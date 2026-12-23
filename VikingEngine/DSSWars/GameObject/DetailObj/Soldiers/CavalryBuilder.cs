using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.Core.DSSWars.Data.Sound;
using VikingEngine.Core.DSSWars.Map.MapData;
using VikingEngine.DSSWars.Data;
using VikingEngine.Graphics;
using VikingEngine.LootFest;


namespace VikingEngine.DSSWars.GameObject
{
    
    class CavalryBuilder : ConscriptedSoldierBuilder
    {
        public CavalryBuilder()
            :base()
        {
            unitBuildType = UnitBuildType.ConscriptCavalry;
            
            targetSpotRange = StandardTargetSpotRange;
            
            goldCost = MathExt.MultiplyInt(2, DssLib.GroupDefaultCost);

            modelAdjY = 0.1f;
        }

        public override AbsSoldierUnit CreateUnit(bool bannerman)
        {
            return new CavalrySoldier();
        }
    }

    class CavalrySoldier : BaseSoldier
    {
        public CavalrySoldier()
            : base()
        {    
            
        }

        protected override DetailUnitModel initModel(bool bannerman)
        {
            updateGroudY(true);
            if (bannerman)
            {
                return new CavalryBannerModel(this);
            }
            else
            {
                return new CavalryModel(this);
            }
        }
    }

    

    class CavalryModel : SoldierUnitAdvancedModel
    {
        Graphics.VoxelModelInstance animalmodel;
        protected float riderY;
        public CavalryModel(AbsSoldierUnit soldier)
           : base(soldier)
        {
            AnimalProfile modelData = AnimalModel(soldier.group.soldierConscript.conscript.animal);
            walkSound = modelData.walkSoundType;
            animalNoiseType = modelData.noiseType;
            animalmodel = DssRef.models.ModelInstance_drawbatch(modelData.modelName, modelData.scale);
            riderY = modelData.riderY;
            

            walkingAnimation = modelData.animation;
            //var soldierProfile = soldier.Profile();
            walkingAnimation.attackframe = CharacterModelBuilder.AttackFrame;
            walkingAnimation.idleframe = CharacterModelBuilder.IdleFrame;
            walkingAnimation.idleblinkframe = CharacterModelBuilder.IdleBlinkFrame;

            resetAnimalNoise();
        }

        public static AnimalProfile AnimalModel(Resource.ItemResourceType animal)
        {
            AnimalProfile modelData;
            switch (animal)
            {
                case Resource.ItemResourceType.Pony:
                    modelData = DssVar.ponyModel;
                    modelData.wagonPullDistance = 0.2f;
                    break;

                default:
                    modelData = DssVar.horseModel;
                    if (Ref.rnd.Chance(0.2))
                    {
                        modelData.modelName = VoxelModelName.horse_white;
                    }
                    break;

                case Resource.ItemResourceType.WarHorse:
                    modelData = DssVar.warHorseModel;
                    break;

                case Resource.ItemResourceType.DraftHorse:
                    modelData = DssVar.draftHorseModel;
                    break;

                case Resource.ItemResourceType.Oxen:
                    modelData = DssVar.oxenModel;
                    break;
                case Resource.ItemResourceType.KineOxen:
                    modelData = DssVar.kineOxenModel;
                    break;

                case Resource.ItemResourceType.WildPig:
                    modelData = DssVar.wildpigModel;
                    break;
                case Resource.ItemResourceType.WildHog:
                    modelData = DssVar.hogModel;
                    break;
                case Resource.ItemResourceType.WarHog:
                    modelData = DssVar.warhogModel;
                    break;
                case Resource.ItemResourceType.StagHog:
                    modelData = DssVar.stagHogModel;
                    break;

                case Resource.ItemResourceType.Wolf:
                    modelData = DssVar.wolfModel;
                    break;

                case Resource.ItemResourceType.Warg:
                    modelData = DssVar.wargModel;
                    break;

                case Resource.ItemResourceType.AlphaWarg:
                    modelData = DssVar.alphaWargModel;
                    break;

                case Resource.ItemResourceType.WildCat:
                    modelData = DssVar.wildcatModel;
                    break;
                case Resource.ItemResourceType.Lion:
                    modelData = DssVar.lionModel;
                    break;
                case Resource.ItemResourceType.WarLion:
                    modelData = DssVar.warlionModel;
                    break;

                case Resource.ItemResourceType.Elephant:
                    modelData = DssVar.elephantModel;
                    break;

                case Resource.ItemResourceType.WarElephant:
                    modelData = DssVar.warElephantModel;
                    break;

                case Resource.ItemResourceType.Oliphant:
                    modelData = DssVar.oliphantModel;
                    break;
            }
            return modelData;
        }

        public override void update(AbsSoldierUnit soldier)
        {
            base.update(soldier);

            model.position.Y += riderY;
        }

        protected override void updateAnimation(AbsSoldierUnit soldier)
        {
            if (soldier.inAttackAnimation())
            {
                model.Frame = walkingAnimation.attackframe;
            }
            else
            {
                model.Frame = walkingAnimation.idleframe;
            }

            if (soldier.state.walking)
            {
                float move = soldier.walkingSpeedWithModifiers(Ref.DeltaGameTimeMs);

                walkingAnimation.update(move, animalmodel, out bool enterEvenFrame);
                if (enterEvenFrame && Ref.peRnd.ChanceF(0.1f))
                {
                    SoundLib.WalkSounds[(int)walkSound].Play(animalmodel.position);
                }

                if (Ref.peRnd.Chance(0.5 / Ref.UpdateTimes60FPS))
                {
                    Engine.ParticleHandler.AddParticles(Graphics.ParticleSystemType.Dust, Ref.peRnd.Vector3_SqXZ(animalmodel.position, 0.02f));
                }
            }
            else 
            {
                animalmodel.Frame = 0;
            }

            WP.Rotation1DToQuaterion(model, soldier.rotation.Radians);
            
            animalmodel.position = model.position;
            animalmodel.Rotation = model.Rotation;

            updateAnimalNoise();
        }

        public override void DeleteMe()
        {
            base.DeleteMe();
            animalmodel.preRemoveFromDrawBatch();
        }
    }

    class CavalryBannerModel : CavalryModel
    {
        HorseBanner banner;

        public CavalryBannerModel(AbsSoldierUnit soldier)
            : base(soldier)
        {
            banner = new HorseBanner(soldier.pfaction.GetFaction(), soldier.soldierData.modelScale, riderY);
        }

        protected override void updateAnimation(AbsSoldierUnit soldier)
        {
            base.updateAnimation(soldier);
            banner.update(soldier);
        }

        public override void DeleteMe()
        {
            base.DeleteMe();
            banner.DeleteMe();
        }

        public override void onNewModel(VoxelModelName name, VoxelModel master, AbsSoldierUnit unit)
        {
            base.onNewModel(name, master, unit);
            banner.onNewModel_asynch(name, master);
        }
    }

    class HorseBanner : AbsModelAttachment_Batched
    {
        public HorseBanner(Faction faction, float soldierScale, float riderY)
        {
            model = faction.AutoLoadModelInstance_batched(
               modelName(), soldierScale * 0.8f);
            diff = new Vector3(-0.12f, 0.06f, -0.05f) * soldierScale;
            diff.Y += riderY;
        }

        public override void update(AbsSoldierUnit parent)
        {
            base.update(parent);
            model.Rotation.RotateWorldX(MathExt.TauOver4);
        }

        protected override VoxelModelName modelName()
        {
            return VoxelModelName.horsebanner;
        }
    }
}
