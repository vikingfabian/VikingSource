using Microsoft.Xna.Framework;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.Core.DSSWars.Data.Sound;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.GameState;
using VikingEngine.DSSWars.Map.Generate;
using VikingEngine.LootFest.GO.Characters.CastleEnemy;
using VikingEngine.Network;
using VikingEngine.ToGG.HeroQuest;
using static VikingEngine.PJ.Bagatelle.BagatellePlayState;

namespace VikingEngine.DSSWars
{
    abstract class AbsStartPlayState : Engine.GameState
    {
        Graphics.TextG loadingStatusText;
        protected MapBackgroundLoading loading;

        public AbsStartPlayState()
            :base(false)
        {
            if (Ref.steam.isInitialized)
            {
                SteamTimeline.SetTimelineGameMode(ETimelineGameMode.k_ETimelineGameMode_LoadingScreen);
            }
            loadingStatusText = new Graphics.TextG(LoadedFont.Regular,
               new Vector2(Engine.Screen.SafeArea.X, Engine.Screen.SafeArea.Bottom - Engine.Screen.IconSize * 2),
               new Vector2(Engine.Screen.TextSize * 2f),
               Graphics.Align.Zero, "...", Color.White, ImageLayers.Lay1);
            
            Ref.music.stop(true);
            Ref.music.DelayBetweenSongs_minutes = new IntervalF(5, 8);
            Ref.music.SetPlaylist(Music.PlayList(), PlatformSettings.PlayMusic);

            new PlaySettings();

            DssRef.storage.meta.gameOverResultCollection = null;
        }

        public override void Time_Update(float time)
        {

            base.Time_Update(time);

            if (loading != null)
            {
                loading.Update();
                loadingStatusText.TextString = loading.ProgressString();

                if (loading.Complete())
                {
                    onLoadComplete();
                }

                if (Ref.music != null)
                {
                    Ref.music.Update();
                }
            }
        }

        abstract protected void onLoadComplete();

    }

    class StartGame : AbsStartPlayState
    {
        TimeStamp joinRequestTime;
        int joinTrials = 0;
        //NetworkLobby netLobby;
        WorldDataStorage storage;
        int map_start_process_done = 0;
        
        PlayState state = null;
        SaveStateMeta loadMeta;
        bool host;
        
