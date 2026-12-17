using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Xml.Schema;
using VikingEngine.Core.DSSWars.Data.Sound;
using VikingEngine.Core.DSSWars.UserGeneratedContent.CityProfile;
using VikingEngine.Core.DSSWars.UserGeneratedContent.CustomFaction;
using VikingEngine.DataStream;
using VikingEngine.DSSWars.Interface;
using VikingEngine.DSSWars.Map.Generate;
using VikingEngine.DSSWars.Players.Profile;
using VikingEngine.Engine;
using VikingEngine.EngineSpace.HUD.RichBox.Artistic;
using VikingEngine.HUD;
using VikingEngine.HUD.RichBox;
using VikingEngine.HUD.RichMenu;
using VikingEngine.Input;
using VikingEngine.LootFest;
using VikingEngine.Network;
using VikingEngine.PJ;

namespace VikingEngine.DSSWars.Data
{
    class GameStorage
    {
        public const int MaxLocalPlayerCount = 4;
        public int playerCount = 1;
        DataStream.FilePath path = new DataStream.FilePath(Ref.steam.UserCloudPath, "DSS_gameoptions", ".sav");
        
        public bool autoSave = true;
        public int autoSaveInterval_Minutes = 45;

        public bool runTutorial = true;
        public bool speed5x = true;
        public bool blockImportAchievements = true;
        public MinimapOptions minimapOptions = new MinimapOptions();

        public LocalPlayerStorage[] localPlayers = null;
        public int selectedPlayer = 0;
        public ProfileStorage profileStorage;
        public FlagStorage flagStorage;
        public CharacterStorage characterStorage;
        public SaveMeta meta = null;
        public float multiplayerGameSpeed = 1;
        public bool generateNewMaps = true;

        //public MapSettingsStorage mapSettings = MapSettingsStorage.Default;
        public MetaProgression metaProgression = new MetaProgression();
        public GameRuleset ruleset = new GameRuleset();
        public GameRuleset ruleset_instance = new GameRuleset();

        public CityProfileStorage cityProfileStorage = new CityProfileStorage();
        public CustomPlayerProfileStorage customPlayerStorage = new CustomPlayerProfileStorage();
        public AdvisorSoundType advisorSoundType = AdvisorSoundType.Default;

        public List<int> mutedSongs = new List<int>();

        //public void SelectPlayer(LocalPlayerStorage)
        //{ 
            
        //}

        public GameStorage(bool publicStorage)
        {
            if (publicStorage)
            {
                DssRef.storage = this;
            }
            flagStorage = new FlagStorage();
            characterStorage = new CharacterStorage();
            profileStorage = new ProfileStorage();
            meta = new SaveMeta();

            localPlayers = new LocalPlayerStorage[MaxLocalPlayerCount];
            for (int i = 0; i < MaxLocalPlayerCount; ++i)
            {
                localPlayers[i] = new LocalPlayerStorage(i);
            }

#if DEMO
            demoSetup();

#else
           //ruleset //ruleset.defaultGameSettings();
#endif
        }

        void demoSetup()
        {
            ruleset.demoSetup();
            //mapSettings = MapSettingsStorage.Default;
            //mapSettings.customSeed = true;
            //mapSettings.seed = 1;
        }

        public void multiplayerGameSpeedToMenu(RichBoxContent content, RichMenu menu)
        {
            var options = new List<float>
            {
                1.0f,
                1.5f,
                2f,
                3f,
                4f,
            };


            DropDownBuilder dropDown = new DropDownBuilder("mp speed");
            foreach (var item in options)
            {
                dropDown.AddOption(TextLib.OneDecimal(item), item == DssRef.storage.multiplayerGameSpeed, item == 1f, new RbAction1Arg<float>((float value) =>
                {
                    DssRef.storage.multiplayerGameSpeed = value;
                    Ref.SetGameSpeed(value);
                    DssRef.storage.Save(null);
                }, item), null);
            }
            dropDown.Build(content, SpriteName.NO_IMAGE, DssRef.lang.Input_GameSpeed, menu);
        }

