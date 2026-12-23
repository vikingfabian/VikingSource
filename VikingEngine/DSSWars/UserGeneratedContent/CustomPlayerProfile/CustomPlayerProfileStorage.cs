using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using VikingEngine.Core.DSSWars.UserGeneratedContent.CityProfile;
using VikingEngine.Core.DSSWars.UserGeneratedContent.CustomPlayerProfile;
using VikingEngine.Core.EngineSpace.HUD.RichMenu;
using VikingEngine.DataStream;
using VikingEngine.DebugExtensions;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.Map.Map2;
using VikingEngine.DSSWars.Players.Profile;
using VikingEngine.DSSWars.UserGeneratedContent;
using VikingEngine.HUD.RichBox;
using VikingEngine.SteamWrapping;

namespace VikingEngine.Core.DSSWars.UserGeneratedContent.CustomFaction
{
    class CustomPlayerProfileStorage
    {
        public const string ProfileSavesRoot = "Custom factions";
        const string FileName = "factionprofile";
        const string FileEnd = ".cfp";
        public bool needsSave = false;

        public List2<PlayerProfile> profiles = new List2<PlayerProfile>(8);

        public List2<int> availableCustomProfiles;

        public CustomPlayerProfileStorage()
        {             
        }

        public void BuildAvailableList()
        {
            availableCustomProfiles = new List2<int>(profiles.Count);
            for (int i = 0; i < profiles.Count; i++)
            {
                if (profiles[i].useCustomProfile)
                {
                    availableCustomProfiles.Add(i);
                }
            }
            availableCustomProfiles.RandomShuffle();
        }

        public void Save()
        {
            if (needsSave)
            {
                needsSave = false;
                bool _needSave = false;

                for (int i = 0; i < profiles.Count; i++)
                {
                    var profile = profiles[i];
                    if (profile.needsSave && profile.workshopPath == null)
                    {
                        SaveProfile(i, null);
                        profiles.array[i].needsSave = false;
                        _needSave = true;
                    }
                }

                if (_needSave)
                {
                    FilePath path = MetaPath();
                    new Timer.AsynchActionTrigger(() =>
                    {
                        try
                        {
                            System.IO.Directory.CreateDirectory(path.CompleteDirectory);
                            DataStream.BeginReadWrite.BinaryIO(true, path, writeMeta, null, null, false);
                        }
                        catch (Exception ex)
                        {
                            BlueScreen.ThreadException = ex;
                        }
                    }, true);
                }
            }
        }

        public void Load()
        {
            LoadProfileList_Async();
        }

        public void LoadProfileList_Async()
        {
            try
            {
                profiles.Clear();
                var rootpath = ProfilePath(Guid_8char.Empty, out _);
                var list = FilePath.ListFilesInStorageDir2(rootpath);
                foreach (var path in list)
                {
                    var profile = LoadProfile_Async(path, null);
                    profiles.Add(profile);
                }
                if (list.Count > 0)
                {
                    FilePath metapath = MetaPath();
                    DataStream.BeginReadWrite.BinaryIO(false, metapath, null, readMeta, null, false);
                }

                LoadWorkshopProfiles();
            }
            catch (Exception e)
            {
                profiles.Clear();
                lib.DoNothing();
            }

        }
        public PlayerProfile LoadProfile_Async(FilePath path, Action<IconWorldData> onComplete)
        {
            BinaryIOobjContainer<PlayerProfile> container = new VikingEngine.BinaryIOobjContainer<PlayerProfile>(new PlayerProfile());
            DataStream.BeginReadWrite.BinaryIO(false, path, null, container.read, null, false);

            return container.data;
        }

