using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Steamworks;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.DataStream;
using VikingEngine.DSSWars.Interface.CutScene;
using VikingEngine.DSSWars.Presentation;
using VikingEngine.DSSWars.Resource;
using VikingEngine.Engine;
using VikingEngine.EngineSpace.HUD.RichBox.Artistic;
using VikingEngine.EngineSpace.HUD.RichBox.Book;
using VikingEngine.HUD;
using VikingEngine.HUD.RichBox;
using VikingEngine.HUD.RichBox.Artistic;
using VikingEngine.HUD.RichMenu;
using VikingEngine.Input;
using VikingEngine.LootFest.BlockMap.Level;
using VikingEngine.LootFest.GO.PickUp;
using VikingEngine.LootFest.Players;
using VikingEngine.PJ;
using VikingEngine.PJ.Display;
using VikingEngine.SteamWrapping;
using VikingEngine.ToGG;
using VikingEngine.ToGG.HeroQuest;
using VikingEngine.ToGG.HeroQuest.Display;

namespace VikingEngine.DSSWars.Interface
{
    class GameMenuSystem
    {
        public const string UnderMenu_Options = "settings";
        public const string UnderMenu_Options_Mouse = "options_mouse";
        public const string UnderMenu_Options_Keyboard = "options_keyboard";
        public const string UnderMenu_Options_Keyboard_Key = "options_keyboard_key";
        public const string UnderMenu_ControllerDisconnected = "controller disconnected";

        public const string UnderMenu_SaveAs = "save as";
        public const string Manual_Main = "manual";
        public const string Manual_Work = "manual_work";
        public const string Manual_Food = "manual_food";
        public const string Manual_Soldiers = "manual_soldiers";


        public bool gameWasPaused;
        Graphics.Image blackFade;
        protected ImageLayers layer = ImageLayers.Foreground7;
        RichMenu menu;
        InputMap input;
        bool storeStack = false;
        List<string> menuStack = null;

        string saveFileName = null;

        static readonly int[] AutoSaveIntervalOptions = [15, 30, 45, 60, 90, 120];
        public GameMenuSystem()
        {
            input = new InputMap(true);            
        }

        public void openMenu()
        {
            if (menu == null)
            {
                saveFileName = DssRef.lang.Hud_Save + " " + Guid_8char.NewId();//DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss");

                if (Ref.steam.isInitialized)
                {
                    SteamTimeline.SetTimelineGameMode(ETimelineGameMode.k_ETimelineGameMode_Menus);
                }
                gameWasPaused = Ref.isPaused;
                if (!Ref.netSession.InMultiplayerSession)
                {
                    Ref.SetPause(true);
                }
                if (blackFade == null)
                {
                    VectorRect area = Engine.Screen.Area;
                    area.AddRadius(4);
                    blackFade = new Graphics.Image(SpriteName.WhiteArea, area.Position, area.Size, layer + 5);
                    blackFade.ColorAndAlpha(Color.Black, 0.4f);
                }

                VectorRect menuArea = Engine.Screen.SafeArea;
                if (DssRef.state.localPlayers[0].hud.head != null)
                {
                    menuArea.Y = DssRef.state.localPlayers[0].hud.head.Bottom + Engine.Screen.IconSize;
                    menuArea.SetBottom(Engine.Screen.SafeArea.Bottom, true);
                }
                menuArea.Width = HudLib.HeadDisplayWidth;
                menuArea.X = Engine.Screen.CenterScreen.X - menuArea.Width / 2;

                menu = new RichMenu(HudLib.RbSettings, menuArea, new Vector2(8), RichMenu.DefaultRenderEdge, layer, new PlayerData(PlayerData.AllPlayers));

                

                DssRef.state.updateMouseVisible();
            }
        }

        public void openAndReturnToStack()
        {
            pauseMenu();
            if (menuStack != null)
            {
                menu.menuStack = menuStack;
                refreshPage(menu, false, out storeStack);
            }
            
            
        }

        public bool menuUpdate()
        {
            bool mouseOver = false;
            if (menu != null)
            {
                if (menu.needRefresh)
                {
                    if (refreshPage(menu, false, out storeStack) == false)
                    {
                        pauseMenu();
                    }
                }
                menu.updateMouseInput(ref mouseOver);


                return true;
            }

            return false;
        }

