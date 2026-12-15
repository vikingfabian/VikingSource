using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using VikingEngine.Core.DSSWars.UserGeneratedContent;
using VikingEngine.DataStream;
using VikingEngine.DebugExtensions;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.GameState;
using VikingEngine.DSSWars.GameState.BattleLab;
using VikingEngine.DSSWars.GameState.MapEditor;
using VikingEngine.DSSWars.GameState.MapEditor2;
using VikingEngine.DSSWars.Interface;
using VikingEngine.DSSWars.Map.Generate;
using VikingEngine.DSSWars.Map.MapLib;
using VikingEngine.DSSWars.Net;
using VikingEngine.DSSWars.Players.Profile;
using VikingEngine.DSSWars.Presentation;
using VikingEngine.Engine;
using VikingEngine.EngineSpace.HUD.RichBox.Artistic;
using VikingEngine.Graphics;
//
using VikingEngine.HUD;
using VikingEngine.HUD.RichBox;
using VikingEngine.HUD.RichBox.Artistic;
using VikingEngine.HUD.RichMenu;
using VikingEngine.Input;
using VikingEngine.Network;
using VikingEngine.Sound;
using VikingEngine.SteamWrapping;
using VikingEngine.Timer;
using static Microsoft.CodeAnalysis.CSharp.SyntaxTokenParser;

namespace VikingEngine.DSSWars
{
    //class TestClass
    //{
    //    string value = "mu";
    //}
    class MainMenuState : AbsDssState
    {
        static bool FirstTimeLoad = true;
        Interface.MenuSystem menuSystem;
        LeaderboardMenu leaderboardMenu;
        MapBackgroundLoading mapBackgroundLoading;
        //NetworkLobby netLobby = new NetworkLobby();
        GameTimer emitTimer = new GameTimer(0.1f);

        Texture2D bgTex;
        Graphics.ImageAdvanced bgImage = null;
        Interface.SplitScreenDisplay splitScreenDisplay = new Interface.SplitScreenDisplay();
        XInputJoinHandler joinHandler = new XInputJoinHandler();
        bool controllerStartGameUpdate = false;
        Graphics.TextG maploading;
        StartGameMode startGameMode = StartGameMode.Play;
        InputActionType mappingFor;

        VectorRect underMenuArea;
        //RichMenu richmenu;
        const float MenuBgOpacity = 0.9f;
        const float ButtonTextTabbing = 0.15f;

        Interface.NetworkSettingsMenu networkSettingsMenu;
        RichMenu topMenu, underMenu, networkMenu, reportsMenu;


        const string UnderMenu_NewGame = "newgame";
        const string UnderMenu_ListEditors = "editors";
        const string UnderMenu_ListExtra = "extra";
        const string UnderMenu_ListMusic= "music list";
        const string UnderMenu_PlayerSetup = "playersett";
        const string UnderMenu_PlayerOnlySetup = "playeronlysett";
        const string UnderMenu_PlayerProfile = "playerprofile";
        const string UnderMenu_ListSaves = "saves";
        const string UnderMenu_ListSavesForExport = "exportsaves";
        const string UnderMenu_Options = "options";
        

        const string UnderMenu_DemoModes = "demo_modes";
        const string UnderMenu_Options_Language = "lang";
        const string UnderMenu_GameOverResults = "gameresults";
        const string UnderMenu_GameOverResults_View = "gameresults_view";
        const string UnderMenu_leaderboards = "leaderboard";

        const string UnderMenu_ListFlags = "list_flags";
        const string UnderMenu_EditFlagsOptions = "selectFlagEditOptions";
        SaveStateMeta loadGame = null;
        MessageGroup_Editor messages;

        bool viewLobbyTutorial = false;


        FlagStorageList flagStorageList = null;

        public MainMenuState(Texture2D bgTex, bool startLoadingMap = true)
            : base()
        {
            if (Ref.steam.isInitialized)
            {
                SteamTimeline.SetTimelineGameMode(ETimelineGameMode.k_ETimelineGameMode_Menus);
            }

            DssRef.storage.profileStorage.refreshProfiles();
            HudLib.Init();
            
            if (FirstTimeLoad)
            {                
                TagLib.Init();
            }
            Ref.isPaused = false;
            loadPreviousInput();
            Engine.Screen.SetupSplitScreen(1);
            if (startLoadingMap)
            {
                mapBackgroundLoading = new MapBackgroundLoading(null as SaveStateMeta);
            }

            Ref.draw.ClrColor = new Color(2, 9, 12);

            menuSystem = new Interface.MenuSystem(new InputMap(Engine.XGuide.LocalHostIndex), Interface.MenuType.Lobby);
            DssRef.storage.checkConnected();
           
            Graphics.TextG version = new Graphics.TextG(LoadedFont.Console, Screen.SafeArea.RightBottom,
                Engine.Screen.TextSizeV2, new Align(Vector2.One), string.Format(HudLib.EngineVersionString, Engine.LoadContent.EngineVersion),
                Color.LightYellow, ImageLayers.Background2);

            maploading = new Graphics.TextG(LoadedFont.Console, Screen.SafeArea.LeftBottom,
                Engine.Screen.TextSizeV2, new Align(new Vector2(0, 1f)), "...",
                Color.DarkGray, ImageLayers.Background2);

            Ref.music.DelayBetweenSongs_minutes = new IntervalF(0);
            Ref.music.SetPlaylist(Music.MenuPlayList(out bool randomOrder), PlatformSettings.PlayMusic, randomOrder);
            Ref.music.DelayBetweenSongs_minutes = IntervalF.NoInterval(TimeExt.SecondsToMinutes(2));

            if (Ref.lobby == null)
            {
                new Net.NetLobby();
            }
            else
            {
                Ref.lobby.startSearchLobbies(true);
            }
            createMenuLayout();
            RestoreMenuStack();

            this.bgTex = bgTex;
            createBackground();
            messages = new MessageGroup_Editor();


            if (DssRef.LastLeaderBoardUpload != LeaderBoardType.NUM_NONE && 
                Ref.steam.isInitialized)
            {
                openUnderMenu(UnderMenu_leaderboards, StackOption.Stack);
            }
            else if (Ref.steam.isInitialized && FirstTimeLoad)
            {
                viewLobbyTutorial = true;//networkTutorial();
                
            }

#if DEBUG
            //for (int i = 0; i < 20; ++i)
            //{
            //    StreamLib.TestGrowingWriter_UShort(Ref.rnd.Int(1000000000));
            //}
            //SpottedArray<TestClass> list = new SpottedArray<TestClass>();

            //for (int i = 0; i < 10; i++)
            //{
            //    list.Add(new TestClass());
            //}

            //list.PullIndex_Safe(1);

            //list.RemoveAt(3);

            //list.Add(new TestClass());
            //list.Add(new TestClass());

            //new TimedAction0ArgTrigger(collectReports, 600);

            //MemoryStreamHandler memory = new MemoryStreamHandler();

            //for (int i = 0; i < 20; ++i)
            //{
            //    {
            //        var test = new PArmy(new PFaction(Ref.rnd.Int(100)), Ref.rnd.Int(100));
            //        var w = memory.GetWriter();
            //        test.write(w);

            //        var test1res = new PArmy(memory.GetReader());
            //        if (test != test1res)
            //        {
            //            throw new Exception();
            //        }
            //        memory.Clear();
            //    }
            //    {
            //        var test = new PGameObject( GameObject.GameObjectType.Army, GameObject.GameObjectType.SoldierGroup ,new PFaction(Ref.rnd.Int(100)), Ref.rnd.Int(100), Ref.rnd.Int(100));
            //        var w = memory.GetWriter();
            //        test.write(w);

            //        var test1res = new PGameObject(memory.GetReader());
            //        if (test != test1res)
            //        {
            //            throw new Exception();
            //        }
            //        memory.Clear();
            //    }
            //    {
            //        var test = new PGameObject(GameObject.GameObjectType.Army, GameObject.GameObjectType.Soldier, new PFaction(Ref.rnd.Int(100)), Ref.rnd.Int(100), Ref.rnd.Int(100), Ref.rnd.Int(100));
            //        var w = memory.GetWriter();
            //        test.write(w);

            //        var test1res = new PGameObject(memory.GetReader());
            //        if (test != test1res)
            //        {
            //            throw new Exception();
            //        }
            //        memory.Clear();
            //    }
            //    {
            //        var test = new PMapObject((GameObject.GameObjectType)Ref.rnd.Int(6), new PFaction(Ref.rnd.Int(100)), Ref.rnd.Int(100));
            //        var w = memory.GetWriter();
            //        test.write(w);

            //        var test1res = new PMapObject(memory.GetReader());
            //        if (test != test1res)
            //        {
            //            throw new Exception();
            //        }
            //        memory.Clear();
            //    }

            //    {
            //        var mapobj = new PMapObject( GameObject.GameObjectType.Army, new PFaction(Ref.rnd.Int(100)), Ref.rnd.Int(100));
            //        var test = new PSoldierGroup(mapobj, Ref.rnd.Int(100));
            //        var w = memory.GetWriter();
            //        test.write(w);

            //        var test1res = new PSoldierGroup(memory.GetReader());
            //        if (test != test1res)
            //        {
            //            throw new Exception();
            //        }
            //        memory.Clear();
            //    }
            //}

#endif
            var saves = DssRef.storage.meta.listSaves(false, out _);
            if (arraylib.HasMembers(saves))
            {
                saves.First().BeginLoadIcon();
            }
            FirstTimeLoad = false;
        }

        void loadPreviousInput()
        {
            List<InputSource> available = availableInput();
            foreach (var p in DssRef.storage.localPlayers)
            {
                if (p.prevInputSource.sourceType != InputSourceType.Num_None)
                {
                    for (int i = 0; i < available.Count; i++)
                    {
                        if (available[i].Equals(p.prevInputSource))
                        { 
                            p.inputSource = available[i];
                            p.inputSource.useTouchAsMouseSim = p.prevInputSource.useTouchAsMouseSim;
                            p.prevInputSource = p.inputSource;
                            
                            available.RemoveAt(i);
                            break;
                        }
                    }
                }
            }
        }

        public void RefreshMenuCall()
        {
            if (underMenu != null)
            {
                underMenu.needRefresh = true;
            }
        }

        void refreshUnderMenu()
        {
            switch (underMenu.menuStack.LastOrDefault())
            {
                case UnderMenu_NewGame:
                    loadGame = null;
                    newGameSettings();
                    break;

                case UnderMenu_Options:
                    optionsMenu();
                    break;
                


                case GameMenuSystem.UnderMenu_Options_Mouse:
                case GameMenuSystem.UnderMenu_Options_Keyboard:
                case GameMenuSystem.UnderMenu_Options_Keyboard_Key:
                    new GameMenuSystem().refreshPage(underMenu, true, out _);
                    break;

                case UnderMenu_GameOverResults:
                    if (DssRef.storage.meta.gameOverResultCollection == null)
                    {
                        DssRef.storage.meta.gameOverResultCollection = new GameOverResultCollection(refreshUnderMenu);
                    }

                    listGameOverResults();
                    break;
                case UnderMenu_GameOverResults_View:

                    break;

                case UnderMenu_leaderboards:
                    if (leaderboardMenu == null)
                    {
                        leaderboardMenu = new LeaderboardMenu(underMenu);
                    }
                    leaderboardMenu.toMenu();
                    break;


                case UnderMenu_Options_Language:
                    selectLanguageMenu();
                    break;

                case UnderMenu_ListSaves:
                    listSaves();
                    break;
                //case UnderMenu_ListSavesForExport:
                //    exportSave_listsaves2();
                //    break;

                case UnderMenu_DemoModes:
                    demoModesPage();
                    break;


                case UnderMenu_ListEditors:
                    {
                        EditorsToMenu();
                    }
                    break;

                case UnderMenu_ListExtra:
                    {

                        RichBoxContent content = new RichBoxContent();

                        content.h1(DssRef.lang.Lobby_Category_ExtraModes, HudLib.TitleColor_Head);

                        content.newLine();

                        content.Add(new ArtButton(RbButtonStyle.Primary, HudLib.AddLockOnDemo(new List<AbsRichBoxMember>() { new RbText(DssRef.lang.Lobby_Mode_BattleLab) }),
                            new RbAction(startBattleLab), new RbTooltip_Text(DssRef.lang.Lobby_Mode_BattleLab_Description), !PlatformSettings.STEAM_DEMO));

                        content.newLine();

                        content.Add(new ArtButton(RbButtonStyle.Primary, HudLib.AddLockOnDemo(new List<AbsRichBoxMember>() { new RbText(DssRef.lang.GameOverResults) }),
                            new RbAction2Arg<string, StackOption>(openUnderMenu, UnderMenu_GameOverResults, StackOption.Stack), null, !PlatformSettings.STEAM_DEMO));
                        
                        content.newLine();

                        content.Add(new ArtButton(RbButtonStyle.Primary, HudLib.AddLockOnDemo(new List<AbsRichBoxMember>() { new RbText(DssRef.lang.Leaderboards_title) }),
                            new RbAction2Arg<string, StackOption>(openUnderMenu, UnderMenu_leaderboards, StackOption.Stack), null, !PlatformSettings.STEAM_DEMO));

                        content.newLine();

                        content.Add(new ArtButton(RbButtonStyle.Primary, HudLib.AddLockOnDemo(new List<AbsRichBoxMember>() { new RbText(DssRef.lang.Lobby_Mode_Commander) }),
                            new RbAction(extra_PlayCommanderVersus), new RbTooltip_Text(DssRef.lang.Lobby_Mode_Commander_Description), !PlatformSettings.STEAM_DEMO));

                        content.newLine();

                        content.Add(new ArtButton(RbButtonStyle.Primary, HudLib.AddLockOnDemo(new List<AbsRichBoxMember>() { new RbText(string.Format(DssRef.todoLang.PlayX, DssRef.todoLang.Minigame_BlackBolt_Name)) }),
                            new RbAction(extra_PlayBlackBolt), new RbTooltip_Text(DssRef.todoLang.Minigame_BlackBolt_Description), !PlatformSettings.STEAM_DEMO));

                        content.newLine();

                        content.Add(new ArtButton(RbButtonStyle.Primary, HudLib.AddLockOnDemo(new List<AbsRichBoxMember>() { new RbText(DssRef.lang.Lobby_MusicPlayList) }),
                            new RbAction2Arg<string, StackOption>(openUnderMenu, UnderMenu_ListMusic, StackOption.Stack), null, !PlatformSettings.STEAM_DEMO));

                        content.newParagraph();
                        content.Add(new RbButton(HudLib.AddLockOnDemo(new List<AbsRichBoxMember>() { new RbText("File debug lab") }),
                            new RbAction(fileLab), null));
                        
                        content.newLine();
                        content.Button("crash", new RbAction(testCrash), null, true);

#if DEBUG
                        if (Ref.steam.isInitialized)
                        {
                            content.newLine();
                            content.Add(new RbButton(new List<AbsRichBoxMember> { new RbText("Create leaderboards") }, new RbAction(AbsLeaderBoard.CreateLeaderBoards)));

                            content.newLine();
                            content.Add(new RbButton(new List<AbsRichBoxMember> { new RbText("Initialize steam stats") }, new RbAction(Ref.steam.stats.initializeAllStatsOnSteam)));
                            content.newLine();
                            content.Add(new RbButton(new List<AbsRichBoxMember> { new RbText("Load global steam stats") }, new RbAction(Ref.steam.stats.beginRequestGlobalStats)));
                        }
#endif

                        //                    if (Ref.steam.statsInitialized)
                        //                    {
                        //                        new GuiTextButton("Initialize steam stats", null, Ref.steam.stats.initializeAllStatsOnSteam, false, layout);
                        //                        new GuiTextButton("Load global steam stats", null, Ref.steam.stats.beginRequestGlobalStats, false, layout);
                        //                    }

                        underMenu.Refresh(content);
                    }
                    break;

                case UnderMenu_PlayerSetup:
                    {
                        RichBoxContent content = new RichBoxContent();
                        if (underMenu.menuStack.Count > 1)
                        {
                            HudLib.returnButton(content, underMenu, true, null);
                        }
                        //bool startTutorialDisplay = false;

                        var title = content.h1(string.Empty, HudLib.TitleColor_Head);
                        content.newLine();

                        bool startAvailable = checkAllPlayersHasControls();

                        switch (startGameMode)
                        {
                            case StartGameMode.Play:
                                {
                                    title.text = PlatformSettings.STEAM_DEMO ? DssRef.lang.LobbyDemoMode_Demo : DssRef.lang.Settings_NewGame;

                                    var start = new ArtButton(RbButtonStyle.SuperPrimary,
                                      new List<AbsRichBoxMember> { new RbBeginTitle(), new RbImage(SpriteName.WarsHudIconStart), new RbSpace(), new RbText(DssRef.lang.Lobby_Start, HudLib.Color_SuperPrimary) },
                                      new RbAction(startGame), null, startAvailable);
                                    content.Add(start);

                                    content.newLine();
                                    HudLib.Label(content, SpriteName.WarsHudIconNetwork, DssRef.lang.Multiplayer_Title);
                                    content.hspace();
                                    content.Add(new RbText(Ref.netsett.JoinPermissionString()));
                                    content.space();
                                    content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbImage(SpriteName.WarsHudIconSettings) },
                                        new RbAction2Arg<string, StackOption>(openUnderMenu, NetworkSettingsMenu.MultiplayerSettings, StackOption.Stack), new RbTooltip_Text(DssRef.lang.Lobby_Category_MultiplayerSettings)));
                                }
                                break;

                            case StartGameMode.Tutorial:
                                {
                                    title.text = DssRef.lang.Lobby_Tutorial;

                                    var startlong = new ArtButton(RbButtonStyle.SuperPrimary,
                                      new List<AbsRichBoxMember> { new RbBeginTitle(), new RbImage(SpriteName.WarsHudIconStart), new RbSpace(), new RbText(DssRef.lang.Lobby_Tutorial, HudLib.Color_SuperPrimary) },
                                      new RbAction(startTutorial), null, startAvailable);
                                    content.Add(startlong);
                                    
                                }
                                break;
                            case StartGameMode.BattleTrials:
                                {
                                    title.text = DssRef.lang.BattleTrials_Title;

                                    content.newLine();
                                    var start = new ArtButton(RbButtonStyle.Primary,
                                          new List<AbsRichBoxMember> { new RbBeginTitle(), new RbImage(SpriteName.WarsHudIconStart), new RbSpace(), new RbText(DssRef.lang.Lobby_Start) },
                                          new RbAction(startTrial), null, startAvailable);
                                    content.Add(start);
                                }
                                break;
                        }

