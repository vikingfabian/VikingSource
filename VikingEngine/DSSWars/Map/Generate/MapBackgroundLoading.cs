using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using VikingEngine.Core.DSSWars.Map.Generate;
using VikingEngine.DebugExtensions;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.Map.Map2;
using VikingEngine.PJ.Joust;

namespace VikingEngine.DSSWars.Map.Generate
{
    class MapGenerator_BackgroundLoading: MapBackgroundLoading
    {
        public MapGenerator_BackgroundLoading()
            :base()
        { }

        public void generate(Map2.Map2Pass pass)
        {
            loadingState = LoadingState.StorageDone;
            generateLoopUntilSuccess(null, pass, true);
        }

        protected override bool GenerateNewMap()
        {
            return true;
        }
    }


    class MapBackgroundLoading
    {
        WorldDataStorage storage;
        protected LoadingState loadingState = 0;
        public bool aborting = false;
        //bool abortCompleted = false;

        //TimeStamp abortTime;
        //TimeStamp abortCompleteTime;


        public Map2.IconMapGenerator dataGenerate = null;
        Map2PostGenerate postGenerate = null;
        //GenerateMap postGenerate;
        int failCount = 0;
        bool generateSuccess =false;
        CancellationTokenSource tokenSource;
        public SaveStateMeta loadMeta;
        public Map2GenerateSettings generateSettings;

        public bool customMap = false;

        public MapBackgroundLoading()
        { }

        public MapBackgroundLoading(Map2.IconMapGenerator generator)
        {
            this.generateSettings = generator.generateSettings;
            dataGenerate = generator;
            begin();
        }

        public MapBackgroundLoading(Map2GenerateSettings generateSettings)
        { 
            this.generateSettings = generateSettings;
            begin();
        }
        public MapBackgroundLoading(SaveStateMeta loadMeta)
        {
            this.loadMeta = loadMeta;
            if (loadMeta == null)
            {
                generateSettings = new Map2GenerateSettings() { mapScale = DssRef.storage.ruleset.mapSize };
            }
            begin();
        }

        void begin()
        {
            if (loadMeta != null)
            {
                DssRef.storage.generateNewMaps = loadMeta.worldmeta.IsGenerated;
                DssRef.storage.ruleset.mapSize = loadMeta.worldmeta.mapScale;
            }

            if (GenerateNewMap())
            {
                loadingState = LoadingState.StorageDone;
                generateLoopUntilSuccess(loadMeta, Map2Pass.All, false);
            }
            else
            {
                int loadingNumber = Ref.rnd.Int(MapFileGeneratorState.MapCountPerSize) + 1;

                WorldMetaData worldMeta;

                if (loadMeta == null)
                {
                    worldMeta = new WorldMetaData(0, DssRef.storage.ruleset.mapSize, loadingNumber);
                }
                else
                {
                    worldMeta = loadMeta.worldmeta;
                    loadingNumber = loadMeta.worldmeta.saveIndex;
                }

                storage = new WorldDataStorage();

                if (StartupSettings.SaveLoadSpecificMap.HasValue)
                {
                    DssRef.storage.ruleset.mapSize = new MapLib.MapScale( StartupSettings.SaveLoadSpecificMap.Value);
                    loadingNumber = 1;
                }
                storage.loadMap(worldMeta);
            }
        }


        public WorldData WorldData()
        { 
            if (DssRef.world == null)
                return null;

            return DssRef.world;
        }

        protected void generateLoopUntilSuccess(SaveStateMeta loadMeta, Map2Pass generatePass, bool customEditorMap)
        {
            generateSuccess = false;
            tokenSource = new CancellationTokenSource();
            CancellationToken cancellationToken = tokenSource.Token;

            Task task = Task.Factory.StartNew(async () =>
            {
                try
                {
                    while (!aborting && failCount < 10)
                    {
                        List<Task> extraTasks = new List<Task>();

                        if (dataGenerate == null)
                        //||
                        //    generatePass == Map2Pass.All)
                            //||
                            //generatePass == GenerateMapPass.Clear ||
                            //generatePass == GenerateMapPass.AllTerrain)
                        {
                            dataGenerate = new Map2.IconMapGenerator();
                        }

                        WorldMetaData worldmeta;
                        ushort seed;
                        if (loadMeta != null)
                        {
                            worldmeta = loadMeta.worldmeta;
                        }
                        else
                        {
                            worldmeta = new WorldMetaData(Ref.rnd.Ushort(), DssRef.storage.ruleset.mapSize, -1);
                            worldmeta.customEditorMap = customEditorMap;
                            seed = Ref.rnd.Ushort();
                        }

                        //bool success;
                        if (generatePass == Map2Pass.All)
                        {
                            List<Task> tasks = new List<Task>();
                            //success = dataGenerate.Generate(false, worldmeta, generateSettings, tasks).Result;
                            await dataGenerate.generatePassRange_async(generateSettings, dataGenerate.currentPass +1, Map2Pass.BuildMapData, null, true);
                            //success = true;
                        }
                        else
                        {
                            //success = dataGenerate.GeneratePass(worldmeta, generateSettings, generatePass, extraTasks);
                            await dataGenerate.generatePass(generateSettings, generatePass);
                        }

                        //if (success)
                        //{
                            if (!aborting)
                            {
                                DssRef.world = dataGenerate.mapBuilder.world;
                            }
                            generateSuccess = true;
                            return;
                        //}
                        //else
                        //{
                        //    failCount++;
                        //}

                        await Task.WhenAll(extraTasks);
                    }
                }
                catch (Exception ex)
                {
                    BlueScreen.ThreadException = ex;
                }
                
            }, cancellationToken);            
        }

