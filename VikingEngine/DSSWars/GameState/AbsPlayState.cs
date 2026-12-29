using Microsoft.Xna.Framework;
using Steamworks;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using VikingEngine.Core.DSSWars.Data.Sound;
using VikingEngine.DSSWars.Build;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.Event;
using VikingEngine.DSSWars.Interface;
using VikingEngine.DSSWars.Interface.CutScene;
using VikingEngine.DSSWars.Interface.MapObjMenu;
using VikingEngine.DSSWars.Map.Generate;
using VikingEngine.DSSWars.Map.MapLayer;
using VikingEngine.DSSWars.Map.MapModels;
using VikingEngine.DSSWars.Map.Path;
using VikingEngine.DSSWars.Map.Path3;
using VikingEngine.DSSWars.Players;
using VikingEngine.DSSWars.Resource;
using VikingEngine.DSSWars.Work;
using VikingEngine.DSSWars.XP;
using VikingEngine.Engine;
using VikingEngine.Graphics;
using VikingEngine.Input;
using VikingEngine.Network;

namespace VikingEngine.DSSWars.GameState
{
    abstract class AbsPlayState : AbsDssState
    {
        public bool casualControls;
        public bool isReady = false;
        public bool hasManorLords = false;
        public WorldResources resources = new WorldResources();
        public MapLayer3_Far mapLayerFar;
        public MapLayer2_Mid mapLayerMid;
        public MapLayer1_Near mapLayerNear;
        public Culling culling;
        public AsynchUpdateable detailLayerThread;

        //public PathUpdateThread[] pathUpdates;
        protected ConcurrentStack<Graphics.VoxelModelInstance> voxelModelInstancesPool_detail = new ConcurrentStack<VoxelModelInstance>();
        protected ConcurrentStack<Graphics.VoxelModelInstance> voxelModelInstancesPool_overview = new ConcurrentStack<VoxelModelInstance>();

        public ConcurrentStack<VoxelModelInstance_Pooled> voxelModelInstancesPooled = new ConcurrentStack<VoxelModelInstance_Pooled>();

        public bool exitThreads = false;
        //protected Timer.Basic subTileReloadTimer = new Timer.Basic(1000, true);
        protected ProcessTime processTime = new ProcessTime();

        public AbsCutScene cutScene = null;
        public bool host = true;
        public GameMenuSystem menuSystem;
        public SpottedArray<Players.RemotePlayer> remotePlayers;
        protected SpottedArrayCounter<Players.RemotePlayer> remotePlayersCounter;
        public List<Players.LocalPlayer> localPlayers;
        public EventManager events;
        //public Progress progress = new Progress();
        public int NextArmyId = 0;
        protected int stepFramesCount = 0;
        public Ambience ambience;
        public bool importedWorld = false;

        public Stack<SpriteText3D> Text3DPool = new Stack<SpriteText3D>();
       
        protected ExitGameStateThreads exitGameStateThreads;

        protected bool bResourceMinuteUpdate = true;
        TimeStamp gameStartTime = TimeStamp.Now();

        public float strongestArmy = 1f, strongestArmy_processing = 0;

        public AbsPlayState() 
            :base() 
        {            
            remotePlayers = new SpottedArray<Players.RemotePlayer>();
            remotePlayersCounter = new SpottedArrayCounter<RemotePlayer>(remotePlayers);
            InitBuildOptions.InitRuleSet();
            WorkLib.Init();
            DssRef.state = this;            
        }

        virtual protected void onGameStart(bool newGame)
        {
            gameStartTime = TimeStamp.Now();
#if DSS
            Input.Mouse.SetMenuMode(SteamWrapping.SteamActionSet.InGameControls);
#else
            Input.Mouse.SetMenuMode(true);
#endif
            DssRef.world.RefreshPlayerFlags();
        }

        public bool resourceCheckTime()
        {
            return gameStartTime.secPassed(5);
        }

