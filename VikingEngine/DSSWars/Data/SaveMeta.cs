using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.Core.DSSWars.UserGeneratedContent;
using VikingEngine.DataStream;
using VikingEngine.DSSWars.GameObject.ObjectPointer;
using VikingEngine.DSSWars.Players.Profile;
using VikingEngine.DSSWars.Presentation;
using VikingEngine.DSSWars.UserGeneratedContent;
using VikingEngine.Engine;
using VikingEngine.HUD.RichBox;
using VikingEngine.Network;
using VikingEngine.SteamWrapping;
using VikingEngine.ToGG;
using static VikingEngine.PJ.Bagatelle.BagatellePlayState;

namespace VikingEngine.DSSWars.Data
{
    class SaveMeta
    {
        const int Version = 5;

        //const int SaveStateCount = 10;
        //const int AutoSaveCount = 10;
        public const int saveCount = 20;

        
        //public const string ImportSaveFolder = "Import Save";
        public const string ImportHeightMap = "Height map";
        SaveIterations saves;
        //SaveIterations namedsaves;


        //DataStream.FilePath importSavePath = new DataStream.FilePath(ImportSaveFolder, null, SaveStateMeta.FileEnd);
        DataStream.FilePath heightmapSavePath = new DataStream.FilePath(ImportHeightMap, null, null);
        DataStream.FilePath path = new DataStream.FilePath(SaveStateMeta.RootFolder + FilePath.Dir + Ref.steam.UserCloudPath , $"Save_collection_meta", ".scm");

        public GameOverResultCollection gameOverResultCollection = null;

        const int SaveClientStateCount = 10;
        SaveClientIterations clientSaves = new SaveClientIterations(SaveClientStateCount);
        List<SaveStateMeta> workshopItems = null;

        public void CreateImportFolders()
        {
            //System.IO.Directory.CreateDirectory(importSavePath.CompleteDirectory);
            System.IO.Directory.CreateDirectory(heightmapSavePath.CompleteDirectory);

        }

        //public List<FilePath> ListSaveImports()
        //{
        //    return FilePath.ListFilesInStorageDir2(importSavePath);
        //    //var files = System.IO.Directory.GetFiles(importSavePath.CompleteDirectory);
        //    //List<string> list = new List<string>();
        //    //foreach (var f in files)
        //    //{
        //    //    if (f.Contains(SaveStateMeta.FileEnd))
        //    //    { 
        //    //        list.Add(f);
        //    //    }
        //    //}

        //    //return list;
        //}

        public List<string> ListHeightMaps()
        {
            var files = System.IO.Directory.GetFiles(heightmapSavePath.CompleteDirectory);
            List<string> list = new List<string>();

            foreach (var f in files)
            {
                // Extract the extension and make it lowercase for safe comparison
                string extension = System.IO.Path.GetExtension(f).ToLower();

                if (System.Array.Exists(VikingEngine.StreamLib.ValidTextureExtensions, ext => ext == extension))
                {
                    list.Add(f);
                }
            }

            return list;
        }

        public SaveMeta()
        {
            saves = new SaveIterations(saveCount);
        }

        public void Save(IStreamIOCallback callBack)
        {
            DataStream.BeginReadWrite.BinaryIO(true, path, write, null, callBack, true);
        }

        public void Load()
        {
            DataStream.FileToDiskManager.TryReadBinaryIO(path, read);
        }

        
        /// <summary>
        /// Go through all files and restore the collection
        /// </summary>
        public void RefreshSaveMeta()
        {           
            new Timer.AsynchActionTrigger(Async_RefreshSaveMeta, true);
            workshopItems = null;
            listSaves(true, out _);
        }
        public void Async_RefreshSaveMeta()
        {
            var newsaves = new SaveIterations(saveCount);
            

            FilePath rootPath = new FilePath( SaveStateMeta.SavesFolderFullPath, null, SaveStateMeta.MetaEnd, FilePathArea.Storage, false);
            var list = FilePath.ListFilesInStorageDir2(rootPath);
            for (int i = 0; i < list.Count; ++i)
            {
                if (asyncReadMeta(list[i], out SaveStateMeta meta))
                {
                    newsaves.AddSave(meta);
                }
            }

            saves = newsaves;
            (Ref.gamestate as MainMenuState)?.RefreshMenuCall();
            

            Save(null);
        }

