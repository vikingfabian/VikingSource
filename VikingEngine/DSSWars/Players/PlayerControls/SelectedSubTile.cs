using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using VikingEngine.Core.BlackBolts.Player;
using VikingEngine.Core.DSSWars.Map.MapData;
using VikingEngine.DSSWars.Build;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.GameObject.ObjectPointer;
using VikingEngine.DSSWars.Map.MapData;
using VikingEngine.DSSWars.Map.MapLib;
using VikingEngine.Graphics;
using VikingEngine.LootFest.Players;
using static System.Collections.Specialized.BitVector32;

namespace VikingEngine.DSSWars.Players
{
    class SelectedSubTile
    {
        public bool hasSelection = false;
        public IntVector2 subTilePos;
        public MapTile1_1 subTile;
        Mesh model;
        public bool isNew = false;
        public SelectTileResult selectTileResult = SelectTileResult.None;
        public bool tileOfInterest = false;
        public City city;
        public SelectedSubTile(LocalPlayer player, bool isHover)
        {
            model = CreateOutlineModel(player, isHover);
           
        }

        public void clear()
        {
            hasSelection = false;
            selectTileResult = SelectTileResult.None;
            tileOfInterest = false;
            //subTile = SubTile.Empty;
        }

        public static Mesh CreateOutlineModel(LocalPlayer player, bool isHover)
        {
            LoadedMesh loadedMesh;
            float scale;

            if (isHover)
            {
                loadedMesh = LoadedMesh.SelectSquareDotted;
                scale = Map.MapData.MapTile1_1.ModelScale * 1.1f;
            }
            else
            {
                loadedMesh = LoadedMesh.SelectSquareSolid;
                scale = Map.MapData.MapTile1_1.ModelScale * 1.0f;
            }

            var model = new Mesh(loadedMesh, Vector3.Zero, new Vector3(scale),
                TextureEffectType.Flat, SpriteName.WhiteArea, Color.White, false);

            model.setVisibleCamera(player.playerData.localPlayerIndex);
            model.AddToRender(DrawGame.NearLayer);
            model.Visible = false;

            return model;
        }

        public void update(IntVector2 subTilePos, LocalPlayer player)
        {
            isNew = false;

            if (DssRef.world.subTileGrid.TryGet(subTilePos, out subTile))
            {
                if (this.subTilePos != subTilePos || DssRef.time.oneSecond)
                {
                    this.subTilePos = subTilePos;
                    isNew = true;
                    tileOfInterest = false;
                    if (DssRef.world.sumtileGrid.TryGet(WP.MaptileToSumTile(subTilePos), out var tile))
                    {
                        city = tile.pcity.City();
                    }

                    if (player.gameControls.InBuildOrdersMode())
                    {
                        selectTileResult = player.gameControls.build.buildMode;
                        hasSelection = true;
                        model.position = WP.MaptileToWorldPosXYZ(subTilePos);
                        //model.position.Y = subTile.groundY;

                        
                        return;
                    }
                    else
                    {
                        selectTileResult = SelectTileResult.None;
                        hasSelection = false;

                        if (city != null) 
                        {
                            if (city.pfaction == player.pfaction)
                            {
                                switch (subTile.mainTerrain)
                                {
                                    case TerrainMainType.Building:
                                        tileOfInterest = true;
                                        switch ((TerrainBuildingType)subTile.subTerrain)
                                        {
                                            case TerrainBuildingType.CityHall_Tent:
                                            case TerrainBuildingType.CityHall_Village:
                                            case TerrainBuildingType.CityHall_Town:
                                            case TerrainBuildingType.CityHall_Capital:
                                                selectTileResult = SelectTileResult.CityHall;
                                                break;
                                            //case TerrainBuildingType.LocalTransport:
                                            ////case TerrainBuildingType.PostalLevel2:
                                            ////case TerrainBuildingType.PostalLevel3:
                                            //    selectTileResult = SelectTileResult.Postal;
                                            //    break;
                                            //case TerrainBuildingType.MerchantTransport:
                                            ////case TerrainBuildingType.RecruitmentLevel2:
                                            ////case TerrainBuildingType.RecruitmentLevel3:
                                            //    selectTileResult = SelectTileResult.Recruitment;
                                            //    break;
                                            //case TerrainBuildingType.ArmedTransport:
                                            //case TerrainBuildingType.GoldDeliveryLevel2:
                                            //case TerrainBuildingType.GoldDeliveryLevel3:
                                            //    selectTileResult = SelectTileResult.GoldDeliver;
                                            //    break;

                                            case TerrainBuildingType.SoldierBarracks:
                                            case TerrainBuildingType.ArcherBarracks:
                                            case TerrainBuildingType.WarmachineBarracks:
                                            //case Map.TerrainBuildingType.KnightsBarracks:
                                            case TerrainBuildingType.GunBarracks:
                                            case TerrainBuildingType.CannonBarracks:
                                                selectTileResult = SelectTileResult.Conscript;
                                                break;

                                            //case TerrainBuildingType.School:
                                            //    selectTileResult = SelectTileResult.School;
                                            //    break;
                                            //case TerrainBuildingType.ResearchCenter:
                                            //    selectTileResult = SelectTileResult.ResearchCenter;
                                            //    break;
                                            //case TerrainBuildingType.BookPress:
                                            //    selectTileResult = SelectTileResult.BookPress;
                                            //    break;

                                            case TerrainBuildingType.Cesspit:
                                                selectTileResult = SelectTileResult.CessPit;
                                                break;
                                        }
                                        break;

                                    case TerrainMainType.Mine:
                                        tileOfInterest = true;
                                        break;

                                    case TerrainMainType.Resourses:
                                        tileOfInterest = true;
                                        break;

                                    case TerrainMainType.Foil:
                                        switch ((TerrainSubFoilType)subTile.subTerrain)
                                        {
                                            //case TerrainSubFoilType.WheatFarm:
                                            //case TerrainSubFoilType.WheatFarmUpgraded:
                                            //case TerrainSubFoilType.ClayPit:
                                            //case TerrainSubFoilType.BogIron:
                                            default:
                                                tileOfInterest = true;
                                                break;
                                        }
                                        break;
                                    case TerrainMainType.Wall:
                                        selectTileResult = SelectTileResult.Wall;
                                        tileOfInterest = true;
                                        //hasSelection = true;
                                        //model.position = WP.SubtileToWorldPosXZgroundY_Centered(subTilePos);
                                        break;
                                    case TerrainMainType.Decor:
                                        tileOfInterest = true;
                                        break;
                                }

                                if (player.profile.casualControls && selectTileResult != SelectTileResult.CityHall)
                                {
                                    selectTileResult = SelectTileResult.None;
                                }

                                hasSelection = selectTileResult != SelectTileResult.None;
                                model.position = WP.SubtileToWorldPosXZgroundY_Centered(subTilePos);
                            }
                        }
                    }
                }
            }
            else
            {
                selectTileResult = SelectTileResult.None;
                hasSelection = false;
            }
        }

