using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.DataStream;
using VikingEngine.DebugExtensions;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.Map.Map2;
using VikingEngine.DSSWars.UserGeneratedContent;
using VikingEngine.Graphics;
using VikingEngine.PJ;
using VikingEngine.PJ.SpaceWar.SpaceShip;
using VikingEngine.SteamWrapping;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static VikingEngine.PJ.Bagatelle.BagatellePlayState;

namespace VikingEngine.DSSWars.Players.Profile
{

    struct FlagMetaData
    {
        public static readonly FlagMetaData Empty = new FlagMetaData() { id = Guid_8char.Empty, pathArea = FilePathArea.Storage };

        public Guid_8char id;
        public string name => "flag " + id;
        public FilePathArea pathArea;

        public FlagMetaData()
        {
            id = Guid_8char.NewId();
            //name = "flag " + id;
            pathArea = FilePathArea.Storage;
        }
    }

    

    class FlagStorage
    {
        //new
        public const string MapSavesRoot = "Flag designs";
        public const string FileEnd = ".flg";
        
        public List2<FlagAndColor> defaultFlagDesigns;

        public FlagAndColor selected;
        public FlagStorage()
        {
            const int StartCount = 8;
            defaultFlagDesigns = new List2<FlagAndColor>(StartCount);

            for (int i = 0; i < StartCount; ++i)
            {
                defaultFlagDesigns.Add(new FlagAndColor(FactionType.Player, i, null));
            }

            selected = defaultFlagDesigns[0];
        }
        public FilePath SavePath2(FlagMetaData? metaData, out FilePath path, out FilePath iconPath)
        {
            string saveFileName;
            if (metaData.HasValue)
            {
                saveFileName = metaData.Value.name;
            }
            else
            {
                saveFileName = string.Empty;
            }
            path = new FilePath(MapSavesRoot + FilePath.Dir + UGClib.WorkshopSavesLocalFolder + FilePath.Dir + saveFileName, saveFileName, FileEnd, FilePathArea.Storage, false);
            iconPath = new FilePath(MapSavesRoot + FilePath.Dir + UGClib.WorkshopSavesLocalFolder + FilePath.Dir + saveFileName, "icon", ".png", FilePathArea.Storage, false);
            return path;
        }

        public SteamWrapping.WorkshopItem WorkshopItemSetup(FlagMetaData metaData)
        {
            SavePath2(metaData, out DataStream.FilePath path, out DataStream.FilePath iconPath);

            var result = new SteamWrapping.WorkshopItem()
            {
                title = metaData.name,
                folderPath = path,
                iconpath = iconPath,
                tags = new List<string>() { Data.DssWorkshop.Flag_Tag },
                description =
                    $"Flag design. {string.Format(HudLib.EngineVersionString, Engine.LoadContent.EngineVersion)}.",
            };

            return result;
        }

        public void save2(FlagAndColor data, Texture2D texture, IStreamIOCallback callbackObj)
        {
            FilePath path, iconPath;
            SavePath2(data.metaData, out path, out iconPath);

            var iconTexture = texture;//Ref.draw.ShrinkTexture(texture, 256, 256);
            new Timer.AsynchActionTrigger(() =>
            {
                try
                {
                    System.IO.Directory.CreateDirectory(path.CompleteDirectory);

                    StreamLib.saveTextureAsPNG(iconTexture, iconPath);

                    DataStream.BeginReadWrite.BinaryIO(true, path, data.write, null, callbackObj, false);

                    Ref.update.AddSyncAction(() => { callbackObj?.SaveComplete(true, 0, true, null); });
                }
                catch (Exception ex)
                {
                    BlueScreen.ThreadException = ex;
                    callbackObj?.SaveComplete(true, 0, false, null);
                }
                finally
                {
                    if (!ReferenceEquals(iconTexture, texture))
                    {
                        GpuResourceSync.Release(iconTexture);
                    }
                }
            }, true);
        }

        