        public void stepFrames(int frameCount)
        {
            stepFramesCount = frameCount;
            Ref.SetGameSpeed(1f);
            Ref.SetPause(false);
        }

        protected void updateStepFrames()
        {
            if (stepFramesCount > 0)
            {
                if (--stepFramesCount <= 0)
                {
                    Ref.SetPause(true);
                }
            }
        }

        protected void startMapThreads()
        {
            new AsynchUpdateable_TryCatch(asynchMapGenerating, "DSS map gen", 57, System.Threading.ThreadPriority.Normal);
            detailLayerThread = new AsynchUpdateable_TryCatch(asynchDetailLayerTiles, "DSS detail layer", 57, System.Threading.ThreadPriority.Normal);
            new AsynchUpdateable_TryCatch(asyncMapBorders, "DSS map borders update", 59, System.Threading.ThreadPriority.Lowest);
        }

        protected void prePlayerInit(int playerCount)
        {
            XpLib.Unlock = new TechnologyUnlock(DssRef.storage.ruleset_instance.setting_techMulti);
            DssRef.storage.profileStorage.refreshProfiles();
            MapObjMenu.InitGame();

           
        }

        protected void postPlayerInit()
        {
            for (var i = 0; i < localPlayers.Count; ++i)
            {
                casualControls |= localPlayers[i].profile.casualControls;
            }

            DssRef.ambience.gameStart();
            culling = new Culling();

            CrossHeightMap crossHeightMap = new CrossHeightMap();

            DssRef.world.fogTexture.initTexture();
            mapLayerFar = new MapLayer3_Far(crossHeightMap);
            mapLayerMid = new MapLayer2_Mid(mapLayerFar, crossHeightMap);
            mapLayerNear = new MapLayer1_Near(crossHeightMap);
           

            crossHeightMap.init();

            ((DrawGame)draw).initMapShaders();

            foreach (var p in localPlayers)
            {
                p.hud.initMap();
            }
        }

        public ConcurrentStack<Graphics.VoxelModelInstance> modelPool(bool detail)
        {
            return detail ? voxelModelInstancesPool_detail : voxelModelInstancesPool_overview;
        }

        virtual public void OnLoadComplete()
        {
           
        }

        protected bool pauseMenuUpdate(out bool blockInput)
        {
            blockInput = false;
            
            if (menuSystem.IsOpen())
            {
                menuSystem.menuUpdate();

                if (closeMenuInput_AnyPlayer())
                {
                    if (Ref.netsett.settingsHasChanged)
                    {
                        Ref.netsett.settingsHasChanged = false;
                        DssRef.storage.Save(null);
                    }
                    menuSystem.CloseMenu();
                    blockInput = true;
                }

                return true;
            }
            return false;
        }

        public void TogglePause()
        {   
            Ref.TogglePause();
            menuSystem.gameWasPaused = Ref.isPaused;
            onSpeedChange();
        }

        public void PlayPause(bool pause)
        {
            Ref.SetPause(pause);
            menuSystem.gameWasPaused = Ref.isPaused;
            onSpeedChange();
        }

        public void GameSpeedClick(int toSpeed)
        {            
            Ref.SetPause(false);
            menuSystem.gameWasPaused = Ref.isPaused;
            Ref.SetGameSpeed(toSpeed);
            onSpeedChange();
        }

        protected int gameSpeedValue()
        {
            int speed = Ref.isPaused ? 0 : (int)Ref.GameTimeSpeed;
            return speed;
        }

        public void onSpeedChange()
        {
            if (host)
            {
                var w = Ref.netSession.BeginWritingPacket(PacketType.PlayPause, PacketReliability.Reliable);                
                w.Write((byte)gameSpeedValue());
            }

            if (Ref.isPaused)
            {
                SoundLib.speed_down.Play(Pan.Right);
            }
            else
            {
                SoundLib.speed_up.Play(Pan.Right, -0.4f + Ref.GameTimeSpeed * 0.26f);
            }
            //LocalHost().hud.needRefresh = true;
            LocalHost().hud.headOptions?.refreshUpdate();
        }