        bool asyncReadMeta(FilePath filePath, out SaveStateMeta meta)
        {
            filePath.FileName = SaveStateMeta.MetaName;
            filePath.FileEnd = SaveStateMeta.MetaEnd;

            if (filePath.Exists())
            {
                meta = new SaveStateMeta();
                DataStream.FileToDiskManager.TryReadBinaryIO(filePath, meta.read);
                return true;
            }
            meta = null;
            return false;
        }
        void async_ListWorkshopItems(List<SubscribedWorkshopItem> items)
        {
            var list = new List<SaveStateMeta>(items.Count);
            //workshopFlagDesigns = new List2<FlagAndColor>(items.Count);
            for (int i = 0; i < items.Count; ++i)
            {
                var filePath = items[i].item.folderPath;
                if (asyncReadMeta(filePath, out SaveStateMeta meta))
                {
                    meta.customSave = items[i].item.title;
                    meta.workshopItemPath = filePath.LocalDirectoryPath;
                    list.Add(meta);
                    
                }
            }
            (Ref.gamestate as MainMenuState)?.RefreshMenuCall();

            workshopItems = list;
            //callback.loadFlagsCallback(playerData, editor);
        }

        public List<SaveStateMeta> listSaves(bool loadWorkshop, out List<SaveStateMeta> workshop)
        {
            if (workshopItems == null && loadWorkshop && Ref.steam.isInitialized)
            {
                
                Ref.steam.QuerySubscribedItems(OnSubscribedItemsLoaded, DssWorkshop.Save_Tag);
            }

            List<SaveStateMeta> allSaves = saves.saves.ToList();

            var sortedSaveStates = allSaves.OrderBy(state => state.saveDate).Reverse().ToList();

            workshop = workshopItems;
            return sortedSaveStates;
        }
        void OnSubscribedItemsLoaded(bool success, List<SubscribedWorkshopItem> items, int totalPages)
        {
            new Timer.Asynch1ArgTrigger<List<SubscribedWorkshopItem>>(async_ListWorkshopItems, items, true);
                      
        }



        public bool LoadClient(PFaction faction)
        {
            double latestTimeDiff = double.MaxValue;
            ClientSaveMeta latest = null;

            foreach (var save in clientSaves.saves)
            {
                if (save != null &&
                    save.host == Ref.netSession.Host().fullId &&
                    save.World.MapId() == DssRef.world.metaData.worldId.MapId() &&
                    save.faction == faction)
                {
                    double timeDiff = DssRef.time.TotalIngameTime().TotalSeconds - save.playTime.TotalSeconds;
                    if (timeDiff < 0)
                    {
                        timeDiff = Math.Abs(timeDiff) * 2f;
                    }

                    if (latest == null || timeDiff < latestTimeDiff)
                    {
                        latest = save;
                    }
                }
            }

            if (latest != null)
            {
                var saveGamestate = new ClientSaveState(latest);
                saveGamestate.load();
                return true;
            }

            return false;
        }


       

        public int NextSaveIndex(bool auto)
        {
           return saves.nextIndex;
        }

        public int NextClientSaveIndex()
        {
            return clientSaves.nextIndex;
        }

        public void AddSave(SaveStateMeta save, IStreamIOCallback callback)
        {
            saves.AddSave(save);
            Save(callback);
        }
        public void AddSave(ClientSaveMeta save)
        {
            clientSaves.AddSave(save);
            Save(null);
        }

        public void write(System.IO.BinaryWriter w)
        {
            w.Write(Version);

            //w.Write(saveCount);

            saves.write(w);

            //autosaves.write(w); 

            clientSaves.write(w);

            Debug.WriteCheck(w);
        }

        public void read(System.IO.BinaryReader r)
        {
            FileCheck fileCheck = new FileCheck();
            try
            {
                int version = r.ReadInt32();
                fileCheck.start(version, Version);
                if (version > Version) { return; }

                //if (version >= 4)
                //{
                //    saveCount = r.ReadInt32();
                //}

                //saves = new SaveIterations(saveCount);
                //autosaves = new SaveIterations(saveCount);

                saves.read(r, version);
                //autosaves.read(r, version);

                clientSaves.read(r, version);

                Debug.ReadCheck(r);
                

                fileCheck.end();
            }
            catch (Exception e)
            {
                fileCheck.exception = e;
            }

            IOLib.fileCheck_savemeta = fileCheck;
        }

        
    }

    class SaveIterations
    {
        public int nextIndex = 0;
        public List2<SaveStateMeta> saves;