        //OLD
        
        //public int selectedIx;

        

        //public FlagAndColor Selected()
        //{
        //    return defaultFlagDesigns[selectedIx];
        //}

        //public void Load()
        //{
        //    var filePath = path(-1);

        //    string[] files = FileToDiskManager.SearchFilesInStorageDir(filePath, true);
            
        //    foreach (string file in files)
        //    {
        //        var num = file.Split('_')[1];
        //        int index = Convert.ToInt32(num) -1;

        //        filePath.FileName = file;

        //        while (index >= defaultFlagDesigns.Count)
        //        {
        //            defaultFlagDesigns.Add(new FlagAndColor(FactionType.Player, defaultFlagDesigns.Count, null));
        //        }

        //        FileToDiskManager.TryReadBinaryIO(filePath, defaultFlagDesigns[index].read);
        //    }
        //}

        //public void Save(int index)
        //{
        //    var filePath = path(index);
        //    System.IO.Directory.CreateDirectory(filePath.CompleteDirectory);
        //    BeginReadWrite.BinaryIO(true, filePath, defaultFlagDesigns[index].write, null, null, true);
        //}

        ////public void old_read(System.IO.BinaryReader r)
        ////{
        ////    for (int i = 0; i < 16; ++i)
        ////    {
        ////        flagDesigns[i].read_old(r);
        ////    }
        ////}

        //FilePath path(int index)
        //{
        //    string num = index >= 0? (index + 1).ToString() : string.Empty;
        //    return new FilePath(Ref.steam.UserCloudPath + System.IO.Path.AltDirectorySeparatorChar + 
        //       "FlagSave", "flag_" + num, ".sav");
        //}

    }

    class FlagStorageList
    {
        public List2<FlagAndColor> userFlagDesigns;
        public List2<FlagAndColor> workshopFlagDesigns;

        MainMenuState callback;
        LocalPlayerStorage playerData;
        bool editor;
        public void Load2(MainMenuState callback, LocalPlayerStorage playerData, bool editor)
        {
            this.callback = callback;
            this.playerData = playerData;
            this.editor = editor;

            new Timer.AsynchActionTrigger(listSaves_async, true);
        }

        void listSaves_async()
        {
            DssRef.storage.flagStorage.SavePath2(null, out var folderpath, out _);
            var list = FilePath.ListFilesInStorageDir2(folderpath);

            userFlagDesigns = new List2<FlagAndColor>(list.Count);
            for (int i = 0; i < list.Count; ++i)
            {
                var filePath = list[i];
                filePath.FindWorkshopFile(FlagStorage.FileEnd);

                var flag = new FlagAndColor();
                DataStream.BeginReadWrite.BinaryIO(false, filePath, null, flag.read, null, false);
                
                userFlagDesigns.Add(flag);
            }

            Ref.update.AddSyncAction(listSaves_complete);
        }

        void listSaves_complete()
        {
            if (Ref.steam.isInitialized)
            {
                Ref.steam.QuerySubscribedItems(OnSubscribedItemsLoaded, Data.DssWorkshop.Flag_Tag, null);
            }
            else
            {
                callback.loadFlagsCallback(playerData, editor);
            }
        }
        void OnSubscribedItemsLoaded(bool success, List<SubscribedWorkshopItem> items, int totalPages)
        {
            
            workshopFlagDesigns = new List2<FlagAndColor>(items.Count);
            for (int i = 0; i < items.Count; ++i)
            {
                var filePath = items[i].item.folderPath;
                filePath.FindWorkshopFile(FlagStorage.FileEnd);

                var flag = new FlagAndColor();
                DataStream.BeginReadWrite.BinaryIO(false, filePath, null, flag.read, null, false);
                flag.metaData.pathArea = FilePathArea.DirectPath;
                workshopFlagDesigns.Add(flag);
            }

            callback.loadFlagsCallback(playerData, editor);
        }
    }
}
