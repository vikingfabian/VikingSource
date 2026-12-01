using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.DSSWars.Interface;

namespace VikingEngine.DSSWars.Resource
{
    static class CraftResourceLib
    {
        public const int FoodWaterUsage = 3;
        public const int FoodFuelUsage = 3;
        public const int FoodCraftAmount = 25;


        //ORE
        public static readonly CraftBlueprint Copper = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Copper,
            4,
            new UseResource[]
            {
                new UseResource(ItemResourceType.Water_G, 1),
                new UseResource(ItemResourceType.Fuel_G, 10),
                new UseResource(ItemResourceType.CopperOre, 2)
            },
            XP.WorkExperienceType.Smelting,
            XP.ExperienceLevel.Beginner_1,
             Build.BuildAndExpandType.Smelter
        );

        public static readonly CraftBlueprint Cupper_AndCooling = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Copper,
            4,
            new UseResource[]
            {
                new UseResource(ItemResourceType.CoolingFluid, 1),
                new UseResource(ItemResourceType.Fuel_G, 10),
                new UseResource(ItemResourceType.CopperOre, 2)
            },
           XP.WorkExperienceType.Smelting,
           XP.ExperienceLevel.Beginner_1,
            Build.BuildAndExpandType.Smelter
        );

        public static readonly CraftBlueprint Iron = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Iron_G,
            4,
            new UseResource[]
            {
                new UseResource(ItemResourceType.Water_G, 2),
                new UseResource(ItemResourceType.Fuel_G, 30),
                new UseResource(ItemResourceType.IronOre_G, 2)
            },
           XP.WorkExperienceType.Smelting,
           XP.ExperienceLevel.Beginner_1,
            Build.BuildAndExpandType.Smelter
        );

        public static readonly CraftBlueprint Iron_AndCooling = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Iron_G,
            4,
            new UseResource[]
            {
                new UseResource(ItemResourceType.CoolingFluid, 2),
                new UseResource(ItemResourceType.Fuel_G, 30),
                new UseResource(ItemResourceType.IronOre_G, 2)
            },
           XP.WorkExperienceType.Smelting,
           XP.ExperienceLevel.Beginner_1,
            Build.BuildAndExpandType.Smelter
        );

        public static readonly CraftBlueprint Silver = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Silver,
            4,
            new UseResource[]
            {
                new UseResource(ItemResourceType.Water_G, 1),
                new UseResource(ItemResourceType.Fuel_G, 30),
                new UseResource(ItemResourceType.SilverOre, 2)
            },
           XP.WorkExperienceType.Smelting,
           XP.ExperienceLevel.Practitioner_2,
            Build.BuildAndExpandType.Smelter
        );

        public static readonly CraftBlueprint Silver_AndCooling = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Silver,
            4,
            new UseResource[]
            {
                new UseResource(ItemResourceType.CoolingFluid, 1),
                new UseResource(ItemResourceType.Fuel_G, 30),
                new UseResource(ItemResourceType.SilverOre, 2)
            },
           XP.WorkExperienceType.Smelting,
           XP.ExperienceLevel.Practitioner_2,
            Build.BuildAndExpandType.Smelter
        );

        public static readonly CraftBlueprint Tin = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Tin,
            4,
            new UseResource[]
            {
                //new UseResource(ItemResourceType.Water_G, 1),
                new UseResource(ItemResourceType.Fuel_G, 4),
                new UseResource(ItemResourceType.TinOre, 2)
            },
           XP.WorkExperienceType.Smelting,
           XP.ExperienceLevel.Beginner_1,
            Build.BuildAndExpandType.Smelter
        );

        public static readonly CraftBlueprint Lead = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Lead,
            4,
            new UseResource[]
            {

                new UseResource(ItemResourceType.Fuel_G, 10),
                new UseResource(ItemResourceType.LeadOre, 2)
            },
           XP.WorkExperienceType.Smelting,
           XP.ExperienceLevel.Beginner_1,
            Build.BuildAndExpandType.Smelter
        );


        //ALLOY
        public static readonly CraftBlueprint BloomeryIron = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.BloomeryIron,
            4,
            new UseResource[]
            {
                new UseResource(ItemResourceType.Fuel_G, 30),
                new UseResource(ItemResourceType.Iron_G, 5)
            },
           XP.WorkExperienceType.CastMetal,
           XP.ExperienceLevel.Expert_3,
            Build.BuildAndExpandType.Foundry
        );

        public static readonly CraftBlueprint Steel = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Steel,
            4,
            new UseResource[]
            {
                new UseResource(ItemResourceType.Water_G, 2),
                new UseResource(ItemResourceType.BloomeryIron, 4)
            },
           XP.WorkExperienceType.CraftMetal,
           XP.ExperienceLevel.Expert_3,
           Build.BuildAndExpandType.Smith
        );

        public static readonly CraftBlueprint Steel_AndCooling = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Steel,
            4,
            new UseResource[]
            {
                new UseResource(ItemResourceType.CoolingFluid, 2),
                new UseResource(ItemResourceType.BloomeryIron, 4)
            },
           XP.WorkExperienceType.CraftMetal,
           XP.ExperienceLevel.Expert_3,
           Build.BuildAndExpandType.Smith
        );

        public static readonly CraftBlueprint CastIron = new CraftBlueprint(
           CraftResultType.Resource,
           (int)ItemResourceType.CastIron,
           4,
           new UseResource[]
           {
                new UseResource(ItemResourceType.Fuel_G, 40),
                new UseResource(ItemResourceType.Stone_G, 2),
                new UseResource(ItemResourceType.Iron_G, 4),
           },
          XP.WorkExperienceType.CastMetal,
          XP.ExperienceLevel.Practitioner_2,
           Build.BuildAndExpandType.Foundry
       );

        public static readonly CraftBlueprint Bronze = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Bronze,
            6,
            new UseResource[]
            {
                new UseResource(ItemResourceType.Stone_G, 1),
                new UseResource(ItemResourceType.Fuel_G, 5),
                new UseResource(ItemResourceType.Copper, 4),
                new UseResource(ItemResourceType.Tin, 2),
            },
           XP.WorkExperienceType.CastMetal,
           XP.ExperienceLevel.Beginner_1,
            Build.BuildAndExpandType.Foundry
        );

        public static readonly CraftBlueprint Mithril = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Mithril,
            4,
            new UseResource[]
            {
                new UseResource(ItemResourceType.Fuel_G, 100),
                new UseResource(ItemResourceType.Silver, 2),
                new UseResource(ItemResourceType.RawMithril, 2)
            },
           XP.WorkExperienceType.CastMetal,
           XP.ExperienceLevel.Master_4,
            Build.BuildAndExpandType.Smelter
        );

        //NON METAL
        public static readonly CraftBlueprint Fuel1 = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Fuel_G,
            10,
            new UseResource[]
            {
                new UseResource(ItemResourceType.Wood_G, 10),
            },
            XP.WorkExperienceType.CraftFuel
        );

        public static readonly CraftBlueprint Charcoal = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Fuel_G,
            25,
            new UseResource[]
            {
                new UseResource(ItemResourceType.Fuel_G, 10),
                new UseResource(ItemResourceType.Wood_G, 10),
            },
            XP.WorkExperienceType.CraftFuel,
            XP.ExperienceLevel.Practitioner_2,
             Build.BuildAndExpandType.CoalPit
        );

        public static readonly CraftBlueprint ClayBrick = new CraftBlueprint(
             CraftResultType.Resource,
             (int)ItemResourceType.Brick,
             10,
             new UseResource[]
             {
                new UseResource(ItemResourceType.Fuel_G, 10),
                new UseResource(ItemResourceType.Clay, 10),
             },
             XP.WorkExperienceType.CraftFuel,
             XP.ExperienceLevel.Beginner_1,
              Build.BuildAndExpandType.Pottery
         );


        //public static readonly CraftBlueprint Food1 = new CraftBlueprint(
        //    CraftResultType.Resource,
        //    (int)ItemResourceType.Food_G,
        //    FoodCraftAmount,
        //    new UseResource[]
        //    {
        //        new UseResource(ItemResourceType.Water_G, FoodWaterUsage),
        //        new UseResource(ItemResourceType.Fuel_G, FoodWaterUsage),
        //        new UseResource(ItemResourceType.RawFood_Group, FoodCraftAmount)
        //    },
        //    XP.WorkExperienceType.Cook
        //)
        //{ tooltipId = Tooltip.Food_BlueprintId };

        //public static readonly CraftBlueprint Food2 = new CraftBlueprint(
        //    CraftResultType.Resource,
        //    (int)ItemResourceType.Food_G,
        //    FoodCraftAmount,
        //    new UseResource[]
        //    {
        //        new UseResource(ItemResourceType.Beer, FoodWaterUsage),
        //        new UseResource(ItemResourceType.Fuel_G, FoodWaterUsage),
        //        new UseResource(ItemResourceType.RawFood_Group, FoodCraftAmount)
        //    },
        //   XP.WorkExperienceType.Cook
        //)
        //{ tooltipId = Tooltip.Food_BlueprintId };
        public static readonly CraftBlueprint Food1 = new CraftBlueprint(
          CraftResultType.Resource,
          (int)ItemResourceType.Food_G,
          FoodCraftAmount,
          new UseResource[]
          {
                new UseResource(ItemResourceType.Water_G, FoodWaterUsage),
                new UseResource(ItemResourceType.Fuel_G, FoodFuelUsage),
                new UseResource(ItemResourceType.RawFood_G, FoodCraftAmount)
          }, XP.WorkExperienceType.Cook
      )
        { tooltipId = Tooltip.Food_BlueprintId };

        public static readonly CraftBlueprint Food2 = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Food_G,
            FoodCraftAmount,
            new UseResource[]
            {
                new UseResource(ItemResourceType.Beer, FoodWaterUsage),
                new UseResource(ItemResourceType.Fuel_G, FoodFuelUsage),
                new UseResource(ItemResourceType.RawFood_G, FoodCraftAmount)
            }, XP.WorkExperienceType.Cook
        )
        { tooltipId = Tooltip.Food_BlueprintId };

        public static readonly CraftBlueprint ConservedFood_Barrel = new CraftBlueprint(
          CraftResultType.Resource,
          (int)ItemResourceType.ConservedFood,
          20,
          new UseResource[]
          {
              new UseResource(ItemResourceType.Beer, FoodWaterUsage),
                new UseResource(ItemResourceType.Container, 1),
                new UseResource(ItemResourceType.Salt, 4),
                new UseResource(ItemResourceType.RawFood_G, 20)
          }, XP.WorkExperienceType.Chemistry
        );

        public static readonly CraftBlueprint ConservedFood_Smoked = new CraftBlueprint(
          CraftResultType.Resource,
          (int)ItemResourceType.ConservedFood,
          10,
          new UseResource[]
          {
                new UseResource(ItemResourceType.Beer, FoodWaterUsage),
                new UseResource(ItemResourceType.RawFood_G, 10),
                new UseResource(ItemResourceType.Fuel_G, FoodFuelUsage),
          }, XP.WorkExperienceType.CraftFuel, XP.ExperienceLevel.Beginner_1, Build.BuildAndExpandType.Smoker
        );

        public static readonly CraftBlueprint ConservedFood_Dried = new CraftBlueprint(
          CraftResultType.Resource,
          (int)ItemResourceType.ConservedFood,
          10,
          new UseResource[]
          {
                new UseResource(ItemResourceType.Beer, FoodWaterUsage / 2),
                new UseResource(ItemResourceType.Salt, 1),
                new UseResource(ItemResourceType.RawFood_G, 10),
          }, XP.WorkExperienceType.CraftFuel, XP.ExperienceLevel.Beginner_1, Build.BuildAndExpandType.Dryer
        );

        public static readonly CraftBlueprint Beer = new CraftBlueprint(
                CraftResultType.Resource,
                (int)ItemResourceType.Beer,
               10,
               new UseResource[]
               {
                new UseResource(ItemResourceType.Water_G, 8),
                new UseResource(ItemResourceType.Fuel_G, 1),
                new UseResource(ItemResourceType.RawFood_G, 1)
               },
            XP.WorkExperienceType.Chemistry,
            XP.ExperienceLevel.Beginner_1,
            Build.BuildAndExpandType.Brewery

           );

        public static readonly CraftBlueprint CoolingFluid = new CraftBlueprint(
                CraftResultType.Resource,
                (int)ItemResourceType.CoolingFluid,
               15,
               new UseResource[]
               {
                new UseResource(ItemResourceType.Water_G, 5),
                new UseResource(ItemResourceType.RawFood_G, 3)
               },
            XP.WorkExperienceType.Chemistry

           );

        public static readonly CraftBlueprint BlackPowder = new CraftBlueprint(
                CraftResultType.Resource,
                (int)ItemResourceType.BlackPowder,
               4,
               new UseResource[]
               {
                new UseResource(ItemResourceType.Fuel_G, 2),
                new UseResource(ItemResourceType.Sulfur, 2),
               },
               XP.WorkExperienceType.Chemistry,
               XP.ExperienceLevel.Practitioner_2,
                Build.BuildAndExpandType.Chemist
           );

        public static readonly CraftBlueprint Palisade = new CraftBlueprint(
               CraftResultType.Resource,
               (int)ItemResourceType.Palisade,
              4,
              new UseResource[]
              {
                    new UseResource(ItemResourceType.Iron_G, 1),
                    new UseResource(ItemResourceType.Wood_G, 40),
              },
              XP.WorkExperienceType.WoodWork,
              XP.ExperienceLevel.Beginner_1,
               Build.BuildAndExpandType.Carpenter
          );

        public static readonly CraftBlueprint Toolkit = new CraftBlueprint(
                CraftResultType.Resource,
                (int)ItemResourceType.Toolkit,
               1,
               new UseResource[]
               {
                    new UseResource(ItemResourceType.Steel, 1),
                    new UseResource(ItemResourceType.FineWood_G, 4),
               },
               XP.WorkExperienceType.CraftMetal,
               XP.ExperienceLevel.Beginner_1,
                Build.BuildAndExpandType.Whitesmith
           );

        public static readonly CraftBlueprint LockMechanic = new CraftBlueprint(
                CraftResultType.Resource,
                (int)ItemResourceType.LockMechanic,
               1,
               new UseResource[]
               {
                    new UseResource(ItemResourceType.Iron_G, 1),
               },
               XP.WorkExperienceType.CraftMetal,
               XP.ExperienceLevel.Beginner_1,
                Build.BuildAndExpandType.Whitesmith
           );
        public static readonly CraftBlueprint AdvancedLockMechanic = new CraftBlueprint(
                CraftResultType.Resource,
                (int)ItemResourceType.AdvancedLockMechanic,
                1,
                new UseResource[]
                {
            new UseResource(ItemResourceType.Iron_G, 1),
                },
                XP.WorkExperienceType.CraftMetal,
                XP.ExperienceLevel.Beginner_1,
                Build.BuildAndExpandType.Whitesmith
            );

        public static readonly CraftBlueprint Container_wood = new CraftBlueprint(
                CraftResultType.Resource,
                (int)ItemResourceType.Container,
               1,
               new UseResource[]
               {
                    new UseResource(ItemResourceType.Wood_G, 10),
               },
               XP.WorkExperienceType.WoodWork,

               XP.ExperienceLevel.Beginner_1,
                Build.BuildAndExpandType.Carpenter
           );
        public static readonly CraftBlueprint Container_clay = new CraftBlueprint(
                CraftResultType.Resource,
                (int)ItemResourceType.Container,
               1,
               new UseResource[]
               {
                    new UseResource(ItemResourceType.Clay, 10),
               },
               XP.WorkExperienceType.Chemistry,

               XP.ExperienceLevel.Beginner_1,
                Build.BuildAndExpandType.Pottery
           );

        const int BrickCount = 10;
        public static readonly CraftBlueprint Brick = new CraftBlueprint(
                    CraftResultType.Resource,
                    (int)ItemResourceType.Brick,
                   BrickCount,
                   new UseResource[]
                   {
                    new UseResource(ItemResourceType.Clay, BrickCount),
                   },
                   XP.WorkExperienceType.Chemistry,

                   XP.ExperienceLevel.Beginner_1,
                    Build.BuildAndExpandType.Pottery
               );

        public static readonly CraftBlueprint Wagon2Wheel = new CraftBlueprint(
                CraftResultType.Resource,
                (int)ItemResourceType.Wagon2Wheel,
               1,
               new UseResource[]
               {
                    new UseResource(ItemResourceType.SkinLinen_G, 4),
                    new UseResource(ItemResourceType.FineWood_G, 8),
               },
               XP.WorkExperienceType.WoodWork,

               XP.ExperienceLevel.Beginner_1,
                Build.BuildAndExpandType.Carpenter
           );

        public static readonly CraftBlueprint Wagon4Wheel = new CraftBlueprint(
                CraftResultType.Resource,
                (int)ItemResourceType.Wagon4Wheel,
               1,
               new UseResource[]
               {
                    new UseResource(ItemResourceType.SkinLinen_G, 2),
                    new UseResource(ItemResourceType.FineWood_G, 16),
                    new UseResource(ItemResourceType.Iron_G, 2),
               },
               XP.WorkExperienceType.WoodWork,

               XP.ExperienceLevel.Practitioner_2,
                Build.BuildAndExpandType.Carpenter
           );

        public static readonly CraftBlueprint WagonClosed = new CraftBlueprint(
                CraftResultType.Resource,
                (int)ItemResourceType.WagonClosed,
                1,
                new UseResource[]
                {
                    new UseResource(ItemResourceType.SkinLinen_G, 4),
                    new UseResource(ItemResourceType.FineWood_G, 64),
                    new UseResource(ItemResourceType.Iron_G, 4),
                },
                XP.WorkExperienceType.WoodWork,

                XP.ExperienceLevel.Practitioner_2,
                Build.BuildAndExpandType.Carpenter
            );

        public static readonly CraftBlueprint WagonIron = new CraftBlueprint(
                CraftResultType.Resource,
                (int)ItemResourceType.WagonIron,
                1,
                new UseResource[]
                {
                    new UseResource(ItemResourceType.SkinLinen_G, 4),
                    new UseResource(ItemResourceType.Wood_G, 32),
                    new UseResource(ItemResourceType.Iron_G, 32),
                },
                XP.WorkExperienceType.WoodWork,

                XP.ExperienceLevel.Expert_3,
                Build.BuildAndExpandType.Carpenter
            );

        public static readonly CraftBlueprint WagonSteel = new CraftBlueprint(
                CraftResultType.Resource,
                (int)ItemResourceType.WagonSteel,
                1,
                new UseResource[]
                {
                    new UseResource(ItemResourceType.SkinLinen_G, 4),
                    new UseResource(ItemResourceType.FineWood_G, 32),
                    new UseResource(ItemResourceType.Steel, 32),
                },
                XP.WorkExperienceType.WoodWork,

                XP.ExperienceLevel.Expert_3,
                Build.BuildAndExpandType.Carpenter
            );

        public static readonly CraftBlueprint GunPowder = new CraftBlueprint(
                CraftResultType.Resource,
                (int)ItemResourceType.GunPowder,
               4,
               new UseResource[]
               {
                new UseResource(ItemResourceType.Fuel_G, 2),
                new UseResource(ItemResourceType.Sulfur, 2),
               },
               XP.WorkExperienceType.Chemistry,

               XP.ExperienceLevel.Expert_3,
                Build.BuildAndExpandType.Chemist
           );
        public static readonly CraftBlueprint LedBullets = new CraftBlueprint(
           CraftResultType.Resource,
           (int)ItemResourceType.LedBullet,
           5,
           new UseResource[]
           {
                new UseResource(ItemResourceType.Fuel_G, 10),
                new UseResource(ItemResourceType.Tin, 1),
                new UseResource(ItemResourceType.Lead, 4),
           },
          XP.WorkExperienceType.CastMetal,
          XP.ExperienceLevel.Beginner_1,
           Build.BuildAndExpandType.Foundry
       );

        //WEAPONS
        public static readonly CraftBlueprint SharpStick = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.SharpStick,
            8,
            new UseResource[]
            {
                new UseResource(ItemResourceType.Wood_G, 4),
                new UseResource(ItemResourceType.Stone_G, 4),
            },
            XP.WorkExperienceType.CraftMetal
        );

        public static readonly CraftBlueprint BronzeSword = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.BronzeSword,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.SkinLinen_G, 1),
                new UseResource(ItemResourceType.Bronze, 3),
            },
            XP.WorkExperienceType.CraftMetal,
            XP.ExperienceLevel.Practitioner_2,
            Build.BuildAndExpandType.Smith
        );

        public static readonly CraftBlueprint ShortSword = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.ShortSword,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.SkinLinen_G, 1),
                new UseResource(ItemResourceType.Iron_G, 3),
            },
            XP.WorkExperienceType.CraftMetal,
            XP.ExperienceLevel.Practitioner_2,
            Build.BuildAndExpandType.Smith
        );

        public static readonly CraftBlueprint Sword = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Sword,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.SkinLinen_G, 1),
                new UseResource(ItemResourceType.Iron_G, 4),
            },
            XP.WorkExperienceType.CraftMetal,
            XP.ExperienceLevel.Expert_3,
            Build.BuildAndExpandType.Smith
        );

        public static readonly CraftBlueprint LongSword = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.LongSword,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.SkinLinen_G, 1),
                new UseResource(ItemResourceType.Steel, 4),
            },
            XP.WorkExperienceType.CraftMetal,
             XP.ExperienceLevel.Expert_3,
            Build.BuildAndExpandType.Smith
        );

        public static readonly CraftBlueprint HandSpearIron = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.HandSpear,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.FineWood_G, 5),
                new UseResource(ItemResourceType.Iron_G, 1),
            },
            XP.WorkExperienceType.CraftMetal,
             XP.ExperienceLevel.Beginner_1,
            Build.BuildAndExpandType.Smith
        );

        public static readonly CraftBlueprint HandSpearBronze = new CraftBlueprint(
           CraftResultType.Resource,
           (int)ItemResourceType.HandSpear,
           1,
           new UseResource[]
           {
                new UseResource(ItemResourceType.FineWood_G, 5),
                new UseResource(ItemResourceType.Bronze, 1),
           },
           XP.WorkExperienceType.CraftMetal,
            XP.ExperienceLevel.Beginner_1,
           Build.BuildAndExpandType.Smith
       );

        public static readonly CraftBlueprint PikeIron = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Pike,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.FineWood_G, 15),
                new UseResource(ItemResourceType.Iron_G, 1),
            },
            XP.WorkExperienceType.CraftMetal,
             XP.ExperienceLevel.Beginner_1,
            Build.BuildAndExpandType.Smith
        );
        public static readonly CraftBlueprint PikeBronze = new CraftBlueprint(
                    CraftResultType.Resource,
                    (int)ItemResourceType.Pike,
                    1,
                    new UseResource[]
                    {
                new UseResource(ItemResourceType.FineWood_G, 15),
                new UseResource(ItemResourceType.Bronze, 1),
                    },
                    XP.WorkExperienceType.CraftMetal,
                     XP.ExperienceLevel.Beginner_1,
                    Build.BuildAndExpandType.Smith
                );
        public static readonly CraftBlueprint Lance = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Lance,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.FineWood_G, 10),
                new UseResource(ItemResourceType.Iron_G, 2),
            },
            XP.WorkExperienceType.CraftMetal,
             XP.ExperienceLevel.Beginner_1,
            Build.BuildAndExpandType.Smith
        );
        public static readonly CraftBlueprint Halberd = new CraftBlueprint(
                    CraftResultType.Resource,
                    (int)ItemResourceType.Halberd,
                    1,
                    new UseResource[]
                    {
                new UseResource(ItemResourceType.FineWood_G, 4),
                new UseResource(ItemResourceType.Iron_G, 5),
                    },
                    XP.WorkExperienceType.CraftMetal,
                     XP.ExperienceLevel.Beginner_1,
                    Build.BuildAndExpandType.Smith
                );


        public static readonly CraftBlueprint MithrilSword = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.MithrilSword,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.SkinLinen_G, 1),
                new UseResource(ItemResourceType.Bronze, 1),
                new UseResource(ItemResourceType.Mithril, 3),
            },
            XP.WorkExperienceType.CraftMetal,
             XP.ExperienceLevel.Master_4,
            Build.BuildAndExpandType.Smith
        );

        public static readonly CraftBlueprint WarhammerIron = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Warhammer,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.SkinLinen_G, 2),
                new UseResource(ItemResourceType.FineWood_G, 4),
                new UseResource(ItemResourceType.Iron_G, 3),
            },
            XP.WorkExperienceType.CraftMetal,
            XP.ExperienceLevel.Practitioner_2,
            Build.BuildAndExpandType.Smith
        );
        public static readonly CraftBlueprint WarhammerBronze = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Warhammer,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.SkinLinen_G, 2),
                new UseResource(ItemResourceType.FineWood_G, 4),
                new UseResource(ItemResourceType.Bronze, 3),
            },
            XP.WorkExperienceType.CraftMetal,
            XP.ExperienceLevel.Practitioner_2,
            Build.BuildAndExpandType.Smith
        );

        //public static readonly CraftBlueprint KnightsLance = new CraftBlueprint(
        //    CraftResultType.Resource,
        //    (int)ItemResourceType.KnightsLance,
        //    1,
        //    new UseResource[]
        //    {
        //        new UseResource(ItemResourceType.Gold, 60),
        //        new UseResource(ItemResourceType.RawFood_Group, 20),
        //        new UseResource(ItemResourceType.Wood_Group, 5),
        //        new UseResource(ItemResourceType.Iron_G, 5),
        //    },
        //   XP.WorkExperienceType.CraftMetal,
        //    XP.ExperienceLevel.Practitioner_2,
        //    Build.BuildAndExpandType.Smith
        //);

        public static readonly CraftBlueprint TwoHandSword = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.TwoHandSword,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.SkinLinen_G, 1),
                new UseResource(ItemResourceType.Steel, 5),
            },
            XP.WorkExperienceType.CraftMetal,
            XP.ExperienceLevel.Expert_3,
            Build.BuildAndExpandType.Smith
        );

        public static readonly CraftBlueprint Slingshot = new CraftBlueprint(
           CraftResultType.Resource,
           (int)ItemResourceType.SlingShot,
           8,
           new UseResource[]
           {
                new UseResource(ItemResourceType.Stone_G, 8),
                new UseResource(ItemResourceType.SkinLinen_G, 8),
           },
           XP.WorkExperienceType.Fletcher
       );

        const int ThrowingSpearResultCount = 2;

        public static readonly CraftBlueprint ThrowingSpear1 = new CraftBlueprint(
          CraftResultType.Resource,
          (int)ItemResourceType.ThrowingSpear,
          ThrowingSpearResultCount,
          new UseResource[]
          {
                 new UseResource(ItemResourceType.FineWood_G, 6),
                new UseResource(ItemResourceType.Iron_G, 1),
          },
          XP.WorkExperienceType.Fletcher
      );
        public static readonly CraftBlueprint ThrowingSpear2 = new CraftBlueprint(
          CraftResultType.Resource,
          (int)ItemResourceType.ThrowingSpear,
          ThrowingSpearResultCount,
          new UseResource[]
          {
                 new UseResource(ItemResourceType.FineWood_G, 6),
                new UseResource(ItemResourceType.Bronze, 1),
          },
          XP.WorkExperienceType.Fletcher
      );

        public static readonly CraftBlueprint Bow = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Bow,
            2,
            new UseResource[]
            {
                new UseResource(ItemResourceType.FineWood_G, 4),
                new UseResource(ItemResourceType.Iron_G, 1),
                new UseResource(ItemResourceType.SkinLinen_G, 2),
            },
            XP.WorkExperienceType.Fletcher,
            XP.ExperienceLevel.Practitioner_2,
            Build.BuildAndExpandType.Carpenter

        );
        public static readonly CraftBlueprint LongBow = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.LongBow,
            2,
            new UseResource[]
            {
                new UseResource(ItemResourceType.FineWood_G, 8),
                new UseResource(ItemResourceType.Iron_G, 1),
                new UseResource(ItemResourceType.SkinLinen_G, 3),
            },
           XP.WorkExperienceType.Fletcher,
            XP.ExperienceLevel.Expert_3,
            Build.BuildAndExpandType.Carpenter
        );

        public static readonly CraftBlueprint CrossBow = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Crossbow,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.FineWood_G, 4),
                new UseResource(ItemResourceType.Steel, 1),
                new UseResource(ItemResourceType.SkinLinen_G, 2),
            },
           XP.WorkExperienceType.Fletcher,
            XP.ExperienceLevel.Expert_3,
            Build.BuildAndExpandType.Carpenter
        );

        public static readonly CraftBlueprint MithrilBow = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.MithrilBow,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.FineWood_G, 8),
                new UseResource(ItemResourceType.Bronze, 1),
                new UseResource(ItemResourceType.Mithril, 1),
                new UseResource(ItemResourceType.SkinLinen_G, 3),
            },
           XP.WorkExperienceType.Fletcher,
           XP.ExperienceLevel.Master_4,
            Build.BuildAndExpandType.Carpenter
        );

        public static readonly CraftBlueprint BronzeHandCannon = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.HandCannon,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.BlackPowder, 1),
                new UseResource(ItemResourceType.LedBullet, 1),
                new UseResource(ItemResourceType.Bronze, 2),
            },
           XP.WorkExperienceType.CastMetal,
            XP.ExperienceLevel.Practitioner_2,
            Build.BuildAndExpandType.Gunmaker
        );

        public static readonly CraftBlueprint BronzeHandCulverin = new CraftBlueprint(
           CraftResultType.Resource,
           (int)ItemResourceType.HandCulverin,
           1,
           new UseResource[]
           {
                new UseResource(ItemResourceType.BlackPowder, 1),
                new UseResource(ItemResourceType.LedBullet, 1),
                new UseResource(ItemResourceType.Bronze, 2),
           },
          XP.WorkExperienceType.CastMetal,
            XP.ExperienceLevel.Practitioner_2,
           Build.BuildAndExpandType.Gunmaker
        );

        public static readonly CraftBlueprint Rifle = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Rifle,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.GunPowder, 1),
                new UseResource(ItemResourceType.LedBullet, 1),
                new UseResource(ItemResourceType.CastIron, 2),
            },
           XP.WorkExperienceType.CastMetal,
            XP.ExperienceLevel.Expert_3,
            Build.BuildAndExpandType.Gunmaker
        );

        public static readonly CraftBlueprint Blunderbuss = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Blunderbuss,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.GunPowder, 1),
                new UseResource(ItemResourceType.LedBullet, 1),
                new UseResource(ItemResourceType.CastIron, 2),
            },
           XP.WorkExperienceType.CastMetal,
            XP.ExperienceLevel.Expert_3,
            Build.BuildAndExpandType.Gunmaker
        );

        public static readonly CraftBlueprint Ballista_Iron = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Ballista,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.FineWood_G, 8),
                new UseResource(ItemResourceType.SkinLinen_G, 4),
                new UseResource(ItemResourceType.Iron_G, 1),
            },
           XP.WorkExperienceType.Fletcher,
            XP.ExperienceLevel.Practitioner_2,
            Build.BuildAndExpandType.Carpenter
        );

        public static readonly CraftBlueprint Ballista_Bronze = new CraftBlueprint(
           CraftResultType.Resource,
           (int)ItemResourceType.Ballista,
           1,
           new UseResource[]
           {
                new UseResource(ItemResourceType.FineWood_G, 8),
                new UseResource(ItemResourceType.SkinLinen_G, 4),
                new UseResource(ItemResourceType.Bronze, 1),
           },
          XP.WorkExperienceType.Fletcher,
           XP.ExperienceLevel.Practitioner_2,
           Build.BuildAndExpandType.Carpenter
       );

        public static readonly CraftBlueprint ManuBallista = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Manuballista,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.FineWood_G, 8),
                new UseResource(ItemResourceType.Bronze, 2),
                new UseResource(ItemResourceType.Iron_G, 1),
            },
           XP.WorkExperienceType.Fletcher,
            XP.ExperienceLevel.Expert_3,
            Build.BuildAndExpandType.Carpenter
        );

        public static readonly CraftBlueprint Catapult = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.Catapult,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.FineWood_G, 10),
                new UseResource(ItemResourceType.SkinLinen_G, 5),
                new UseResource(ItemResourceType.Iron_G, 2),
            },
           XP.WorkExperienceType.Fletcher,
            XP.ExperienceLevel.Expert_3,
            Build.BuildAndExpandType.Carpenter
        );

        public static readonly CraftBlueprint SiegeCannonBronze = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.SiegeCannonBronze,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.BlackPowder, 40),
                new UseResource(ItemResourceType.Stone_G, 40),
                new UseResource(ItemResourceType.Bronze, 50),
            },
           XP.WorkExperienceType.CastMetal,
            XP.ExperienceLevel.Master_4,
            Build.BuildAndExpandType.Gunmaker
        );

        public static readonly CraftBlueprint ManCannonBronze = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.ManCannonBronze,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.BlackPowder, 10),
                new UseResource(ItemResourceType.Stone_G, 10),
                new UseResource(ItemResourceType.Bronze, 20),
            },
           XP.WorkExperienceType.CastMetal,
            XP.ExperienceLevel.Expert_3,
            Build.BuildAndExpandType.Gunmaker
        );

        public static readonly CraftBlueprint SiegeCannonIron = new CraftBlueprint(
           CraftResultType.Resource,
           (int)ItemResourceType.SiegeCannonIron,
           1,
           new UseResource[]
           {
               new UseResource(ItemResourceType.FineWood_G, 10),
                new UseResource(ItemResourceType.GunPowder, 10),
                new UseResource(ItemResourceType.CastIron, 20),
           },
          XP.WorkExperienceType.CraftMetal,
           XP.ExperienceLevel.Master_4,
           Build.BuildAndExpandType.Gunmaker
       );

        public static readonly CraftBlueprint ManCannonIron = new CraftBlueprint(
           CraftResultType.Resource,
           (int)ItemResourceType.ManCannonIron,
           1,
           new UseResource[]
           {
               new UseResource(ItemResourceType.FineWood_G, 10),
                new UseResource(ItemResourceType.GunPowder, 10),
                new UseResource(ItemResourceType.CastIron, 20),
           },
          XP.WorkExperienceType.CraftMetal,
           XP.ExperienceLevel.Master_4,
           Build.BuildAndExpandType.Gunmaker
       );

        public static readonly CraftBlueprint PaddedArmor = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.PaddedArmor,
            1,
            new UseResource[]
            {
        new UseResource(ItemResourceType.SkinLinen_G, 4),
            },
           XP.WorkExperienceType.CraftArmor, XP.ExperienceLevel.Beginner_1
        );

        public static readonly CraftBlueprint HeavyPaddedArmor = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.HeavyPaddedArmor,
            1,
            new UseResource[]
            {
        new UseResource(ItemResourceType.SkinLinen_G, 8),
            },
           XP.WorkExperienceType.CraftArmor, XP.ExperienceLevel.Practitioner_2
        );

        public static readonly CraftBlueprint BronzeArmor = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.BronzeArmor,
            1,
            new UseResource[]
            {
        new UseResource(ItemResourceType.SkinLinen_G, 4),
        new UseResource(ItemResourceType.Bronze, 2),
            },
           XP.WorkExperienceType.CraftArmor, XP.ExperienceLevel.Beginner_1, Build.BuildAndExpandType.Armory
        );

        public static readonly CraftBlueprint MailArmor = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.IronArmor,
            1,
            new UseResource[]
            {
        new UseResource(ItemResourceType.SkinLinen_G, 4),
        new UseResource(ItemResourceType.Iron_G, 2),
            },
           XP.WorkExperienceType.CraftArmor, XP.ExperienceLevel.Practitioner_2,
             Build.BuildAndExpandType.Armory
        );

        public static readonly CraftBlueprint HeavyMailArmor = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.HeavyIronArmor,
            1,
            new UseResource[]
            {
        new UseResource(ItemResourceType.SkinLinen_G, 2),
        new UseResource(ItemResourceType.Iron_G, 6),
            },
           XP.WorkExperienceType.CraftArmor, XP.ExperienceLevel.Expert_3,
            Build.BuildAndExpandType.Armory
        );

        public static readonly CraftBlueprint PlateArmor = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.LightPlateArmor,
            1,
            new UseResource[]
            {
        new UseResource(ItemResourceType.PaddedArmor, 1),
        new UseResource(ItemResourceType.Steel, 2),
            },
           XP.WorkExperienceType.CraftArmor, XP.ExperienceLevel.Practitioner_2,
            Build.BuildAndExpandType.Armory
        );

        public static readonly CraftBlueprint FullPlateArmor = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.FullPlateArmor,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.IronArmor, 1),
                new UseResource(ItemResourceType.Steel, 6),
            },
           XP.WorkExperienceType.CraftArmor, XP.ExperienceLevel.Expert_3,
            Build.BuildAndExpandType.Armory
        );

        public static readonly CraftBlueprint MithrilArmor = new CraftBlueprint(
           CraftResultType.Resource,
           (int)ItemResourceType.MithrilArmor,
           1,
           new UseResource[]
           {
                new UseResource(ItemResourceType.PaddedArmor, 1),
                new UseResource(ItemResourceType.Mithril, 3),
           },
          XP.WorkExperienceType.CraftArmor, XP.ExperienceLevel.Master_4,
           Build.BuildAndExpandType.Armory
       );

        //MOUNT
        public static readonly CraftBlueprint MountBronzeArmor = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.MountBronzeArmor,
            1,
            new UseResource[]
            {
        new UseResource(ItemResourceType.SkinLinen_G, 16),
        new UseResource(ItemResourceType.Bronze, 8),
            },
           XP.WorkExperienceType.CraftArmor, XP.ExperienceLevel.Beginner_1, Build.BuildAndExpandType.Armory
        );

        public static readonly CraftBlueprint MountPaddedArmor = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.MountPaddedArmor,
            1,
            new UseResource[]
            {
        new UseResource(ItemResourceType.SkinLinen_G, 16),
            },
           XP.WorkExperienceType.CraftArmor, XP.ExperienceLevel.Beginner_1
        );

        public static readonly CraftBlueprint MountHeavyPaddedArmor = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.MountHeavyPaddedArmor,
            1,
            new UseResource[]
            {
        new UseResource(ItemResourceType.SkinLinen_G, 32),
            },
           XP.WorkExperienceType.CraftArmor, XP.ExperienceLevel.Practitioner_2
        );


        public static readonly CraftBlueprint MountIronArmor = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.MountIronArmor,
            1,
            new UseResource[]
            {
        new UseResource(ItemResourceType.SkinLinen_G, 16),
        new UseResource(ItemResourceType.Iron_G, 8),
            },
           XP.WorkExperienceType.CraftArmor, XP.ExperienceLevel.Practitioner_2,
             Build.BuildAndExpandType.Armory
        );

        public static readonly CraftBlueprint MountHeavyIronArmor = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.MountHeavyIronArmor,
            1,
            new UseResource[]
            {
        new UseResource(ItemResourceType.SkinLinen_G, 8),
        new UseResource(ItemResourceType.Iron_G, 24),
            },
           XP.WorkExperienceType.CraftArmor, XP.ExperienceLevel.Expert_3,
            Build.BuildAndExpandType.Armory
        );

        public static readonly CraftBlueprint MountLightPlateArmor = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.MountLightPlateArmor,
            1,
            new UseResource[]
            {
        new UseResource(ItemResourceType.SkinLinen_G, 16),
        new UseResource(ItemResourceType.Steel, 8),
            },
           XP.WorkExperienceType.CraftArmor, XP.ExperienceLevel.Practitioner_2,
            Build.BuildAndExpandType.Armory
        );

        public static readonly CraftBlueprint MountFullPlateArmor = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.MountFullPlateArmor,
            1,
            new UseResource[]
            {
        new UseResource(ItemResourceType.SkinLinen_G, 8),
        new UseResource(ItemResourceType.Steel, 24),
            },
           XP.WorkExperienceType.CraftArmor, XP.ExperienceLevel.Expert_3,
            Build.BuildAndExpandType.Armory
        );

        public static readonly CraftBlueprint MountMithrilArmor = new CraftBlueprint(
           CraftResultType.Resource,
           (int)ItemResourceType.MountMithrilArmor,
           1,
           new UseResource[]
           {
                new UseResource(ItemResourceType.PaddedArmor, 4),
                new UseResource(ItemResourceType.Mithril, 12),
           },
          XP.WorkExperienceType.CraftArmor, XP.ExperienceLevel.Master_4,
           Build.BuildAndExpandType.Armory
       );


        public static readonly CraftBlueprint BucklerShield = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.BucklerShield,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.FineWood_G, 2),
                new UseResource(ItemResourceType.Iron_G, 2),
            },
           XP.WorkExperienceType.CraftArmor, XP.ExperienceLevel.Practitioner_2
        );

        public static readonly CraftBlueprint RoundShield = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.RoundShield,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.FineWood_G, 4),
                new UseResource(ItemResourceType.SkinLinen_G, 2),
                new UseResource(ItemResourceType.Iron_G, 2),
            },
            XP.WorkExperienceType.CraftArmor, XP.ExperienceLevel.Beginner_1
        );

        public static readonly CraftBlueprint HeaterShield = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.HeaterShield,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.FineWood_G, 8),
                new UseResource(ItemResourceType.SkinLinen_G, 8),
                new UseResource(ItemResourceType.Iron_G, 2),
            },
            XP.WorkExperienceType.CraftArmor, XP.ExperienceLevel.Beginner_1
        );

        public static readonly CraftBlueprint TowerShield = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.TowerShield,
            1,
            new UseResource[]
            {
                new UseResource(ItemResourceType.FineWood_G, 16),
                new UseResource(ItemResourceType.SkinLinen_G, 16),
                new UseResource(ItemResourceType.Iron_G, 2),
            },
            XP.WorkExperienceType.CraftArmor, XP.ExperienceLevel.Practitioner_2
        );


        const int HenSlaughterCount = 4;
        const int LargeAnimalSlaughterCount = 2;

        public static readonly CraftBlueprint SlaughterFowl = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.RawFood_G,
            9 * HenSlaughterCount,
            new UseResource[]
            {
                new UseResource(ItemResourceType.Fowl, HenSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterFowl }.addSecondResult(ItemResourceType.SkinLinen_G, 1 * HenSlaughterCount);

        public static readonly CraftBlueprint SlaughterHen = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.RawFood_G,
            16 * HenSlaughterCount,
            new UseResource[]
            {
                new UseResource(ItemResourceType.Hen, HenSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterHen }.addSecondResult(ItemResourceType.SkinLinen_G, 1 * HenSlaughterCount);

        // --- Pigs / Hogs ---

        public static readonly CraftBlueprint SlaughterBoar = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.RawFood_G,
            40,
            new UseResource[]
            {
        new UseResource(ItemResourceType.Boar, LargeAnimalSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterBoar }.addSecondResult(ItemResourceType.SkinLinen_G, 6);


        public static readonly CraftBlueprint SlaughterPig = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.RawFood_G,
            60,
            new UseResource[]
            {
        new UseResource(ItemResourceType.Pig, LargeAnimalSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterPig }.addSecondResult(ItemResourceType.SkinLinen_G, 5);

        public static readonly CraftBlueprint SlaughterWildPig = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.RawFood_G,
            60,
            new UseResource[]
            {
        new UseResource(ItemResourceType.WildPig, LargeAnimalSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterWildPig }.addSecondResult(ItemResourceType.SkinLinen_G, 5);

        public static readonly CraftBlueprint SlaughterWildHog = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.RawFood_G,
            100,
            new UseResource[]
            {
        new UseResource(ItemResourceType.WildHog, LargeAnimalSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterWildHog }.addSecondResult(ItemResourceType.SkinLinen_G, 5);

        public static readonly CraftBlueprint SlaughterWarHog = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.RawFood_G,
            60,
            new UseResource[]
            {
        new UseResource(ItemResourceType.WarHog, LargeAnimalSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterWarHog }.addSecondResult(ItemResourceType.SkinLinen_G, 5);

        public static readonly CraftBlueprint SlaughterStagHog = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.RawFood_G,
            120,
            new UseResource[]
            {
        new UseResource(ItemResourceType.StagHog, LargeAnimalSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterStagHog }.addSecondResult(ItemResourceType.SkinLinen_G, 10);

        // --- Oxen ---

        public static readonly CraftBlueprint SlaughterOxen = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.RawFood_G,
            80,
            new UseResource[]
            {
        new UseResource(ItemResourceType.Oxen, LargeAnimalSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterOxen }.addSecondResult(ItemResourceType.SkinLinen_G, 50);

        public static readonly CraftBlueprint SlaughterKineOxen = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.RawFood_G,
            100,
            new UseResource[]
            {
        new UseResource(ItemResourceType.KineOxen, LargeAnimalSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterKineOxen }.addSecondResult(ItemResourceType.SkinLinen_G, 80);


        // --- Horses ---

        public static readonly CraftBlueprint SlaughterPony = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.RawFood_G,
            40,
            new UseResource[]
            {
        new UseResource(ItemResourceType.Pony, LargeAnimalSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterPony }.addSecondResult(ItemResourceType.SkinLinen_G, 10);

        public static readonly CraftBlueprint SlaughterHorse = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.RawFood_G,
            80,
            new UseResource[]
            {
        new UseResource(ItemResourceType.Horse, LargeAnimalSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterHorse }.addSecondResult(ItemResourceType.SkinLinen_G, 12);

        public static readonly CraftBlueprint SlaughterWarHorse = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.RawFood_G,
            40,
            new UseResource[]
            {
        new UseResource(ItemResourceType.WarHorse, LargeAnimalSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterWarHorse }.addSecondResult(ItemResourceType.SkinLinen_G, 12);

        public static readonly CraftBlueprint SlaughterDraftHorse = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.RawFood_G,
            80,
            new UseResource[]
            {
        new UseResource(ItemResourceType.DraftHorse, LargeAnimalSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterDraftHorse }.addSecondResult(ItemResourceType.SkinLinen_G, 12);


        // --- Cats (Skin Focus) ---

        public static readonly CraftBlueprint SlaughterWildCat = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.SkinLinen_G,
            50,
            new UseResource[]
            {
        new UseResource(ItemResourceType.WildCat, LargeAnimalSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterWildCat };

        public static readonly CraftBlueprint SlaughterLion = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.SkinLinen_G,
            120,
            new UseResource[]
            {
        new UseResource(ItemResourceType.Lion, LargeAnimalSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterLion };

        public static readonly CraftBlueprint SlaughterWarLion = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.SkinLinen_G,
            120,
            new UseResource[]
            {
        new UseResource(ItemResourceType.WarLion, LargeAnimalSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterWarLion };


        // --- Wolves (Skin Focus) ---

        public static readonly CraftBlueprint SlaughterWolf = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.SkinLinen_G,
            50,
            new UseResource[]
            {
        new UseResource(ItemResourceType.Wolf, LargeAnimalSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterWolf };

        public static readonly CraftBlueprint SlaughterWarg = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.SkinLinen_G,
            70,
            new UseResource[]
            {
        new UseResource(ItemResourceType.Warg, LargeAnimalSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterWarg };

        public static readonly CraftBlueprint SlaughterAlphaWarg = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.SkinLinen_G,
            70,
            new UseResource[]
            {
        new UseResource(ItemResourceType.AlphaWarg, LargeAnimalSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterAlphaWarg };


        // --- Elephants ---
        const int ElephantSlaughterCount = 1;

        public static readonly CraftBlueprint SlaughterElephant = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.RawFood_G,
            100,
            new UseResource[]
            {
        new UseResource(ItemResourceType.Elephant, ElephantSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterElephant }.addSecondResult(ItemResourceType.SkinLinen_G, 20);

        public static readonly CraftBlueprint SlaughterWarElephant = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.RawFood_G,
            80,
            new UseResource[]
            {
        new UseResource(ItemResourceType.WarElephant, ElephantSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterWarElephant }.addSecondResult(ItemResourceType.SkinLinen_G, 16);

        public static readonly CraftBlueprint SlaughterOliphant = new CraftBlueprint(
            CraftResultType.Resource,
            (int)ItemResourceType.RawFood_G,
            200,
            new UseResource[]
            {
        new UseResource(ItemResourceType.Oliphant, ElephantSlaughterCount),
            },
            XP.WorkExperienceType.AnimalCare, XP.ExperienceLevel.Beginner_1
        )
        { workTag = (int)ItemResourceType.SlaughterOliphant }.addSecondResult(ItemResourceType.SkinLinen_G, 30);
    }
}