        public SaveIterations(int length)
        {
            saves = new List2<SaveStateMeta>(length);
        }


        public void AddSave(SaveStateMeta save)
        {
            bool replaced = false;

            if (string.IsNullOrEmpty(save.customSave))
            {
                for (int i = 0; i < saves.Count; i++)
                {
                    if (saves[i] != null && saves[i].index == save.index)
                    {
                        saves[i] = save;
                        replaced = true;
                        break;
                    }
                }
            }

            if (!replaced)
            {
                saves.Add(save);
            }

            if (string.IsNullOrEmpty(save.customSave))
            {
                nextIndex = save.index + 1;
                if (nextIndex >= SaveMeta.saveCount)
                {
                    nextIndex = 0;
                }
            }
        }

        public void write(System.IO.BinaryWriter w)
        {
            w.Write((byte)nextIndex);
            w.Write((ushort)saves.Count);
            
            foreach (var state in saves)
            {   
                state.write(w);
            }
        }
        public void read(System.IO.BinaryReader r, int version)
        {
            nextIndex = r.ReadByte();
            int count = r.ReadUInt16();
            
            for (int i = 0; i < count; i++)
            {
                var state = new SaveStateMeta(r);
                if (state.stateVersion == SaveGamestate.Version)
                {
                    saves.Add(state);
                }
            }

        }
    }

    class SaveStateMeta : IStreamIOCallback
    {
        //public static readonly string PlayMapDir = DssLib.ContentDir + "PlayMap" + DataStream.FilePath.Dir;

        
        public static readonly string RootFolder = $"Game saves_ver{SaveGamestate.Version}";
        public const string FileEnd = ".sav";
        public const string FileName = "GameSave";
        public const string MetaName = "meta";
        public const string MetaEnd = ".mta";

        public DateTime saveDate;
        public TimeSpan playTime;
        public int localPlayerCount = 1;
        
        int difficulty;
        public GameModeMainType gameMode = GameModeMainType.NUM;
        
        /// <summary>
        /// Only for file preview
        /// </summary>
        public GameRuleset ruleset;

        const int Version = 6;
        public int metaVersion = Version;
        public int stateVersion= SaveGamestate.Version;

        public string workshopItemPath = null;
        public bool autosave;
        public int index;

        public string customSave = null;
        public string playmap = null;
        public string import = null;
        public bool importedWorld = false;

        public Texture2D icon = null;

        public WorldMetaData worldmeta = null;
        public SaveStateMeta(bool autosave, string customSave)
        {
            this.customSave = customSave;
            saveDate = DateTime.Now;
            playTime = DssRef.time.TotalIngameTime();
            localPlayerCount = DssRef.state.localPlayers.Count;

            difficulty = DssRef.difficulty.TotalDifficulty();
            gameMode = DssRef.difficulty.setting_gameMode;
            worldmeta = DssRef.world.metaData;

            this.autosave = autosave;
            this.index = DssRef.storage.meta.NextSaveIndex(autosave);
        }
        public SaveStateMeta(System.IO.BinaryReader r)
        {
            read(r);
        }

        public void Path(out FilePath path, out FilePath metapath, out FilePath iconPath)
        {
            filepath(index, customSave, out path, out metapath, out iconPath);  
        }

        public static readonly string SavesFolderFullPath =Ref.steam.UserCloudPath + FilePath.Dir + RootFolder + FilePath.Dir + UGClib.WorkshopSavesLocalFolder + FilePath.Dir;

        
        void filepath(int index, string customSave, out FilePath path, out FilePath metapath, out FilePath iconPath)
        {
            string folderName = string.IsNullOrEmpty(customSave) ? "quicksave_" + index : customSave;

            
            if (workshopItemPath != null)
            {
                path = new FilePath(workshopItemPath,
                    FileName, FileEnd, FilePathArea.DirectPath, false);
                
            }
            else
            {
                path = new FilePath(SavesFolderFullPath + FilePath.Dir + folderName,
                    FileName, FileEnd, FilePathArea.Storage, false);
            }

            
            metapath = new FilePath(path.LocalDirectoryPath, MetaName, MetaEnd, path.pathArea, false);
            iconPath = new FilePath(path.LocalDirectoryPath, "icon", ".png", path.pathArea, false);
        }

        public string TitleString()
        {
            if (string.IsNullOrEmpty(customSave))
            {
                return DssRef.lang.Hud_Save + " " + index.ToString();
            }
            else
            {
                return customSave;
            }
        }