        public bool refreshPage(RichMenu menu, bool lobby, out bool storeStack)
        {
            storeStack = false;
            switch (menu.menuStack.LastOrDefault())
            {
                default:
                    return false;

                    case UnderMenu_SaveAs:
                    {
                        RichBoxContent content = new RichBoxContent();
                        HudLib.returnButton(content, menu, true, lobby ? null : DssRef.state.menuSystem.CloseMenu);
                        //DssRef.storage.saveAsToMenu(content, menu);
                        content.h1( SpriteName.LFNewSaveFileIcon, DssRef.todoLang.Hud_SaveAs, HudLib.TitleColor_Head);
                        content.newLine();
                        var editButton = new ArtButton(RbButtonStyle.Outline, new List<AbsRichBoxMember> { new RbImage(SpriteName.InterfaceTextInput) },
                            new RbAction(beginEditName), null);
                        content.Add(editButton);
                        content.Add(new RbText(saveFileName, Color.LightYellow));
                        content.newParagraph();
                        content.Add(new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember> {
                            new RbImage(SpriteName.WarsHudIconSave),
                            new RbSpace(),
                            new RbText( DssRef.lang.Hud_Save) },
                            new RbAction1Arg<bool>(saveGameState, true),
                            new RbTooltip_Text(DssRef.lang.Hud_Save))
                            {
                                fillWidth = false
                            });
                        menu.Refresh(content);
                    }
                    break;

                case UnderMenu_Options:
                    {
                        storeStack = true;
                        RichBoxContent content = new RichBoxContent();
                        HudLib.returnButton(content, menu, true, lobby ? null : DssRef.state.menuSystem.CloseMenu);
                        SettingsToMenu(content, menu, false);
                        menu.Refresh(content);
                    }
                    break;
                
                case UnderMenu_Options_Mouse:
                    storeStack = true;
                    mouseOptions(menu, lobby);
                    break;

                case UnderMenu_Options_Keyboard:
                    storeStack = true;
                    keyboardOptions(menu, lobby);
                    break;

                case UnderMenu_Options_Keyboard_Key:
                    storeStack = true;
                    listMapOptions(menu, lobby);
                    break;

                case UnderMenu_ControllerDisconnected:
                    {
                        RichBoxContent content = new RichBoxContent();
                        HudLib.returnButton(content, menu, true, DssRef.state.menuSystem.CloseMenu);

                        content.h1(DssRef.lang.GameMenu_ControllerDisconnected, HudLib.TitleColor_Head);

                        content.newLine();
                        muteDisconnect(content);

                        menu.Refresh(content);
                    }
                    break;
                case NetworkSettingsMenu.BlockList:
                    {
                        RichBoxContent content = new RichBoxContent();
                        new NetworkSettingsMenu(menu, false).blockList(content);
                        menu.Refresh(content);
                    }
                    break;
                case NetworkSettingsMenu.JoinHistoryList:
                    {
                        RichBoxContent content = new RichBoxContent();
                        new NetworkSettingsMenu(menu, false).joinHistoryList(content);
                        menu.Refresh(content);
                    }
                    break;

                case Manual_Main:
                    {
                        storeStack = true;
                        RichBoxContent content = new RichBoxContent();
                        HudLib.returnButton(content, menu, true, null);

                        content.h1(DssRef.lang.GameManual, HudLib.TitleColor_Head);

                        content.newLine();
                        content.Add(new ArtButton(RbButtonStyle.Primary, HudLib.AddMoreArrowToButton(new List<AbsRichBoxMember> {
                            new RbImage(SpriteName.WarsHammer),
                            new RbSpace(),
                            new RbText(DssRef.lang.GameManualTitle_Work),
                            
                            }), new RbAction2Arg<string, StackOption>(menu.OpenMenu, Manual_Work, StackOption.Stack))
                            {
                                fillWidth = true
                            });

                        content.newLine();
                        content.Add(new ArtButton(RbButtonStyle.Primary, HudLib.AddMoreArrowToButton(new List<AbsRichBoxMember> {
                            new RbImage(SpriteName.WarsResource_Food),
                            new RbSpace(),
                            new RbText(DssRef.lang.Resource_TypeName_Food),

                            }), new RbAction2Arg<string, StackOption>(menu.OpenMenu, Manual_Food, StackOption.Stack))
                        {
                            fillWidth = true
                        });

                        content.newLine();
                        content.Add(new ArtButton(RbButtonStyle.Primary, HudLib.AddMoreArrowToButton(new List<AbsRichBoxMember> {
                            new RbImage(SpriteName.WarsSoldierMan),
                            new RbSpace(),
                            new RbText(DssRef.lang.GameManualTitle_Soldiers),

                            }), new RbAction2Arg<string, StackOption>(menu.OpenMenu, Manual_Soldiers, StackOption.Stack))
                        {
                            fillWidth = true
                        });

                        menu.Refresh(content);
                    }
                    break;
                case Manual_Work:
                    {
                        storeStack = true;
                        RichBoxContent content = new RichBoxContent();
                        HudLib.returnButton(content, menu, true, null);

                        new RichBook().GenerateUI(content, DssRef.lang.manual_work, null, HudLib.BookSettings);

                        menu.Refresh(content);

                        foreach (var p in DssRef.state.localPlayers)
                        {
                            p.tutorial?.onOpenManual();
                        }
                    }
                    break;
                case Manual_Food:
                    {
                        storeStack = true;
                        RichBoxContent content = new RichBoxContent();
                        HudLib.returnButton(content, menu, true, null);

                        new RichBook().GenerateUI(content, DssRef.lang.manual_food, null, HudLib.BookSettings);

                        menu.Refresh(content);
                    }
                    break;
                case Manual_Soldiers:
                    {
                        storeStack = true;
                        RichBoxContent content = new RichBoxContent();
                        HudLib.returnButton(content, menu, true, null);

                        new RichBook().GenerateUI(content, DssRef.lang.manual_soldiers, new Dictionary<string, string> {
                            { "barracks", DssRef.lang.BuildingType_SoldierBarracks },
                            { "queue", DssRef.lang.Hud_ProductionQueue },

                        }, 
                        HudLib.BookSettings);

                        menu.Refresh(content);
                    }
                    break;
            }

