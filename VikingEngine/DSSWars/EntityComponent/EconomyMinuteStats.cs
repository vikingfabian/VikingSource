using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.DSSWars.Resource;

namespace VikingEngine.Core.DSSWars.EntityComponent
{
    struct EconomyMinuteStats
    {
        public static readonly int COUNT = (int)EconomySource.NUM;
        public ushort currentMinute, prevMinute;

        public void minuteUpdate()
        {
            prevMinute = currentMinute;
            currentMinute = 0;
        }

        public void addGold(long add)
        {
            currentMinute =(ushort)(currentMinute + add * Money.GoldToCopper);
        }

        public int Gold => Convert.ToInt32(prevMinute * Money.CopperToGold);
    }

    enum EconomySource
    {
        //Income
        WorkerTax,
        GoldAndCoins,
        TradeSales,
        ArmyTrade,

        //Costs
        ServiceMen,
        Guards,
        ArmyUpkeep,
        BlackMarket,
        BlackMarketFood,
        CraftingCosts,

        //Other
        CasualPay,

        NUM,

    }
}