        public void PauseOnNetSave(bool pause)
        {
            Ref.SetPause(pause);
            if (Ref.isPaused)
            {
                SoundLib.speed_down.Play(Pan.Right);
            }
            else
            {
                SoundLib.speed_up.Play(Pan.Right, -0.4f + Ref.GameTimeSpeed * 0.26f);
            }
            LocalHost().hud.needRefresh = true;
        }

        public bool closeMenuInput_AnyPlayer()
        {
            foreach (var local in localPlayers)
            {
                if (local.gameControls.input.menuInput.openCloseInputEvent())
                {
                    return true;
                }
            }
            return false;
        }


        protected bool asynchArmyAiUpdate(int id, float time)
        {
            if (UpdateReady())
            {
                var factions = DssRef.world.factions.counter();
                while (factions.Next())
                {
                    if (factions.sel.IsNetHosted())
                    {
                        var armiesC = factions.sel.armies.counter();
                        while (armiesC.Next())
                        {
                            armiesC.sel.asynchAiUpdate(time);
                        }
                    }
                }
            }
            return exitThreads;
        }



        bool asynchMapGenerating(int id, float time)
        {
            if (cutScene == null)
            {
                if (!host)
                {
                    mapLayerMid.refresh_async();
                }

                culling.asynch_update(time);
                async_transportCullingUpdate();
                //mapLayerNear.asynchUpdate();
                mapLayerMid.unitsOnMap.asynchUpdate();
                mapLayerFar.unitsOnMap.asynchUpdate();

                DssRef.world.async_fog_update();

            }
            return exitThreads;
        }
        bool asynchDetailLayerTiles(int id, float time)
        {
            if (cutScene == null)
            {   
                mapLayerNear.asynchUpdate();
            }
            return exitThreads;
        }

        virtual protected void async_transportCullingUpdate() { }
        virtual public void async_transportUnitsPathUpdate(Path3Thread thread) { }

        bool asyncMapBorders(int id, float time)
        {
            if (UpdateReady())
            {
                mapLayerMid.runAsyncTask();
            }
            return exitThreads;
        }

        virtual public bool UpdateReady()
        {
            return cutScene == null;
        }

        protected bool asynchSleepObjectsUpdate(int id, float time)
        {
            if (cutScene == null)
            {
                if (time > 0)
                {
                    var factions = DssRef.world.factions.counter();
                    while (factions.Next())
                    {
                        factions.sel.asynchSleepObjectsUpdate(time);                        
                    }

                    var citiesC = DssRef.world.cities.counter();
                    //foreach (var m in DssRef.world.cities)
                    while(citiesC.Next())
                    {
                        if (citiesC.sel.IsNetHosted)
                        {
                            citiesC.sel.async_sleepUpate(time);
                        }
                    }

                }
            }
            return exitThreads;
        }

        protected bool asyncResourcesUpdate(int id, float time)
        {
            //This thread is the only thay may edit subtiles
            if (UpdateReady())
            {
                resources.asyncEditTiles();
                //Runs every minute to upate any resource progression: trees grow, food spoil, etc
                if (bResourceMinuteUpdate || StartupSettings.DebugResoursesSuperSpeed)
                {
                    bResourceMinuteUpdate = false;

                    resources.asyncGrowUpdate();
                }
            }
            return exitThreads;
        }

        protected override void createDrawManager()
        {
            draw = new DSSWars.DrawGame();
        }


        protected bool asyncBattlesUpdate(int id, float time)
        {
            if (cutScene == null)
            {                
                var factions = DssRef.world.factions.counter();
                while (factions.Next())
                {
                    //if (factions.sel.IsNetHosted())
                    //{
                        var armiesC = factions.sel.armies.counter();
                        while (armiesC.Next())
                        {
                            armiesC.sel.asyncBattleUpdate();
                        }
                    //}
                }              
            }
            return exitThreads;
        }