        /// <param name="callback">Tag is true for icon</param>
        public void SaveProfile(int profileIndex, Action<object> callback)
        {
            FilePath path = ProfilePath(profiles[profileIndex].id, out var iconPath);

            new Timer.AsynchActionTrigger(() =>
            {
                try
                {
                    System.IO.Directory.CreateDirectory(path.CompleteDirectory);

                    DataStream.BeginReadWrite.BinaryIO(true, path, profiles[profileIndex].write, null, null, false);

                    callback?.Invoke(false);
                }
                catch (Exception ex)
                {
                    BlueScreen.ThreadException = ex;
                }
            }, true);

            RichBoxContent content = new RichBoxContent();
            CustomFactionMenu.ProfileOverviewDisplay(content, profiles[profileIndex]);
            new RichPngBuilder(ColorExt.VeryDarkGray, content, HudLib.RbSettings,
                new IntVector2(256), HudLib.HeadDisplayWidth, iconPath, callback, true);

        }

        public FilePath ProfilePath(Guid_8char id, out FilePath iconPath)
        {
            string saveFolderName = $"faction profile_{id}";
            FilePath path = new FilePath(ProfileSavesRoot + FilePath.Dir + UGClib.WorkshopSavesLocalFolder, FileName, FileEnd, FilePathArea.Storage, false);
            if (id != Guid_8char.Empty)
            {
                path.LocalDirectoryPath += FilePath.Dir + saveFolderName;
            }
            iconPath = path;
            iconPath.FileName = "icon";
            iconPath.FileEnd = ".png";
            return path;
        }
        public FilePath MetaPath()
        {
            string saveFileName = $"faction profiles_meta";
            FilePath path = new FilePath(ProfileSavesRoot, saveFileName, ".fmt", FilePathArea.Storage, false);
            return path;
        }

        public void destroyProfile(int index)
        {
            var path = ProfilePath(profiles[index].id, out _);
            if (Directory.Exists(path.CompleteDirectory))
            {
                Directory.Delete(path.CompleteDirectory, true);
            }
            profiles.RemoveAt(index);
        }

        public void writeMeta(System.IO.BinaryWriter w)
        {
            new SaveVersion(SaveGamestate.Version, SaveGamestate.SubVersion).write(w);
            //Write which to exclude
            int hashcount = 0;
            for (int i = 0; i < profiles.Count; i++)
            {
                PlayerProfile profile = profiles[i];
                if (!profile.useCustomProfile)
                {
                    hashcount++;                    
                }
            }

            w.Write((ushort)hashcount);
            for (int i = 0; i < profiles.Count; i++)
            {
                PlayerProfile profile = profiles[i];
                if (!profile.useCustomProfile)
                {
                    profile.id.writeHash(w);
                }
            }

            Debug.WriteCheck(w);
        }
        public void readMeta(System.IO.BinaryReader r)
        {
            SaveVersion version = new SaveVersion();
            version.read(r);

            Dictionary<int, int> hashToIndex = new Dictionary<int, int>();
            for (int i = 0; i < profiles.Count; i++)
            {
                hashToIndex.TryAdd(profiles[i].id.GetHashCode(), i);
            }

            int hashcount = r.ReadUInt16();
            for (int i = 0; i < hashcount; ++i)
            {
                int hash = Guid_8char.ReadHash(r);
                if (hashToIndex.TryGetValue(hash, out int ix))
                {
                    profiles.array[ix].useCustomProfile = false;
                }
            }

            Debug.ReadCheck(r);
        }

        public void LoadWorkshopProfiles()
        {
            for (int i = profiles.Count - 1; i > 0; i--)
            {
                if (profiles.array[i].workshopPath != null)
                {
                    profiles.RemoveAt(i);
                }
            }

            Ref.steam.QuerySubscribedItems(OnSubscribedItemsLoaded, DssWorkshop.CustomFaction_Tag, null);
        }

        void OnSubscribedItemsLoaded(bool success, List<SubscribedWorkshopItem> items, int totalPages)
        {
            profiles.AddCapacity(items.Count);

            for (int i = 0; i < items.Count; ++i)
            {
                var filePath = items[i].item.folderPath;
                filePath.FileName = FileName;
                filePath.FileEnd = FileEnd;

                var profile = LoadProfile_Async(filePath, null);
                profile.workshopPath = items[i].item.folderPath.LocalDirectoryPath;
                profiles.Add(profile);
            }
            (Ref.gamestate as MainMenuState)?.RefreshMenuCall();
        }
    }
}