        public void Update()
        {
            if (aborting)
            {
                return;
            }

            if (GenerateNewMap())
            {
                if (generateSuccess)
                {
                    if (dataGenerate.currentPass >=  Map2Pass.NUM)
                    {
                        postGenerateUpdate();
                    }
                    else
                    {
                        loadingState = LoadingState.Complete;
                    }
                }                
            }
            else
            {
                if (storage.loadComplete)
                {
                    postGenerateUpdate();
                }
                else if (storage.LoadingStarted)
                {
                    loadingState = LoadingState.Storage;
                }
            }
        }

        void postGenerateUpdate()
        {
            try
            {
                if (loadingState <= LoadingState.StorageDone)
                {
                    loadingState = LoadingState.Post1Started;
                    Task.Factory.StartNew(async () =>
                    {
                        try
                        {
                            if (dataGenerate != null)
                            {
                                
                                postGenerate = new Map2PostGenerate(dataGenerate.mapBuilder.world);
                                //postGenerate.placeTerrain();
                                new GenerateMapTileContent(dataGenerate.mapBuilder.world).placeTerrain();

                                postGenerate.citiesAndFactionsSetup(dataGenerate.generateSettings, this);

                                loadingState++;
                            }
                        }
                        catch (Exception ex)
                        {
                            BlueScreen.ThreadException = ex;

                        }
                    });
                }
                else if (loadingState == LoadingState.PostPart1Done)
                {
                    //if (postGenerate.citiesComplete)
                    {
                        loadingState = LoadingState.Complete;
                    }
                }
            }
            catch (Exception e)
            {
                System.Diagnostics.Debug.WriteLine(e.ToString());
            }
        }

        virtual protected bool GenerateNewMap()
        {
            return DssRef.storage.generateNewMaps || generateSettings.useGenerate;
        }

        public void Abort()
        { 
            aborting = true;
            //abortTime = TimeStamp.Now();

            if (storage != null)
            {
                storage.worldData.abortLoad = true;
            }
            tokenSource?.Cancel();

            System.Threading.Thread.Sleep(100);
        }

        public string ProgressString()
        {
            if (loadingState == LoadingState.Complete)
            {
                return string.Format(DssRef.lang.Progressbar_MapLoadingState, DssRef.lang.Progressbar_ProgressComplete);
            }
            else
            {
                if (DssRef.storage.generateNewMaps && !generateSuccess)
                {
                    return string.Format(DssRef.lang.Progressbar_MapLoadingState_GeneratingPercentage, "??"/*GenerateMap.LoadStatus*/, failCount);
                }

                string part = string.Format(DssRef.lang.Progressbar_MapLoadingState_LoadPart, (int)loadingState, (int)LoadingState.Complete);
                return string.Format(DssRef.lang.Progressbar_MapLoadingState, part);
            }
        }

        public bool IconComplete()
        {
            if (aborting)
            {
                return false;
            }
            return dataGenerate != null && dataGenerate.currentPass >= Map2Pass.NUM;
        }

        public bool Complete()
        {
            if (aborting)
            {
                return true;
            }

            if (loadMeta != null && loadMeta.metaVersion >= 3)
            { 
                return true;
            }

            if (loadingState == LoadingState.Complete)
            {
                if (GenerateNewMap())
                {
                    if (!aborting)
                    { DssRef.world = dataGenerate.mapBuilder.world; }
                }
                else
                {
                    if (!aborting)
                    { DssRef.world = storage.worldData; }
                }
                return true;
            }

            return false;
        }

         

        protected enum LoadingState
        { 
            StorageQue,
            Storage,
            StorageDone,
            Post1Started,
            PostPart1Done,
            //Post2Started,
            //PostPart2Done,
            Complete,
        }
    }
}
