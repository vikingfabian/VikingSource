using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.Core.DSSWars.EntityComponent;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.Players;
using VikingEngine.DSSWars.Resource;
using VikingEngine.HUD.RichBox;
using VikingEngine.HUD.RichBox.Artistic;
using VikingEngine.ToGG.Commander;

namespace VikingEngine.Core.DSSWars.Interface.MapObjMenu
{
    class EconomyDisplay
    {
        int[] economy = new int[EconomyMinuteStats.COUNT];

        public EconomyDisplay(LocalPlayer player, City city)
        {
            addCity(city, player.viewEconomyRealtime);
        }
        public EconomyDisplay(LocalPlayer player, Faction faction)
        {
            SpottedPointerArrayCounter citiesC = new SpottedPointerArrayCounter();
            while (citiesC.Next(ref faction.cities, DssRef.world.cities, out City citySel))
            {
                addCity(citySel, player.viewEconomyRealtime);
            }
        }

        void addCity(City city, bool realTime)
        {
            if (realTime)
            {
                for (int i = 0; i < EconomyMinuteStats.COUNT; ++i)
                {
                    economy[i] += DssRef.world.cityEconomy[city.myIndex * EconomyMinuteStats.COUNT + i].currentMinute;
                }
            }
            else
            {
                for (int i = 0; i < EconomyMinuteStats.COUNT; ++i)
                {
                    economy[i] += DssRef.world.cityEconomy[city.myIndex * EconomyMinuteStats.COUNT + i].prevMinute;
                }
            }
        }

        public void ToHud(LocalPlayer player, RichBoxContent content)
        {
            //    //Income
            //    WorkerTax,
            //GoldAndCoins,
            //TradeSales,
            //ArmyTrade,

            ////Costs
            //ServiceMen,
            //Guards,
            //Armies,
            //BlackMarket,
            //BlackMarketFood,
            //CraftingCosts,

            source(EconomySource.WorkerTax, true, SpriteName.WarsWorker, DssRef.lang.Economy_TaxIncome);
            source(EconomySource.GoldAndCoins, true, SpriteName.WarsBuild_Coinminter, DssRef.todoLang.Economy_GoldAndCoinMinting);
#if DEBUG
            source(EconomySource.TradeSales, true, SpriteName.WarsTrade, DssRef.todoLang.Economy_TradeSalesDebug);
#endif
            source(EconomySource.ArmyTrade, true, SpriteName.WarsTrade, DssRef.todoLang.Economy_ArmyTrade);

            content.newParagraph();
            source(EconomySource.ServiceMen, false, SpriteName.WarsServiceMen, DssRef.lang.Economy_ServicemenUpkeep);
            source(EconomySource.Guards, false, SpriteName.WarsGuard, DssRef.lang.Economy_GuardUpkeep);
            source(EconomySource.ArmyUpkeep, false, SpriteName.WarsArmy, "Army upkeep");
            source(EconomySource.BlackMarket, false, SpriteName.WarsServiceMen, DssRef.lang.Hud_BlackMarket);
            source(EconomySource.BlackMarketFood, false, SpriteName.WarsServiceMen, "Black market food");
            source(EconomySource.CraftingCosts, false, SpriteName.WarsBluePrint, "Crafting costs");
            content.text(DssRef.lang.Hud_Time_ValuePerMinute, HudLib.InfoYellow_Light);
            content.newParagraph();
            content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbText("View realtime") },
                player.EconomyRealtimeProperty));

            void source(EconomySource economySource, bool income, SpriteName icon, string caption)
            {
                content.newLine();
                if (income)
                {
                    content.Add(new RbImage(SpriteName.rtsIncomeTime));
                }
                else
                {
                    content.Add(new RbImage(SpriteName.rtsUpkeepTime));
                }
                content.space();
                content.Add(new RbImage(icon));
                content.hspace();
                content.Add(new RbText(caption + ":", HudLib.TitleColor_Label));
                content.hspace();
                content.Add(new RbText(TextLib.LargeNumber(Convert.ToInt32(economy[(int)economySource] * Money.CopperToGold))));
            }
        }
    }
}
