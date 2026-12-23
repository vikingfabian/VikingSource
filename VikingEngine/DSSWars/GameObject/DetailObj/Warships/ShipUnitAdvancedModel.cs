using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.Core.DSSWars.Data.Sound;
using VikingEngine.Core.DSSWars.Map.MapData;
using VikingEngine.DSSWars.Map.MapData;
using VikingEngine.DSSWars.Map.MapLib;
using VikingEngine.Graphics;

namespace VikingEngine.DSSWars.GameObject
{
    class ShipUnitAdvancedModel : AbsDetailUnitAdvancedModel
    {
        static int FoamModelIndex = 0;

        Graphics.AbsVoxelObj captain, leftcrew, rightcrew;
        Mesh foamModel;
        Vector3 captainPosDiff, leftCrewPosDiff, rightCrewPosDiff;
        
        GameTimeStamp soundStamp = GameTimeStamp.None;

        public ShipUnitAdvancedModel()
        { }

        public ShipUnitAdvancedModel(AbsSoldierUnit soldier)
            : base(soldier)
        {
            switch (soldier.soldierData.modelName)
            {
                case LootFest.VoxelModelName.wars_soldier_ship:
                    captainPosDiff = new Vector3(0, 0.28f, -.3f);
                    leftCrewPosDiff = new Vector3(-0.076f, 0.14f, 0.07f);
                    break;
                case LootFest.VoxelModelName.wars_archer_ship:
                    captainPosDiff = new Vector3(0, 0.28f, -.3f);
                    leftCrewPosDiff = new Vector3(-0.076f, 0.14f, 0.07f);
                    break;
                case LootFest.VoxelModelName.wars_folk_ship:
                    captainPosDiff = new Vector3(-0.05f, 0.18f, -.27f);
                    leftCrewPosDiff = new Vector3(-0.076f, 0.12f, 0.065f);
                    break;
                case LootFest.VoxelModelName.wars_viking_ship:
                    captainPosDiff = new Vector3(0.05f, 0.12f, -0.34f);
                    leftCrewPosDiff = new Vector3(-0.076f, 0.12f, -0.05f);
                    break;
                case LootFest.VoxelModelName.wars_ballista_ship:
                    captainPosDiff = new Vector3(0, 0.14f, -0.05f);
                    leftCrewPosDiff = new Vector3(-0.076f, 0.14f, 0.00f);
                    break;
                case LootFest.VoxelModelName.wars_knight_ship:
                    captainPosDiff = new Vector3(0, 0.34f, -.3f);
                    leftCrewPosDiff = new Vector3(-0.076f, 0.17f, 0.06f);
                    break;
            }

            captainPosDiff = soldier.soldierData.modelScale * captainPosDiff;//new Vector3(-0.05f, 0.18f, -.27f);

            leftCrewPosDiff = soldier.soldierData.modelScale * leftCrewPosDiff;//new Vector3(-0.076f, 0.12f, 0.065f);
            rightCrewPosDiff = leftCrewPosDiff;
            rightCrewPosDiff.X = -rightCrewPosDiff.X;

            float crewScale = DssConst.Men_StandardModelScale * 1.6f;

            var faction = soldier.pfaction.GetFaction();

            if (faction == null)
            {
                return;
            }

            captain = faction.AutoLoadModelInstance_batched(
                LootFest.VoxelModelName.wars_captain, DssConst.Men_StandardModelScale * 0.7f);

            leftcrew = faction.AutoLoadModelInstance_batched(
                LootFest.VoxelModelName.wars_shipcrew, crewScale);

            rightcrew = faction.AutoLoadModelInstance_batched(
                LootFest.VoxelModelName.wars_shipcrew, crewScale);

            if (Ref.gamesett.waterFoam)
            {
                if (!DssRef.models.shipWaveModels.TryPop(out foamModel))
                {
                    foamModel = new Mesh(LoadedMesh.plane, Vector3.Zero, DssConst.Men_StandardModelScale * 3f * new Vector3(0.96f, 1, 2), TextureEffectType.Flat,
                        SpriteName.WaterEdgeMask_ship, Color.White, false);
                    foamModel.Opacity = WaterEdgeBuilder.Opacity;
                    foamModel.position.Y = MapHeight2.WaterFoamY - 0.005f;
#if DEBUG
                    FoamModelIndex++;
                    foamModel.DebugName = "Foam model " + FoamModelIndex.ToString();
#endif
                }

                foamModel.AddToRender(DrawGame.WaterEffectLayer);
            }
        }

        public override void update(AbsSoldierUnit soldier)
        {
            if (model == null)
            { return; }
                
            base.update(soldier);
           
            model.position.Y -= 0.02f;
            WP.Rotation1DToQuaterion(model, soldier.rotation.Radians);

            captain.Rotation = model.Rotation;
            captain.position = model.Rotation.TranslateAlongAxis(
                captainPosDiff, model.position);

            leftcrew.Rotation = model.Rotation;
            leftcrew.position = model.Rotation.TranslateAlongAxis(
                leftCrewPosDiff, model.position);

            rightcrew.Rotation = model.Rotation;
            rightcrew.position = model.Rotation.TranslateAlongAxis(
                rightCrewPosDiff, model.position);

            if (foamModel != null)
            {
                foamModel.position.X = model.position.X;
                foamModel.position.Z = model.position.Z;
                foamModel.Rotation = model.Rotation;
            }

            if (soldier.state.walking )
            {
                for (int i = 0; i < Ref.GameTimePassed33ms; ++i)//
                {
                    Engine.ParticleHandler.AddParticleAreaFlat(Graphics.ParticleSystemType.WaterFoam, VectorExt.SetY(model.position, MapHeight2.WaterFoamY),
                    DssConst.Men_StandardModelScale * 0.8f, 5);
                }
            }

            if (soundStamp.TimeOut())
            {
                soundStamp.setTimeFromNow(DssConst.ShipSoundTimeSec.PeRandom());
                if (Ref.peRnd.ChanceF(DssConst.SoundChanceShip))
                {
                    SoundLib.ship_knirr.Play(model.position);
                }
            }
        }

        public override void displayHealth(float percHealth)
        {
            if (captain != null)
            {
                int viewCount = (int)Math.Ceiling(12 * percHealth);
                int left = viewCount / 2;
                int right = viewCount - left;

                leftcrew.Frame = 6 - left;
                rightcrew.Frame = 6 - right;
            }
        }

        public override void DeleteMe()
        {
            base.DeleteMe();

            if (captain != null)
            {
                captain.DeleteMe();
                leftcrew.DeleteMe();
                rightcrew.DeleteMe();
                if (foamModel != null)
                {
                    foamModel.DeleteMe();
                    DssRef.models.shipWaveModels.Push(foamModel);
                    foamModel = null;
                }
            }
        }

    }

}
