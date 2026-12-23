using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;
using VikingEngine.Core.Wand.Equipment;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.Conscript;
using VikingEngine.DSSWars.Resource;

namespace VikingEngine.Core.DSSWars.Conscript2
{
    static class BarracksCategoryLib
    {
        public static void Properties(BarracksCategory type, out SpriteName icon, out string name, out ItemResourceType[] weapons, out bool hasGuardOption)
        {
            hasGuardOption = true;
            switch (type)
            {
                default:
                case BarracksCategory.All:
                    name = "All barracks";
                    weapons = null;
                    icon = SpriteName.MissingImage;
                    break;

                case BarracksCategory.Soldier:
                    name = DssRef.lang.BuildingType_SoldierBarracks;
                    weapons = ConscriptDataLib.SoldierWeapons;
                    icon = SpriteName.WarsBuild_SoldierBarracks;
                    break;
                case BarracksCategory.Archer:
                    name = DssRef.lang.BuildingType_ArcherBarracks;
                    weapons = ConscriptDataLib.ArcherWeapons;
                    icon = SpriteName.WarsBuild_ArcherBarracks;
                    break;
                case BarracksCategory.Warmashine:
                    name = DssRef.lang.BuildingType_WarmachineBarracks;
                    weapons = ConscriptDataLib.WarmachineWeapons;
                    icon = SpriteName.WarsBuild_WarmachineBarracks;
                    break;
                case BarracksCategory.Gun:
                    name = DssRef.lang.BuildingType_GunBarracks;
                    weapons = ConscriptDataLib.GunWeapons;
                    icon = SpriteName.WarsBuild_GunBarracks;
                    break;
                case BarracksCategory.Cannon:
                    name = DssRef.lang.BuildingType_CannonBarracks;
                    weapons = ConscriptDataLib.CannonWeapons;
                    icon = SpriteName.WarsBuild_CannonBarracks;
                    break;

                case BarracksCategory.AnimalTrainer:
                    name =DssRef.todoLang.BuildingType_AnimalTrainer;
                    weapons = null;
                    icon = SpriteName.MissingImage;
                    break;
            }
        }
    }
    enum BarracksCategory : byte
    {
        All,
        Soldier,
        Archer,
        Warmashine,
        Gun,
        Cannon,
        AnimalTrainer,
        NUM
    }
}