        public static MayBuildResult mayTerraform(IntVector2 subTilePos, LocalPlayer player, GroundType toGround, out City city)
        {
            city = null;

            if (DssRef.state.GodPowers())
            {
                return MayBuildResult.Yes;
            }
            if (DssRef.world.subTileGrid.TryGet(subTilePos, out var subTile))
            {
                if (subTile.groundType != toGround && GroundPropertiesLib.Get(subTile.groundType).canTerraform)
                {
                    city = DssRef.world.sumtileGrid.Get(WP.MaptileToSumTile(subTilePos)).pcity.City();
                    if (city.pfaction == player.pfaction)
                    {

                        return MayBuildResult.Yes;
                    }
                    else
                    {
                        return MayBuildResult.No_OutsideRegion;
                    }
                }
            }

            return MayBuildResult.No_BadGround;
        }

        public MayBuildResult mayBuild(LocalPlayer player, out GroundType? mustTerraform, out bool upgrade)
        {
            if (DssRef.state.GodPowers())
            {
                upgrade = false;
                mustTerraform = null;
                return MayBuildResult.Yes;
            }
            return MayBuild(subTilePos, player, out mustTerraform, out upgrade, out _);
        }

        public static MayBuildResult MayBuild(IntVector2 subTilePos, LocalPlayer player, out GroundType? mustTerraform, out bool upgrade, out City city)
        {
            if (DssRef.world.subTileGrid.TryGet(subTilePos, out var subTile))
            { 
                if (DssRef.world.sumtileGrid.TryGet(WP.MaptileToSumTile(subTilePos), out var tile))
                {
                    //if (tile.MayBuild())
                    {
                        

                        var result = MayBuild(tile.pcity, subTile, subTilePos, player, out mustTerraform, out upgrade);
                        if (tile.pcity.HasValue())
                        {
                            city = tile.pcity.City();
                        }
                        else
                        {
                            city = player.gameControls.map.selection.obj.GetCity();
                        }
                        return result;
                    }
                }
            }

            city = null;
            upgrade = false;
            mustTerraform = null;
            return MayBuildResult.ERR;
        }

