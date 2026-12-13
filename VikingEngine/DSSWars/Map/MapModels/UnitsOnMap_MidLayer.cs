using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using VikingEngine.Core.BlackBolts.Data;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.Map.MapData;
using VikingEngine.DSSWars.Map.MapLib;
using VikingEngine.DSSWars.Resource;
using VikingEngine.Graphics;

namespace VikingEngine.DSSWars.Map.MapModels
{
    abstract class AbsUnitsOnMap
    {
        int processFactionCount = 20;
        protected List<Graphics.PolygonColor> polygons = new List<Graphics.PolygonColor>(256);

        bool processing = true;
        SpottedArrayCounter<Faction> factions;
        SpottedArrayCounter<City> cities;
        Graphics.IVerticeData verticeData;
        protected Graphics.VoxelModel model;
        LoadedTexture textureType;

        Timer.Basic updateTimer = new Timer.Basic(500, false);

        public AbsUnitsOnMap(int layer, LoadedTexture textureType)
        {
            this.textureType = textureType;
            factions = DssRef.world.factions.counter();
            cities = DssRef.world.cities.counter();
            model = new Graphics.VoxelModel(false);
            
            model.AddToRender(layer);
            model.Visible = false;
        }

        public void update()
        {
            if (!processing)
            {
                if (verticeData != null)
                {
                    model.BuildFromVerticeData(verticeData,
                        new List<int> { verticeData.DrawData.numTriangles / 2 }, textureType);
                    model.Visible = true;

                    verticeData = null;
                }

                processFactionCount = Bound.Min(DssRef.world.factions.Count / 10, 1);
                factions = DssRef.world.factions.counter();
                cities = DssRef.world.cities.counter();
                begin();

                processing = true;
            }


        }

        virtual protected void begin()
        { }

        public void asynchUpdate()
        {
            if (processing)
            {

                for (int i = 0; i < processFactionCount; ++i)
                {
                    if (factions.Next())
                    {
                        var faction_sp = factions.sel;
                        if (faction_sp != null)
                        {
                            addFaction(faction_sp);
                        }
                    }
                    else
                    { //Complete
                        if (polygons.Count > 0)
                        {
                            model.Visible = true;
                            verticeData = Graphics.PolygonLib.BuildVDFromPolygons(
                                new Graphics.PolygonsAndTrianglesColor(polygons, null));
                            polygons.Clear();
                        }
                        else
                        {
                            model.Visible = false;
                            updateTimer.Reset();
                        }
                        processing = false;
                        return;
                    }
                }
            }
        }

        abstract protected void addFaction(Faction faction_sp);
    }
    class UnitsOnMap_MidLayer: AbsUnitsOnMap
    {
        

        public UnitsOnMap_MidLayer()
            :base(DrawGame.MidLayer, LoadedTexture.SpriteSheet)
        {
            Graphics.CustomEffect ModelEffect = new Graphics.CustomEffect("FlatVerticeColor", false);

            model.Effect = ModelEffect;

        }

