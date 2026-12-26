using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.Core.DSSWars.EntityComponent;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.GameObject.ObjectPointer;
using VikingEngine.DSSWars.Resource;

namespace VikingEngine.DSSWars.GameObject
{
    //ECONOMY
    partial class City
    {
        void cityEconomyData(out int taxIncome_copp, out int servicemenUpkeep_copp, 
            out int cityGuardUpkeep_copp/*, out AnimalPenUpkeep animalPenUpkeep*/)
        {
            taxIncome_copp = (int)tax(out _);
            servicemenUpkeep_copp = workingAndFreeServiceMen * DssConst.UpkeepPerServiceMan_copp;
            cityGuardUpkeep_copp = soldiersCount * DssConst.UpkeepPerGuard_copp;
            //animalPenUpkeep = PenFoodUpkeep_minute;
        }
        public float tax(out float taxPerWorker_copp)
        {
            taxPerWorker_copp = DssConst.TaxPerWorker_copp;
            
            if (GetCasual())
            {
                taxPerWorker_copp = DssConst.Casual_TaxPerWorker_copp;

                switch (casualCityProfile.unlock_farming)
                {
                    case 1:
                        taxPerWorker_copp += DssConst.Casual_Farm2TaxIncreasePercUnits_copp;
                        break;
                    case 2:
                        taxPerWorker_copp += DssConst.Casual_Farm3TaxIncreasePercUnits_copp;
                        break;
                }
            }
            else
            {
                if (buildingStructure.Bank_count > 0)
                {
                    taxPerWorker_copp += DssConst.BankTaxIncreasePercUnits_copp;
                }
                if (cityCulture == CityCulture.Lawbiding)
                {
                    taxPerWorker_copp *= 2f;
                }
            }
            //}
            //else
            //{
            //    return workerCount * taxPerWorker_copp;
            //}

            return workForce.amount * taxPerWorker_copp;
        }

        public int income_oneMinUpdate(double incomeMultiplier)
        {
            for (int i = 0; i < EconomyMinuteStats.COUNT; i++)
            {
                DssRef.world.cityEconomy[myIndex * EconomyMinuteStats.COUNT + i].minuteUpdate();
            }

            cityEconomyData(out int taxIncome_copp, out int servicemenUpkeep_copp,
                out int cityGuardUpkeep_copp);

            // CityEconomyData cityEconomy = new CityEconomyData(this);
            DssRef.world.cityEconomy[myIndex * EconomyMinuteStats.COUNT + (int)EconomySource.WorkerTax].currentMinute = (ushort)taxIncome_copp;
            DssRef.world.cityEconomy[myIndex * EconomyMinuteStats.COUNT + (int)EconomySource.ServiceMen].currentMinute = (ushort)servicemenUpkeep_copp;
            DssRef.world.cityEconomy[myIndex * EconomyMinuteStats.COUNT + (int)EconomySource.Guards].currentMinute = (ushort)cityGuardUpkeep_copp;
            int income;
            if (GetCasual())
            {
                income = taxIncome_copp - cityGuardUpkeep_copp;
            }
            else
            {
                income = taxIncome_copp - cityGuardUpkeep_copp - servicemenUpkeep_copp;
            }
            previousIncome_copp = income;
            money.copper += income;

            return income;
        }
    }

    
}