        public static MayBuildResult MayBuild(PCity tilePCity, MapTile1_1 subTile, IntVector2 subTilePos, LocalPlayer player, out GroundType? mustTerraform, out bool upgrade)
        {
            mustTerraform = null;
            upgrade = false;

            MayBuildResult regionResult = BuildLib.Get(player.gameControls.build.placeBuildingType).mayBuild_regionCheck(tilePCity, subTilePos, player.pfaction, player.gameControls.map.selection.obj.GetCity());

            //if (tilecity != null)
            //{
            //    if (tilecity.pfaction.GetPlayer() == player || DssRef.state.GodPowers())
            //    {
            switch (regionResult)
            {
                default:
                    return regionResult;

                case MayBuildResult.Yes:
                case MayBuildResult.Yes_ChangeCity:
                    MayBuildResult tileMayBuild = subTile.MayBuild(player.gameControls.build.placeBuildingType, false, out mustTerraform, out upgrade);
                    return tileMayBuild;

            }

                    //if (tileMayBuild == MayBuildResult.Yes)
                    //{
                    //    if (player.gameControls.map.selection.obj == tilecity)
                    //    {
                    //        return MayBuildResult.Yes;
                    //    }
                    //    else
                    //    {
                    //        List<BuildAndExpandType> available = new List<BuildAndExpandType>((int)BuildAndExpandType.NUM_NONE);
                    //        AvailableBuildTypes.Available(available, tilecity, false);

                    //        if (!available.Contains(player.gameControls.build.placeBuildingType))
                    //        {
                    //            return MayBuildResult.Yes_ChangeCity;
                    //        }
                    //        else
                    //        {
                    //            return MayBuildResult.No_OutsideRegion;
                    //        }
                    //    }
                    //}
                    //else
                    //{ 
                    //    return tileMayBuild;
                    //}
            //    }
            //}

            //return MayBuildResult.No_OutsideRegion;
        }

        //public MayBuildResult MayBuild(LocalPlayer player, out bool upgrade)
        //{
        //    upgrade = false;
        //    if (city != null)
        //    {
        //        if (city.faction.player == player)
        //        {
        //            //var current = subTile.GeBuildingType();
        //            if (subTile.MayBuild(player.buildControls.placeBuildingType, out upgrade))
        //            {
        //                if (player.mapControls.selection.obj == city)
        //                {
        //                    return MayBuildResult.Yes;
        //                }
        //                else
        //                {
        //                    return MayBuildResult.Yes_ChangeCity;
        //                }
        //            }
        //            else
        //            {
        //                return MayBuildResult.No_Occupied;
        //            }
        //        }
        //    }

        //    return MayBuildResult.No_OutsideRegion;
        //}

        public static bool MayDemolish(IntVector2 subTilePos, LocalPlayer player, out City city)
        {
            if (DssRef.world.subTileGrid.TryGet(subTilePos, out var subTile))
            {
                IntVector2 tilePos = WP.MaptileToSumTile(subTilePos);
                if (DssRef.world.sumtileGrid.TryGet(tilePos, out var tile) && tile.pcity.HasValue())
                {
                    city = tile.pcity.City();
                    
                        if (city.pfaction.GetPlayer() == player || DssRef.state.GodPowers())
                        {
                            if (subTilePos != city.citySquareSubtilePos && subTilePos != city.maptilePos) //center tile is protected
                            {
                                if (subTile.mainTerrain == TerrainMainType.Mine)
                                {
                                    return subTile.orient_variantOrLvl.Value2 > 0;
                                }

                                var buildingType = BuildLib.GetType(subTile.mainTerrain, subTile.subTerrain);
                                if (buildingType != BuildAndExpandType.NUM_NONE)
                                {
                                    return true;
                                }
                            }
                        }
                    
                }
            }
            city = null;
            return false;
        }


        public bool viewSelection(bool view)
        {
            model.Visible = hasSelection && view;
            return model.Visible;
        }

        //public bool selectable(Faction playerFaction, out City city)
        //{
        //    selectTileResult = SelectTileResult.None;
        //    if (hasSelection)
        //    {
        //        if (DssRef.world.tileGrid.TryGet(WP.SubtileToTilePos(subTilePos), out var tile))
        //        {
        //            city = tile.City();
        //            if (city.faction == playerFaction)
        //            {
        //                switch (subTile.GeBuildingType())
        //                {
        //                    case Map.TerrainBuildingType.StoneHall:
        //                        selectTileResult = SelectTileResult.CityHall;
        //                        break;
        //                    case Map.TerrainBuildingType.Square:
        //                        selectTileResult = SelectTileResult.Resources;
        //                        break;
        //                }

        //                return selectTileResult != SelectTileResult.None;
        //            }
        //        }
        //    }

        //    city = null;
        //    return false;
        //}
    }

    enum SelectTileResult
    { 
        None,
        CityHall,
        Postal,
        Recruitment,
        GoldDeliver,
        Conscript,
        //School,
        //ResearchCenter,
        //BookPress,
        Wall,
        CessPit,
        //Resources,

        Build,
        Terraform,
        ClearTerrain,
        Demolish,

        EditorBuild,
        EditorDemolish,

    }

    enum MayBuildResult
    { 
        ERR,
        Yes,
        YesUpgrade,
        Yes_ChangeCity,
        No_OutsideRegion,
        No_InsideRegion,
        No_Occupied,
        No_RequirementFailed,
        No_BadGround,

    }
}
