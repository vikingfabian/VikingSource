using System;
using System.Collections.Generic;
using System.Text;

namespace VikingEngine.Core.DSSWars.Data
{
    class Economy
    {

    }

    enum EconomySource
    { 
        //Income
        WorkerTax,
        GoldAndCoins,
        TradeSales,

        //Costs
        ServiceMen,
        Armies,
        BlackMarket,
        BlackMarketFood,
        CraftingCosts,

        NUM,

    }
}