        public StartGame(bool host, /*NetworkLobby netLobby,*/ SaveStateMeta loadMeta, MapBackgroundLoading loading)
            :base()
        {
            DssRef.settings.playType = PlayStateType.Play;
            this.host = host;
            this.loadMeta = loadMeta;

            var pStorage = DssRef.storage.localPlayers[0];
            if (DssRef.storage.profileStorage.profiles[pStorage.profileIndex].casualControls)
            {
                DssRef.stats.startnew_casual.addOne();
            }

            if (loadMeta == null)
            {
                // new game
                DssRef.stats.startNewGame.addOne();

                if (Difficulty.ModeSupportsTutorial(DssRef.difficulty.setting_gameMode, DssRef.storage.ruleset.factionStartSize) == false)
                {
                    DssRef.storage.runTutorial = false;
                }

                switch (DssRef.difficulty.setting_gameMode)
                {
                    case GameModeMainType.FullStory:
                        DssRef.stats.startNewStory.addOne();
                        break;
                    case GameModeMainType.QuickBoss:
                        DssRef.stats.startNewQuickBoss.addOne();
                        break;
                    case GameModeMainType.QuickMatch:
                        DssRef.stats.startQuickMatch.addOne();
                        break;
                    case GameModeMainType.Sandbox:
                        DssRef.stats.startNewSandbox.addOne();
                        break;
                    case GameModeMainType.Peaceful:
                        DssRef.stats.startNewPeaceful.addOne();
                        break;
                    case GameModeMainType.Spectator:
                        DssRef.stats.startNewSpectator.addOne();
                        break;
                }

                switch (DssRef.storage.ruleset.factionStartSize)
                {
                    case FactionStartSize.Full:
                        DssRef.stats.startnewsize_full.addOne();
                        break;
                    case FactionStartSize.OneCity:
                        DssRef.stats.startnewsize_onecity.addOne();
                        break;
                    case FactionStartSize.Settler:
                        DssRef.stats.startnewsize_settler.addOne();
                        break;
                }

                switch (DssRef.difficulty.PercDifficulty)
                {
                    case 25:
                        DssRef.stats.startNew25perc.addOne();
                        break;
                    case 50:
                        DssRef.stats.startNew50perc.addOne();
                        break;
                    case 75:
                        DssRef.stats.startNew75perc.addOne();
                        break;
                    case 100:
                        DssRef.stats.startNew100perc.addOne();
                        break;
                    case 125:
                        DssRef.stats.startNew125perc.addOne();
                        break;
                    case 150:
                        DssRef.stats.startNew150perc.addOne();
                        break;
                    case 175:
                        DssRef.stats.startNew175perc.addOne();
                        break;
                    case 200:
                        DssRef.stats.startNew200perc.addOne();
                        break;
                    case 300:
                        DssRef.stats.startNew300perc.addOne();
                        break;

                }

                if (DssRef.difficulty.setting_gameMode != GameModeMainType.Spectator)
                {
                    if (DssRef.storage.runTutorial)
                    {
                        DssRef.stats.startTutorial.addOne();
                    }
                    else if (PlatformSettings.STEAM_DEMO)
                    {
                        DssRef.stats.startNewDemo.addOne();
                    }
                }

                if (DssRef.storage.playerCount > 1)
                {
                    DssRef.stats.startNewLocalMultiplayer.addOne();
                }

                if (DssRef.storage.localPlayers[0].inputSource.HasControllerInput)
                {
                    DssRef.stats.controller_user.addOne();
                }
                else
                {
                    DssRef.stats.keyboard_user.addOne();
                }

                switch (DssRef.storage.ruleset.mapSize.GetSizeCategory())
                {
                    case MapSizeCategory.Tiny:
                    case MapSizeCategory.Small:
                        DssRef.stats.startNew_MapSmall.addOne();
                        break;
                    case MapSizeCategory.Medium:
                    case MapSizeCategory.Large:
                        DssRef.stats.startNew_MapLarge.addOne();
                        break;
                    case MapSizeCategory.Huge:
                    case MapSizeCategory.Epic:
                        DssRef.stats.startNew_MapHuge.addOne();
                        break;
                }

                if (DssRef.storage.ruleset.module_deptAndDeserters)
                {
                    DssRef.stats.startNew_Module_DeptDeserters.addOne();
                }
                if (DssRef.storage.ruleset.module_fogOfWar)
                {
                    DssRef.stats.startNew_Module_FOW.addOne();
                }
                if (DssRef.storage.ruleset.module_foodAndWater)
                {
                    DssRef.stats.startNew_Module_ThirstStarvation.addOne();
                }
                if (DssRef.storage.ruleset.module_noPauseCommand)
                {
                    DssRef.stats.startNew_Module_NoPause.addOne();
                }
                if (DssRef.storage.ruleset.module_physicalGold)
                {
                    DssRef.stats.startNew_Module_PhysicalGold.addOne();
                }

            }
            else
            {
                SoundLib.loading.Play();
            }

            Ref.lobby.startSearchLobbies(false);
            if (host)
            {

                if (loading == null)
                {
                    //Ref.netSession.LobbyPublicity = Network.LobbyPublicity.Public;
                    loading = new MapBackgroundLoading(null as SaveStateMeta);
                }

                this.loading = loading;
                //this.netLobby = netLobby;

                Ref.lobby.startCreateLobby(true);
            }
            else
            {
                joinRequest();
                //if (Ref.netSession.Host() != null)
                //{
                //    var w = Ref.netSession.BeginWritingPacket(Network.PacketType.DssJoined_WantWorld,
                //        Network.PacketReliability.Reliable, Ref.netSession.Host().Id);
                //}
            }
        }

        void joinRequest()
        {
            joinRequestTime.setNow();
            if (Ref.netSession.Host() != null)
            {
                var w = Ref.netSession.BeginWritingPacket(Network.PacketType.DssJoined_WantWorld,
                    Network.PacketReliability.Reliable, Ref.netSession.Host().Id);
                StreamLib.WriteColorStream_3B(w, DssRef.storage.profileStorage.Selected().flag.col0_Main);
            }
        }

        public override void Time_Update(float time)
        {
            base.Time_Update(time);
            if (!host)
            {
                if (joinRequestTime.secPassed(3))
                {
                    if (++joinTrials >= 3)
                    {
                        new ExitToLobby(false);
                    }
                    else
                    {
                        joinRequest();
                    }
                }
            }
        }

        protected override void onLoadComplete()
        {
            if (state == null)
            {
                state = new PlayState(host, loadMeta, null);
            }
        }

        public override void NetworkReadPacket(ReceivedPacket packet)
        {
            switch (packet.type)
            {
                case PacketType.DssSendWorld:
                    state = new PlayState(host, loadMeta, packet.r);

                    break;
            }
        }

        public override void NetEvent_LargePacket(ReceivedPacket packet)
        {
            switch (packet.type)
            {
                case PacketType.DssSendWorld:
                    state = new PlayState(host, loadMeta, packet.r);
                    break;
            }
        }
    }
}