        protected void initPathFindingThreads()
        {
            int count = PathThreadCount();

            DssRef.world.initPaths(count);

            /*
            //OLD
            pathUpdates = new PathUpdateThread[count + 1];
            int startIx = 0;
            int factionLength = DssRef.world.factions.Count / count;
            for (int i = 0; i < count; i++)
            {
                int end = startIx + factionLength;
                if (i == count - 1)
                {
                    //last
                    end = DssRef.world.factions.Count - 1;
                }
                pathUpdates[i] = new PathUpdateThread(i, startIx, end);
                //pathUpdates[i].PreallocatePools(1, 1);
                startIx = end + 1;
            }
            pathUpdates[count] = new PathUpdateThread_Player(count);
            //pathUpdates[count].PreallocatePools(1, 1);
            DssRef.world.PreallocatePools(count, count);

            */
        }

        public void updateMouseVisible()
        {
            Input.Mouse.SetMenuMode(menuSystem != null && menuSystem.IsOpen());

            //Mouse.Hide();
            
        }

        public void beginExit()
        {
            Ref.music.stop(true);
            exitThreads = true;
            DssRef.ambience.gameEnd();

            DssRef.world.ClearPools();
                
            Battle.SoldierBattleData.ClearPool();

            if (DssRef.world?.factions != null)
            {
                var factionsC = DssRef.world.factions.counter();
                while (factionsC.Next())
                {
                    factionsC.sel?.ClearModels();
                }
            }

            if (cutScene is EndScene)
            {
                cutScene.Close();
            }

            exitGameStateThreads = new ExitGameStateThreads(exit);
        }
        void exit()
        {            
            new ExitToLobby(false);
        }

        public Players.AbsHumanPlayer GetOrCreateRemotePlayer(AbsNetworkPeer peer, int SplitScreenIndex)
        {
            if (peer == null)
            {
                return null;
            }
            Players.AbsHumanPlayer player = peer.instancePeers?[SplitScreenIndex].Tag as Players.AbsHumanPlayer;
            if (player != null)
            {
                return player;
            }

            var remotePlayerC = remotePlayers.counter();
            while (remotePlayerC.Next())
            {
                if (remotePlayerC.sel.networkPeer == null)
                {
                    remotePlayerC.RemoveAtCurrent();
                }
                else if (remotePlayerC.sel.networkPeer.peer == peer)
                {
                    return remotePlayerC.sel;
                }
                else if (remotePlayerC.sel.networkPeer.peer.fullId == peer.fullId)
                {
                    //Duplicate!
                    remotePlayerC.sel.DeleteMe();
                    remotePlayerC.RemoveAtCurrent();
                }
            }

            if (peer.fullId == Ref.netSession.LocalPeer().fullId)
            {
                return LocalHost();
            }

            //No found
            peer.initInstancePeers();
            foreach (var ins in peer.instancePeers)
            {
                remotePlayers.Add(new Players.RemotePlayer(ins));
            }
            return (Players.AbsHumanPlayer)peer.instancePeers[SplitScreenIndex].Tag;
        }
        virtual public void OneMinute_Update()
        { }

        public bool IsSinglePlayer_LocalAndOnline()
        { 
            return DssRef.storage.playerCount == 1 && remotePlayers.Count == 0;
        }
        public bool IsSinglePlayer_Local()
        {
            return DssRef.storage.playerCount == 1;
        }
        public bool IsLocalMultiplayer()
        {
            return localPlayers.Count >= 2;
        }
        public LocalPlayer LocalHost()
        {
            return localPlayers[0];
        }
        virtual public PlayState playstate()
        {
            return null;
        }

        abstract public bool GodPowers();

        public override bool MayUseLowLatencyGC()
        {
            return true;
        }
        abstract public PlayStateType PlayType();

        abstract public int PathThreadCount();
    }

    enum PlayStateType
    { 
        Play,
        BattleLab,
        BattleTrials,
        MapEditor,
    }
}