            return true;
        }
        void completeMenu(RichBoxContent content)
        {
            menu.Refresh(content, null);
            //menu.updateHeightFromContent(Engine.Screen.SafeArea.Bottom);
            menu.addBackground(new NineSplitSettings(SpriteName.WarsHudScrollerBg, 1, 6, 1f, true, true), layer + 2);
        }

        public void CloseMenu()
        {
            if (menu != null)
            {
                if (Ref.steam.isInitialized)
                {
                    SteamTimeline.SetTimelineGameMode(ETimelineGameMode.k_ETimelineGameMode_Playing);
                }
                if (Ref.gamesett.settingsHasChanged)
                {
                    foreach (var p in DssRef.state.localPlayers)
                    {
                        p.gameControls.refreshInput();
                    }
                    Ref.gamesett.settingsHasChanged = false;
                    Ref.gamesett.Save();
                }

                Ref.SetPause(gameWasPaused);
                blackFade?.DeleteMe();
                blackFade = null;
                if (storeStack)
                {
                    storeStack = false;
                    menuStack = menu.menuStack;
                }
                else
                {
                    menuStack = null;
                }
                menu.DeleteMe();
                menu = null;

                DssRef.state.updateMouseVisible();
            }
        }

        public void OnMultiplayer()
        {
            if (menu != null)
            {
                Ref.SetPause(gameWasPaused);
            }
        }

        void watchEpilogue()
        {
            CloseMenu();
            new CutScene.NightmarePrologue();
        }

        void saveGameState(bool namedSave)
        {
            CloseMenu();

            if (DssRef.state.cutScene == null)
            {
                if (Ref.netSession.InMultiplayerSession)
                {
                    if (Ref.netSession.IsHost)
                    {
                        ((PlayState)DssRef.state).RequestClientGamestates(false);
                    }
                }
                else
                {
                    new SaveScene(false, namedSave? saveFileName : null);
                }
            }
        }

        void saveAndExit()
        {
            CloseMenu();

            if (DssRef.state.cutScene == null)
            {
                if (Ref.netSession.InMultiplayerSession)
                {
                    if (Ref.netSession.IsHost)
                    {
                        ((PlayState)DssRef.state).RequestClientGamestates(true, true);
                    }
                }
                else
                {
                    new SaveScene(true, null).ExitGame = true;
                }
                //new SaveScene(true).ExitGame = true;
            }
            else
            {
                DssRef.state.beginExit();
            }
        }

        void exit()
        {
            if (Ref.steam.statsInitialized)
            {
                Ref.steam.stats.upload();
            }
            CloseMenu();
            DssRef.state.beginExit();
        }

        public void controllerDisconnectMenu()
        {
            pauseMenu();
            menu.menuStack.Add(UnderMenu_ControllerDisconnected);
            refreshPage(menu, false, out storeStack);
        }

