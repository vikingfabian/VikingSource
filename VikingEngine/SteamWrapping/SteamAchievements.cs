
using System;

using System.Collections.Generic;
using System.Linq;
using System.Text;
#if PCGAME
using Steamworks;
using VikingEngine.Core.DSSWars.Data.GameClient;

namespace VikingEngine.SteamWrapping
{
    struct SteamAchievementData
    {
        public int enumValue;

        public string idString;
        public string name;
        public string description;
        public bool achieved;
        public int iconImage;

        public SteamAchievementData(int enumValue, string idString)
        {
            this.enumValue = enumValue;
            this.idString = idString;
            name = null;
            description = null;
            achieved = false;
            iconImage = 0;
        }
    }

    public class SteamAchievements
    {
        Callback<UserAchievementStored_t> UserAchievementStoredCallback;

        static SteamAchievementData[] achievements;
        //bool isInitialized;
        
        /* Constructors */
        public SteamAchievements()
        {
            //isInitialized = false;

            if (PlatformSettings.RunProgram == StartProgram.LootFest3)
            {
                achievements = new SteamAchievementData[(int)LootFest.Data.LfAchievementIndex.NUM_ACHIEVEMENTS];

                for (LootFest.Data.LfAchievementIndex ix = 0; ix < LootFest.Data.LfAchievementIndex.NUM_ACHIEVEMENTS; ++ix)
                {
                    var achivement = new SteamAchievementData((int)ix, ix.ToString());
                    achievements[achivement.enumValue] = achivement;
                }
            }
            else if (PlatformSettings.RunProgram == StartProgram.DSS)
            {
                achievements = new SteamAchievementData[(int)AchievementIndex.NUM_ACHIEVEMENTS];

                for (AchievementIndex ix = 0; ix < AchievementIndex.NUM_ACHIEVEMENTS; ++ix)
                {
                    var achivement = new SteamAchievementData((int)ix, ix.ToString());
                    achievements[achivement.enumValue] = achivement;
                }
            }

            if (Ref.steam.isInitialized)
            {
                UserAchievementStoredCallback = new Callback<UserAchievementStored_t>(OnUserAchievementStored, false);
            }

        }

        public static bool DebugSetAchievement_Local(int enumValue)
        {
            if (achievements == null)
            {
                new SteamAchievements();
            }

            var achievement = achievements[enumValue];
            if (!achievement.achieved)
            {
                achievement.achieved = true;
                achievements[enumValue] = achievement;
            }

            return false;
        }

        /* Novelty methods */
        public bool SetAchievement(int enumValue)
        {   
            var achievement = achievements[enumValue];
            if (!achievement.achieved)
            {
                achievement.achieved = true;
                achievements[enumValue] = achievement;

                if (Ref.steam.isInitialized)
                {
                    SteamUserStats.SetAchievement(achievement.idString);
                    Ref.steam.statsNeedUpdate = true;
                    return true;
                    //return SteamUserStats.StoreStats();
                }
                
            }
         
            return false;
        }

        public bool SetAchievement_async(int enumValue)
        {
            if (Ref.steam.isInitialized)
            {
                if (!achievements[enumValue].achieved)
                {
                    Ref.update.AddSyncAction(new SyncAction(() => { SetAchievement(enumValue); }));
                    return true;
                }
            }

            return false;
        }

        public bool SetAchievement(string id)
        {
            if (Ref.steam.isInitialized)
            {
                SteamUserStats.SetAchievement(id);
                Ref.steam.statsNeedUpdate = true;
                return true;
            }

            return false;
        }

        public bool ClearAchievement(int enumValue)
        {
            if (Ref.steam.isInitialized)
            {
                SteamUserStats.ClearAchievement(achievements[enumValue].idString);
                Ref.steam.statsNeedUpdate = true;
                return true;
            }

            return false;
        }

        public void ResetAllAchievements()
        {
            for (int i = 0; i < achievements.Length; ++i)
            {
                ClearAchievement(i);
            }
        }

        /// <summary>
        /// Called any time we attempt to request stats
        /// </summary>
        public void OnUserStatsRecieved(UserStatsReceived_t caller)
        {
            //isInitialized = true;

            if (achievements != null)
            {
                for (int i = 0; i < achievements.Length; ++i)
                {
                    SteamAchievementData a = achievements[i];

                    SteamUserStats.GetAchievement(a.idString, out a.achieved);
                    a.name = SteamUserStats.GetAchievementDisplayAttribute(a.idString, "name");
                    a.description = SteamUserStats.GetAchievementDisplayAttribute(a.idString, "desc");

                    achievements[i] = a;
                }
            }
        }

        /// <summary>
        /// Called any time achievements are succesfully stored on Steam
        /// </summary>
        /// <param name="caller"></param>
        void OnUserAchievementStored(UserAchievementStored_t caller)
        {
            if (caller.m_nGameID == SteamUtils.GetAppID().m_AppId)
            {
                Debug.Log("Stored achievements for Steam");
            }
        }
    }
}
#endif