                        if (!startAvailable)
                        {
                            content.newLine();
                            content.Add(new RbText(DssRef.lang.Lobby_PlayerWithoutInputWarning, HudLib.NotAvailableColor));
                        }

                        content.newParagraph();

                        playerSetupToMenu(content);

                        const bool ViewMultiplayer = true;
                        if (ViewMultiplayer)
                        {
                            content.newParagraph();

                            DropDownBuilder mpOptions = new DropDownBuilder("local_mp");
                            {
                                for (int i = 1; i <= GameStorage.MaxLocalPlayerCount; ++i)
                                {
                                    mpOptions.AddOption(i.ToString(), i == DssRef.storage.playerCount, i == 1, new RbAction2Arg<int, bool>(setPlayerCount, i, true), null);
                                }
                                mpOptions.injectAfter = new List<AbsRichBoxMember>(2) { new RbSpace() };
                                HudLib.InfoButton(mpOptions.injectAfter, new RbTooltip_Text(DssRef.lang.Lobby_LocalMultiplayerControllerRequired));
                                mpOptions.Build(content, SpriteName.NO_IMAGE, DssRef.lang.Lobby_LocalMultiplayerEdit, underMenu);
                            }
                        }

                        underMenu.Refresh(content);

                    }
                    break;

                case UnderMenu_PlayerOnlySetup:
                    {
                        RichBoxContent content = new RichBoxContent();
                        
                        playerSetupToMenu(content);

                        underMenu.Refresh(content);

                    }
                    break;

                case UnderMenu_PlayerProfile:
                    {
                        var profile = DssRef.storage.profileStorage.Selected();
                        //DssRef.storage.flagStorage.selectedIx = profile.flag.StorageIndex;
                        DssRef.storage.characterStorage.selectedIx = profile.character.StorageIndex;

                        RichBoxContent content = new RichBoxContent();
                        HudLib.returnButton(content, underMenu, true, null);

                        content.h1(DssRef.lang.Lobby_PlayerProfileEdit, HudLib.TitleColor_Head);

                        content.newLine();
                        HudLib.Label(content, DssRef.lang.HUD_DisplayName);
                        content.newLine();
                        var editButton = new ArtButton(RbButtonStyle.Outline, new List<AbsRichBoxMember> { new RbImage(SpriteName.InterfaceTextInput) },
                                new RbAction(beginEditPlayerName), null);
                            content.Add(editButton);
                            content.space();
                        
                        content.Add(new RbText(profile.DisplayName(), Color.LightYellow));
                        
                        content.newParagraph();

                        listAndEditFlag(/*content,*/ DssRef.storage.localPlayers[DssRef.storage.selectedPlayer], false);

                        listAndEditCharacter(content, DssRef.storage.profileStorage.selectedIx, false);

                        underMenu.Refresh(content);
                    }
                    break;

                case UnderMenu_ListMusic:
                    {

                        RichBoxContent content = new RichBoxContent();
                        HudLib.returnButton(content, underMenu, true, null);

                        List<Sound.SongData> list = Music.PlayList();
                        foreach (var m in list)
                        {
                            songButton(m);
                        }

                        content.newParagraph();

                        List<Sound.SongData> other = Music.OtherSongs();
                        foreach (var m in other)
                        {
                            songButton(m);
                        }

                        underMenu.Refresh(content);

                        void songButton(SongData song)
                        { 
                            content.newLine();
                            content.Add(new ArtButton(RbButtonStyle.Outline, new List<AbsRichBoxMember> {
                                new RbImage(SpriteName.MenuPixelIconMusicVol),
                                new RbSpace(),
                                new RbText(song.name) },
                                new RbAction1Arg<Sound.SongData>(Ref.music.PlaySong, song)));
                            if (song.artist != null)
                            {
                                content.newLine();
                                content.Add(new RbText(song.artist, HudLib.TitleColor_Label));
                            }
                        }
                    }
                    break;

                case UnderMenu_ListFlags:
                    listAndEditFlag(DssRef.storage.localPlayers.First(), listFlagsInEditor);
                    break;

                //case UnderMenu_EditFlagsOptions:
                    
