using Sentry;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Security;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.Core.DSSWars.Data.GameClient;
using VikingEngine.DSSWars.Map.MapLib;
using VikingEngine.HUD.RichBox;

namespace VikingEngine.DSSWars.Data
{
    class Statistics
    {
        public int SoldiersRecruited = 0;

        public int FriendlySoldiersLost = 0;
        public int EnemySoldiersKilled = 0;
        public int SoldiersDeserted = 0;

        public int CitiesCaptured = 0;
        public int CitiesLost = 0;

        public int BattlesWon = 0;
        public int BattlesLost = 0;

        public int WarsStartedByYou = 0;
        public int WarsStartedByEnemy = 0;

        public int AlliedFactions = 0;
        public int ServantFactions = 0;

        public int foundCities = 0;

        int decorBuilt = 0;
        int statuesBuilt = 0;


        public void ToHud(RichBoxContent content)
        {
            content.text(string.Format(DssRef.lang.EndGameStatistics_SoldiersRecruited, TextLib.LargeNumber(SoldiersRecruited)));
            content.text(string.Format(DssRef.lang.EndGameStatistics_FriendlySoldiersLost, TextLib.LargeNumber(FriendlySoldiersLost)));
            content.text(string.Format(DssRef.lang.EndGameStatistics_EnemySoldiersKilled, TextLib.LargeNumber(EnemySoldiersKilled)));
            content.text(string.Format(DssRef.lang.EndGameStatistics_SoldiersDeserted, TextLib.LargeNumber(SoldiersDeserted)));
            content.text(string.Format(DssRef.lang.EndGameStatistics_CitiesCaptured, TextLib.LargeNumber(CitiesCaptured)));
            content.text(string.Format(DssRef.lang.EndGameStatistics_CitiesLost, TextLib.LargeNumber(CitiesLost)));
            content.text(string.Format(DssRef.lang.EndGameStatistics_BattlesWon, TextLib.LargeNumber(BattlesWon)));
            content.text(string.Format(DssRef.lang.EndGameStatistics_BattlesLost, TextLib.LargeNumber(BattlesLost)));
            content.text(string.Format(DssRef.lang.EndGameStatistics_WarsStartedByYou, TextLib.LargeNumber(WarsStartedByYou)));
            content.text(string.Format(DssRef.lang.EndGameStatistics_WarsStartedByEnemy, TextLib.LargeNumber(WarsStartedByEnemy)));
            content.newParagraph();
            content.text(string.Format(DssRef.lang.EndGameStatistics_AlliedFactions, TextLib.LargeNumber(AlliedFactions)));
            content.text(string.Format(DssRef.lang.EndGameStatistics_ServantFactions, TextLib.LargeNumber(ServantFactions)));
            content.newParagraph();
            content.text(string.Format(DssRef.lang.EndGameStatistics_StatuesBuilt, statuesBuilt));
            content.text(string.Format(DssRef.lang.EndGameStatistics_DecorsBuilt, decorBuilt));
        }

        public void onDecorBuild_async(TerrainDecorType decorType)
        {
            decorBuilt++;

            switch (decorType)
            {
                case TerrainDecorType.Statue_Horse:
                case TerrainDecorType.Statue_Leader:
                case TerrainDecorType.Statue_Pillar:
                case TerrainDecorType.Statue_Lion:
                    statuesBuilt++;
                    break;

                case TerrainDecorType.Statue_ThePlayer:
                    DssRef.achieve.UnlockAchievement_async(AchievementIndex.statue_of_player);
                    statuesBuilt++;
                    break;
            }
            
            if (decorBuilt >= Achievements.DecorationsTotalCount &&
                statuesBuilt >= Achievements.DecorationsStatueCount)
            {
                DssRef.achieve.UnlockAchievement_async(AchievementIndex.decorations_tier1);

                if (decorBuilt >= Achievements.DecorationsTotalCount * 2 &&
                    statuesBuilt >= Achievements.DecorationsStatueCount * 2)
                {
                    DssRef.achieve.UnlockAchievement_async(AchievementIndex.decorations_tier2);

                    if (decorBuilt >= Achievements.DecorationsTotalCount * 4 &&
                        statuesBuilt >= Achievements.DecorationsStatueCount * 4)
                    {
                        DssRef.achieve.UnlockAchievement_async(AchievementIndex.decorations_tier3);
                    }
                }
            }
        }

        public void onCityFound()
        { 
            foundCities++;

            switch (foundCities)
            {
                case 1:
                    DssRef.achieve.UnlockAchievement(AchievementIndex.colonizer_tier1);
                    break;
                case 3:
                    DssRef.achieve.UnlockAchievement(AchievementIndex.colonizer_tier2);
                    break;
                case 9:
                    DssRef.achieve.UnlockAchievement(AchievementIndex.colonizer_tier3);
                    break;
            }
        }

        public void writeGameState(BinaryWriter w)
        {
            w.Write(SoldiersRecruited);
            w.Write(FriendlySoldiersLost);
            w.Write(EnemySoldiersKilled);


            w.Write(CitiesCaptured);
            w.Write(CitiesLost);
            w.Write(BattlesWon);
            w.Write(BattlesLost);
            w.Write(WarsStartedByYou);
            w.Write(WarsStartedByEnemy);
            w.Write(AlliedFactions);
            w.Write(ServantFactions);

            w.Write(decorBuilt);
            w.Write(statuesBuilt);
            w.Write((ushort)foundCities);
        }

        public void readGameState(BinaryReader r, int subVersion)
        {
            SoldiersRecruited =r.ReadInt32();
            FriendlySoldiersLost = r.ReadInt32();
            EnemySoldiersKilled = r.ReadInt32();

            if (subVersion >= 138)
            {
                CitiesCaptured = r.ReadInt32();
                CitiesLost = r.ReadInt32();
                BattlesWon = r.ReadInt32();
                BattlesLost = r.ReadInt32();
                WarsStartedByYou = r.ReadInt32();
                WarsStartedByEnemy = r.ReadInt32();
                AlliedFactions = r.ReadInt32();
                ServantFactions = r.ReadInt32();

                decorBuilt = r.ReadInt32();
                statuesBuilt = r.ReadInt32();
            }
            else
            {
                CitiesCaptured = r.ReadUInt16();
                CitiesLost = r.ReadUInt16();
                BattlesWon = r.ReadUInt16();
                BattlesLost = r.ReadUInt16();
                WarsStartedByYou = r.ReadUInt16();
                WarsStartedByEnemy = r.ReadUInt16();
                AlliedFactions = r.ReadUInt16();
                ServantFactions = r.ReadUInt16();

                decorBuilt = r.ReadUInt16();
                statuesBuilt = r.ReadUInt16();
            }

            if (subVersion >= 101)
            {
                foundCities = r.ReadUInt16();
            }
        }
    }
}