        public void BeginLoadIcon()
        {
            if (icon == null)
            {
                new Timer.AsynchActionTrigger(async_loadIcon, true);                
            }
        }
        void async_loadIcon()
        {
            Path(out FilePath path, out FilePath metapath, out FilePath iconPath);
            if (iconPath.Exists())
            {
                //DataStream.FileToDiskManager.TryReadBinaryIO(iconPath, readIcon);
               icon = StreamLib.loadPngTexture(iconPath);
            }
        }

        public void uploadSteamWorkshop()
        {
            Path(out FilePath path, out FilePath metapath, out FilePath iconPath);
            var item = new SteamWrapping.WorkshopItem()
            {
                title = TitleString(),
                folderPath = path,
                iconpath = iconPath,
                tags = new List<string>() { DssWorkshop.Save_Tag },
                description =
                    InfoString() + ". " + string.Format(HudLib.EngineVersionString, Engine.LoadContent.EngineVersion),
            };

            Ref.steam.BeginUpload(item);
        }


        public string InfoString()
        {
            string playTime = HudLib.TimeSpan_LongText(this.playTime);
            string result = string.Empty;
            if (gameMode != GameModeMainType.NUM)
            {
                LangLib.GameModeText(gameMode, out string caption, out _);
                result += string.Format(DssRef.lang.Language_ItemCount_Colon, DssRef.lang.Settings_GameMode, caption) + Environment.NewLine;
            }
            result += string.Format(DssRef.lang.EndGameStatistics_Time, playTime) + Environment.NewLine;
            if (autosave)
            {
                result += DssRef.lang.GameMenu_AutoSave + Environment.NewLine;
            }

            if (worldmeta != null)
            {
                result += string.Format(DssRef.lang.Settings_TotalDifficulty, difficulty) + Environment.NewLine +
                    DssRef.lang.Lobby_MapSizeTitle + ": " + worldmeta.mapScale.SizeString() + Environment.NewLine;
            }

            //if (setting_foodMulti > 0)
            //{
            //result += string.Format(DssRef.lang.Language_ItemCount_Colon, DssRef.lang.Settings_FoodMultiplier, TextLib.OneDecimal(ruleset.setting_foodMulti)) + Environment.NewLine +
            //    string.Format(DssRef.lang.Language_ItemCount_Colon, DssRef.lang.Settings_WaterMultiplier, TextLib.OneDecimal(ruleset.setting_waterMulti)) + Environment.NewLine +
            //    string.Format(DssRef.lang.Language_ItemCount_Colon, DssRef.lang.Settings_ChildMultiplier, TextLib.OneDecimal(ruleset.setting_childMulti)) + Environment.NewLine +
            //    string.Format(DssRef.lang.Language_ItemCount_Colon, DssRef.lang.Settings_CraftMultiplier, TextLib.OneDecimal(ruleset.setting_craftMulti)) + Environment.NewLine;

            //}

            if (localPlayerCount > 1)
            {
                result += string.Format(DssRef.lang.Language_ItemCount_Colon, DssRef.lang.Lobby_LocalMultiplayerEdit, localPlayerCount) + Environment.NewLine;
            }

            result += " [" + HudLib.Date(saveDate) + "]";

            return result;
        }


        public void toolTip(RichBoxContent content, object tag)
        {
            string playTime = HudLib.TimeSpan_LongText(this.playTime);
            //string result = string.Empty;
            if (gameMode != GameModeMainType.NUM)
            {
                LangLib.GameModeText(gameMode, out string caption, out _);
                content.text( string.Format(DssRef.lang.Language_ItemCount_Colon, DssRef.lang.Settings_GameMode, caption));
            }
            content.text(string.Format(DssRef.lang.EndGameStatistics_Time, playTime));
            if (autosave)
            {
                content.text(DssRef.lang.GameMenu_AutoSave + Environment.NewLine);
            }

            if (worldmeta != null)
            {
                content.text(string.Format(DssRef.lang.Settings_TotalDifficulty, difficulty));
                   content.text( DssRef.lang.Lobby_MapSizeTitle + ": " + worldmeta.mapScale.SizeString());
            }

            //if (setting_foodMulti > 0)
            //{
            //result += string.Format(DssRef.lang.Language_ItemCount_Colon, DssRef.lang.Settings_FoodMultiplier, TextLib.OneDecimal(ruleset.setting_foodMulti)) + Environment.NewLine +
            //    string.Format(DssRef.lang.Language_ItemCount_Colon, DssRef.lang.Settings_WaterMultiplier, TextLib.OneDecimal(ruleset.setting_waterMulti)) + Environment.NewLine +
            //    string.Format(DssRef.lang.Language_ItemCount_Colon, DssRef.lang.Settings_ChildMultiplier, TextLib.OneDecimal(ruleset.setting_childMulti)) + Environment.NewLine +
            //    string.Format(DssRef.lang.Language_ItemCount_Colon, DssRef.lang.Settings_CraftMultiplier, TextLib.OneDecimal(ruleset.setting_craftMulti)) + Environment.NewLine;

            //}

            if (localPlayerCount > 1)
            {
                content.text(string.Format(DssRef.lang.Language_ItemCount_Colon, DssRef.lang.Lobby_LocalMultiplayerEdit, localPlayerCount) );
            }

            content.text("[" + HudLib.Date(saveDate) + "]");

            if (icon != null)
            {
                content.newLine();
                var iconTex = new RbTexture(icon);
                iconTex.LargeSizeSetup(1f);
                content.Add(iconTex);
            }
        }

