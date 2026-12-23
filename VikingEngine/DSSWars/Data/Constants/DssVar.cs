using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.Core.DSSWars.Data.Sound;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.GameObject.DetailObj.Soldiers;
using VikingEngine.DSSWars.Resource;
using VikingEngine.LootFest;
using VikingEngine.ToGG.ToggEngine.Map;

namespace VikingEngine.DSSWars
{
    static class DssVar
    {
        public static float Men_AsynchCollisionGroupRadius;
        public static float StandardBoundRadius;
        public static float DefaultGroupSpacing;
        public static float SoldierGroup_Spacing;
        public static float SoldierGroup_Spacing_Radius;
        public static float SoldierGroup_CollisionRadius;
        public static float SoldierGroup_MoveCollisionRadius;

        public static float SoldierGroup_GridExtraSpacing;
        public static float Worker_StandardBoundRadius;
        public static float Men_StandardWalkingSpeed_PerSec;
        public static Vector3 WorkerUnit_ResourcePosDiff;

        public static AnimalProfile emptyAnimalModel;
        public static AnimalProfile fowlModel, henModel, pheasantModel;
        public static AnimalProfile boarModel;
        public static AnimalProfile oxenModel, kineOxenModel;
        public static AnimalProfile pigModel;
        public static AnimalProfile dogModel, houndModel;
        public static AnimalProfile elephantModel, warElephantModel, oliphantModel;
        public static AnimalProfile ponyModel, horseModel, warHorseModel, draftHorseModel;
        public static AnimalProfile wolfModel, wargModel, alphaWargModel;
        public static AnimalProfile wildpigModel, hogModel, warhogModel, stagHogModel;
        public static AnimalProfile wildcatModel, lionModel, warlionModel;