        override protected void addFaction(Faction faction_sp)
        {
            faction_sp.Colors(out Color main, out Color second);
            PolygonColor topPoly = new PolygonColor();
            topPoly.setSprite(SpriteName.WarsTextureGroupSquare, Dir4.N);
            topPoly.SetColor(main);

            var armies = faction_sp.armies.counter();
            while (armies.Next())
            {
                if (armies.sel.inFogView)
                {
                    var groups = armies.sel.groups.counter();
                    while (groups.Next())
                    {
                        Vector3 pos = groups.sel.position;
                        pos.Y += 0.07f;

                        if (pos.Y < MapHeight2.UnitQuadMinY)
                        {
                            pos.Y = MapHeight2.UnitQuadMinY;
                        }

                        topPoly.quadXZPlacement(pos,
                            new Vector2(groups.sel.groupRadius), groups.sel.rotation.radians - MathExt.TauOver4);
                        polygons.Add(topPoly);

                        topPoly.quadXZSides(0.08f, SpriteName.WhiteArea_LFtiles, Dir4.N, second, polygons);

                        PolygonColor typeSymbol = topPoly;
                        typeSymbol.Move(new Vector3(0, 0.01f, 0));
                        typeSymbol.setSprite(SpriteName.WarsTextureGroupSquareMelee, Dir4.N);
                        typeSymbol.SetColor(second);


                    }
                }
            }

            topPoly = new PolygonColor();
            topPoly.setSprite(SpriteName.WarsDelivery, Dir4.E);
            topPoly.SetColor(Color.White);

            SpottedPointerArrayCounter citiesC = new SpottedPointerArrayCounter();
            while (citiesC.Next(ref faction_sp.cities, DssRef.world.cities, out City citySel))
            {
                if (citySel.fogExplored)
                {
                    for (int i = 0; i < citySel.transportWorkers.Count; i++)
                    {
                        if (citySel.transportWorkers[i].state == Core.DSSWars.Transport.TransportState.InRoute)
                        {
                            if (citySel.transportWorkers[i].moveAlongHighPath.WorldPos(citySel.transportPaths.Array[citySel.transportWorkers[i].pathIndex].path,
                                out var position, out _, out _))
                            {
                                position.Y = WP.GroundY(position) + 0.06f;
                                topPoly.quadXZPlacement(position,
                                    new Vector2(0.8f), 0);
                                polygons.Add(topPoly);

                                IconName.Item(citySel.transportWorkers[i].carry.type, out var icon, out _);
                                PolygonColor typeSymbol = topPoly;
                                position.Y += 0.05f;
                                position.Z -= 1f;

                                typeSymbol.quadXZPlacement(position,
                                    new Vector2(0.5f), 0);
                                typeSymbol.setSprite(icon, Dir4.E);
                                polygons.Add(typeSymbol);
                            }
                        }
                    }
                }
            }
        }
    }

    class UnitsOnMap_FarLayer : AbsUnitsOnMap
    {
        const float AddY = 0.16f;
        const float OutlineAddY = AddY - 0.05f;

        static readonly IntervalF StrengthPercToScale = new IntervalF(1f, 2f);
        IntervalF armyStrengthRange;
        public UnitsOnMap_FarLayer()
            : base(DrawGame.FarLayer, LoadedTexture.FlagTexture)
        {
            model.Effect = Engine.Draw.TextureEffects[(int)TextureEffectType.Flat];
        }
        protected override void begin()
        {
            base.begin();
            armyStrengthRange = new IntervalF(1f, Bound.Min(DssRef.state.strongestArmy, 200f));
        }

        override protected void addFaction(Faction faction)
        {
            if (faction.armies.Count > 0)
            {
                Sprite sprite = faction.player.profile.flag.GetOrCreateSprite(faction.myIndex);
                PolygonColor topPoly = new PolygonColor();
                topPoly.setSprite(sprite.SourceF, Dir4.E);
                PolygonColor outlinePoly = new PolygonColor();
                outlinePoly.setSprite(DssRef.world.blackFlagSprite.SourceF, Dir4.E);

                var armies = faction.armies.counter();
                while (armies.Next())
                {                   
                    if (armies.sel.inFogView && armies.sel.strengthValue > 0)
                    {
                        float scale = armyStrengthRange.GetValuePercentPosClamped(armies.sel.strengthValue);
                        scale = StrengthPercToScale.GetFromPercent(scale);
                        topPoly.quadXZPlacement(VectorExt.AddY( armies.sel.position, AddY), new Vector2(scale), 0);
                        polygons.Add(topPoly);
                        outlinePoly.quadXZPlacement(VectorExt.AddY(armies.sel.position,OutlineAddY), new Vector2(scale * 1.2f), 0);
                        polygons.Add(outlinePoly);
                    }
                }
            }   

        }
    }
}