        //public string ExportString()
        //{
        //    return FilePath.SanitizeFileName( Path.FileName + "_" + string.Format(DssRef.lang.EndGameStatistics_Time, playTime) + "_" + string.Format(DssRef.lang.Settings_DifficultyLevel, difficulty) + "_seed" + worldmeta.worldId.seed);
        //}

        public SaveStateMeta()
        {            
        }

        public void netSetup()
        {
            worldmeta = DssRef.world.metaData;
        }

        public void storageSetup()
        {
            playTime = DssRef.time.TotalIngameTime();
            localPlayerCount = DssRef.state.localPlayers.Count;
            difficulty = DssRef.difficulty.TotalDifficulty();
            gameMode = DssRef.difficulty.setting_gameMode;

            //setting_foodMulti = DssRef.storage.ruleset.setting_foodMulti;
            //setting_waterMulti = DssRef.storage.ruleset.setting_waterMulti;
            //setting_childMulti = DssRef.storage.ruleset.setting_childMulti;
            //setting_craftMulti = DssRef.storage.ruleset.setting_craftMulti;
            ruleset = DssRef.storage.ruleset;
            worldmeta = DssRef.world.metaData;
        }

        

        public void write(System.IO.BinaryWriter w)
        {        
            
            w.Write(metaVersion);
            w.Write(stateVersion);

            w.Write((byte)gameMode);

            ruleset.write(w, true);
           
            w.Write(autosave);
            StreamLib.WriteString2(w, customSave);
            w.Write((byte)index);
            w.Write(saveDate.Ticks); 
            w.Write(playTime.Ticks);
            w.Write(localPlayerCount);
            
            w.Write((short)difficulty);

            if (worldmeta == null)
            {
                worldmeta = DssRef.world.metaData;
            }
            worldmeta.write(w);
            w.Write(importedWorld);

            Debug.WriteCheck(w);
        }

        public void read(System.IO.BinaryReader r)
        {
            
            metaVersion = r.ReadInt32();
            if (metaVersion > Version) { return; }

            stateVersion = r.ReadInt32();
            gameMode = (GameModeMainType)r.ReadByte();

            ruleset.read(r, true);
                          
            autosave = r.ReadBoolean();
            customSave = StreamLib.ReadString2(r);
            index = r.ReadByte();
            

            saveDate = new DateTime(r.ReadInt64());
            playTime = new TimeSpan(r.ReadInt64());
            localPlayerCount = r.ReadInt32();
            
            difficulty = r.ReadInt16();

            worldmeta = new WorldMetaData(r);

            importedWorld = r.ReadBoolean();
            
            Debug.ReadCheck(r);            
        }

        public int CompareTo(SaveStateMeta other)
        {
            if (other == null)
                return 1;
            return saveDate.CompareTo(other.saveDate);
        }

        //public void loadImportMeta()
        //{
        //    DataStream.BeginReadWrite.BinaryIO(false, Path, null, readMetaOnly, this, true);
        //}

        public void SaveComplete(bool save, int player, bool completed, byte[] value) 
        {
            ((MainMenuState)Ref.gamestate).continueFromSave(this);
        }

        public void readMetaOnly(System.IO.BinaryReader r)
        {
            SaveVersion version = new SaveVersion();
            version.read(r);

            //META            
            read(r);
            Debug.ReadCheck(r);
        }
    }
}
