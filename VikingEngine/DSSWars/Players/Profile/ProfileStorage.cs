using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.DataStream;

namespace VikingEngine.DSSWars.Players.Profile
{
    class ProfileStorage
    {
        public List<PlayerProfile> profiles;
        public int selectedIx = 0;

        public ProfileStorage()
        {
            const int StartCount = 8;
            profiles = new List<PlayerProfile>(StartCount);

            for (int i = 0; i < StartCount; ++i)
            {
                profiles.Add(new PlayerProfile(i));
            }
        }

        public PlayerProfile Selected()
        { 
            return profiles[selectedIx];
        }

        public void SetSelected(PlayerProfile profile)
        {
            profiles[selectedIx] = profile;
        }

        public void Load()
        {
            var filePath = path(-1);

            string[] files = FileToDiskManager.SearchFilesInStorageDir(filePath, true);

            foreach (string file in files)
            {
                var num = file.Split('_')[1];
                int index = Convert.ToInt32(num) - 1;

                filePath.FileName = file;

                while (index >= profiles.Count)
                {
                    profiles.Add(new PlayerProfile(profiles.Count));
                }

                FileToDiskManager.TryReadBinaryIO(filePath, new ProfileReader(index).read);
            }
        }
        public void SaveSelected()
        {
            Save(selectedIx);
        }
        public void Save(int index)
        {
            var filePath = path(index);
            System.IO.Directory.CreateDirectory(filePath.CompleteDirectory);
            BeginReadWrite.BinaryIO(true, filePath, profiles[index].write, null, null, true);
        }

        FilePath path(int index)
        {
            string num = index >= 0 ? (index + 1).ToString() : string.Empty;
            return new FilePath(Ref.steam.UserCloudPath + FilePath.Dir +
               "ProfileSave", "profile_" + num, ".prs");
        }

        public void refreshProfiles()
        {
            for (int i = 0; i < profiles.Count; i++)
            {
                var profile = profiles[i];
                { 
                    profile.refreshProfiles(i);
                }
                profiles[i] = profile;
            }
        }

        public bool casualProperty(object tag, bool set, bool value)
        {
            int index = (int)tag;
            var profile = profiles[index];
            if (set)
            {
                if (profile.casualControls != value)
                {
                    profile.casualControls = value;
                    profiles[index] = profile;
                    Save(index);
                }
            }

            return profile.casualControls;
        }

        public void SetCasualToAll(bool casual)
        {
            for (int i = 0; i < profiles.Count; i++)
            {
                var profile = profiles[i];
                {
                    profile.casualControls = casual;
                }
                profiles[i] = profile;
            }
        }
    }

    class ProfileReader
    {
        int index;

        public ProfileReader(int index)
        { this.index = index; }

        public void read(System.IO.BinaryReader r)
        {
            try
            {
                DssRef.storage.profileStorage.profiles[index] = new PlayerProfile(index, r);
#if DEBUG
                if (DssRef.storage.profileStorage.profiles[index].StorageIndex < 0)
                    throw new Exception();
#endif
            }
            catch
            {
                return;
            }
        }
    }

}