        public void TutorialCompleteMenu()
        {
            openMenu();
            RichBoxContent content = new RichBoxContent();

            content.h1(DssRef.lang.Tutorial_CompleteTitle, HudLib.TitleColor_Head);
            content.text(DssRef.lang.Tutorial_AdvisorDescription);

            content.newLine();
            content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbText(DssRef.lang.GameMenu_Resume) }, new RbAction(CloseMenu))
            {
                fillWidth = true
            });

            endTutorialButton(content);

            completeMenu(content);
        }

        public void pauseMenu()
        {
            openMenu();
            RichBoxContent content = new RichBoxContent();
           
            content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                new RbImage(SpriteName.WarsHudIconReturn),
                        new RbSpace(),
                new RbText(DssRef.lang.GameMenu_Resume) }, new RbAction(CloseMenu))
                {
                    fillWidth = true
                });

            HudLib.WishListButton(content);


            if (Ref.netSession.IsHostingMultiplayer)
            {
                PlayerHud_HeadOptions.SpeedOptions(DssRef.state.LocalHost(), content, false, true);
            }

            if (!PlatformSettings.STEAM_DEMO && 
                DssRef.settings.playType == GameState.PlayStateType.Play)
            {
                if (DssRef.state.LocalHost().tutorial != null)
                { //TODO yes no dialogue
                    endTutorialButton(content);
                }

                if (DssRef.state.host)
                {
                    content.newLine();
                    content.Add(new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember> {
                        new RbImage(SpriteName.WarsHudIconSave),
                        new RbSpace(),
                        new RbText( DssRef.todoLang.Hud_QuickSave) }, 
                        new RbAction1Arg<bool>(saveGameState, false),
                        new RbTooltip_Text(DssRef.todoLang.Hud_QuickSave_Description))
                    {
                        fillWidth = false
                    });
                    content.Add(new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember> {
                        new RbImage(SpriteName.WarsHudIconSave),
                        new RbSpace(0.5f),
                        new RbImage(SpriteName.InterfaceTextInput),
                        new RbSpace(),
                        new RbText(DssRef.todoLang.Hud_SaveAs) },
                        new RbAction2Arg<string, StackOption>(menu.OpenMenu, UnderMenu_SaveAs, StackOption.Stack),
                        new RbTooltip_Text(DssRef.todoLang.Hud_SaveAs_Description))
                    {
                        fillWidth = false
                    });
                }
                content.newLine();

                content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                    new RbImage(SpriteName.SteamIcon),
                    new RbSpace(),
                    new RbImage(SpriteName.WarsHudIconNetwork),
                    new RbSpace(),
                    new RbText(DssRef.lang.Multiplayer_Invite)
                    }, new RbAction(Ref.netSession.Invite), new RbTooltip_Text(DssRef.lang.Steam_OpenSteamOverlay))
                {
                    fillWidth = true
                });

                content.newLine();

                content.Add(new ArtButton(RbButtonStyle.Primary, HudLib.AddMoreArrowToButton(new List<AbsRichBoxMember> {
                    new RbImage(SpriteName.MenuPixelIconManual),
                    new RbSpace(),
                    new RbText(DssRef.lang.GameManual)
                    }), new RbAction2Arg<string, StackOption>(menu.OpenMenu, Manual_Main, StackOption.Stack))
                    {
                        fillWidth = true
                    });


//#if DEBUG
                content.newLine();
                content.Add(new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember> { new RbText(DssRef.lang.GameMenu_NextSong) }, new RbAction(() => { Ref.music.debugNext(); CloseMenu(); }))
                    {
                        fillWidth = true
                    });
