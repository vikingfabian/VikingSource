using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.Core.DSSWars.Data.GameClient;
using VikingEngine.Core.DSSWars.Map.MapData;
using VikingEngine.DebugExtensions;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.GameObject.ObjectPointer;

namespace VikingEngine.DSSWars.XP
{
    class TechnologyManager
    {
        /// <remark>
        /// Players must be fully initialized
        /// </remark>
        public void initGame(bool newGame)
        {
            if (newGame)
            {
                Task.Factory.StartNew(() =>
                {
                    try
                    {
                        var factionsCounter = DssRef.world.factions.counter();
                        while (factionsCounter.Next())
                        {
                            SpottedPointerArrayCounter citiesC = new SpottedPointerArrayCounter();
                            while (citiesC.Next(ref factionsCounter.sel.cities, DssRef.world.cities, out City citySel))
                            {
                                citySel.technology.addFactionUnlocked(factionsCounter.sel.technology, true, true);
                            }
                        }

                        asyncOneMinuteUpdate(false);
                    }
                    catch (Exception ex)
                    {
                        BlueScreen.ThreadException = ex;
                    }
                    
                });
            }
        }

        public void asyncOneMinuteUpdate(bool runSpread)
        {
            //Collect tech spread

            if (runSpread)
            {
                //var citiesC = DssRef.world.cities.counter();
                //while (citiesC.Next()) //foreach (var city in DssRef.world.cities)
                //{
                    //if (citiesC.sel.IsNetHosted)
                    //{
                    //    //if (citiesC.sel.debugTagged || citiesC.sel.myIndex == 192)
                    //    //{
                    //    //    lib.DoNothing();
                    //    //}
                    //    CityCollection ncoll = citiesC.sel.Neighbors();
                    //    {
                    //        //    EcsStaticArrayCounter neighbors = citiesC.sel.CityNeighbors();
                    //        //while (neighbors.Next(DssRef.world.cities, out City nCity))//foreach (var ni in city.neighborCities)
                    //        //{
                    //        foreach (var pnCity in ncoll.list)
                    //        {
                    //            City nCity = pnCity.City();
                    //            //var nCity = DssRef.world.cities[ni];
                    //            if (citiesC.sel.pfaction == nCity.pfaction)
                    //            {
                    //                TechnologyTemplate.GainTechSpread(citiesC.sel, nCity.technology, DssConst.TechnologyGain_CitySpread, TechnologyGainReason.CityToCitySpread);
                    //                //city.technology.gainTechSpread(nCity.technology, DssConst.TechnologyGain_CitySpread);
                    //            }
                    //            else
                    //            {
                    //                switch (DssRef.world.diplomacy.GetRelation(citiesC.sel.pfaction, nCity.pfaction).Relation)
                    //                {
                    //                    case RelationType.RelationType2_Good:
                    //                        TechnologyTemplate.GainTechSpread(citiesC.sel, nCity.technology, DssConst.TechnologyGain_GoodRelation_PerMin, TechnologyGainReason.FactionToFactionSpread);

                    //                        //city.technology.gainTechSpread(nCity.technology, DssConst.TechnologyGain_GoodRelation_PerMin);
                    //                        break;
                    //                    case RelationType.RelationType3_Ally:
                    //                        TechnologyTemplate.GainTechSpread(citiesC.sel, nCity.technology, DssConst.TechnologyGain_AllyRelation_PerMin, TechnologyGainReason.FactionToFactionSpread);

                    //                        //city.technology.gainTechSpread(nCity.technology, DssConst.TechnologyGain_AllyRelation_PerMin);
                    //                        break;
                    //                }
                    //            }
                    //        }
                    //    }
                    //    City.ReturnToPool(ncoll);
                    //}
                //}
            }

            //Faction tech overview
            //Apply unlock to work
            var factionsC = DssRef.world.factions.counter();
            while (factionsC.Next())
            {
                if (factionsC.sel.IsNetHosted())
                {
                    TechnologyTemplate factionTech = new TechnologyTemplate();
                    factionTech.zero();
                    factionTech.addFactionUnlocked(factionsC.sel.technology, false, false);

#if DEBUG
                    if (StartupSettings.UnlockAllProgress && factionsC.sel.player.IsLocalPlayer())
                    {
                        SpottedPointerArrayCounter unlockCities = new SpottedPointerArrayCounter();
                        while (unlockCities.Next(ref factionsC.sel.cities, DssRef.world.cities, out City citySel))
                        {
                            citySel.technology.unlockAll_debug();
                        }
                    }
#endif

                    SpottedPointerArrayCounter citiesC = new SpottedPointerArrayCounter();
                    while (citiesC.Next(ref factionsC.sel.cities, DssRef.world.cities, out City citySel))
                    {
                        var unlocks = citySel.technology.GetUnlocks(false);
                        //citySel.workTemplate.applyUnlock(unlocks);
                        factionTech.countUnlocks(citySel.technology);
                        if (unlocks.allUnlocked && factionsC.sel.player.IsLocalPlayer())
                        {
                            DssRef.achieve.UnlockAchievement_async(AchievementIndex.techtree);
                        }
                    }

                    factionsC.sel.technology = factionTech;
                    //factionsC.sel.workTemplate.applyUnlock(factionTech.GetUnlocks(true));
                }
            }
        }
    }
}