                //    break;
                default:
                    networkSettingsMenu.refresh();
                    break;
            }

            if (Ref.netsett.settingsHasChanged)
            {
                Ref.netsett.settingsHasChanged = false;
                DssRef.storage.Save(null);
            }
        }

        private void EditorsToMenu()
        {
            var playerData = DssRef.storage.localPlayers.First();

            RichBoxContent content = new RichBoxContent();

            content.h1(DssRef.lang.Lobby_Category_Editor, HudLib.TitleColor_Head);

            content.newLine();
            content.Add(new ArtButton(RbButtonStyle.Primary, HudLib.AddLockOnDemo(new List<AbsRichBoxMember>() {
                            new RbImage(SpriteName.WarsMapIcon, 0.9f),
                            new RbSpace(),
                            new RbText(DssRef.lang.Lobby_Editor_MapEditor) }),
                new RbAction(mapIconEditor), null, !PlatformSettings.STEAM_DEMO));

            content.newLine();
            content.Add(new ArtButton(RbButtonStyle.Primary, HudLib.AddLockOnDemo(new List<AbsRichBoxMember>() {
                            new RbImage(SpriteName.VoxelEditorColorCube, 0.9f),
                            new RbSpace(),
                            new RbText(DssRef.lang.Lobby_Editor_VoxelEditor) }),
                new RbAction(voxeleditor), new RbTooltip_Text(DssRef.lang.VoxelEditor_Description), !PlatformSettings.STEAM_DEMO));

            content.newParagraph();

            //listAndEditFlag(content, playerData, true);
            //(editor ? DssRef.storage.flagStorage.selected : playerData.Flag()).RbButton();
            content.Add(new ArtButton(RbButtonStyle.Primary, HudLib.AddLockOnDemo(
                HudLib.AddMoreArrowToButton(new List<AbsRichBoxMember>() {
                            new RbTexture(DssRef.storage.flagStorage.selected.flagDesign.CreateTexture(DssRef.storage.flagStorage.selected)),//new RbImage(SpriteName.VoxelEditorColorCube, 0.9f),
                            new RbSpace(),
                            new RbText(".Browse flags")}, false)) ,
                new RbAction2Arg<LocalPlayerStorage, bool>(listAndEditFlag, playerData, true), new RbTooltip_Text(DssRef.lang.FlagEditor_Description), !PlatformSettings.STEAM_DEMO){ fillWidth = false });

            content.newLine();
            listAndEditCharacter(content, DssRef.storage.profileStorage.selectedIx, true);
            //RichBoxContent content = new RichBoxContent();
            underMenu.Refresh(content);
        }

        void beginEditPlayerName()
        {
            var profile = DssRef.storage.profileStorage.Selected();
            var reciever = new TextInputState(profile.DisplayName(), PlayerNameEditEvent, null);
            SteamInputManager.tryOpenSteamKeyboard(reciever);
        }
        void PlayerNameEditEvent(string result, object tag)
        {
            var profile = DssRef.storage.profileStorage.Selected();
            { 
                profile.name = result;
            }
            DssRef.storage.profileStorage.SetSelected(profile);
            DssRef.storage.profileStorage.SaveSelected();
            underMenu.needRefresh = true;
        }

        public void playOnCustomMap(MapBackgroundLoading map)
        {
            mapBackgroundLoading = map;
            openUnderMenu(UnderMenu_NewGame, StackOption.ClearStack);
        }

        public void cancelCustomMap()
        {
            restartBackgroundLoading();
            openUnderMenu(UnderMenu_NewGame, StackOption.ReplaceLast);
        }

        void createMenuLayout()
        {
            VectorRect leftArea = Screen.SafeArea;
            leftArea.Width = Screen.IconSize * 5;
            leftArea.Round();

            VectorRect titleArea = leftArea;
            titleArea.Height = leftArea.Width * 0.6f;
            titleArea.Round();

            VectorRect menuArea = leftArea;
            menuArea.AddToTopSide(-titleArea.Height);

            const int BgOffScreenLength = 10;

            VectorRect titleBgArea = titleArea;
            {
                titleBgArea.X = -BgOffScreenLength;
                titleBgArea.SetRight(titleArea.Right, true);
                titleBgArea.Y = -BgOffScreenLength;
                titleBgArea.SetBottom(titleArea.Bottom, true);

                NineSplitAreaTexture titleBg = new NineSplitAreaTexture(new NineSplitSettings(SpriteName.WarsHudScrollerBg, 1, 6, 1f, true, true), titleBgArea, ImageLayers.Lay8);

                VectorRect recolorArea = titleBgArea;
                recolorArea.AddRadius(-2);
                Image recolor = new Image(SpriteName.WhiteArea, recolorArea.Position, recolorArea.Size, ImageLayers.Lay7);
                recolor.Color = new Color(100, 125, 134, 150);
            }

            //new TextG(LoadedFont.Bold, titleArea.Center, Screen.TextTitleScale * 2f, Align.CenterAll, "DSS 2", HudLib.TitleColor_Head, ImageLayers.Lay4);
            var logo = new Image(SpriteName.DSS2MainMenu, titleArea.PercentToPosition(new Vector2(0.5f, 0.4f)), VectorExt.Normalize( SpriteSheet.DSS2Logo.Vec, out _) * titleArea.Height * 2f, ImageLayers.Lay4, true);
            logo.Opacity = 0.7f;
            //logo.Color = HudLib.TitleColor_Head;

            VectorRect menuBgArea = menuArea;
            {
                menuBgArea.X = titleBgArea.X;
                menuBgArea.SetRight(titleBgArea.Right, true);
                menuBgArea.SetBottom(Engine.Screen.Area.Bottom + BgOffScreenLength, true);
                NineSplitAreaTexture menuBg = new NineSplitAreaTexture(new NineSplitSettings(SpriteName.WarsHudScrollerBg, 1, 6, 1f, true, true), menuBgArea, ImageLayers.Lay9);

                VectorRect recolorArea = menuBgArea;
                recolorArea.AddRadius(-3);
                Image recolor = new Image(SpriteName.WhiteArea, recolorArea.Position, recolorArea.Size, ImageLayers.Lay7);
                recolor.Color = new Color(100, 125, 134, 50);
                //menuBg.SetOpacity(MenuBgOpacity);
            }

            VectorRect menuContentArea = menuArea;
            menuContentArea.AddToTopSide(-Engine.Screen.IconSize *0.5f);
            //menuContentArea.AddRadius(-8);

            topMenu = new RichMenu(HudLib.RbSettings, menuContentArea, new Vector2(8), RichMenu.DefaultRenderEdge, ImageLayers.Lay4, new PlayerData(PlayerData.AllPlayers));

            topMenu.Refresh(new RichBoxContent() { new RbNewLine() });
            mainMenu();

            underMenuArea = new VectorRect(menuBgArea.Right + Screen.BorderWidth, menuContentArea.Y, Screen.IconSize * 6, menuContentArea.Height);            
        }

        public void openUnderMenu(string menuName, StackOption stack)
        {
            if (underMenu == null)
            {
                underMenu = new RichMenu(HudLib.RbSettings, underMenuArea, new Vector2(8), RichMenu.DefaultRenderEdge, ImageLayers.Lay4, new PlayerData(PlayerData.AllPlayers));
                underMenu.renderList.alwaysRedraw = true;
                underMenu.addBackground(new NineSplitSettings(SpriteName.WarsHudScrollerBg, 1, 6, 1f, true, true), ImageLayers.Lay9).SetOpacity(MenuBgOpacity);

                networkSettingsMenu = new NetworkSettingsMenu(underMenu, true);
            }
            else
            {
                closingOptionsMenuEvent();
            }

            
            underMenu.OpenMenu(menuName, stack);
        }

        void openNetWorkMenu()
        {
            if (networkMenu == null)
            {
                var area = new VectorRect(Engine.Screen.SafeArea.Right, Engine.Screen.SafeArea.Y + Engine.Screen.IconSize, Screen.IconSize * 6, Engine.Screen.SafeArea.Height - Engine.Screen.IconSize * 2);
                
                area.X -= area.Width + Engine.Screen.MinClickSize;
                networkMenu = new RichMenu(HudLib.RbSettings, area, new Vector2(4), new Vector2(4), ImageLayers.Lay4, new PlayerData(PlayerData.AllPlayers));
            
            }
        }

        void networkTutorial()
        {
            openNetWorkMenu();

            RichBoxContent content = new RichBoxContent();
            content.h1(DssRef.lang.Multiplayer_Lobby, HudLib.TitleColor_Head2);
            content.space();
            HudLib.InfoButton(content, new RbTooltip(networkTutorialTip));

            networkMenu.Refresh(content);
        }

        void networkTutorialTip(RichBoxContent content, object tag)
        {
            HudLib.BulletPoint(content);
            content.Add(new RbText(DssRef.lang.Multiplayer_Tutorial_HostStart));
            content.newLine();
            HudLib.BulletPoint(content);
            content.Add(new RbText(DssRef.lang.Multiplayer_Tutorial_JoinButton));
            content.newLine();
            HudLib.BulletPoint(content);
            content.Add(new RbText(DssRef.lang.Multiplayer_Tutorial_Visible));
        }

        public override void NetEvent_SessionsFound(List<AbsAvailableSession> availableSessions)
        {
            base.NetEvent_SessionsFound(availableSessions);
           

            if (availableSessions.Count == 0 && viewLobbyTutorial)
            {
                networkTutorial();
            }
            else
            {
                viewLobbyTutorial = false;
                openNetWorkMenu();

                RichBoxContent content = new RichBoxContent();
                foreach (var session in availableSessions)
                {
                    content.newLine();

                    RichBoxContent buttonContent = new RichBoxContent();
                    buttonContent.Add(new RbBeginTitle(1));
                    buttonContent.Add(new RbImage(SpriteName.WarsHudIconMultiplayerJoin));
                    buttonContent.Add(new RbSpace());
                    buttonContent.Add(new RbText(DssRef.lang.Network_Join, HudLib.TitleColor_Head2, LoadedFont.Bold));

                    buttonContent.newLine();
                    HudLib.BulletPoint(buttonContent);
                    buttonContent.Add(new RbText(LoadContent.CheckCharsSafety(session.hostName, LoadedFont.Regular), HudLib.TitleColor_Name_Dark));

                    var meta = session.metaData as LobbyMetaData;
                    buttonContent.newLine();

                    HudLib.BulletSeperationPoint(buttonContent);
                    LangLib.GameModeText(meta.mode, out string modeName, out _);
                    buttonContent.Add(new RbText(modeName, HudLib.InfoYellow_Dark));

                    HudLib.BulletSeperationPoint(buttonContent);
                    buttonContent.Add(new RbText(TextLib.PercentTextWithSymbol(meta.difficulty), HudLib.InfoYellow_Dark));

                    HudLib.BulletSeperationPoint(buttonContent);
                    buttonContent.Add(new RbImage(SpriteName.WarsHudIconPlayerCount));
                    buttonContent.Add(new RbSpace(0.5f));
                    buttonContent.Add(new RbText(meta.playerCount.ToString(), HudLib.InfoYellow_Dark));

                    if (!meta.MatchingVersion)
                    {
                        buttonContent.icontext(SpriteName.cmdWarningTriangle, string.Format(DssRef.lang.Language_ItemCount_Colon, DssRef.lang.Hud_Version, session.metaData.Version), HudLib.NotAvailableColor_Dark);
                    }

                    if (!meta.allowCasual && DssRef.storage.profileStorage.Selected().casualControls)
                    {
                        buttonContent.iconicontext(SpriteName.cmdWarningTriangle, HudLib.CheckImage(false), string.Format( DssRef.lang.Language_LabelAndText_Colon, DssRef.lang.Hud_Allow,  DssRef.lang.Settings_CasualControls)).overrideColor = HudLib.NotAvailableColor_Dark;
                    }

                    if (meta.playerCount >= meta.maxPlayerCount && meta.maxPlayerCount != 0)
                    {
                        buttonContent.iconicontext(SpriteName.cmdWarningTriangle, HudLib.CheckImage(false), DssRef.lang.Hud_Full).overrideColor = HudLib.NotAvailableColor_Dark;
                    }

                        content.Add(new ArtButton(RbButtonStyle.Primary, buttonContent,
                        new RbAction1Arg<AbsAvailableSession>((AbsAvailableSession session) =>
                        {
                            Ref.lobby.lockSession();
                            new Net.ConnectState(session);
                        }, session), new RbAction2Arg<string, StackOption>(openUnderMenu, UnderMenu_PlayerOnlySetup, StackOption.ClearStack)));
                }

                networkMenu.Refresh(content);
            }
        }


        void collectReports()
        {
            createReportMenu();
            if (Ref.steam.isInitialized)
            {
                var report = new DebugExtensions.DownloadSteamCrashReports(false, reportContent);
            }
            else
            {
                RichBoxContent content = new RichBoxContent();
                content.text("Steam not initialized");
                reportsMenu.OpenMenu(content, string.Empty);
            }

            void createReportMenu()
            {
                var area = Engine.Screen.SafeArea;
                area.X = underMenuArea.X;
                area.SetRight(Engine.Screen.SafeArea.Right, true);
                reportsMenu = new RichMenu(HudLib.RbSettings, area, new Vector2(8), RichMenu.DefaultRenderEdge, ImageLayers.Background0, new PlayerData(PlayerData.AllPlayers));
                reportsMenu.addBackground(new NineSplitSettings(SpriteName.WarsHudScrollerBg, 1, 6, 1f, true, true), ImageLayers.Background3);
            }

            void reportContent(DownloadSteamCrashReports reports)
            {
                RichBoxContent content = new RichBoxContent();
                foreach (var report in reports.reports)
                {
                    bool first = true;
                    foreach (var line in report)
                    {
                        if (first)
                        {
                            first = false;
                            content.h2(line, HudLib.TitleColor_Head);
                        }
                        else
                        {
                            content.text(line);
                        }
                    }

                    content.Add(new RbSeperationLine());
                }

                reportsMenu.OpenMenu(content, string.Empty);
            }
        }
          
        void closingOptionsMenuEvent()
        {
            if (Ref.gamesett.settingsHasChanged)
            {
                Ref.gamesett.settingsHasChanged = false;
                Ref.gamesett.Save();
            }
            if (Ref.gamesett.graphicsHasChanged)
            {
                Ref.gamesett.graphicsHasChanged = false;
                new MainMenuState(bgTex);
            }
        }

        public static Texture2D LoadBg()
        {
            var bgTex = Ref.main.Content.Load<Texture2D>(DssLib.ContentDir + "story_background2"/*"darkforest_bg"*/);
            return bgTex;
        }

        //void load_asynch()
        //{
        //    //bgTex = Ref.main.Content.Load<Texture2D>(DssLib.ContentDir + "darkforest_bg");
        //    //new Timer.Action0ArgTrigger(loadingComplete);

        //    LoopingSound sound = new LoopingSound();
        //    sound.setVolume(0);
        //    sound.Load(arraylib.RandomListMember(AmbienceSounds));

        //    lobbyAmbienceLoop = sound;
        //}

        void createBackground()
        {
            float menuW = topMenu.backgroundArea.Width;//menuSystem.menu.area.Width;
            float w = (Engine.Screen.SafeArea.Width - menuW) * 0.9f;
            float h = w / bgTex.Width * bgTex.Height;

            var area = Engine.Screen.Area;
            area.AddToLeftSide(-menuW);

            float x = area.Center.X - w * 0.5f;//Engine.Screen.SafeArea.Right - w + 10;
            float y = Screen.Area.PercentToPosition(1, 0.55f).Y/*Screen.CenterScreen.Y*/ - h * 0.5f;

            bgImage = new Graphics.ImageAdvanced(SpriteName.NO_IMAGE,
                new Vector2(x, y), new Vector2(w, h), ImageLayers.Background5, false);
            bgImage.Texture = bgTex;
            bgImage.SetFullTextureSource();
            //bgImage.Color = ColorExt.GrayScale(0.8f);
            bgImage.Opacity = 1;//0.8f;

            var area2 = bgImage.Area;
            area2.AddPercentRadius(0.1f);
            area2.Y = 0;
            ImageAdvanced bgimage2 = new Graphics.ImageAdvanced(SpriteName.NO_IMAGE,
                area2.Position, area2.Size, ImageLayers.Background6, false);
            bgimage2.Texture = bgTex;

            bgimage2.SetFullTextureSource();
            bgimage2.Color = ColorExt.GrayScale(0.9f);

            createUpdateBackground(area);
            createBanners(area);
        }

        void createUpdateBackground(VectorRect bgArea)
        { 
            Graphics.Image updateIcon = new Image( SpriteName.warsWorkerPromoMap2, bgArea.PercentToPosition(new Vector2(0.03f)),
                Screen.IconSizeV2 * new Vector2(2, 1), ImageLayers.Background4 );
            //updateIcon.Rotation = 0.05f;
            //updateIcon.Color = Color.LightGray;
            updateIcon.Opacity = 0.7f;

            //Graphics.Image updateIcon2 = (Graphics.Image)updateIcon.CloneMe();
            //updateIcon2.position += updateIcon2.size * 0.3f;
            //updateIcon2.LayerBelow(updateIcon);
        }

        void createBanners(VectorRect bgArea)
        {
            float rightPos = bgArea.PercentToPosition(new Vector2(0.15f)).X;
            banner(SpriteName.SupportDlcBanner, DssRef.DlcSupporter.owned);
            banner(SpriteName.GooBanner, DssRef.FromGloryToGoo.owned);


            void banner(SpriteName sprite, bool owns)
            {
                float width = Engine.Screen.IconSize;
                Vector2 sz = new Vector2(width, width / SpriteSheet.DoomBannerSize.X * SpriteSheet.DoomBannerSize.Y);

                VectorRect area = new VectorRect(new Vector2(rightPos - sz.X, 0), sz);

                var img = new Graphics.Image(sprite, area.Position, area.Size, ImageLayers.Background3, false);
                if (owns)
                {
                    img.Opacity = 0.8f;
                }
                else
                {
                    img.ColorAndAlpha(Color.Black, 0.1f);
                }

                rightPos += width * 1.4f;
            }
        }

        void playMusic()
        {
            if (Ref.music != null)
            {
                Ref.music.PlaySong(Data.Music.Intro, false);
            }
        }

        void testCrash()
        {
            throw new Exception("Test crash");
            //Ref.sentry.debugMessage();
        }

        // new HUD.GuiTextButton(">>download crash reports", null, downloadCrashReports, false, layout);
        void mainMenu()
        {
           
            
            RichBoxContent content = new RichBoxContent();
#if DEBUG

            if (StartupSettings.CheatActive)
            {
                content.text("! debug cheats !");
            }
            content.Button("start", new RbAction(startGame), null, true);
            //content.Button("map editor", new RbAction(op), null, true);
            content.Button("map editor icon", new RbAction(mapIconEditor), null, true);
            content.Button("map editor detail", new RbAction(startBattleLab), null, true);

            content.Button("battle lab", new RbAction(startBattleLab), null, true);
            content.Button("trial", new RbAction(startTrial), null, true);
            content.Button("crash reports", new RbAction(Ref.steam.downloadCrashReports), null, true);
            if (Ref.steam.isInitialized)
            {
                content.Button("wish", new RbAction(() =>
                    {
                        Steamworks.SteamFriends.ActivateGameOverlayToStore(
                            new Steamworks.AppId_t(3585100),
                            Steamworks.EOverlayToStoreFlag.k_EOverlayToStoreFlag_None);
                    }
                ), null, true);
            }

            content.Button("crash", new RbAction(testCrash), null, true);

            content.Button("Character creator", new RbAction(characterCreator), null, true);
            content.Button("Shader lab", new RbAction(shaderLab), null, true);
            content.Button("Dev setup", new RbAction(()=> {
                DssRef.storage.runTutorial = false;
                DssRef.storage.speed5x = true;
                Screen.WindowScalePerc = 90;
                Screen.PcDisplayMode = WindowDisplayMode.Windowed;
                Ref.gamesett.masterVolProperty(null, true, 0.1f);
                Ref.gamesett.lockMouseToWindow = false;
               Screen.ApplyScreenSettings();

                Ref.gamesett.graphicsHasChanged = true;
                Ref.gamesett.settingsHasChanged = true;

            }), null, true);
            //content.Button("Achive", new RbAction(() =>
            //{
            //    DssRef.achieve.UnlockAchievement(AchievementIndex.rear_flanking);
            //}), null, true);
#endif

#if DEMO
            //{
            //    content.newLine();

            //    var moreArrow = new RbImage(moreOptArrow, MoreArrowScale);
            //    moreArrow.color = HudLib.MenuMoreOptionsArrowCol;

            //    var btn = new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
            //        new RbBeginTitle(),
            //        new RbImage(SpriteName.WarsHudIconTutorial),
            //        new RbTab(ButtonTextTabbing),
            //        new RbText(DssRef.lang.Lobby_Tutorial),
            //        new RbTab(MoreArrowTabbing),
            //        moreArrow,
            //    },
            //    new RbAction1Arg<bool>(beginDemoTutorial,  true), null);
            //    btn.fillWidth = true;
            //    content.Add(btn);
            //}


            {
                content.newLine();

                var moreArrow = new RbImage(moreOptArrow, MoreArrowScale);
                moreArrow.color = HudLib.MenuMoreOptionsArrowCol;

                var btn = new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                    new RbBeginTitle(),
                    new RbImage(SpriteName.WarsHudIconStart),
                    new RbTab(ButtonTextTabbing),
                    new RbText(DssRef.lang.LobbyDemoMode_Demo),
                    new RbTab(MoreArrowTabbing),
                    moreArrow,
                },
                new RbAction2Arg<string, StackOption>(openUnderMenu, UnderMenu_DemoModes, StackOption.ClearStack),
                //new RbAction(beginDemo), 
                new RbTooltip_Text(string.Format(DssRef.lang.Demo_Description, 90)));
                btn.fillWidth = true;
                content.Add(btn);
            }
            //content.newLine();
           
            //content.Add(new RbButton(new List<AbsRichBoxMember>() { new RbText(DssRef.lang.Lobby_Mode_BattleLab) },
            //                new RbAction(startBattleLab), new RbTooltip_Text(DssRef.lang.Lobby_Mode_BattleLab_Description)));

            HudLib.WishListButton(content);

            if (false)
            {
                content.newParagraph();

                var moreArrow = new RbImage(moreOptArrow, MoreArrowScale);
                moreArrow.color = HudLib.MenuMoreOptionsArrowCol;

                var btn = new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember> {
                    new RbBeginTitle(),
                    new RbImage(SpriteName.WarsHudIconStart),
                    new RbTab(ButtonTextTabbing),
                    new RbText(DssRef.lang.BattleTrials_Title),
                    new RbTab(MoreArrowTabbing),
                    moreArrow,
                },
                new RbAction(beginTrialDemo), new RbTooltip_Text(DssRef.lang.BattleTrials_Description));
                btn.fillWidth = true;
                content.Add(btn);
            }
            //{
            //    content.newParagraph();

            //    var moreArrow = new RbImage(moreOptArrow, MoreArrowScale);
            //    moreArrow.color = HudLib.MenuMoreOptionsArrowCol;

            //    var btn = new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember> {
            //        new RbBeginTitle(),
            //        new RbImage(SpriteName.WarsHudIconTutorial),
            //        new RbTab(ButtonTextTabbing),
            //        new RbText(DssRef.lang.LobbyDemoMode_LongTutorial),
            //        new RbTab(MoreArrowTabbing),
            //        moreArrow,
            //    },
            //    new RbAction1Arg<bool>(beginDemoTutorial, false), null);
            //    btn.fillWidth = true;
            //    content.Add(btn);
            //}
#else
            var saves = DssRef.storage.meta.listSaves(false,out _);
            if (arraylib.HasMembers(saves))
            {
                content.newLine();

                var btn = new ArtButton(RbButtonStyle.SuperPrimary, new List<AbsRichBoxMember> {
                    new RbBeginTitle(),
                    new RbImage(SpriteName.WarsHudIconOpen),
                    new RbTab(ButtonTextTabbing),
                    new RbText(DssRef.lang.GameMenu_ContinueFromSave, HudLib.Color_SuperPrimary/*, new Color(165, 144, 82)*/),
                    //new RbTab(MoreArrowTabbing),
                },
                new RbAction1Arg<SaveStateMeta>(continueFromSave, saves[0]), new RbTooltip(saves[0].toolTip));
                btn.fillWidth = true;
                content.Add(btn);
            }
            {
                content.newLine();

                //var moreArrow = new RbImage(moreOptArrow, MoreArrowScale);
                //moreArrow.color = HudLib.MenuMoreOptionsArrowCol;

                var btn = new ArtButton(arraylib.HasMembers(saves)  ? RbButtonStyle.Secondary: RbButtonStyle.SuperPrimary,
                    HudLib.AddMoreArrowToButton(
                    new List<AbsRichBoxMember> { 
                    new RbBeginTitle(), 
                    new RbImage(SpriteName.WarsHudIconAdd), 
                    new RbTab(ButtonTextTabbing), 
                    new RbText(DssRef.lang.Settings_NewGame, arraylib.HasMembers(saves) ? null : HudLib.Color_SuperPrimary),
                    //new RbTab(MoreArrowTabbing),
                    //moreArrow,
                }),
                new RbAction2Arg<string, StackOption>(openUnderMenu, UnderMenu_NewGame, StackOption.ClearStack), null);
                btn.fillWidth = true;
                content.Add(btn);
            }
            {
                content.newLine();

                var btn = new ArtButton(RbButtonStyle.Secondary, HudLib.AddMoreArrowToButton(new List<AbsRichBoxMember> {
                    new RbImage(SpriteName.WarsHudIconOpen), new RbTab(ButtonTextTabbing), new RbText(DssRef.lang.GameMenu_LoadState),                   
                }), new RbAction2Arg<string, StackOption>(openUnderMenu, UnderMenu_ListSaves, StackOption.ClearStack), null);
                btn.fillWidth = true;
                content.Add(btn);
            }

            if (DssRef.DlcSupporter.owned)
            {
                content.newParagraph();
                content.text("Supporter bonus: Advisor sound", HudLib.TitleColor_Label);
                DropDownBuilder advisorDropdown = new DropDownBuilder("advisor_sound");
                {
                    for (int i = 0; i < (int)AdvisorSoundType.NUM; i++)
                    {
                        AdvisorSoundType type = (AdvisorSoundType)i;
                        bool isSelected = DssRef.storage.advisorSoundType == (AdvisorSoundType)type;
                        advisorDropdown.AddOption(type.ToString(), isSelected, false, new RbAction1Arg<AdvisorSoundType>((AdvisorSoundType selected) =>
                        {
                            DssRef.storage.advisorSoundType = selected;
                            SoundLib.LoadAdvisorSounds(true);
                            topMenu.CloseDropDown();
                        }, type), null);

                    }
                }
                advisorDropdown.Build(content, SpriteName.NO_IMAGE, "Sound", topMenu);

            }