//#endif
            }

            if (DssRef.state.IsLocalMultiplayer())
            {
                content.newLine();
                DssRef.storage.multiplayerGameSpeedToMenu(content, menu);
            }

            
            content.newLine();
            Ref.gamesett.volumeOptions(content);

            content.newParagraph();
            content.Add(new ArtButton(RbButtonStyle.Primary, HudLib.AddMoreArrowToButton(new List<AbsRichBoxMember> {
                new RbImage(SpriteName.WarsHudIconSettings),
                new RbSpace(),
                new RbText(DssRef.lang.Lobby_Category_Options)
            }), new RbAction2Arg<string, StackOption>(menu.OpenMenu, UnderMenu_Options, StackOption.Stack))
            { 
                fillWidth = true,
            });

            //SettingsToMenu(content, menu, false);
            foreach (var p in DssRef.state.localPlayers)
            {
                if (DssRef.state.localPlayers.Count > 1)
                {
                    content.h2(p.Name, HudLib.TitleColor_Name);
                }
                content.newLine();
                content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbText(DssRef.lang.InputActionName_ToggleHudDetail) },
                    p.hud.maxHudProperty));
                content.newLine();
                content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbText(DssRef.lang.InputActionName_MiniMap) },
                    p.hud.minimapProperty));
                
            }
            content.newLine();
            content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbText(Ref.langOpt.GameSettings_DisplayInputHelp) },
                DisplayInputHelpProperty));

            content.newParagraph();
            content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                new RbImage(SpriteName.InterfaceIconCamera),
                new RbSpace(),
                new RbText(Ref.langOpt.Settings_StoreCameraPosition)
            }, new RbAction(() => { DssRef.state.LocalHost().storedCameraPos = XGuide.LocalHost.view.Camera.GetStoredPosition(); })));

            if (DssRef.state.LocalHost().storedCameraPos.hasValue)
            {
                //content.newLine();
                content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                new RbImage(SpriteName.InterfaceIconCamera),
                new RbSpace(),
                new RbText(Ref.langOpt.Settings_LoadCameraPosition)
                }, new RbAction(() => {
                    CloseMenu();
                    XGuide.LocalHost.view.Camera.ResetToPosition(DssRef.state.LocalHost().storedCameraPos);
                    DssRef.state.LocalHost().gameControls.map.loadCamPos();

                })));
            }
            content.newParagraph();
            content.Add(new RbSeperationLine());

            content.newLine();
            content.Add(new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember> { 
                new RbImage(SpriteName.EditorRemoveCross),
                new RbSpace(),
                new RbText(DssRef.lang.GameMenu_ExitGame) }, 
                new RbAction(exit, RbSoundType.Back))
            {
                fillWidth = true
            });

            if (!PlatformSettings.STEAM_DEMO && 
                DssRef.settings.playType == GameState.PlayStateType.Play &&
                DssRef.state.host)
            {
                content.newLine();
                content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                    
                    new RbImage(SpriteName.WarsHudIconSave),
                        new RbSpace(0.5f),
                    new RbImage(SpriteName.EditorRemoveCross),
                        new RbSpace(),
                    new RbText(DssRef.lang.Hud_SaveAndExit) }, new RbAction(saveAndExit, RbSoundType.Back))
                {
                    fillWidth = true
                });
            }
            completeMenu(content);
           
        }

        void endTutorialButton(RichBoxContent content)
        {
            content.newLine();

            bool inAdvisorMode = true;
            foreach (var p in DssRef.state.localPlayers)
            {
                if (p.tutorial != null)
                {
                    inAdvisorMode = p.tutorial.AdvisorMode();
                    break;
                }
            }

            content.Add(new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember> {
                        new RbText(inAdvisorMode? DssRef.lang.Tutorial_EndAdvisor : DssRef.lang.Tutorial_EndTutorial) }, new RbAction(endTutorial))
            {
                fillWidth = true
            });
        }

        bool DisplayInputHelpProperty(object tag, bool set, bool value)
        {
            if (set)
            {
                Ref.gamesett.displayInputHelp = value;
                Ref.gamesett.settingsHasChanged = true;

                foreach (var p in DssRef.state.localPlayers)
                {
                    p.hud.inputHelp.refreshUpdate(p);
                }
            }
            return Ref.gamesett.displayInputHelp;
        }

        public static void SettingsToMenu(RichBoxContent content, RichMenu menu, bool lobby)
        {
            //Ref.gamesett.volumeOptions(content);

            if (lobby)
            {
                content.newParagraph();
                content.h2(DssRef.lang.Settings_Title_Monitor, HudLib.TitleColor_Head); 
                Ref.gamesett.monitorOptions(content, menu);

                content.newParagraph();
            }

            //content.newParagraph();
            content.h2(DssRef.lang.Settings_Title_Graphics, HudLib.TitleColor_Head);
            Ref.gamesett.graphicsOptions(content, menu);

            content.newParagraph();
            content.h2(DssRef.lang.Settings_Title_Input, HudLib.TitleColor_Head);
            content.newLine();
            content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbText(DssRef.lang.Settings_PanOnZoom) }, Ref.gamesett.panOnZoomProperty));

            content.newLine();
            content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbText(Ref.langOpt.Input_LockMouseToWindow) },
                Ref.gamesett.LockMouseProperty));
            
            if (Screen.PcDisplayMode != WindowDisplayMode.Windowed || Ref.gamesett.lockMouseToWindow)
            {
                var edgePushOptions = new DropDownBuilder("edge push");
                
                for (MouseEdgePush opt = 0; opt < MouseEdgePush.NUM; opt++)
                {
                    string caption;
                    switch (opt)
                    {
                        default:
                            caption = Ref.langOpt.Input_NoControl;
                            break;
                        case MouseEdgePush.Passive:
                            caption = Ref.langOpt.Input_PassiveControl;
                            break;
                        case MouseEdgePush.Active:
                            caption = Ref.langOpt.Input_ActiveControl;
                            break;

                    }

                    edgePushOptions.AddOption(caption, opt == Ref.gamesett.edgePush, opt == MouseEdgePush.Active,
                        new RbAction1Arg<MouseEdgePush>((MouseEdgePush opt) =>
                        {
                            Ref.gamesett.edgePush = opt;
                            Ref.gamesett.settingsHasChanged = true;
                            menu.CloseDropDown();
                        }, opt), null);
                }
                edgePushOptions.Build(content, SpriteName.NO_IMAGE, Ref.langOpt.Input_MouseEdgePush_Title, menu);

            }

            HudLib.Label(content, SpriteName.MouseScroll, DssRef.lang.Settings_ScrollSensitivity_Game);
            content.space();
            content.Add(new RbDragButton(new DragButtonSettings(0.1f, 10, 0.1f), Ref.gamesett.scrollGameProperty, true));

            HudLib.Label(content, SpriteName.MouseScroll, DssRef.lang.Settings_ScrollSensitivity_Menu);
            content.space();
            content.Add(new RbDragButton(new DragButtonSettings(0.1f, 10, 0.1f), Ref.gamesett.scrollMenuProperty, true));

            HudLib.Label(content, SpriteName.ArrowKeys, Ref.langOpt.Settings_KeyMapPanSpeed);
            content.space();
            content.Add(new RbDragButton(new DragButtonSettings(0.1f, 4, 0.1f), Ref.gamesett.panSpeedProperty, true));

            HudLib.Label(content, SpriteName.NO_IMAGE, string.Format(DssRef.lang.Language_LabelAndText_Colon, Ref.langOpt.GameSettings_InputSmoothing, Ref.langOpt.MouseButtonAction_Pan));
            content.space();
            content.Add(new RbDragButton(new DragButtonSettings(0.0f, 1f, 0.1f), Ref.gamesett.panSmoothingProperty, true));

            HudLib.Label(content, SpriteName.NO_IMAGE, string.Format(DssRef.lang.Language_LabelAndText_Colon, Ref.langOpt.GameSettings_InputSmoothing, DssRef.lang.ButtonAction_Zoom));
            content.space();
            content.Add(new RbDragButton(new DragButtonSettings(0.0f, 0.9f, 0.1f), Ref.gamesett.zoomSmoothingProperty, true));

            content.newLine();
            content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbImage(SpriteName.Mouse, 0.8f), new RbSpace(), new RbText(Ref.langOpt.MouseSettings_Title) },
                new RbAction2Arg<string, StackOption>(menu.OpenMenu, UnderMenu_Options_Mouse, StackOption.Stack)));
            content.newLine();
            content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbImage(SpriteName.Keyboard, 0.8f), new RbSpace(), new RbText(Ref.langOpt.KeyboardSettings_Title) },
                new RbAction2Arg<string, StackOption>(menu.OpenMenu, UnderMenu_Options_Keyboard, StackOption.Stack)));

            content.newParagraph();
            content.h2(DssRef.lang.Settings_Title_Gameplay, HudLib.TitleColor_Head);

            if (!PlatformSettings.STEAM_DEMO)
            {
                content.newLine();
                content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbText(DssRef.lang.GameMenu_AutoSave) }, autoSaveProperty));

                if (DssRef.storage.autoSave)
                {
                    content.newLine();
                    HudLib.Label(content, SpriteName.WarsHudIconChildArrow, DssRef.lang.AutoSaveTime);
                    content.newLine();
                    foreach (var interval in AutoSaveIntervalOptions)
                    {
                        content.Add(new ArtOption(interval == DssRef.storage.autoSaveInterval_Minutes, new List<AbsRichBoxMember> { new RbText(interval.ToString()) }, new RbAction1Arg<int>((int selected) =>
                        {
                            DssRef.storage.autoSaveInterval_Minutes = selected;
                            DssRef.storage.Save(null);
                        }, interval), new RbTooltip_Text(DssRef.lang.Hud_Time_Minutes)));
                    }
                    content.newParagraph();
                }
                else
                { 
                    content.newLine();
                }

                if (lobby)
                {
                    //if (DssRef.storage.metaProgression.totalGameTimeMinutes >= 15)
                    {
                        
                        content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbText(string.Format(DssRef.lang.GameMenu_UseSpeedX, DssConst.MaxSpeedOption)) }, speed5Property));
                    }
                    content.newLine();
                    content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbText(DssRef.lang.GameMenu_BlockImportAchievements) }, blockImportAchievementsProperty));
                }
            }

            
            //content.newLine();
            //content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbText(".Low memory garbarge collecting") }, Ref.gamesett.lowGCProperty));
            content.newLine();
            HudLib.Label(content, DssRef.lang.Settings_Blood);
            content.space();
            RbDragButton.RbDragButtonGroup(content, new List<float> { 100 }, new DragButtonSettings(0, GameSettings.MaxBlood, 10), Ref.gamesett.bloodProperty, false);

            content.newLine();
            muteDisconnect(content);

            content.newLine();
            content.Add(new RbText(Ref.langOpt.Settings_ControllerVibration + ":", HudLib.TitleColor_Label));
            content.space();
            RbDragButton.RbDragButtonGroup(content, new List<float> { 100 }, new DragButtonSettings(0, 100, 10), Ref.gamesett.vibrationProperty, false);

            bool autoSaveProperty(object tag, bool set, bool value)
            {
                if (set)
                {
                    DssRef.storage.autoSave = value;

                    DssRef.storage.Save(null);
                }
                return DssRef.storage.autoSave;
            }

            bool speed5Property(object tag, bool set, bool value)
            {
                if (set)
                {
                    DssRef.storage.speed5x = value;

                    DssRef.storage.Save(null);
                }
                return DssRef.storage.speed5x;
            }

            bool blockImportAchievementsProperty(object tag, bool set, bool value)
            {
                if (set)
                {
                    DssRef.storage.blockImportAchievements = value;

                    DssRef.storage.Save(null);
                }
                return DssRef.storage.blockImportAchievements;
            }

            content.newParagraph();
            content.h2(DssRef.lang.Multiplayer_Title, HudLib.TitleColor_Head);
            content.newLine();
            new NetworkSettingsMenu(menu, false).multiplayerSettingsMenuContent(content);
        }

        static void muteDisconnect(RichBoxContent content)
        {
            content.Add(new ArtCheckbox(new List<AbsRichBoxMember>{
                new RbImage(SpriteName.PixController1),
                new RbSpace(0.5f),
                new RbText(Ref.langOpt.GameSettings_MuteControllerDisconnect)
            }, Ref.gamesett.muteControllerDisconnectProperty));
        }


        static InputActionType CurrentEditInput;

        public static void keyboardOptions(RichMenu menu, bool lobby)
        {
            RichBoxContent content = new RichBoxContent();
            HudLib.returnButton(content, menu, true, lobby ? null : DssRef.state.menuSystem.CloseMenu);

            content.h1(Ref.langOpt.KeyboardSettings_Title, HudLib.TitleColor_Head);

            var map = Ref.gamesett.keyboardMap;
            var list = map.listInputs(true);
            foreach (InputActionType input in list)
            {
                IButtonMap button = null;
                map.getset(input, ref button, false);

                content.newLine();
                content.Add(new RbText(LangLib.InputActionName(input), HudLib.TitleColor_Label));
                content.space();

                content.Add(new ArtButton(RbButtonStyle.Primary, KeyTypeButtonContent(button.ButtonName, button.Icon), 
                    new RbAction1Arg<InputActionType>(
                    (InputActionType action) => {
                        CurrentEditInput = action;
                        menu.OpenMenu(UnderMenu_Options_Keyboard_Key,  StackOption.Stack);
                    }, input)));
            }

            menu.Refresh(content, null);
        }

        public static void listMapOptions(RichMenu menu, bool lobby)
        {

            RichBoxContent content = new RichBoxContent();
            HudLib.returnButton(content, menu, true, lobby ? null : DssRef.state.menuSystem.CloseMenu);

            content.h1(LangLib.InputActionName(CurrentEditInput), HudLib.TitleColor_Head);

            var map =Ref.gamesett.keyboardMap;

            var availableKeyboardKeys = VikingEngine.Input.Keyboard.AllMappableKeys();

            foreach (Keys key in availableKeyboardKeys)
            {
                content.Add(new ArtButton(RbButtonStyle.Primary, KeyTypeButtonContent(key.ToString(), Input.KeyboardButtonMap.GetKeySprite(key)),
                    new RbAction2Arg<RichMenu, Keys>(onKeyBoardKeySelect, menu, key)));
            }


            //layout.End();

            //inKeyMapsMenu = true;
            //mappingFor = input;
            //layout.OnDelete += closingOptionsMenuEvent;

            menu.Refresh(content);
            new VikingEngine.DSSWars.Players.PlayerControls.KeyMapListener(menu);
        }

        public static void onKeyBoardKeySelect(RichMenu menu, Keys key)
        {
            IButtonMap map = new KeyboardButtonMap(key);
            Ref.gamesett.keyboardMap.getset(CurrentEditInput, ref map, true);
            menu.OpenMenu(UnderMenu_Options_Keyboard, StackOption.ClearStack);
        }

        static List<AbsRichBoxMember> KeyTypeButtonContent(string name, SpriteName icon)
        {
            List<AbsRichBoxMember> buttonContent = new List<AbsRichBoxMember>();
            if (icon != SpriteName.KeyUnknown &&
                icon != SpriteName.NO_IMAGE)
            {
                buttonContent.Add(new RbImage(icon));
            }
            else
            {
                buttonContent.Add(new RbText(name));
            }

            return buttonContent;
        }

        public static void mouseOptions(RichMenu menu, bool lobby)
        {
            RichBoxContent content = new RichBoxContent();

            HudLib.returnButton(content, menu, true, lobby ? null : DssRef.state.menuSystem.CloseMenu);

            content.h1(Ref.langOpt.MouseSettings_Title, HudLib.TitleColor_Head);

            // Map of available actions and their display names
            Dictionary<MouseButtonAction, string> mouseActions = new Dictionary<MouseButtonAction, string>()
            {
                { MouseButtonAction.None, Ref.langOpt.MouseButtonAction_None },
                { MouseButtonAction.Select, Ref.langOpt.MouseButtonAction_Select },
                { MouseButtonAction.Cancel, Ref.langOpt.MouseButtonAction_Cancel },
                { MouseButtonAction.Pan, Ref.langOpt.MouseButtonAction_Pan },
                { MouseButtonAction.PanAndCancel, Ref.langOpt.MouseButtonAction_PanAndCancel },
                { MouseButtonAction.PanAndOrder, Ref.langOpt.MouseButtonAction_PanAndOrder },
                { MouseButtonAction.PanAndOrderAndCancel, Ref.langOpt.MouseButtonAction_PanAndOrderAndCancel },
                { MouseButtonAction.Order, Ref.langOpt.MouseButtonAction_Order },
            };

            // Local helper method for one dropdown
            void AddMouseButtonDropdown(MouseButton button, SpriteName icon, string label)
            {
                DropDownBuilder dropDown = new DropDownBuilder(label);

                MouseButtonAction currentAction = Ref.gamesett.keyboardMap.GetMouseAction(button);

                foreach (var kv in mouseActions)
                {
                    dropDown.AddOption(
                        kv.Value,
                        kv.Key == currentAction,
                        kv.Key == MouseButtonAction.Select,
                        new RbAction1Arg<MouseButtonAction>((MouseButtonAction action) =>
                        {
                            Ref.gamesett.keyboardMap.SetMouseAction(button, action);
                            Ref.gamesett.settingsHasChanged = true;
                            menu.CloseDropDown();
                        }, kv.Key),
                        null
                    );
                }

                dropDown.Build(content, icon, label, menu);
            }
            
            // Add dropdowns for each mouse button
            AddMouseButtonDropdown(MouseButton.Left, SpriteName.MouseButtonLeft, Ref.langOpt.MouseButton_Left);
            AddMouseButtonDropdown(MouseButton.Right, SpriteName.MouseButtonRight, Ref.langOpt.MouseButton_Right);
            AddMouseButtonDropdown(MouseButton.Middle, SpriteName.MouseButtonMiddle, Ref.langOpt.MouseButton_Middle);
            AddMouseButtonDropdown(MouseButton.X1, SpriteName.MouseButtonX1, Ref.langOpt.MouseButton_X1);
            AddMouseButtonDropdown(MouseButton.X2, SpriteName.MouseButtonX2, Ref.langOpt.MouseButton_X2);

            menu.Refresh(content);
        }

       

        void endTutorial()
        {
            foreach (var p in DssRef.state.localPlayers)
            {
                p.tutorial?.EndCurrentTutorialMode();
            }
            CloseMenu();
        }

        public void debugMenu()
        {
            openMenu();

            RichBoxContent content = new RichBoxContent();

            content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbText(DssRef.lang.GameMenu_Resume) }, new RbAction(CloseMenu))
            {
                fillWidth = true
            });
            content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbText($"Next event ({DssRef.state.events.StoryIndex()})") }, new RbAction(()=> { 
                DssRef.state.events.TestNextEvent();
                CloseMenu();
            })));
            content.newLine();
            content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbText("Find city from id (broken)") }, new RbAction(beginFindCityId))
            {
                fillWidth = true
            });
            content.newLine();
            content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbText("Enter battle lab") }, 
                new RbAction(()=>
                {
                    DssRef.state.LocalHost().EnterBattleLab();
                    CloseMenu();
                }))
            {
                fillWidth = true
            });

            content.newParagraph();
            content.h2("Food calculator");
            content.text("To reach 1000 food:");

            content.newParagraph();
            content.text(DssRef.lang.BuildingType_Orchard, HudLib.TitleColor_TypeName);
            content.newLine();
            
            float collectCount = 1000f/ DssConst.OrchidFoodAmount;
            HudLib.LabelAndText(content, SpriteName.WarsResource_Water, DssRef.lang.Resource_TypeName_Water, (collectCount * (DssConst.OrchardWaterCost)).ToString());
            HudLib.LabelAndText(content, SpriteName.LittleStatsTime, DssRef.lang.BuildHud_WorkTime, (collectCount * (DssConst.WorkTime_Plant + DssConst.WorkTime_PluckOrchards)).ToString());


            content.newParagraph();
            content.text(DssRef.lang.Resource_TypeName_Wheat, HudLib.TitleColor_TypeName);
            content.newLine();

            collectCount = 1000f / DssConst.WheatFoodAmount;
            float craftCount = 1000f / CraftResourceLib.FoodCraftAmount;
            HudLib.LabelAndText(content, SpriteName.WarsResource_Water, DssRef.lang.Resource_TypeName_Water, (collectCount * DssConst.PlantWaterCost + craftCount * CraftResourceLib.FoodWaterUsage).ToString());

            float workSeconds = collectCount * (DssConst.WorkTime_Plant + DssConst.WorkTime_GatherFoil_FarmCulture);
            float fuel = CraftResourceLib.FoodFuelUsage / (float)CraftResourceLib.FoodCraftAmount * craftCount;

            workSeconds += fuel * DssConst.WorkTime_Craft;
        
            HudLib.LabelAndText(content, SpriteName.LittleStatsTime, DssRef.lang.BuildHud_WorkTime, workSeconds.ToString());
            HudLib.LabelAndText(content, SpriteName.WarsResource_Fuel, DssRef.lang.Resource_TypeName_Fuel, fuel.ToString());

            completeMenu(content);
            //GuiLayout layout = new GuiLayout("DEBUG", menu);
            //{
            //    DssRef.state.localPlayers[0].debugMenu(layout);
            //}
            //layout.End();
        }

        void beginFindCityId()
        {
            CloseMenu();
            new TextInputScene("City id", findCityIdEvent);
            //var reciever = new TextInputState(string.Empty, findCityIdEvent, null);
            //SteamInputManager.tryOpenSteamKeyboard(reciever);
        }
        void findCityIdEvent(string result, object tag)
        {
            //Engine.Screen.SetupSplitScreen(DssRef.state.localPlayers.Count);
            if (int.TryParse(result, out int id) &&  DssRef.world.cities.TryGetIndex(id, out var city))
            { 
                DssRef.state.LocalHost().gameControls.map.setCameraPos(city.maptilePos);
            }
            
        }
        public void beginEditName()
        {
            var reciever = new TextInputState(saveFileName, NameEditEvent, null);
            SteamInputManager.tryOpenSteamKeyboard(reciever);
        }
        void NameEditEvent(string result, object tag)
        {
            if (!string.IsNullOrEmpty(result))
            {
                saveFileName = FilePath.SanitizeFileName(result);
            }
            menu.needRefresh = true;
        }

        public void controllerLost()
        {
            pauseMenu();

        }

        public bool IsOpen()
        { 
            return menu != null;
        }
    }
}
