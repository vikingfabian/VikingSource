using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using VikingEngine.Core.EngineSpace.HUD.RichMenu;
using VikingEngine.DataStream;
using VikingEngine.DebugExtensions;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.Map.Map2;
using VikingEngine.DSSWars.Players.Profile;
using VikingEngine.DSSWars.UserGeneratedContent;
using VikingEngine.Engine;
using VikingEngine.HUD.RichBox;
using VikingEngine.SteamWrapping;

namespace VikingEngine.Core.DSSWars.UserGeneratedContent.CityProfile
{

    class CityProfileStorage
    {
        public const string ProfileSavesRoot = "City profiles";
        const string FileName = "cityprofile";
        const string FileEnd = ".cpr";

        public bool needsSave = false;

        public List2<CityProfile> profiles;

        public CityProfileStorage()
        {
            profiles = new List2<CityProfile>(8);
        }

        public FilePath ProfilePath(int index, out FilePath iconPath)
        {
            return ProfilePath(profiles[index].id, out iconPath);
        }

        public FilePath ProfilePath(Guid_8char id, out FilePath iconPath)
        {
            string saveFolderName = $"city profile_{id}";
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

        public void destroyProfile(int index)
        {
            var path = ProfilePath(profiles[index].id, out _);
            if (Directory.Exists(path.CompleteDirectory))
            {
                Directory.Delete(path.CompleteDirectory, true);
            }
            profiles.RemoveAt(index);
        }

        public FilePath MetaPath()
        {
            string saveFileName = $"city profiles_meta";
            FilePath path = new FilePath(ProfileSavesRoot, saveFileName, ".pmt", FilePathArea.Storage, false);
            return path;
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
                    if (profile.needsSave && profile.workshopItem == null)
                    {
                        SaveProfile(i, null);
                        profiles.Array[i].needsSave = false;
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

        public void writeMeta(System.IO.BinaryWriter w)
        {
            new SaveVersion(SaveGamestate.Version, SaveGamestate.SubVersion).write(w);

            for (int i = 0; i < profiles.Count; i++)
            {
                CityProfile profile = profiles[i];
                if (profile.favorite || profile.autoApply)
                {
                    w.Write(true);
                    profile.id.writeHash(w);
                    w.Write(profile.favorite);
                    w.Write(profile.autoApply);
                }
            }
            w.Write(false);
            Debug.WriteCheck(w);
        }
        public void readMeta(System.IO.BinaryReader r)
        {
            SaveVersion version = new SaveVersion();
            version.read(r);

            Dictionary<int, int> hashToIndex = new Dictionary<int, int>();
            for (int i = 0; i < profiles.Count; i++)
            {
                hashToIndex.Add(profiles[i].id.GetHashCode(), i);
            }

            while (r.ReadBoolean())
            {
                int hash = Guid_8char.ReadHash(r);
                if (hashToIndex.TryGetValue(hash, out int ix))
                {
                    profiles.Array[ix].favorite = r.ReadBoolean();
                    profiles.Array[ix].autoApply = r.ReadBoolean();
                }
            }

            Debug.ReadCheck(r);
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
            CityProfileMenu.ProfileOverviewDisplay(content, profiles[profileIndex]);
            new RichPngBuilder(ColorExt.VeryDarkGray, content, HudLib.RbSettings,
                new IntVector2(256), HudLib.HeadDisplayWidth, iconPath, callback, true);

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

                //TODO: if using workshop, these have to be moved over as a copy

                var list = FilePath.ListFilesInStorageDir2(ProfilePath(Guid_8char.Empty, out _));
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

        public void LoadWorkshopProfiles()
        {
            for (int i = profiles.Count - 1; i > 0; i--)
            {
                if (profiles.Array[i].IsWorkshopItem)
                {
                    profiles.RemoveAt(i);
                }
            }

            Ref.steam.QuerySubscribedItems(OnSubscribedItemsLoaded, DssWorkshop.CityProfile_Tag, null);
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
                profile.workshopItem = items[i].item.folderPath.LocalDirectoryPath;
                profiles.Add(profile);
            }
            (Ref.gamestate as MainMenuState)?.RefreshMenuCall();
        }
        public CityProfile LoadProfile_Async(FilePath path, Action<IconWorldData> onComplete)
        {
            CityProfile data = new CityProfile();
            DataStream.BeginReadWrite.BinaryIO(false, path, null, data.read, null, false);

            return data;
        }

    }

}