#endif
            content.newParagraph();
            {
                var btn = new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbImage(SpriteName.WarsHudIconSettings) },
                     new RbAction2Arg<string, StackOption>(openUnderMenu, UnderMenu_Options, StackOption.ClearStack), new RbTooltip_Text(DssRef.lang.Lobby_Category_Options));
                content.Add(btn);
            }
            {
                var btn = new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbImage(SpriteName.WarsHudIconNetworkSettings) },
                     new RbAction2Arg<string, StackOption>(openUnderMenu, NetworkSettingsMenu.MultiplayerSettings, StackOption.ClearStack), new RbTooltip_Text(DssRef.lang.Lobby_Category_MultiplayerSettings));
                content.Add(btn);
            }
            {
                var btn = new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbImage(SpriteName.WarsHudIconEditor) }, 
                    new RbAction2Arg<string, StackOption>(openUnderMenu, UnderMenu_ListEditors, StackOption.ClearStack), new RbTooltip_Text(DssRef.lang.Lobby_Category_Editor));
                content.Add(btn);
            }
            {
                var btn = new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbImage(SpriteName.WarsHudIconExtraModes) },
                    new RbAction2Arg<string, StackOption>(openUnderMenu, UnderMenu_ListExtra , StackOption.ClearStack), new RbTooltip_Text(DssRef.lang.Lobby_Category_ExtraModes));
                content.Add(btn);
            }

            //EXIT
            content.Add(new RbNewLine_AtHeight(topMenu.richboxArea.Height - topMenu.richBox.lineSpacing * 2f));
            {
                content.newParagraph();
                var btn = new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember> { new RbImage(SpriteName.WarsHudIconExit, 0.7f), new RbTab(ButtonTextTabbing), new RbText(DssRef.lang.Lobby_ExitGame) }, new RbAction(exitGame, RbSoundType.Back), null);
                //btn.fillWidth = true;
                content.Add(btn);
            }

            topMenu.Refresh(content);
        }

        void demoModesPage()
        {
            RichBoxContent content = new RichBoxContent();

            content.h1(SpriteName.WarsUnitLevelLegend, DssRef.lang.Settings_AdvancedControls, HudLib.TitleColor_Head);
            content.space();
            HudLib.InfoButton(content, new RbTooltip(tooltip, false));
            //content.text(DssRef.lang.Settings_AdvancedControls_Description, HudLib.InfoYellow_Light);
            modeButtons(false);

            content.Add(new RbSeperationLine());

            content.h1(SpriteName.WarsHudCasualMode, DssRef.lang.Settings_CasualControls, HudLib.TitleColor_Head);
            content.space();
            HudLib.InfoButton(content, new RbTooltip(tooltip, true));
            //content.text(DssRef.lang.Settings_CasualControls_Description, HudLib.InfoYellow_Light);
            modeButtons(true);

            void modeButtons(bool casual)
            {
                if (!casual)
                {
                    content.newLine();

                    //var moreArrow = new RbImage(moreOptArrow, MoreArrowScale);
                    //moreArrow.color = HudLib.MenuMoreOptionsArrowCol;

                    var btn = new ArtButton(RbButtonStyle.Primary, HudLib.AddMoreArrowToButton(new List<AbsRichBoxMember> {
                            new RbBeginTitle(),
                            new RbImage(SpriteName.WarsHudIconTutorial),
                            new RbTab(ButtonTextTabbing),
                            new RbText(DssRef.lang.Lobby_Tutorial),
                            //new RbTab(MoreArrowTabbing),
                            //moreArrow,
                        }),
                    new RbAction2Arg<bool, bool>(beginDemoLink, casual, true), null);
                    btn.fillWidth = true;
                    content.Add(btn);
                }


                {
                    content.newLine();

                    //var moreArrow = new RbImage(moreOptArrow, MoreArrowScale);
                    //moreArrow.color = HudLib.MenuMoreOptionsArrowCol;

                    var btn = new ArtButton(RbButtonStyle.Primary, HudLib.AddMoreArrowToButton(new List<AbsRichBoxMember> {
                            new RbBeginTitle(),
                            new RbImage(SpriteName.WarsHudIconStart),
                            new RbTab(ButtonTextTabbing),
                            new RbText(DssRef.lang.LobbyDemoMode_Demo),
                            //new RbTab(MoreArrowTabbing),
                            //moreArrow,
                        }),
                    new RbAction2Arg<bool, bool>(beginDemoLink, casual, false),
                    //new RbAction(beginDemo), 
                    new RbTooltip_Text(string.Format(DssRef.lang.Demo_Description, 90)));
                    btn.fillWidth = true;
                    content.Add(btn);
                }
                
            }

            underMenu.Refresh(content);
        
        
            void tooltip(RichBoxContent content, object tag)
            {
                bool casual = (bool)tag;

                content.text(casual? DssRef.lang.Settings_CasualControls_Description: DssRef.lang.Settings_AdvancedControls_Description, HudLib.InfoYellow_Light);
            }
        }


        void openPlayerSetupForMode(StartGameMode mode)
        {
            this.startGameMode = mode;
            openUnderMenu(UnderMenu_PlayerSetup, StackOption.Stack);
        }

        void beginDemoLink(bool casual, bool tutorial)
        {
            //DssRef.storage.runTutorial_1short_2normal = 2;//bShort ? 1 : 2;
            //openUnderMenu(UnderMenu_PlayerSetup, StackOption.Stack);

            if (!casual)
            {
                DssRef.storage.runTutorial = tutorial;
                if (tutorial)
                {
                    
                }
                else
                {
                    SaveStateMeta meta = new SaveStateMeta();
                    meta.playmap = "demomap5";

                    loadGame = meta;
                }
            }
            else
            {
                //Casual
                DssRef.storage.runTutorial = true;
            }

            //DssRef.storage.runTutorial_1short_2normal = (casual || tutorial)? 2 : 0;
            DssRef.storage.profileStorage.SetCasualToAll(casual);

            openPlayerSetupForMode( tutorial? StartGameMode.Tutorial : StartGameMode.Play);
        }

        void beginDemo()
        {
            DssRef.storage.runTutorial = false;

            SaveStateMeta meta = new SaveStateMeta();
            meta.playmap = "demomap5";

            loadGame = meta;
            //openUnderMenu(UnderMenu_PlayerSetup, StackOption.Stack);
            openPlayerSetupForMode(StartGameMode.Play);
        }
        void beginTrialDemo()
        {
            //DssRef.storage.runTutorial_1short_2normal = 0;

            //SaveStateMeta meta = new SaveStateMeta();
            //meta.playmap = "demomap2";

            //loadGame = meta;
            //openUnderMenu(UnderMenu_PlayerSetup, StackOption.Stack);
            openPlayerSetupForMode(StartGameMode.BattleTrials);
        }
        //void openMapEditor()
        //{
        //    mapBackgroundLoading?.Abort();
        //    new MapEditor_GeneratorScene();
        //}

        void startBattleLab()
        {
            //mapBackgroundLoading?.Abort();
            new StartDetailEditor(mapBackgroundLoading);
        }
        void startTrial()
        {
            mapBackgroundLoading?.Abort();
            new StartBattleLab();
        }
        

        void loadMod()
        {
            string dir = "Modding" + DataStream.FilePath.Dir + "ModConst.txt";

            Data.Constants.ModLoader loader = new Data.Constants.ModLoader(dir);
        }

        public void credits()
        {
            GuiLayout layout = new GuiLayout("Credits", menuSystem.menu);
            layout.scrollOnly = true;
            {
                //var oldFormat = menu.style.textFormat;
                //menu.style.textFormat.Font = LoadedFont.Console;
                //menu.style.textFormat.size *= 1.6f;

                new GuiLabel("DSS war party", layout);

                new GuiLabel("Art, Design & Programming:" + Environment.NewLine +
                    "Fabian \"Viking\" Jakobsson", layout);

                new GuiLabel("Music:" + Environment.NewLine +
                    "Diva Production Music / Melody Loops" + Environment.NewLine +
                    "EdRecords / Melody Loops" + Environment.NewLine +
                    "Jon Wright / Melody Loops" + Environment.NewLine +
                    "Erick McNereney / Melody Loops" + Environment.NewLine +
                    "Soundroll / Melody Loops", layout);

                new GuiLabel("Main playtesters:" + Environment.NewLine +
                    "Pontus Bengtsson" + Environment.NewLine +
                    "Craig \"Total Miner\" Martin" + Environment.NewLine +
                    "Rocky Johnsson" + Environment.NewLine +
                    "blumpo" + Environment.NewLine +
                    "Staticwombat"
                    , layout);

                //new GuiLabel("Winner of the Creative Coast \"Game Concept Challenge\" 2018 Award", layout);

                new GuiSectionSeparator(layout);

                new GuiLabel("vikingfabian games", layout);
            }
            layout.End();
        }
        //void settingsGui(GuiLayout layout)
        //{

        void keyMappingMenu()
        {
            GuiLayout layout = new GuiLayout(DssRef.lang.Settings_ButtonMapping, menuSystem.menu);
            {
                new GuiTextButton(HudLib.InputName(InputSourceType.Keyboard), null, new GuiAction1Arg<bool>(keyMappingMenu_InputSource, true), true, layout);
                //new GuiTextButton(HudLib.InputName(InputSourceType.XController), null, new GuiAction1Arg<bool>(keyMappingMenu_InputSource, false), true, layout);
            }
            layout.End();
        }

        void keyMappingMenu_InputSource(bool keyboard)
        {
            //GuiLayout layout = new GuiLayout(HudLib.InputName(keyboard ? InputSourceType.Keyboard : InputSourceType.XController), menuSystem.menu);
            //{
            //    var map = keyboard ? Ref.gamesett.keyboardMap : Ref.gamesett.controllerMap;
            //    var list = map.listInputs(keyboard);
            //    foreach (var input in list)
            //    {
            //        IButtonMap button = null;
            //        map.getset(input, ref button, false);
            //        List<AbsRichBoxMember> buttonContent = new List<AbsRichBoxMember>(6)
            //        {
            //            new RbText(map.Name(input) + ": "),
            //        };
            //        RichBoxContent.ButtonMap(button, buttonContent);
            //        new GuiRichButton(HudLib.RbOnGuiSettings, buttonContent, null,
            //            new GuiAction2Arg<bool, InputActionType>(listMapOptions, keyboard, input),
            //            true, layout);
            //    }
            //}
            //layout.End();
        }

        //void listMapOptions(bool keyboard, InputActionType input)
        //{
        //    var map = keyboard ? Ref.gamesett.keyboardMap : Ref.gamesett.controllerMap;
        //    GuiLayout layout = new GuiLayout(map.Name(input), menuSystem.menu);
        //    {
        //        if (keyboard)
        //        {
        //            foreach (var key in availableKeyboardKeys)
        //            {
        //                var icon = Input.KeyboardButtonMap.GetKeyTile(key);
        //                if (icon != SpriteName.KeyUnknown)
        //                {
        //                    new GuiImageButton(icon, null,
        //                        new GuiAction1Arg<Keys>(listMapOptions_keyboardlink, key),
        //                        false, layout);
        //                }
        //            }
        //        }
        //    }
        //    layout.End();

        //    inKeyMapsMenu = true;
        //    mappingFor = input;
        //    layout.OnDelete += closingOptionsMenuEvent;

        //}

        //void closedKeymapsMenu()
        //{
        //    inKeyMapsMenu = false;
        //}

        void listMapOptions_keyboardlink(Keys key)
        {
            IButtonMap buttonMap = new KeyboardButtonMap(key);
            Ref.gamesett.keyboardMap.getset(mappingFor, ref buttonMap, true);

            menuSystem.menu.PopLayout();
            menuSystem.menu.PopLayout();
            keyMappingMenu_InputSource(true);

        }
        void listMapOptions_controllerlink(InputActionType input, IButtonMap buttonmap)
        {

        }

        void selectLanguageMenu()
        {
            //menuSystem.menu.blockMenuReturn = Ref.gamesett.language == LanguageType.NONE;

            RichBoxContent content = new RichBoxContent();

            Presentation.Translation translate = new Presentation.Translation();
            var options = translate.available();
            //GuiLayout layout = new GuiLayout(string.Empty, menuSystem.menu);
            //{
                foreach (var option in options)
                {
                    content.newLine();
                    var btn =new RbButton(new List<AbsRichBoxMember> { new RbImage(translate.sprite(option)) },
                        new RbAction1Arg<LanguageType>(selectLanguegeLink, option));
                btn.overrideBgColor = ColorExt.VeryDarkGray;
                content.Add(btn);
                //new GuiImageButton(translate.sprite(option), null, new GuiAction1Arg<LanguageType>(selectLanguegeLink, option), false, layout);
            }
            //}
            //layout.End();

            underMenu.Refresh(content);
        }

        void selectLanguegeLink(LanguageType language)
        {
            //menuSystem.menu.blockMenuReturn = false;

            if (language != Ref.gamesett.language)
            {
                Ref.gamesett.language = language;
                new ChangeLanguageRefresh();
            }
            else
            {
                underMenu.menuBack();
                //menuSystem.menu.PopLayout();
            }
        }

        
        void gameModeClick(GameModeMainType mode)
        {
            var prev = DssRef.difficulty.setting_gameMode;
            DssRef.difficulty.setting_gameMode = mode;
            DssRef.storage.Save(null);
            underMenu.CloseDropDown();

            bool mapChange = (prev == GameModeMainType.QuickMatch) != (mode == GameModeMainType.QuickMatch);
            if (mapChange)
            {
                restartBackgroundLoading();
            }
            //mainMenu();
            //newGameSettings();
        }

        void newGameSettings()
        {

            RichBoxContent content = new RichBoxContent();
            {
                content.newLine();

                //var moreArrow = new RbImage(moreOptArrow, MoreArrowScale);
                //moreArrow.color = HudLib.MenuMoreOptionsArrowCol;

                var btn = new ArtButton(RbButtonStyle.SuperPrimary, HudLib.AddMoreArrowToButton(new List<AbsRichBoxMember> {
                                    new RbBeginTitle(),
                                    new RbImage(SpriteName.WarsHudIconAdd),
                                    new RbSpace(),
                                    new RbText(string.Format(DssRef.lang.Language_CatergoryDashUndercategory, DssRef.lang.Settings_NewGame, DssRef.lang.Hud_Next), 
                                        HudLib.Color_SuperPrimary),
                                    //new RbTab(MoreArrowTabbing),
                                    //moreArrow,
                                }),
                    new RbAction1Arg<StartGameMode>(openPlayerSetupForMode, StartGameMode.Play), null);

                btn.fillWidth = true;
                content.Add(btn);
            }

            content.newParagraph();
            content.h1(DssRef.lang.Lobby_GameSetup, HudLib.TitleColor_Head);

            GameStorage defaultOptions = new GameStorage(false);

            //var loadingMeta = mapBackgroundLoading.WorldData()?.metaData;
            WorldData customWorld = mapBackgroundLoading?.WorldData();//mapBackgroundLoading?.dataGenerate?.world;

            bool continueCustomMap = customWorld !=null && customWorld.metaData.customEditorMap;
            if (continueCustomMap)
            {
                content.newLine();
                content.Add(new RbText(DssRef.lang.MapType_CustomMap));
                content.space();
                content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbText(Ref.langOpt.Hud_Cancel) },
                    new RbAction(cancelCustomMap), new RbTooltip_Text(DssRef.lang.MapType_CustomMap)));
            }
            else
            {
                DropDownBuilder mapSzOptions = new DropDownBuilder("mapSz");
                {
                    for (MapSizeCategory sz = 0; sz < MapSizeCategory.Epic; ++sz)
                    {
                        var dropOpt = mapSzOptions.AddOption(new MapScale(sz).SizeString(), DssRef.storage.ruleset.mapSize.sizeCategory == sz, defaultOptions.ruleset.mapSize.sizeCategory == sz,
                             new RbAction1Arg<MapSizeCategory>(setMapSize, sz), null);
                        switch (sz)
                        {
                            case 0:
                                dropOpt.iconAfter = SpriteName.MenuIconPerformanceCold;
                                break;
                            case MapSizeCategory.Epic - 1:
                                dropOpt.iconAfter = SpriteName.MenuIconPerformanceHot;
                                break;
                        }
                    }
                    mapSzOptions.Build(content, SpriteName.NO_IMAGE, DssRef.lang.Lobby_MapSizeTitle, underMenu);
                    if (DssRef.storage.ruleset.mapSize.sizeCategory == MapSizeCategory.Tiny)
                    {
                        difficultyLabel(Difficulty.TinyMapSize_DifficultyAdd);
                    }
                }
            }

            content.newLine();
            content.Add(new RbText( string.Format(DssRef.lang.Settings_TotalDifficulty, DssRef.difficulty.TotalDifficulty()), HudLib.InfoYellow_Light));

            Difficulty.OptionsRb(content, underMenu, difficultyOptionsLink);
             

            DropDownBuilder modeOptions = new DropDownBuilder("mode");
            {
                foreach (var mode in GameRuleset.AvailableModes)
                {
                   LangLib.GameModeText(mode, out string caption, out string desc);
                    modeOptions.AddOption(caption, mode == DssRef.difficulty.setting_gameMode, mode == Difficulty.DefaultMode,
                        new RbAction1Arg<GameModeMainType>(gameModeClick, mode), new RbTooltip_Text(desc));
                }
                modeOptions.Build(content, SpriteName.NO_IMAGE, DssRef.lang.Settings_GameMode, underMenu);

                difficultyLabel(DssRef.difficulty.gameModeDifficulty(DssRef.difficulty.PercDifficulty));
            }

            switch (DssRef.difficulty.setting_gameMode)
            { 
                case GameModeMainType.QuickBoss:
                    DropDownBuilder timeOptions = new DropDownBuilder("bosstime");
                    for (int i = 0; i < GameRuleset.QuickBossOptions_Time_Difficulty.Length; ++i)
                    {
                        timeOptions.AddOption(GameRuleset.QuickBossOptions_Time_Difficulty[i].Value1.ToString(), i == DssRef.storage.ruleset.QuickBossTimeOption,
                            i == 1, new RbAction1Arg<int>((int option) =>
                            {
                                DssRef.storage.ruleset.QuickBossTimeOption = option;
                                underMenu.CloseDropDown();
                            }, i), null);
                    }
                    timeOptions.Build(content, SpriteName.cmdIconTimeOut, DssRef.lang.QuickBoss_TimeOption, underMenu);
                    break;

                case GameModeMainType.QuickMatch:
                    content.newLine();
                    content.Add(new RbImage(SpriteName.WarsHudIconPlayerCount));
                    content.space();
                    content.Add(new RbText(DssRef.lang.Lobby_PlayerCount, HudLib.TitleColor_Label));
                    content.space();
                    content.Add(new RbDragButton(new DragButtonSettings(2, 8, 1), quickPlayerCountProperty));

                    content.newLine();
                    content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbText(DssRef.lang.Lobby_TwoTeams) }, bQuickTwoTeamProperty));

                    break;
            }
            
            DropDownBuilder factionSizeOptions = new DropDownBuilder("faction sz");
            {
                for (FactionStartSize sz = 0; sz < FactionStartSize.NUM; sz++)
                {
                    factionSizeOptions.AddOption(LangLib.FactionStartSizeName(sz), DssRef.storage.ruleset.factionStartSize == sz, FactionStartSize.Full == sz,
                        new RbAction1Arg<FactionStartSize>((FactionStartSize size) =>
                        {
                            if (DssRef.storage.ruleset.factionStartSize != size)
                            {
                                if (size == FactionStartSize.Settler)
                                {
                                    DssRef.storage.runTutorial = false;
                                }
                                DssRef.storage.ruleset.factionStartSize = size;
                                DssRef.storage.Save(null);
                                underMenu.CloseDropDown();

                                restartBackgroundLoading();
                            }
                        }, sz), null);
                }

                factionSizeOptions.Build(content, SpriteName.NO_IMAGE, DssRef.lang.FactionStartSize, underMenu);
            }

            content.newParagraph();
            //content.h2(DssRef.lang.Settings_AdvancedGameSettings, HudLib.TitleColor_Head2);

            if (Difficulty.ModeSupportsTutorial(DssRef.difficulty.setting_gameMode, DssRef.storage.ruleset.factionStartSize))//DssRef.difficulty.setting_gameMode != GameModeMainType.Spectator)
            {
                content.newLine();
                content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbText(DssRef.lang.Tutorial_MenuOption) }, tutorialProperty));
            }

            content.newParagraph();
            content.h2(DssRef.todoLang.Modules_Label, HudLib.TitleColor_Head2);

            ModuleButton(SpriteName.birdCannonBallSmoke1, DssRef.todoLang.Module_FogOfWar, SpriteName.birdCannonBallSmoke1,
                fogOfWarProperty, Difficulty.ModulePerc_FogOfWar);
            
            ModuleButton(SpriteName.WarsResource_Water, DssRef.todoLang.Module_FoodUpkeep, SpriteName.WarsResource_FoodEmpty,
              foodAndWaterProperty, Difficulty.ModulePerc_FoodUpkeep);
            
            ModuleButton(SpriteName.rtsUpkeep, DssRef.todoLang.Module_LossOfUnits, SpriteName.unitEmoteAngry,
               deptAndDesertersProperty, Difficulty.ModulePerc_LossOfUnits);
            
            ModuleButton(SpriteName.WarsBuild_Bank, DssRef.todoLang.Module_LocalGold, SpriteName.WarsBuild_GoldDeliver,
               physicalGoldProperty, Difficulty.ModulePerc_LocalGold);
            
            ModuleButton(SpriteName.cmdIconTimeOut, DssRef.todoLang.Module_NoPause, SpriteName.cmdIconTimeOut,
               noPauseProperty, Difficulty.ModulePerc_NoPause);
            
            void ModuleButton(SpriteName icon1, string title, SpriteName icon2, BoolGetSet_Tag property, int difficulty)
            {
                content.newLine();
                content.Add(new ArtButton(RbButtonStyle.Module, new List<AbsRichBoxMember> {

                    new RbImage(property(null, false, false)?  SpriteName.WarsHudModuleCheckYes : SpriteName.WarsHudModuleCheckNo),
                    new RbSpace(),
                     new RbImage(icon1),
                     new RbSpace(0.5f),
                    new RbText(title, ColorExt.MultiplyRGB( Color.BlueViolet, 0.3f), LoadedFont.Bold),
                    new RbSpace(0.5f),
                    new RbImage(icon2),
                    new RbNewLine(),

                    new RbSpace(5),
                    new RbImage(SpriteName.DoomSkull),
                    new RbSpace(0.5f),
                     new RbText(string.Format(DssRef.todoLang.Language_AddXDifficultyPercentage, difficulty), HudLib.NotAvailableColor_Dark_Grayed),
                }, 
                new RbAction1Arg<BoolGetSet_Tag>((BoolGetSet_Tag property) =>
                {
                    bool value = !property.Invoke(null, false, false);
                    property.Invoke(null, true, value);
                }, property)));
            }

            

            //if (!continueCustomMap)
            //{
            //    if (DssRef.storage.generateNewMaps)
            //    {
            //        content.newLine();
            //        content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbText(DssRef.lang.Map_CustomSeed) }, bCustomSeedProperty, null));
            //        if (DssRef.storage.mapSettings.customSeed)
            //        {
            //            RbDragButton.RbDragButtonGroup(content, new List<float> { 1f }, new DragButtonSettings(ushort.MinValue, ushort.MaxValue, 1),
            //                SeedProperty, false);
            //        }
            //    }
            //}
            
            //content.newLine();
            //content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbText(DssRef.lang.Settings_AllowPause) }, allowPauseProperty));
            //content.newLine();
            //content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbText(DssRef.lang.Settings_CentralGold) }, physicalGoldProperty,
            //    new RbTooltip_Text(DssRef.lang.Settings_CentralGold_Description)));


            if (DssRef.storage.metaProgression.unlockedDangerousSettings || DssRef.difficulty.setting_gameMode == GameModeMainType.QuickMatch)
            {
                content.newLine();
                content.Add(new RbImage(SpriteName.WarsTechnology_Unlocked));
                content.space();
                content.Add(new RbText(DssRef.lang.Settings_TechMultiplier, HudLib.TitleColor_Label));
                content.space();
                content.Add(new RbDragButton(new DragButtonSettings(GameRuleset.TechMultiBound, 1), DssRef.storage.ruleset.TechMultiProperty));

            }

            if (DssRef.storage.metaProgression.unlockedDangerousSettings)
            {
                content.newLine();
                content.Add(new RbImage(SpriteName.WarsResource_Food));
                content.space();
                content.Add(new RbText(DssRef.lang.Settings_FoodMultiplier, HudLib.TitleColor_Label));
                content.space();
                content.Add(new RbDragButton(new DragButtonSettings(GameRuleset.FoodMultiBound, 0.1f), FoodMultiProperty, true, new RbTooltip_Text(DssRef.lang.Settings_FoodMultiplier_Description)));

                content.newLine();
                content.Add(new RbImage(SpriteName.WarsResource_WaterAdd));
                content.space();
                content.Add(new RbText(DssRef.lang.Settings_WaterMultiplier, HudLib.TitleColor_Label));
                content.space();
                content.Add(new RbDragButton(new DragButtonSettings(GameRuleset.WaterMultiBound, 0.1f), WaterMultiProperty, true, new RbTooltip_Text(DssRef.lang.Settings_WaterMultiplier_Description)));


                content.newLine();
                content.Add(new RbImage(SpriteName.WarsWorkerAdd));
                content.space();
                content.Add(new RbText(DssRef.lang.Settings_ChildMultiplier, HudLib.TitleColor_Label));
                content.space();
                content.Add(new RbDragButton(new DragButtonSettings(GameRuleset.ChildMultiBound, 0.1f), ChildMultiProperty, true, new RbTooltip_Text(DssRef.lang.Settings_ChildMultiplier_Description)));

                content.newLine();
                content.Add(new RbImage(SpriteName.WarsHammer));
                content.space();
                content.Add(new RbText(DssRef.lang.Settings_CraftMultiplier, HudLib.TitleColor_Label));
                content.space();
                content.Add(new RbDragButton(new DragButtonSettings(GameRuleset.CraftMultiBound, 0.1f), CraftMultiProperty, true, new RbTooltip_Text(DssRef.lang.Settings_CraftMultiplier_Description)));
            }

            content.newParagraph();
            content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { 
                new RbImage(SpriteName.WarsHudIconReset),
                new RbSpace(0.5f),
                new RbText(DssRef.lang.Settings_ResetToDefault) }, new RbAction(resetToDefault)));

            underMenu.Refresh(content);

            bool tutorialProperty(object tag, bool set, bool value)
            {
                if (set)
                {
                    DssRef.storage.runTutorial = value;
                    if (value && DssRef.storage.ruleset.factionStartSize == FactionStartSize.Settler)
                    {
                        DssRef.storage.ruleset.factionStartSize = FactionStartSize.OneCity;
                        restartBackgroundLoading();
                    }

                    DssRef.storage.Save(null);
                }
                return DssRef.storage.runTutorial;
            }

            //bool generateNewMapsProperty(int index, bool set, bool value)
            //{
            //    if (set && DssRef.storage.generateNewMaps != value)
            //    {
            //        DssRef.storage.generateNewMaps = value;
            //        DssRef.storage.Save(null);
            //        restartBackgroundLoading();
            //    }
            //    return DssRef.storage.generateNewMaps;
            //}

            //bool bCustomSeedProperty(object tag, bool set, bool value)
            //{
            //    if (set)
            //    {
            //        DssRef.storage.mapSettings.customSeed = value;

            //        restartBackgroundLoading();
            //        DssRef.storage.Save(null);
            //    }
            //    return DssRef.storage.mapSettings.customSeed;
            //}

            //int SeedProperty(object tag, bool set, int value)
            //{

            //    if (set)
            //    {
            //        DssRef.storage.mapSettings.seed = (ushort)value;

            //        restartBackgroundLoading();
            //        DssRef.storage.Save(null);
            //    }
            //    return DssRef.storage.mapSettings.seed;
            //}

            int quickPlayerCountProperty(object tag, bool set, int value)
            {
                if (set)
                {
                    DssRef.difficulty.setting_QuickMatch_PlayerCount = value;
                    restartBackgroundLoading();
                    DssRef.storage.Save(null);
                }
                return DssRef.difficulty.setting_QuickMatch_PlayerCount;
            }

            bool bQuickTwoTeamProperty(object tag, bool set, bool value)
            {
                if (set)
                {
                    DssRef.difficulty.setting_QuickMatch_TwoTeams = value;
                    DssRef.storage.Save(null);
                }
                return DssRef.difficulty.setting_QuickMatch_TwoTeams;
            }

            void difficultyLabel(int add)
            {
                if (add != 0)
                {
                    content.Add(new RbText(TextLib.PercentAddTextInt(add), HudLib.NotAvailableColor_Dark));
                }
            }
        }
               
      

        private void playerSetupToMenu(RichBoxContent content)
        {
            var available = availableInput();

            content.h1(DssRef.lang.Lobby_PlayerSetup, HudLib.TitleColor_Head);

            if (DssRef.storage.playerCount > 1)
            {
                DropDownBuilder splitOptions = new DropDownBuilder("split type");
                {
                    for (Engine.SplitScreenOptions opt = 0; opt < SplitScreenOptions.NUM; opt++)
                    {
                        string caption = null;
                        switch (opt)
                        {
                            case SplitScreenOptions.HorizontalFirst:
                                caption = Ref.langOpt.SplitScreen_HorizontalFirst;
                                break;
                            case SplitScreenOptions.VerticalFirst:
                                caption = Ref.langOpt.SplitScreen_VerticalFirst;
                                break;
                            case SplitScreenOptions.HorizontalOnly:
                                caption = Ref.langOpt.SplitScreen_HorizontalOnly;
                                break;
                            case SplitScreenOptions.VerticalOnly:
                                caption = Ref.langOpt.SplitScreen_VerticalOnly;
                                break;
                        }
                        splitOptions.AddOption(caption, opt == Engine.Screen.splitScreenOptions, opt == SplitScreenOptions.HorizontalOnly,
                            new RbAction1Arg<Engine.SplitScreenOptions>((Engine.SplitScreenOptions option) =>
                            {
                                Engine.Screen.splitScreenOptions = option;
                                refreshSplitScreen();
                            }, opt), null);
                    }
                }   splitOptions.Build(content, SpriteName.MenuIconScreenResolution, Ref.langOpt.SplitScreen_Title, underMenu);

                int adjustCount = 0;
                if (Engine.Screen.splitScreenOptions <= SplitScreenOptions.HorizontalFirst)
                {
                    adjustCount = DssRef.storage.playerCount < 3 ? 1 : 2;
                }
                else
                {
                    adjustCount = DssRef.storage.playerCount - 1;
                }

                const float MaxAdjust = 1f;
                if (adjustCount >= 1)
                {
                    content.newLine();
                    content.Add(new RbText(string.Format(Ref.langOpt.SplitScreen_AdjustSplit, 1), HudLib.TitleColor_Label));
                    
                    content.space();
                    content.Add(new RbDragButton(new DragButtonSettings(-MaxAdjust, MaxAdjust, 0.1f), splitAdj1Property, true, null));

                    content.space(2);
                    content.Add(new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember> { new RbText("= 0") },
                        new RbAction(() => { splitAdj1Property(null, true, 0); })));
                }
                if (adjustCount >= 2)
                {
                    content.newLine();
                    content.Add(new RbText(string.Format(Ref.langOpt.SplitScreen_AdjustSplit, 2), HudLib.TitleColor_Label));
                    content.space();
                    content.Add(new RbDragButton(new DragButtonSettings(-MaxAdjust, MaxAdjust, 0.1f), splitAdj2Property, true, null));
                    content.space(2);
                    content.Add(new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember> { new RbText("= 0") },
                        new RbAction(() => { splitAdj2Property(null, true, 0); })));
                }
                if (adjustCount >= 3)
                {
                    content.newLine();
                    content.Add(new RbText(string.Format(Ref.langOpt.SplitScreen_AdjustSplit, 3), HudLib.TitleColor_Label));
                    content.space();
                    content.Add(new RbDragButton(new DragButtonSettings(-MaxAdjust, MaxAdjust, 0.1f), splitAdj3Property, true, null));
                    content.space(2);
                    content.Add(new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember> { new RbText("= 0") },
                        new RbAction(() => { splitAdj3Property(null, true, 0); })));
                }
            }


            for (int playerNum = 1; playerNum <= DssRef.storage.playerCount; ++playerNum)
            {                
                var playerData = DssRef.storage.localPlayers[playerNum - 1];
                if (DssRef.storage.playerCount > 1)
                {
                    content.h2(string.Format(DssRef.lang.Player_DefaultName, playerNum), HudLib.TitleColor_Name);
                }
                content.newLine();
                if (!PlatformSettings.STEAM_DEMO)
                {
                    content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { 
                        new RbImage( SpriteName.WarsHudCasualMode),
                        new RbSpace(0.5f),
                        new RbText(DssRef.lang.Settings_CasualControls) }, DssRef.storage.profileStorage.casualProperty, new RbTooltip_Text(DssRef.lang.Settings_CasualControls_Description))
                    { propertyTag = playerData.profileIndex, });
                }

                if (available.Count > 1)
                {
                    DropDownBuilder inputOptions = new DropDownBuilder($"inputOptions{playerNum}");
                    foreach (var m in available)
                    {
                        inputOptions.AddOption(m.IsXnaController ? SpriteName.birdControllerIcon : SpriteName.Keyboard, m.ToString(),
                            playerData.inputSource.Equals(m), m.HasMouse,
                            new RbAction1Arg<InputSource>((InputSource inputSource) =>
                            {
                                playerData.inputSource = inputSource;
                                DssRef.storage.checkPlayerDoublettes(0);
                                refreshSplitScreen();
                                underMenu.CloseDropDown();
                                DssRef.storage.Save(null);
                            }, m), null);
                    }
                    inputOptions.Build(content, SpriteName.NO_IMAGE, DssRef.lang.Settings_Title_Input, underMenu);

                    content.newLine();
                    content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbText(Ref.langOpt.Input_SimulateMouse) },
                        playerData.SimulateMouseProperty));
                }
                
                listAndEditProfile(content, playerNum, playerData, false);
                if (DssRef.storage.playerCount > 1)
                {
                    content.newLine();
                    content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbText(DssRef.lang.Lobby_NextScreen) },
                        new RbAction1Arg<int>(nextScreenIndex, playerNum)));
                }
            }

            if (DssRef.storage.playerCount > 1 && available.Count == 1)
            {
                content.newLine();
                content.Add(new RbImage(SpriteName.cmdWarningTriangle));
                content.space();
                content.Add(new RbText(DssRef.lang.MustTurnOffSteamInput, HudLib.InfoYellow_Light));
            }

            float splitAdj1Property(object tag, bool set, float value)
            {
                if (set)
                {
                    Screen.splitScreenDivideAdjustment1 = value;
                    refreshSplitScreen();
                }
                return Screen.splitScreenDivideAdjustment1;
            }
            float splitAdj2Property(object tag, bool set, float value)
            {
                if (set)
                {
                    Screen.splitScreenDivideAdjustment2 = value;
                    refreshSplitScreen();
                }
                return Screen.splitScreenDivideAdjustment2;
            }
            float splitAdj3Property(object tag, bool set, float value)
            {
                if (set)
                {
                    Screen.splitScreenDivideAdjustment3 = value;
                    refreshSplitScreen();
                }
                return Screen.splitScreenDivideAdjustment3;
            }
        }

        void listAndEditProfile(RichBoxContent content, int playerNum, LocalPlayerStorage playerData, bool editor)
        {
            DssRef.storage.profileStorage.refreshProfiles();

            DropDownBuilder options = new DropDownBuilder("listprofiles" + playerNum.ToString());
            {
                for (int i = 0; i < DssRef.storage.profileStorage.profiles.Count; ++i)
                {
                    options.AddSubOption(DssRef.storage.profileStorage.profiles[i].RbButton(), i == playerData.profileIndex, false, new RbAction2Arg<int, int>(selectProfileLink, playerNum, i), null);
                }
                options.menuCaption = playerData.Profile().RbButton();
                options.injectAfter = new List<AbsRichBoxMember>() {
                                    new ArtButton(editor? RbButtonStyle.Primary : RbButtonStyle.Secondary, new List<AbsRichBoxMember> {
                                        new RbImage(SpriteName.EditorToolPencil) }, new RbAction2Arg<int, int>(openProfileEditor, playerNum -1, playerData.profileIndex), new RbTooltip_Text(DssRef.lang.Lobby_PlayerProfileEdit))
                                };
                options.Build(content, SpriteName.NO_IMAGE, null, underMenu);
            }

            content.newLine();
            var flag = DssRef.storage.profileStorage.profiles[playerData.profileIndex].flag;
            content.Add(new ArtButton(RbButtonStyle.Primary, 
                HudLib.AddMoreArrowToButton(new List<AbsRichBoxMember>() {
                            new RbTexture(flag.flagDesign.CreateTexture(flag)),//new RbImage(SpriteName.VoxelEditorColorCube, 0.9f),
                            new RbSpace(),
                            new RbText(".Browse flags")}, false),
                new RbAction2Arg<LocalPlayerStorage, bool>(listAndEditFlag, playerData, false), new RbTooltip_Text(DssRef.lang.FlagEditor_Description), !PlatformSettings.STEAM_DEMO)
            { fillWidth = false });
        }
        void selectProfileLink(int playerNumber, int profile)
        {
            int ix = playerNumber - 1;
            LocalPlayerStorage playerData = DssRef.storage.localPlayers[ix];

            //TODO
            playerData.profileIndex = profile;

            DssRef.storage.checkPlayerDoublettes(ix);

            DssRef.storage.Save(null);
            refreshSplitScreen();

            underMenu.CloseDropDown();
        }
        void openProfileEditor(int playerIndex, int ProfileIx)
        {
            DssRef.storage.selectedPlayer = playerIndex;
            DssRef.storage.profileStorage.selectedIx = ProfileIx;
            openUnderMenu(UnderMenu_PlayerProfile, StackOption.Stack);
        }

        void listAndEditCharacter(RichBoxContent content, int profileIx, bool editor)
        {
            var profile = DssRef.storage.profileStorage.Selected();

            DropDownBuilder flagOptions = new DropDownBuilder("listcharacters");
            {
                for (int i = 0; i < DssRef.storage.characterStorage.profiles.Count; ++i)
                {
                    flagOptions.AddSubOption(DssRef.storage.characterStorage.profiles[i].RbButton(/*DssRef.storage.flagStorage.selectedIx,*/ true), i == profile.character.StorageIndex, false, new RbAction1Arg<int>(selectCharacterLink, i), null);
                }
                flagOptions.menuCaption = DssRef.storage.profileStorage.profiles[profileIx].character.RbButton(/*DssRef.storage.flagStorage.selectedIx,*/ true);
                flagOptions.injectAfter = new List<AbsRichBoxMember>() {
                                    new ArtButton(editor? RbButtonStyle.Primary : RbButtonStyle.Secondary,
                                     HudLib.AddLockOnDemo(new List<AbsRichBoxMember> {
                                        new RbImage(SpriteName.EditorToolPencil) }), new RbAction(characterCreator), new RbTooltip_Text(DssRef.lang.Editor_CharacterCreator + ": " + DssRef.lang.Editor_CharacterCreator_Description), !PlatformSettings.STEAM_DEMO)
                                };
                flagOptions.Build(content, SpriteName.NO_IMAGE, null, underMenu);
            }
        }

        void selectCharacterLink(int charIx)
        {
            //LocalPlayerStorage playerData = DssRef.storage.localPlayers[ix];

            //TODO
            //playerData.flagDesignIndex = profile;

            //DssRef.storage.checkPlayerDoublettes(ix);

            PlayerProfile profile = DssRef.storage.profileStorage.Selected();
            {
                profile.character = DssRef.storage.characterStorage.profiles[charIx];
                DssRef.storage.characterStorage.selectedIx = charIx;
            }
            //DssRef.storage.flagStorage.selected = profile.flag;
            DssRef.storage.profileStorage.SetSelected(profile);
            DssRef.storage.profileStorage.SaveSelected();
            //DssRef.storage.Save(null);
            refreshSplitScreen();

            underMenu.CloseDropDown();
        }
        void characterCreator()
        {
            storeMenuStack();

            //DssRef.storage.flagStorage.selectedIx = DssRef.storage.profileStorage.Selected().flag.StorageIndex;
            new StartEditor(null, false, EditorType.Character);
        }

        void shaderLab()
        {
            new StartEditor(null, false, EditorType.Shader);
        }


        bool listFlagsInEditor = true;
        void listAndEditFlag(/*RichBoxContent content,*/ LocalPlayerStorage playerData, bool editor)
        {
            DssRef.storage.selectedPlayer = playerData.index;

            listFlagsInEditor = editor;
            if (underMenu.menuStack.LastOrDefault() != UnderMenu_ListFlags)
            {
                underMenu.menuStack.Add(UnderMenu_ListFlags);
            }
            RichBoxContent content = new RichBoxContent();
            HudLib.returnButton(content, underMenu, true, null);

            content.h2(".Retail", HudLib.TitleColor_Label2);
            //content.newLine();
            //content.Add(new RichBoxScale(1.4f));
            //for (int i = 0; i < DssRef.storage.flagStorage.defaultFlagDesigns.Count; ++i)
            //{
            //    var texture = DssRef.storage.flagStorage.defaultFlagDesigns[i].flagDesign.CreateTexture(DssRef.storage.flagStorage.defaultFlagDesigns[i]);
            //    content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbTexture(texture) }, new RbAction2Arg<int, bool>(selectFlagLink, i, editor), null));
            //}
            //content.Add(new RichBoxScale());
            //content.newParagraph();
            listFlags(DssRef.storage.flagStorage.defaultFlagDesigns);

            content.h2(".User", HudLib.TitleColor_Label2);
            

            if (flagStorageList == null)
            {
                content.text(DssRef.lang.Hud_Loading, HudLib.InfoYellow_Light);
            }
            else
            {
                listFlags(flagStorageList.userFlagDesigns);                
            }
            content.newLine();
                content.Add(new ArtButton(RbButtonStyle.Primary,
                new List<AbsRichBoxMember> {
                new RbImage(SpriteName.WarsHudIconAdd),
                new RbSpace(0.5f),
                new RbImage(SpriteName.WarsHudIconEditor),
                new RbSpace(0.5f),
                new RbText("Create new") }, new RbAction2Arg<FlagAndColor, bool>(openFlagEditor, null, false)));

            if (flagStorageList != null && Ref.steam.isInitialized)
            {
                content.h2(".Workshop", HudLib.TitleColor_Label2);
                listFlags(flagStorageList.workshopFlagDesigns);

                Ref.steam.browseToHud(content, DssWorkshop.Flag_Tag);
                //content.newLine();
                //content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                //new RbImage(SpriteName.SteamIcon, 0.8f), new RbSpace(),
                //new RbText("Browse") }, new RbAction1Arg<string>(Ref.steam.OpenWorkshopFilteredByTag, DssWorkshop.Flag_Tag),
                //    new RbTooltip_Text(DssRef.lang.Steam_OpenSteamOverlay), true));
                
                content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember>{
                    new RbImage(SpriteName.WarsHudIconReset),
                    new RbSpace(0.5f),
                    new RbText("Reload")},
                    new RbAction(() =>
                    {
                        flagStorageList.Load2(this, playerData, editor);
                    })));
            }

            underMenu.Refresh(content);

            if (flagStorageList == null)
            {
                flagStorageList = new FlagStorageList();
                flagStorageList.Load2(this, playerData, editor);
            }
            //DropDownBuilder flagOptions = new DropDownBuilder("listflags");
            //{
            //    for (int i = 0; i < DssRef.storage.flagStorage.defaultFlagDesigns.Count; ++i)
            //    {
            //        flagOptions.AddSubOption(DssRef.storage.flagStorage.defaultFlagDesigns[i].RbButton(), i == DssRef.storage.flagStorage.selectedIx/*playerData.Flag().StorageIndex*/, false, new RbAction2Arg<int,bool>(selectFlagLink, i, editor), null);
            //    }
            //    flagOptions.menuCaption = (editor? DssRef.storage.flagStorage.selected : playerData.Flag()).RbButton();
            //    flagOptions.injectAfter = new List<AbsRichBoxMember>() {
            //                        new ArtButton(editor? RbButtonStyle.Primary : RbButtonStyle.Secondary, new List<AbsRichBoxMember> {
            //                            new RbImage(SpriteName.EditorToolPencil) }, new RbAction1Arg<int>(openFlagEditor, DssRef.storage.flagStorage.selectedIx/*playerData.Flag().StorageIndex*/), new RbTooltip_Text(DssRef.lang.Lobby_FlagEdit))
            //                    };
            //    flagOptions.Build(content, SpriteName.NO_IMAGE, null, underMenu);
            //}

            void listFlags(List2<FlagAndColor> flags)
            {
                if (flags.Count == 0)
                {
                    content.text(DssRef.lang.Hud_EmptyList, HudLib.InfoYellow_Light);
                }
                else
                {
                    content.newLine();
                    content.Add(new RichBoxScale(1.4f));
                    for (int i = 0; i < flags.Count; ++i)
                    {
                        var texture = flags[i].flagDesign.CreateTexture(flags[i]);
                        AbsRbAction clickAction;
                        //if (editor)
                        //{
                            clickAction = new RbAction1Arg<FlagAndColor>(selectFlagEditOptions, flags[i]);
                        //}
                        //else
                        //{
                            //clickAction = new RbAction2Arg<int, bool>(selectFlagLink, i, editor);
                        //}
                        content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbTexture(texture) }, clickAction, null));
                    }
                    content.Add(new RichBoxScale());
                }
                content.newParagraph();
            }
        }

        public void loadFlagsCallback(LocalPlayerStorage playerData, bool editor)
        {
            if (underMenu.menuStack.LastOrDefault() == UnderMenu_ListFlags)
            {
                listAndEditFlag(playerData, editor);
            }
            
        }
        void selectFlagEditOptions(FlagAndColor flag)
        {

            underMenu.menuStack.Add(UnderMenu_EditFlagsOptions);

            RichBoxContent content = new RichBoxContent();
            HudLib.returnButton(content, underMenu, true, null);


            var texture = flag.flagDesign.CreateTexture(flag);

            content.Add(new RbBeginTitle(1));
            content.Add(new RbTexture(texture));
            content.hspace();
            content.Add(new RbText("Edit options", HudLib.TitleColor_Head));
            content.text(flag.metaData.id.ToString(), HudLib.SecondaryTextColor);

            content.newParagraph();
            bool mayEdit = flag.metaData.pathArea == FilePathArea.Content;

            content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbText(DssRef.lang.Lobby_FlagSelectTitle) }, 
                new RbAction(()=>
                {
                    DssRef.storage.flagStorage.selected = flag;
                    var playerData = DssRef.storage.localPlayers[DssRef.storage.selectedPlayer];
                    DssRef.storage.profileStorage.selectedIx = playerData.profileIndex;
                    
                    PlayerProfile profile = DssRef.storage.profileStorage.Selected();
                    profile.flag = flag;
                    DssRef.storage.profileStorage.SetSelected(profile);
                    DssRef.storage.profileStorage.SaveSelected();

                    underMenu.menuBack();
                    underMenu.menuBack();
                }), null));
            content.newLine();
            content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                new RbImage(SpriteName.WarsHudIconEditor),
                new RbSpace(0.5f),
                new RbText(DssRef.lang.Lobby_FlagEdit) }, new RbAction2Arg<FlagAndColor, bool>(openFlagEditor, flag, false), null, flag.metaData.pathArea == FilePathArea.Storage));
            content.newLine();
            content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                new RbImage(SpriteName.WarsHudIconCopy),
                new RbSpace(0.5f),
                new RbImage(SpriteName.WarsHudIconEditor),
                new RbSpace(0.5f),
                new RbText("Edit as copy") }, new RbAction2Arg<FlagAndColor, bool>(openFlagEditor, flag, true), null));
            content.newLine();
            content.Add(new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember> {
                new RbImage(SpriteName.EditorRemoveCross),
                new RbSpace(0.5f),new RbText(DssRef.lang.Hud_Delete) }, new RbAction(() => {

                    for (int i = 0; i < flagStorageList.userFlagDesigns.Count; i++)
                    {
                        if (flagStorageList.userFlagDesigns[i] == flag)
                        {
                            flagStorageList.userFlagDesigns.RemoveAt(i);
                            break;
                        }
                    }
                    DssRef.storage.flagStorage.SavePath2(flag.metaData, out var path, out _);
                    Directory.Delete(path.CompleteDirectory, true);

                    underMenu.menuBack();
               }), null, flag.metaData.pathArea == FilePathArea.Storage));

            if (Ref.steam.isInitialized)
            {
                content.newParagraph();
                content.h2("Steam Workshop", HudLib.TitleColor_Head2);
                content.newLine();
                content.Add(new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember> {
                    new RbImage(SpriteName.WarsHudIconExport),
                    new RbSpace(0.5f),new RbText("Upload") },
                new RbAction(() =>
                {
                    arraylib.RemoveLast(underMenu.menuStack);
                    Ref.steam.BeginUpload(DssRef.storage.flagStorage.WorkshopItemSetup(flag.metaData));

                }), null, flag.metaData.pathArea == FilePathArea.Storage));
                //content.newLine();
                //content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbImage(SpriteName.SteamIcon), new RbSpace(), new RbText("Display upload") }, Ref.steam.DisplayAfterUploadProperty, null) { enabled = flag.metaData.pathArea == FilePathArea.Storage });
                Ref.steam.optionsToHud(content, false);
            }

            underMenu.Refresh(content);
        }

        
        void selectFlagLink(int flagIx, bool editorMode)
        {
           /*

            var profile = DssRef.storage.profileStorage.profiles[DssRef.storage.profileStorage.selectedIx];
            {
                DssRef.storage.flagStorage.selectedIx = flagIx;
                if (!editorMode)
                {
                    profile.flag = DssRef.storage.flagStorage.defaultFlagDesigns[flagIx];
                }
            }
            DssRef.storage.profileStorage.profiles[DssRef.storage.profileStorage.selectedIx] = profile;
            DssRef.storage.profileStorage.SaveSelected();
           */
            //DssRef.storage.Save(null);
            refreshSplitScreen();

            underMenu.CloseDropDown();
        }
        void openFlagEditor(FlagAndColor flag, bool asCopy)
        {
            if (flag == null)
            {
                flag = new FlagAndColor( FactionType.Player, -1, null);
            }
            else if (asCopy)
            {
                flag = flag.Clone();
            }
            arraylib.RemoveLast(underMenu.menuStack);
            storeMenuStack();

            int p = -1;
            bool bController = Input.XInput.KeyIsDown(Buttons.A, ref p) || Input.XInput.KeyIsDown(Buttons.X, ref p);
            new StartEditor(flag, bController, EditorType.Flag);
        }

        void storeMenuStack()
        {
            if (DssRef.settings == null)
            {
                new PlaySettings();
            }

            if (underMenu != null)
            {
                DssRef.settings.returnFromEditorMenuStack = underMenu.menuStack;
            }
        }
        public void RestoreMenuStack()
        {
            if (DssRef.settings != null)
            {
                if (DssRef.settings.returnFromEditorMenuStack != null)
                {
                    openUnderMenu(string.Empty, StackOption.Stack);
                    underMenu.menuStack = DssRef.settings.returnFromEditorMenuStack;
                    refreshUnderMenu();
                }
                DssRef.settings.returnFromEditorMenuStack = null;
            }
        }
        //void newGameSettings()
        //{
        //    var mapSizes = new List<GuiOption<MapSize>>((int)MapSize.NUM);
        //    for (MapSize sz = 0; sz < MapSize.NUM; ++sz)
        //    {
        //        mapSizes.Add(new GuiOption<MapSize>(WorldData.SizeString(sz), sz));
        //    }


        //    GuiLayout layout = new GuiLayout(string.Empty, menuSystem.menu);
        //    {
        //        new GuiLargeTextButton(DssRef.lang.Lobby_Start, null, new GuiAction(startGame), false, layout);
        //        new GuiOptionsList<MapSize>(SpriteName.NO_IMAGE, DssRef.lang.Lobby_MapSizeTitle, mapSizes, mapSizeProperty, layout);
        //        new GuiCheckbox(DssRef.lang.Settings_GenerateMaps, DssRef.lang.Settings_GenerateMaps_SlowDescription, generateNewMapsProperty, layout);

        //        difficultyLevelText = new GuiLabel("XXX", layout);

        //        new GuiTextButton(string.Format(DssRef.lang.Settings_DifficultyLevel, DssRef.difficulty.PercDifficulty), null, selectDifficultyMenu, true, layout);
        //        new GuiSectionSeparator(layout);

        //        new GuiLabel(DssRef.lang.Hud_Advanced, layout);


        //        gameModeText(DssRef.difficulty.setting_gameMode, out string modecaption, out string modedesc);

        //        new GuiTextButton(DssRef.lang.Settings_GameMode + " (" + modecaption + ")", modedesc, selectGameModeMenu, true, layout);
        //        new GuiCheckbox(DssRef.lang.Settings_AllowPause, null, allowPauseProperty, layout);
        //        new GuiLabel(, layout);
        //        var foodSlider = new GuiFloatSlider(SpriteName.WarsResource_Food, DssRef.lang.Settings_FoodMultiplier, foodMultiProperty, new IntervalF(0.5f, 10f), false, layout);
        //        foodSlider.onLeaveCallback = new Action(foodSliderLeave);
        //        foodSlider.ToolTip = DssRef.lang.Settings_FoodMultiplier_Description;

        //        new GuiCheckbox(DssRef.lang.Settings_CentralGold, DssRef.lang.Settings_CentralGold_Description, centralGoldProperty, layout);

        //        new GuiTextButton(DssRef.lang.Settings_ResetToDefault, null, resetToDefault, false, layout);
        //    }
        //    layout.End();

        //    refreshDifficultyLevel();
        //}

        public float FoodMultiProperty(object tag, bool set, float value)
        {
            return GetSet.Do<float>(set, ref DssRef.storage.ruleset.setting_foodMulti, value);
        }
        public float WaterMultiProperty(object tag, bool set, float value)
        {
            return GetSet.Do<float>(set, ref DssRef.storage.ruleset.setting_waterMulti, value);
        }

        public float ChildMultiProperty(object tag, bool set, float value)
        {
            return GetSet.Do<float>(set, ref DssRef.storage.ruleset.setting_childMulti, value);
        }
        public float CraftMultiProperty(object tag, bool set, float value)
        {
            return GetSet.Do<float>(set, ref DssRef.storage.ruleset.setting_craftMulti, value);
        }

       
       

        //void selectGameModeMenu()
        //{
        //    GuiLayout layout = new GuiLayout(string.Empty, menuSystem.menu);
        //    {
        //        //List<GameModeMainType> availableModes = new List<GameModeMainType>
        //        //{
        //        //     GameModeMainType.FullStory,
        //        //      GameModeMainType.QuickMatch,
        //        //       GameModeMainType.Sandbox,
        //        //        GameModeMainType.Peaceful,
        //        //         GameModeMainType.Spectator,
        //        //};
        //        foreach (var mode in Difficulty.AvailableModes)//for (GameModeMainType mode = 0; mode < GameModeMainType.NUM; ++mode)
        //        {
        //            LangLib.GameModeText(mode, out string caption, out string desc);

        //            new GuiTextButton(caption, desc,
        //                new GuiAction1Arg<GameModeMainType>(gameModeClick, mode), false, layout);
        //        }
        //    }
        //    layout.End();
        //}

        void selectDifficultyMenu()
        {
            GuiLayout layout = new GuiLayout(string.Empty, menuSystem.menu);
            {
                Difficulty.OptionsGui(layout, difficultyOptionsLink);
            }
            layout.End();
        }


        void difficultyOptionsLink(int difficulty)
        {
            DssRef.difficulty.set(difficulty);
            DssRef.storage.Save(null);
            //refreshDifficultyLevel();
            //mainMenu();
            //newGameSettings();
            underMenu.CloseDropDown();

            //menuSystem.menu.PopLayout();
        }

        void resetToDefault()
        {

            DssRef.difficulty = new Difficulty();
            DssRef.storage.ruleset = new GameRuleset();//.defaultGameSettings();
            DssRef.storage.Save(null);
            //mainMenu();
            //newGameSettings();
            underMenu.Refresh();
        }

        void foodSliderLeave()
        { 
            DssRef.storage.Save(null);
        }

        void extra_PlayCommanderVersus()
        {
            new StartExtra(true);
        }
        void extra_PlayBlackBolt()
        {
            new StartExtra(false);
        }


        public bool noPauseProperty(object tag, bool set, bool value)
        {
            if (set)
            {
                DssRef.storage.ruleset.module_noPauseCommand = value;
                DssRef.storage.Save(null);
            }
            return DssRef.storage.ruleset.module_noPauseCommand;
        }
       
        public bool fogOfWarProperty(object tag, bool set, bool value)
        {
            if (set)
            {
                DssRef.storage.ruleset.module_fogOfWar = value;
                DssRef.storage.Save(null);
            }
            return DssRef.storage.ruleset.module_fogOfWar;
        }
        public bool foodAndWaterProperty(object tag, bool set, bool value)
        {
            if (set)
            {
                DssRef.storage.ruleset.module_foodAndWater = value;
                DssRef.storage.Save(null);
            }
            return DssRef.storage.ruleset.module_foodAndWater;
        }
        public bool deptAndDesertersProperty(object tag, bool set, bool value)
        {
            if (set)
            {
                DssRef.storage.ruleset.module_deptAndDeserters = value;
                DssRef.storage.Save(null);
            }
            return DssRef.storage.ruleset.module_deptAndDeserters;
        }
        public bool physicalGoldProperty(object tag, bool set, bool value)
        {
            if (set)
            {
                DssRef.storage.ruleset.module_physicalGold = value;
                DssRef.storage.Save(null);
            }
            return DssRef.storage.ruleset.module_physicalGold;
        }
        public bool bossProperty(object tag, bool set, bool value)
        {
            if (set)
            {
                DssRef.difficulty.runStory = value;
                DssRef.storage.Save(null);
                //refreshDifficultyLevel();
            }
            return DssRef.difficulty.runStory;
        }

        public MapSizeCategory mapSizeProperty(bool set, MapSizeCategory value)
        {
            if (set && DssRef.storage.ruleset.mapSize.sizeCategory != value)
            {
                DssRef.storage.ruleset.mapSize = new MapScale(value);
                DssRef.storage.Save(null);

                restartBackgroundLoading();
            }
            return DssRef.storage.ruleset.mapSize.sizeCategory;
        }

        public void setMapSize(MapSizeCategory value)
        {
            DssRef.storage.ruleset.mapSize = new MapScale( value);
            DssRef.storage.Save(null);
            underMenu.CloseDropDown();

            restartBackgroundLoading();
        }

        void crashTest()
        {
            BlueScreen.ThreadException = new Exception("crash test");
        }

        void restartBackgroundLoading()
        {
            if (mapBackgroundLoading != null)
            {
                mapBackgroundLoading.Abort();
                mapBackgroundLoading = new MapBackgroundLoading(null as SaveStateMeta);
            }
        }


        //void inputWarningMenu()
        //{
        //    GuiLayout layout = new GuiLayout(DssRef.lang.Lobby_WarningTitle, menuSystem.menu);
        //    {
        //        new GuiLabel(DssRef.lang.Lobby_PlayerWithoutInputWarning, layout);
        //        new GuiIconTextButton(SpriteName.MenuIconResume, Ref.langOpt.Hud_Back, null, mainMenu, false, layout);
        //        new GuiIconTextButton(SpriteName.MenuPixelIconPlay, DssRef.lang.Lobby_IgnoreWarning, null, startGame_nochecks, false, layout);
        //    }
        //    layout.End();
        //}

        //void selectInputClick(int playerNumber, InputSource source)
        //{
        //    var playerData = DssRef.storage.localPlayers[playerNumber - 1];
        //    playerData.inputSource = source;
        //    DssRef.storage.checkPlayerDoublettes(playerNumber - 1);

        //    DssRef.storage.Save(null);
        //    refreshSplitScreen();
        //    mainMenu();
        //}

        List<InputSource> availableInput()
        {
            var result = joinHandler.ListConneted();
            if (Ref.steam.isDeck)
            {
                result.Add(InputSource.DefaultPC);
            }
            else
            {
                result.Insert(0, InputSource.DefaultPC);
            }
            return result;
        }

        void nextScreenIndex(int playerNumber)
        {
            var ix = playerNumber - 1;
            var playerData = DssRef.storage.localPlayers[ix];
            var prevScreen = playerData.screenIndex;
            playerData.screenIndex++;
            if (playerData.screenIndex >= DssRef.storage.playerCount)
            {
                playerData.screenIndex = 0;
            }

            //Find player to swap with
            for (var i = 0; i < DssRef.storage.playerCount; i++)
            {
                if (i != ix &&
                    playerData.screenIndex == DssRef.storage.localPlayers[i].screenIndex)
                {
                    DssRef.storage.localPlayers[i].screenIndex = prevScreen;
                    break;
                }
            }

            refreshSplitScreen();
        }

        //public bool verticalSplitProperty(object tag, bool set, bool value)
        //{
        //    if (set)
        //    {
        //        DssRef.storage.verticalScreenSplit = value;
        //        refreshSplitScreen();
        //        DssRef.storage.Save(null);
        //    }
        //    return DssRef.storage.verticalScreenSplit;
        //}

       
        //public bool longerBuildQueueProperty(int index, bool set, bool value)
        //{
        //    if (set)
        //    {
        //        DssRef.storage.longerBuildQueue = value;

        //        DssRef.storage.Save(null);
        //    }
        //    return DssRef.storage.longerBuildQueue;
        //}

        //public bool tutorialProperty(int index, bool set, bool value)
        //{
        //    if (set)
        //    {
        //        DssRef.storage.runTutorial = value;

        //        DssRef.storage.Save(null);
        //    }
        //    return DssRef.storage.runTutorial;
        //}

        //public void refreshUnderMenu()
        //{
        //    if (underMenu != null)
        //    {
        //        underMenu.Refresh();
        //    }
        //}

        void refreshSplitScreen()
        {
            findUnusedInput();

            checkScreenIndexes();

            splitScreenDisplay.Refresh(underMenuArea.Right);
        }

        void checkScreenIndexes()
        {
            List<int> expectedIndexes = new List<int>();
            for (int i = 0; i < DssRef.storage.playerCount; ++i)
            {
                expectedIndexes.Add(i);
            }

            for (int i = 0; i < DssRef.storage.playerCount; ++i)
            {
                expectedIndexes.Remove(DssRef.storage.localPlayers[i].screenIndex);
            }

            if (expectedIndexes.Count > 0)
            {
                //error, reset indexes
                for (int i = 0; i < GameStorage.MaxLocalPlayerCount; ++i)
                {
                    DssRef.storage.localPlayers[i].screenIndex = i;
                }
            }
        }
        void findUnusedInput()
        {
            //find unused input
            //Remove used
            List<InputSource> available = availableInput();

            for (int i = 0; i < DssRef.storage.playerCount; ++i)
            {
                for (int j = 0; j < available.Count; j++)
                {
                    if (DssRef.storage.localPlayers[i].inputSource.Equals(available[j]))
                    {
                        available.RemoveAt(j);
                        break;
                    }
                }
            }

            for (int i = 0; i < DssRef.storage.playerCount; ++i)
            {
                if (DssRef.storage.localPlayers[i].inputSource.sourceType == InputSourceType.Num_None)
                {
                    if (available.Count > 0)
                    {
                        DssRef.storage.localPlayers[i].inputSource = arraylib.PullFirstMember(available);
                    }
                    else
                    {
                        return;
                    }
                }
            }
        }

        void localMultiplayerMenu()
        {
            GuiLayout layout = new GuiLayout(DssRef.lang.Lobby_LocalMultiplayerTitle, menuSystem.menu);
            {
                new GuiLabel(DssRef.lang.Lobby_LocalMultiplayerControllerRequired, layout);
                for (int i = 1; i <= GameStorage.MaxLocalPlayerCount; ++i)
                {
                    new GuiTextButton(i.ToString(), null, new GuiAction2Arg<int, bool>(setPlayerCount, i, true), false, layout);
                }
            }
            layout.End();
        }

        void setPlayerCount(int count, bool menuReturn)
        {
            DssRef.storage.playerCount = count;
            refreshSplitScreen();

            underMenu.CloseDropDown();
        }

        void exitGame()
        {
            Ref.update.exitApplication = true;
        }

        void listProfiles(int playerNumber)
        {
            GuiLayout layout = new GuiLayout(DssRef.lang.Lobby_FlagSelectTitle, menuSystem.menu);
            {
                for (int i = 0; i < DssRef.storage.flagStorage.defaultFlagDesigns.Count; ++i)
                {
                    DssRef.storage.flagStorage.defaultFlagDesigns[i].Button(layout, new GuiAction2Arg<int, int>(selectProfileLink, playerNumber, i), false);
                }
            }
            layout.End();
        }
        void optionsMenu()
        { 
            RichBoxContent content = new RichBoxContent();

            content.h1(DssRef.lang.Lobby_Category_Options, HudLib.TitleColor_Head);

            content.newLine();
            var btn = new RbButton(new List<AbsRichBoxMember> { new RbImage(new Presentation.Translation().sprite(Ref.gamesett.language)) },
                new RbAction2Arg<string, StackOption>(openUnderMenu, UnderMenu_Options_Language, StackOption.Stack));
            btn.overrideBgColor = ColorExt.VeryDarkGray;
            content.Add(btn);

            Ref.gamesett.volumeOptions(content);
            GameMenuSystem.SettingsToMenu(content, underMenu, true);

            content.newParagraph();
            IOLib.FileCheckToHud(content);

            string steamResult = $"steam:{(Ref.steam.isInitialized ? 'T' : 'F')}";
            
            HudLib.BulletSeperationPoint(content);
            content.Add(new RbText(steamResult, HudLib.SecondaryTextColor));
            if (Ref.steam.initError)
            {
                content.Add(new RbButton(new List<AbsRichBoxMember> { new RbText("!" + ((int)Ref.steam.steamInitResult).ToString()) },
                        null,
                        new RbTooltip_Text(Ref.steam.steamInitErrorMsg)));
            }
            underMenu.Refresh(content);
        }

        

        public override void OnResolutionChange()
        {
            base.OnResolutionChange();
            Ref.gamesett.Save();
            new MainMenuState(bgTex).openUnderMenu(UnderMenu_Options, StackOption.ClearStack);
        }
        public override void LostFocus()
        {
            base.LostFocus();
            
        }

        public override void DeleteMe()
        {
            base.DeleteMe();
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            //lobbyAmbienceLoop?.StopAndUnload();
        }
        

        //void optionsMenu()
        //{            
        //    GuiLayout layout = new GuiLayout(Ref.langOpt.Options_title, menuSystem.menu);
        //    {
        //        new GuiImageButton(new Translation().sprite(Ref.gamesett.language), null, new GuiAction(selectLanguageMenu), true, layout);

        //        new GuiIconTextButton(SpriteName.Keyboard, DssRef.lang.Settings_ButtonMapping, null, new GuiAction(keyMappingMenu), true, layout);
        //        Ref.gamesett.optionsMenu(layout);
        //        new GuiCheckbox(DssRef.lang.GameMenu_AutoSave, null, autoSaveProperty, layout);
        //        new GuiCheckbox(DssRef.lang.Tutorial_MenuOption, null, tutorialProperty, layout);
        //        new GuiCheckbox(string.Format(DssRef.lang.GameMenu_UseSpeedX, LocalPlayer.MaxSpeedOption), null, speed5Property, layout);
        //        new GuiCheckbox(DssRef.lang.GameMenu_LongerBuildQueue, null, longerBuildQueueProperty, layout);
        //    }
        //    layout.End();

        //    layout.OnDelete += closingOptionsMenuEvent;
        //}



   

        void voxeleditor()
        {
            mapBackgroundLoading?.Abort();
            storeMenuStack();

            new StartEditor(null, true,  EditorType.Voxel);
        }

        void fileLab()
        {
            storeMenuStack();

            new StartEditor(null, true, EditorType.Files);
        }

        void mapIconEditor()
        {
            new StartIconEditor(null);//StartEditor(0, true, EditorType.Map2);
        }
        void mapDetailEditor()
        {
            
        }
        void mapFileGenerator()
        {
            new MapFileGeneratorState();
        }


        

        protected override void createDrawManager()
        {
            draw = new DSSWars.DrawMenu();
        }


        public override void Time_Update(float time)
        {
            bool mouseOver = false;
            base.Time_Update(time);



            menuSystem.menu?.Update();

            topMenu.updateMouseInput(ref mouseOver);
            if (underMenu != null)
            {
                underMenu.updateMouseInput(ref mouseOver);

                if (Ref.steam.InWorkshopUploadProgress())
                {
                    RichBoxContent content = new RichBoxContent();
                    Ref.steam.WorkshopUploadToHud(content);
                    underMenu.Refresh(content);
                    underMenu.needRefresh = true;
                }
                else if (underMenu.needRefresh)
                {
                    refreshUnderMenu();
                }
            }

            if (topMenu.needRefresh)
            {
                mainMenu();
            }

            if (networkMenu != null)
            { 
                networkMenu.updateMouseInput(ref mouseOver);
            }

            splitScreenDisplay.update();

            if (mapBackgroundLoading != null)
            {
                mapBackgroundLoading.Update();
                maploading.TextString = mapBackgroundLoading.ProgressString();
            }

            messages?.Update(ref mouseOver);
            //if (StartupSettings.AutoStartLevel && PlatformSettings.DevBuild)
            //{
            //    startGame();
            //}

            if (joinHandler.ConnectEvent())
            {
                DssRef.storage.checkConnected();
                refreshSplitScreen();
            }

            if (controllerStartGameUpdate)
            {
                int index;
                if (Input.XInput.KeyDownEvent_index(Buttons.Start, out index))
                {
                    selectController_startGame(new InputSource(InputSourceType.XController, index), null);
                }
            }

            if (VikingEngine.Input.Keyboard.Ctrl && VikingEngine.Input.Keyboard.KeyDownEvent(Keys.V))
            {
                voxeleditor();
            }

            //if (VikingEngine.Input.Keyboard.Ctrl && VikingEngine.Input.Keyboard.KeyDownEvent(Keys.M))
            //{
            //    ();
            //}

            if (Ref.music != null)
            {
                Ref.music.Update();
            }
            //lobbyAmbienceLoop?.fadeInSound(0.5f, Ref.gamesett.AmbientVol());

            //if (inKeyMapsMenu)
            //{
            //    foreach (var key in availableKeyboardKeys)
            //    {
            //        if (Input.Keyboard.KeyDownEvent(key))
            //        {
            //            listMapOptions_keyboardlink(key);
            //        }
            //    }
            //}

        }

        void emitGlow()
        {
            if (emitTimer.TimeOut_Event)
            {
                emitTimer.goalTimeSec = Ref.rnd.Float(0.01f, 0.2f);
                emitTimer.Reset();

                if (bgImage != null && DssRef.storage.playerCount == 1)
                {
                    Ref.draw.CurrentRenderLayer = 1;
                    float maxSpeed = bgImage.Ypos * 0.0001f;
                    Vector2 speed = Ref.rnd.vector2_cirkle(maxSpeed);
                    speed.Y -= maxSpeed * 0.5f;
                    var particle = new ParticleImage(SpriteName.WhiteArea, bgImage.Area.PercentToPosition(0.51f, 0.43f), VectorExt.V2(bgImage.Height * 0.01f), ImageLayers.Background7, speed);
                    particle.Color = Color.LightYellow;
                    particle.Opacity = 0.2f;
                    particle.particleData.setFadeout(400, 200);
                    Ref.draw.CurrentRenderLayer = 0;
                }
            }
        }
        public void loadFileClick(SaveStateMeta saveMeta)
        {
            loadGame = saveMeta;

            openPlayerSetupForMode(StartGameMode.Play);
        }

        public void continueFromSave(SaveStateMeta saveMeta)//int listIndex)
        {
            //var save =DssRef.storage.meta.listSaves()[listIndex];

            if (saveMeta == null)
            {
                return;
            }

            mapBackgroundLoading?.Abort();
            mapBackgroundLoading.loadMeta = saveMeta;

            var availableList = availableInput();
                
            new StartGame(true, /*netLobby,*/ saveMeta, mapBackgroundLoading);
          
        }

        void startTutorial()
        {
            DssRef.storage.runTutorial = true;
            startGame();
        }

        void startGame()
        {
            if (checkAllPlayersHasControls())
            {
                if (loadGame != null)
                {
                    continueFromSave(loadGame);
                }
                else
                {
                    //if (DssRef.storage.playerCount == 1)
                    //{
                    //    var availableList = availableInput();
                    //    //if (availableList.Count > 1)
                    //    //{
                    //    //    controllerStartGameUpdate = true;
                    //    //    selectInputMenu(1, true, null);
                    //    //}
                    //    //else
                    //    {
                    //        selectController_startGame(availableList[0], null);
                    //    }
                    //    return;
                    //}
                    //else
                    //{
                    //Check if a player is without input
                    //for (int i = 0; i < DssRef.storage.playerCount; ++i)
                    //{
                    //    if (DssRef.storage.localPlayers[i].inputSource.sourceType == InputSourceType.Num_Non)
                    //    {
                    //        //inputWarningMenu();
                    //        return;
                    //    }
                    //}

                    //}

                    startGame_nochecks();
                }
            }
        }

        bool checkAllPlayersHasControls()
        {
            for (int i = 0; i < DssRef.storage.playerCount; ++i)
            {
                if (DssRef.storage.localPlayers[i].inputSource.sourceType == InputSourceType.Num_None)
                {
                    if (DssRef.storage.playerCount == 1)
                    {
                        var playerData = DssRef.storage.localPlayers[i];
                        playerData.inputSource = availableInput().First();
                        return true;
                    }
                    else
                    {
                        //inputWarningMenu();
                        return false;
                    }
                }
            }
            return true;
        }

        void startGame_nochecks()
        {
            new StartGame(true, /*netLobby,*/ null, mapBackgroundLoading);
        }

        void listGameOverResults()
        {
            RichBoxContent content = new RichBoxContent();
            HudLib.returnButton(content, underMenu, true, null);

            if (DssRef.storage.meta.gameOverResultCollection.allFiles == null)
            {
               
                content.Add(new RbText(DssRef.lang.Hud_Loading, HudLib.InfoYellow_Light));
            }
            else
            {
                foreach (var file in DssRef.storage.meta.gameOverResultCollection.allFiles.Files)
                {
                    var goResult = file.Tag as GameOverResult;
                    if (goResult != null)
                    {
                        content.newLine();
                        content.Add(new ArtButton(RbButtonStyle.Primary,
                            goResult.ButtonContent(), new RbAction1Arg<GameOverResult>(openGameOverResult, goResult),
                            new RbTooltip(goResult.tooltipContent))
                        { fillWidth = true });
                } }
            }

            underMenu.Refresh(content);
        }

        void openGameOverResult(GameOverResult result)
        {
            RichBoxContent content = new RichBoxContent();
            HudLib.returnButton(content, underMenu, true, null);

            content.newParagraph();
            result.ToHud(content, false);

            underMenu.OpenMenu(content, UnderMenu_GameOverResults_View);
        }

        void listSaves()
        {
            var saves = DssRef.storage.meta.listSaves(true, out var workshopItems);

            RichBoxContent content = new RichBoxContent();
            //HudLib.returnButton(content, underMenu, true, null);
            content.h1(/*SpriteName.WarsHudIconOpen, */DssRef.lang.GameMenu_LoadState, HudLib.TitleColor_Head);

            for (int i = 0; i < saves.Count; ++i)
            {
                var savemeta = saves[i];
                savemeta.BeginLoadIcon();
                content.newLine();

                //var moreArrow = new RbImage(moreOptArrow, MoreArrowScale);
                //moreArrow.color = HudLib.MenuMoreOptionsArrowCol;

                var btn = new ArtButton(RbButtonStyle.Primary, HudLib.AddMoreArrowToButton(new List<AbsRichBoxMember> {
                        new RbImage(SpriteName.WarsHudIconOpen),
                        new RbSpace(),
                        new RbText(savemeta.TitleString()),
                        new RbSpace()
                        //new RbTab(MoreArrowTabbing),
                        //moreArrow,
                    }, false),
                    new RbAction1Arg<SaveStateMeta>(loadFileClick, savemeta),
                    new RbTooltip(savemeta.toolTip));

                //btn.fillWidth = true;
                content.Add(btn);

                content.space();
                if (Ref.steam.isInitialized)
                {
                    content.Add(new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember>{
                        new RbImage(SpriteName.SteamIcon),
                        new RbSpace(0.5f),
                        new RbImage(SpriteName.WarsHudIconExport),                        
                    }, new RbAction(savemeta.uploadSteamWorkshop), new RbTooltip_Text("Upload to Steam workshop")));
                }

                content.Add(new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember>{
                            new RbImage(SpriteName.EditorRemoveCross),
                    }, new RbAction(DssRef.storage.meta.RefreshSaveMeta)));
            }
            if (Ref.steam.isInitialized)
            {
                content.newParagraph();                
                Ref.steam.optionsToHud(content, true);


                content.newParagraph();
                content.h2("Steam workshop", HudLib.TitleColor_Head2);
                Ref.steam.browseToHud(content, DssWorkshop.Save_Tag);

                if (arraylib.HasMembers(workshopItems))
                {
                    //content.newParagraph();
                    foreach (var item in workshopItems)
                    {
                        item.BeginLoadIcon();

                        content.newLine();
                        var btn = new ArtButton(RbButtonStyle.Primary, HudLib.AddMoreArrowToButton(new List<AbsRichBoxMember> {
                        new RbImage(SpriteName.SteamIcon),
                        new RbSpace(0.5f),
                        new RbImage(SpriteName.WarsHudIconOpen),
                        new RbSpace(),
                        new RbText(item.TitleString()),
                        new RbSpace()
                        //new RbTab(MoreArrowTabbing),
                        //moreArrow,
                    }, true),
                        new RbAction1Arg<SaveStateMeta>(loadFileClick, item),
                        new RbTooltip(item.toolTip));
                        btn.fillWidth = true;
                        content.Add(btn);
                    }
                }
                else if (Ref.steam.isInitialized && workshopItems == null)
                {
                    content.text(DssRef.lang.Hud_Loading, HudLib.InfoYellow_Light);
                }
            }
            content.newParagraph();
            content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember>{
                    new RbImage(SpriteName.WarsHudIconReset),
                    new RbSpace(0.5f),
                    new RbText("Reload")},
                   new RbAction(DssRef.storage.meta.RefreshSaveMeta)));

            
            //content.newLine();
            //content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { 
            //    new RbImage(SpriteName.SteamIcon), new RbSpace(), new RbText("Display upload") }, 
            //    Ref.steam.DisplayAfterUploadProperty, null) { enabled = true });


            //SaveStateMeta exportPath = new SaveStateMeta();
            //exportPath.import = " ";
            //var tooltip = new RbTooltip_Text(string.Format(DssRef.lang.ExportImportDescription, exportPath.Path.CompleteDirectory));

            //content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbImage(SpriteName.WarsHudIconExport), new RbSpace() ,new RbText(DssRef.lang.Lobby_ExportSave) },
            //    new RbAction2Arg<string, StackOption>(openUnderMenu, UnderMenu_ListSavesForExport, StackOption.Stack), tooltip));

            //content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbImage(SpriteName.WarsHudIconImport), new RbSpace(), new RbText(DssRef.lang.Lobby_ImportSave) },
            //    new RbAction(importSaves2), tooltip));

            //new GuiSectionSeparator(layout);
            //new GuiTextButton(DssRef.lang.Lobby_ExportSave, string.Format(DssRef.lang.Lobby_ExportSave_Description, SaveMeta.ImportSaveFolder), exportSave_listsaves, true, layout);
            //new GuiTextButton(DssRef.lang.Lobby_ImportSave, null, importSaves, true, layout);

            underMenu.Refresh(content);
        }


        //void listSaves()
        //{
        //    var saves = DssRef.storage.meta.listSaves();

        //    GuiLayout layout = new GuiLayout(DssRef.lang.GameMenu_LoadState, menuSystem.menu);
        //    {
        //        for (int i = 0; i < saves.Count; ++i)
        //        {
        //            var save = saves[i];
        //            new GuiTextButton(save.TitleString(), save.InfoString(), new GuiAction1Arg<SaveStateMeta>(continueFromSave, save), false, layout); 
        //        }

        //        new GuiSectionSeparator(layout);
        //        new GuiTextButton(DssRef.lang.Lobby_ExportSave, string.Format( DssRef.lang.Lobby_ExportSave_Description, SaveMeta.ImportSaveFolder), exportSave_listsaves, true, layout);
        //        new GuiTextButton(DssRef.lang.Lobby_ImportSave, null, importSaves, true, layout); 
        //    }
        //    layout.End();
        //}

        //void exportSave_listsaves()
        //{

        //    var saves = DssRef.storage.meta.listSaves();

        //    GuiLayout layout = new GuiLayout(DssRef.lang.Lobby_ExportSave, menuSystem.menu);
        //    {
        //        for (int i = 0; i < saves.Count; ++i)
        //        {
        //            var save = saves[i];
        //            new GuiTextButton(save.TitleString(), save.InfoString(), new GuiAction1Arg<SaveStateMeta>(exportSaveSelected, save), false, layout);
        //        }
        //    }
        //    layout.End();
        //}
        //void exportSave_listsaves2()
        //{
        //    RichBoxContent content = new RichBoxContent();
        //    HudLib.returnButton(content, underMenu, true, null);
        //    var saves = DssRef.storage.meta.listSaves();

        //    for (int i = 0; i < saves.Count; ++i)
        //    {
        //        var save = saves[i];
        //        var btn = new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
        //            new RbImage(SpriteName.WarsHudIconExport),
        //            new RbSpace(),
        //            new RbText(save.TitleString()),
        //            },
        //            new RbAction1Arg<SaveStateMeta>(exportSaveSelected, save),
        //            new RbTooltip(save.toolTip));

        //        //btn.fillWidth = true;
        //        content.Add(btn);
        //    }
            
        //    underMenu.Refresh(content);
        //}

        void exportSaveSelected(SaveStateMeta saveMeta)
        {
            /*
            SaveStateMeta exportPath = new SaveStateMeta();
            //exportPath.storageSetup();
            exportPath.import = saveMeta.ExportString();

            var fileName = FileToDiskManager.SearchFilesInStorageDir(saveMeta.Path, false)[0];
            File.Copy(fileName, exportPath.Path.CompletePath(true), overwrite: true);

            RichBoxContent content = new RichBoxContent();
            content.h1(DssRef.lang.Hud_SaveCompleted, HudLib.TitleColor_Head);
            content.text(DssRef.lang.Lobby_ExportSave);
            content.newLine();
            content.Add(new RbText(exportPath.Path.CompletePath(true), HudLib.InfoYellow_Light));
            messages.Add(content);
            //mainMenu2();
            */
        }

        bool importSavesMenu = false;
        //void importSaves()
        //{
        //    var saves = DssRef.storage.meta.listSaves();
        //    importSavesMenu = true;

        //    GuiLayout layout = new GuiLayout(DssRef.lang.Lobby_ImportSave, menuSystem.menu);
        //    {
        //        new GuiLabel(DssRef.lang.Hud_Loading, layout);
        //    }
        //    layout.OnDelete += new Action(() => { importSavesMenu = false; });
        //    layout.End();
        //}

        void importSaves2()
        {
            RichBoxContent content = new RichBoxContent();
            HudLib.returnButton(content, underMenu, true, null);


            //var saves = DssRef.storage.meta.listSaves();
            importSavesMenu = true;

            content.Add(new RbText(DssRef.lang.Hud_Loading, HudLib.InfoYellow_Light));

            underMenu.menuStack.Add("import");
            underMenu.Refresh(content);
            new Timer.AsynchActionTrigger(loadSaveImportsList_async2, true);
            
        }

        void loadSaveImportsList_async2()
        {
            //var list = DssRef.storage.meta.ListSaveImports();

            //new Timer.Action1ArgTrigger<List<FilePath>>(listImports2, list);
        }

        
        void listImports2(List<FilePath> names)
        {
            RichBoxContent content = new RichBoxContent();
            HudLib.returnButton(content, underMenu, true, null);

            if (importSavesMenu)
            {
                for (int i = 0; i < names.Count; ++i)
                {
                    var save = names[i].FileName;
                   
                    var btn = new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                            new RbImage(SpriteName.WarsHudIconImport),
                            new RbSpace(),
                            new RbText(LoadContent.CheckCharsSafety(save, LoadedFont.Regular)),

                        },
                    new RbAction1Arg<FilePath>(importSave, names[i]));

                    btn.fillWidth = true;
                    content.Add(btn);
                    
                }

                if (names.Count == 0)
                {
                    content.Add(new RbText(DssRef.lang.Hud_EmptyList, HudLib.InfoYellow_Light));
                }
            }
            underMenu.Refresh(content);
        }

        void importSave(FilePath name)
        {
            SaveStateMeta meta = new SaveStateMeta();            
            meta.import = name.FileName;
            meta.importedWorld = true;
            loadGame = meta;
            openPlayerSetupForMode(StartGameMode.Play);
            
        }
        

        void selectController_startGame(InputSource inputSource, SaveStateMeta saveMeta)
        {
            var playerData = DssRef.storage.localPlayers[0];
            playerData.inputSource = inputSource;
            DssRef.storage.checkPlayerDoublettes(0);

            new StartGame(true, saveMeta, mapBackgroundLoading);
        }

    }

    class GamerStatus
    {
        public Graphics.TextS text;
        public bool joined = false;
        public Graphics.ImageAdvanced flagTexure;
    }

    enum StartGameMode
    { 
        Play,
        Tutorial,
        BattleLab,
        BattleTrials,
    }

}