        public static Dictionary<ItemResourceType, ShieldProperties> Shields;
        public static void UpdateConstants()
        {
            emptyAnimalModel = new AnimalProfile(VoxelModelName.ErrorCube, DssConst.Men_StandardModelScale * 0.5f, new WalkingAnimation(), AnimalNoiseType.hen, WalkSoundType.Foot);

            henModel = new AnimalProfile(VoxelModelName.Hen, DssConst.Men_StandardModelScale * 0.3f, new WalkingAnimation(1, 4, WalkingAnimation.StandardMoveFrames * 0.25f), AnimalNoiseType.hen, WalkSoundType.Foot);
            fowlModel = henModel.Copy(VoxelModelName.Fowl, 0.9f);
            pheasantModel = henModel.Copy(VoxelModelName.Pheasant, 1f);

            pigModel = new AnimalProfile(VoxelModelName.Pig, DssConst.Men_StandardModelScale * 0.5f, new WalkingAnimation(1, 2, WalkingAnimation.StandardMoveFrames * 0.5f), AnimalNoiseType.pig, WalkSoundType.Foot);
            boarModel = pigModel.Copy(VoxelModelName.Boar, 0.8f);

            dogModel = new AnimalProfile(VoxelModelName.dog1, DssConst.Men_StandardModelScale * 0.6f, new WalkingAnimation(1, 4, WalkingAnimation.StandardMoveFrames * 1.1f), AnimalNoiseType.dog, WalkSoundType.Foot);
            houndModel = dogModel.Copy(VoxelModelName.hound1, 1.2f);

            oxenModel = new AnimalProfile(VoxelModelName.oxen1, DssConst.Men_StandardModelScale * 1.1f, new WalkingAnimation(1, 4, WalkingAnimation.StandardMoveFrames * 1.1f), AnimalNoiseType.oxen, WalkSoundType.Foot, 0.018f);
            kineOxenModel = oxenModel.Copy(VoxelModelName.kineoxen1, 1.2f);

            horseModel = new AnimalProfile(VoxelModelName.horse_brown, DssConst.Men_StandardModelScale * 1.1f, new WalkingAnimation(1, 6, WalkingAnimation.StandardMoveFrames * 1f), AnimalNoiseType.horse, WalkSoundType.Horse, 0.018f);
            ponyModel = horseModel.Copy(VoxelModelName.pony_brown, 0.8f);
            ponyModel.wagonPullDistance = 0.05f;
            warHorseModel = horseModel.Copy(VoxelModelName.warhorse_brown, 1.1f);
            draftHorseModel = horseModel.Copy(VoxelModelName.drafthorse_red, 1.2f);

            wolfModel = new AnimalProfile(VoxelModelName.wolf1, DssConst.Men_StandardModelScale * 1.1f, new WalkingAnimation(2, 6, WalkingAnimation.StandardMoveFrames * 0.9f), AnimalNoiseType.wolf, WalkSoundType.Foot, 0.018f);
            wargModel = wolfModel.Copy(VoxelModelName.warg1, 1.1f);
            alphaWargModel = wargModel.Copy(VoxelModelName.alphawarg1, 1.1f);

            hogModel = new AnimalProfile(VoxelModelName.hog1, DssConst.Men_StandardModelScale * 1.1f, new WalkingAnimation(1, 4, WalkingAnimation.StandardMoveFrames * 1f), AnimalNoiseType.hog, WalkSoundType.Foot, 0.013f, 0.2f);
            wildpigModel = hogModel.Copy(VoxelModelName.wildpig1, 0.9f);
            warhogModel = hogModel.Copy(VoxelModelName.warhog1, 1.2f);
            stagHogModel = hogModel.Copy(VoxelModelName.staghog1, 1.2f);

            lionModel = new AnimalProfile(VoxelModelName.lion1, DssConst.Men_StandardModelScale * 1.1f, new WalkingAnimation(2, 6, WalkingAnimation.StandardMoveFrames * 0.9f), AnimalNoiseType.lion, WalkSoundType.Foot, 0.018f, 0.23f);
            wildcatModel = lionModel.Copy(VoxelModelName.wildcat1, 0.9f);
            warlionModel = lionModel.Copy(VoxelModelName.warlion1, 1.2f);

            elephantModel = new AnimalProfile(VoxelModelName.Phant_elephant, DssConst.Men_StandardModelScale * 1.9f, new WalkingAnimation(1, 2, WalkingAnimation.StandardMoveFrames * 2), AnimalNoiseType.elephant, WalkSoundType.Heavy, 0, -0.4f);
            elephantModel.riderY = 0.38f * elephantModel.scale;
            warElephantModel = elephantModel.Copy(VoxelModelName.Phant_warelephant, 1.1f);

            oliphantModel = warElephantModel.Copy(VoxelModelName.Phant_oliphant, 1.5f);
            oliphantModel.riderY = 0.42f * oliphantModel.scale;

            Projectile.Projectile_PeekHeight = DssConst.Men_StandardModelScale * 1f;
            Men_AsynchCollisionGroupRadius = StandardBoundRadius * 2f;
            StandardBoundRadius = 0.4f * DssConst.Men_StandardModelScale;
            DefaultGroupSpacing = StandardBoundRadius * 2.5f;
            SoldierGroup_Spacing = DssConst.SoldierGroup_RowWidth * DefaultGroupSpacing * 1.15f;
            SoldierGroup_Spacing_Radius = SoldierGroup_Spacing * 0.5f;
            SoldierGroup_CollisionRadius = DssConst.SoldierGroup_RowWidth * DefaultGroupSpacing * 0.45f;
            SoldierGroup_MoveCollisionRadius = SoldierGroup_CollisionRadius * 0.6f;

            SoldierGroup_GridExtraSpacing = DefaultGroupSpacing;
            Worker_StandardBoundRadius = StandardBoundRadius * 2f;
            Men_StandardWalkingSpeed_PerSec = DssConst.Men_StandardWalkingSpeed * TimeExt.SecondToMs;
            WorkerUnit_ResourcePosDiff = new Vector3(0, DssConst.Men_StandardModelScale * 1.2f, DssConst.Men_StandardModelScale * 0.25f);

            Shields = new Dictionary<ItemResourceType, ShieldProperties>
            {
                { ItemResourceType.NONE, new ShieldProperties() },
                { ItemResourceType.BucklerShield, new ShieldProperties() { blocksRefillTimeSecMultiply = 2, meleeSpeedBonus = 0.4f} },
                { ItemResourceType.RoundShield, new ShieldProperties() { blocksRefillTimeSecMultiply = 3f, meleeSpeedBonus = 0.2f, armorBonus = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 0.25)  } },
                { ItemResourceType.HeaterShield, new ShieldProperties() { blocksRefillTimeSecMultiply = 5, meleeSpeedBonus = 0.0f, armorBonus = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 0.5), moveSpeedMultiply = 0.9f }},
                { ItemResourceType.TowerShield, new ShieldProperties() { blocksRefillTimeSecMultiply = 8, meleeSpeedBonus = -0.4f, armorBonus = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 2), moveSpeedMultiply = 0.7f }},
            };

            BloodBlock.UpdateConstants();
            SoldierGroup.Init();
        }
    }
}