        public void Load()
        {
            
            DataStream.FileToDiskManager.TryReadBinaryIO(path, read);
            if (StartupSettings.Saves)
            {
                meta.Load();
            }
            //flagStorage.Load();
            characterStorage.Load();
            profileStorage.Load();
            cityProfileStorage.Load();
            customPlayerStorage.Load();
        }

       
        public void Save(IStreamIOCallback callBack)
        {
            try
            {
                System.IO.Directory.CreateDirectory(path.CompleteDirectory);
            }
            catch (Exception ex)
            {
                IOLib.fileCheck_gamestorage.createFolderFail = false;
                IOLib.fileCheck_gamestorage.exception = ex;
                return;
            }
            DataStream.BeginReadWrite.BinaryIO(true, path, write, null, callBack, true);
        }
        public const int Version = 40;
        public void writeGameSetup(System.IO.BinaryWriter w)
        {
            w.Write(Version);
            ruleset.write(w, true);
            DssRef.difficulty.write(w);
        }
        public void readGameSetup(System.IO.BinaryReader r)
        {
            int version = r.ReadInt32();
            ruleset.read(r, true);
            ruleset_instance = ruleset;
            DssRef.difficulty.read(r, version);
        }

        
        public void write(System.IO.BinaryWriter w)
        {
            w.Write(Version);
                        
            metaProgression.write(w);
            writeGameSetup(w);

            for (int i = 0; i < MaxLocalPlayerCount; ++i)
            {
                localPlayers[i].write(w);
            }

            w.Write(generateNewMaps);
            w.Write(autoSave);
            w.Write(multiplayerGameSpeed);
            
            w.Write(runTutorial);

            w.Write(speed5x);
            minimapOptions.write(w);
            //mapSettings.write(w);

            w.Write(mutedSongs.Count);
            foreach (var s in mutedSongs)
            {
                w.Write(s);
            }
            w.Write(blockImportAchievements);

            w.Write((byte)advisorSoundType);

            Debug.WriteCheck(w);
            
            Ref.netsett.write(w);
        }

        public void read(System.IO.BinaryReader r)
        {
            read(r, false);
        }
        public void read(System.IO.BinaryReader r, bool gamestate)
        {
            FileCheck fileCheck = new FileCheck();
            try
            {
                int version = r.ReadInt32();

                if (version > Version || version < 40)
                {
                    return;
                }


                fileCheck.start(version, Version);

                metaProgression.read(r);

                if (version > Version)
                {
                    return;
                }

                readGameSetup(r);

                if (!gamestate)
                {
                   
                    for (int i = 0; i < MaxLocalPlayerCount; ++i)
                    {
                        localPlayers[i].read(r, version);
                    }
                }

                generateNewMaps = r.ReadBoolean();
                autoSave = r.ReadBoolean();

                multiplayerGameSpeed = r.ReadSingle();

                runTutorial = r.ReadBoolean();               

                speed5x = r.ReadBoolean();
                minimapOptions.read(r);

                //mapSettings.read(r, version);

                generateNewMaps = true;

                    mutedSongs.Clear();
                    int mutedSongsCount = r.ReadInt32();
                    for (int i = 0; i < mutedSongsCount; ++i)
                    { 
                        mutedSongs.Add(r.ReadInt32());
                    }
                    blockImportAchievements = r.ReadBoolean();

                if (version >= 40)
                {
                    advisorSoundType = (AdvisorSoundType)r.ReadByte();
                }

                Debug.ReadCheck(r);

                    Ref.netsett.read(r, version);

                fileCheck.end();

#if DEMO
                demoSetup();
#endif

            }
            catch (Exception e)
            {
                fileCheck.exception = e;
                new Data.GameStorage(true);
                DssRef.difficulty = new Difficulty();
                Ref.netsett = new NetworkSettings();    
            }

            IOLib.fileCheck_gamestorage = fileCheck;
        }

        
        public void checkPlayerDoublettes()
        {
            for (int i = 0; i < MaxLocalPlayerCount - 1; ++i)
            {
                checkPlayerDoublettes(i);
            }
        }

        public void checkPlayerDoublettes(int masterIndex)
        {
            for (int i = 0; i < MaxLocalPlayerCount; ++i)
            {
                if (i != masterIndex)
                {
                    localPlayers[i].checkDoublette(i, localPlayers);
                }
            }
        }

        public LocalPlayerStorage PlayerFromScreenIndex(int screen)
        {
            for (int i = 0; i < MaxLocalPlayerCount; ++i)
            {
                if (localPlayers[i].screenIndex == screen)
                {
                    return localPlayers[i];
                }
            }

            throw new Exception("Missing screen " + screen.ToString());
        }

        public void checkConnected()
        {
            for (int i = 0; i < MaxLocalPlayerCount; ++i)
            {
                if (!localPlayers[i].inputSource.Connected)
                {
                    localPlayers[i].inputSource = InputSource.Empty;
                }
            }
        }

        public PlayerProfile GetHostProfile()
        {
            return profileStorage.profiles[localPlayers[0].profileIndex];
        }
        public void SetHostProfile(PlayerProfile profile)
        {
            profileStorage.profiles[localPlayers[0].profileIndex] = profile;
        }
    }

    
}
