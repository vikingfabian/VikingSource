using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.Core.DSSWars.UserGeneratedContent;
using VikingEngine.DataStream;
using VikingEngine.DSSWars.GameState.MapEditor;
using VikingEngine.DSSWars.Interface.MapObjMenu;
using VikingEngine.DSSWars.Map.Generate;
using VikingEngine.DSSWars.Map.Map2;
using VikingEngine.DSSWars.Map.MapLib;
using VikingEngine.DSSWars.Map.Settings;
using VikingEngine.DSSWars.Presentation;
using VikingEngine.Engine;
using VikingEngine.EngineSpace.HUD.RichBox.Artistic;
using VikingEngine.Graphics;
using VikingEngine.HUD.RichBox;
using VikingEngine.HUD.RichBox.Artistic;
using VikingEngine.HUD.RichMenu;
using VikingEngine.Input;
using VikingEngine.LootFest.Map.Terrain;
using VikingEngine.LootFest.Players;
using VikingEngine.SteamWrapping;
using static VikingEngine.PJ.Bagatelle.BagatellePlayState;

namespace VikingEngine.DSSWars.GameState.MapEditor2.IconEditor
{
    enum Map2GeneratorTab
    { 
        File,
        //Setup,
        Nodes,        
        Icon,        
        Bioms,        
        CityPlacements,
        Complete,
        NUM
    }

    enum Map2GeneratorSubTab
    {
        Generate,
        Paint,
        Heightmap,
        Processing,
        NUM
    }

    

    class IconEditorDisplay
    {
        public Map2GeneratorTab tab = 0;
        public RichMenu menu;
        IconEditorScene state;
        public Vector2 topRight;
        public ImageGroup2D loadingDisplay;
        static readonly List<float> MapSizeAdd = new List<float> { 8, 64, 1024 };

        Map2GeneratorSubTab subTab = Map2GeneratorSubTab.Generate;

        public IconEditorDisplay(IconEditorScene state)
        { 
            this.state = state;
            var area = Screen.SafeArea;
            area.Width = Screen.IconSize * 8;

            topRight = area.RightTop;
            topRight.X += Engine.Screen.BorderWidth;

            menu = new RichMenu(HudLib.RbSettings, area, new Vector2(10), RichMenu.DefaultRenderEdge, ImageLayers.Top2, new PlayerData(PlayerData.AllPlayers));
            menu.addBackground(HudLib.HudMenuBackground, ImageLayers.Top2_Back);


            TextG loadingText = new TextG(LoadedFont.Regular, Engine.Screen.Area.PercentToPosition(0.5f, 0.2f), Screen.TextSizeV2 * 2f, Align.CenterAll, DssRef.lang.Hud_Loading, Color.White, ImageLayers.Top0_Front, true);
            var loadArea = loadingText.GetArea();
            loadArea.Size.X += Screen.IconSize * 0.5f;
            Graphics.Image loadingSpinner = new Image(SpriteName.WhiteArea, loadArea.RightCenter, Screen.IconSizeV2 * 0.6f, ImageLayers.Top1_Front, true);
            loadArea.Size.X += Screen.IconSize * 0.5f;
            loadArea.AddRadius(Screen.IconSize * 0.5f);

            Graphics.Image loadingBg = new Image(SpriteName.WhiteArea, loadArea.Position, loadArea.Size, ImageLayers.Top1_Back, false);
            loadingBg.ColorAndAlpha(Color.Black, 0.2f);

            new Motion2d(MotionType.ROTATE, loadingSpinner, new Vector2(MathHelper.Tau * 0.5f), MotionRepeate.Loop, 1000, true);

            loadingDisplay = new ImageGroup2D(new List<AbsDraw2D> { loadingText, loadingSpinner, loadingBg });
            loadingDisplay.Hide();

            refreshMenu();
        }

        public void update(ref bool mouseOver)
        {
            menu.updateMouseInput(ref mouseOver);
            if (menu.needRefresh)
            {
                refreshMenu();
            }
        }

        public void refreshMenu()
        {
            iconMenu();            
        }

        void iconMenu()
        {
            RichBoxContent content = new RichBoxContent();
            content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbImage(SpriteName.Undo) },
                new RbAction(state.undo), new RbTooltip_Text(DssRef.lang.Hud_Undo), state.editHistory.CanUndo));

            content.newParagraph();
            content.h1("Map 2.0 - Icon editor", HudLib.TitleColor_Head);

            content.newLine();
            content.Add(new ArtButton(RbButtonStyle.Primary,
                       new List<AbsRichBoxMember> { new RbText("Generate all") }, 
                       new RbAction2Arg<Map2Pass, Map2Pass>(state.generatePass, 0, Map2Pass.IconCities)));
           

            content.newParagraph();

            var tabs = new List<ArtTabMember>();
            {
                for (Map2GeneratorTab tabType = 0; tabType < Map2GeneratorTab.NUM; tabType++)
                {
                    tabs.Add(new ArtTabMember(new List<AbsRichBoxMember> { new RbText(tabType.ToString()) }));
                }

                var tabGroup = new ArtTabgroup(tabs, (int)tab, (int ix) =>
                {
                    tab = (Map2GeneratorTab)ix;
                    
                }, null);

                content.Add(tabGroup);
            }
            state.tool?.refreshTools(tab);
            content.newLine();

            switch (tab)
            {
                case Map2GeneratorTab.File:
                    tab_file(content);
                    break;

                case Map2GeneratorTab.Nodes:
                    tab_nodes(content);
                    break;

                case Map2GeneratorTab.Icon:
                    tab_Icon(content);
                    break;

                case Map2GeneratorTab.Bioms:
                    content.Add(new ArtButton(RbButtonStyle.Primary,
                       new List<AbsRichBoxMember> { new RbText(DssRef.lang.MapGenerator_GenerateAction) },
                       new RbAction2Arg<Map2Pass, Map2Pass>(state.generatePass, Map2Pass.Bioms, Map2Pass.Bioms), null, state.generator.currentPass < Map2Pass.ScaleUp));

                    if (state.generator.currentPass > Map2Pass.NodeGrid && state.generator.currentPass < Map2Pass.ScaleUp)
                    {
                        paintHud(content, true , false, false, true, false);
                    }
                    break;

                case Map2GeneratorTab.CityPlacements:


                    HudLib.Label(content, DssRef.todoLang.MapEditor_SpaceBetween);
                    content.space();
                    RbDragButton.RbDragButtonGroup(content, new List<float> { 4 }, new DragButtonSettings(4, 16, 1), state.generator.generateSettings.SpaceBetweenCitiesProperty, false);

                    content.newLine();
                    HudLib.Label(content, DssRef.todoLang.MapEditor_PercentageFill);
                    content.space();
                    RbDragButton.RbDragButtonGroup(content, new List<float> { 20 }, new DragButtonSettings(5, 100, 5), state.generator.generateSettings.CityPlacementPercProperty, false);
                    content.newLine();
                    content.Add(new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember> {
                        new RbImage(SpriteName.WarsHudIconReset),
                        new RbSpace(0.5f),
                        new RbText(DssRef.lang.Settings_ResetToDefault)
                        }, new RbAction1Arg<Map2GeneratorTab>(state.generator.generateSettings.ResetToDefault, tab)));


                    content.newParagraph();
                    content.Add(new ArtButton(RbButtonStyle.SuperPrimary,
                       new List<AbsRichBoxMember> { new RbText(DssRef.lang.MapGenerator_GenerateAction, HudLib.HeadBarTextColor_Beige) },
                       new RbAction2Arg<Map2Pass, Map2Pass>(state.generatePass, Map2Pass.IconCities, Map2Pass.IconCities), null, state.generator.currentPass < Map2Pass.ScaleUp));
                    break;

                case Map2GeneratorTab.Complete:
                    if (state.generator.currentPass < Map2Pass.ScaleUp)
                    {
                        content.Add(new ArtButton(RbButtonStyle.Primary,
                           new List<AbsRichBoxMember> { new RbText(DssRef.todoLang.MapEditor_PostProcessMap) },
                           new RbAction2Arg<Map2Pass, Map2Pass>(state.generatePass, Map2Pass.ScaleUp, Map2Pass.PostNoise), null, state.generator.currentPass < Map2Pass.ScaleUp));
                    }
                    else
                    {
                        content.Add(new ArtButton(RbButtonStyle.Primary,
                           new List<AbsRichBoxMember> { new RbImage(SpriteName.Undo), new RbSpace(0.5f), new RbText(DssRef.todoLang.MapEditor_RevertToIcon) },
                           new RbAction(state.revertToIconPass)));
                    }
                    
                    content.newLine();
                    content.Add(new ArtButton(RbButtonStyle.Primary,
                          new List<AbsRichBoxMember> { new RbText(DssRef.todoLang.MapEditor_OpenDetailEditor) },
                          new RbAction(() =>
                          {
                              new StartDetailEditor(new MapBackgroundLoading(state.generator));
                          }), null, state.generator.currentPass >= Map2Pass.Icon));
                    
                    content.newLine();
                    content.Add(new ArtButton(RbButtonStyle.Primary,
                          new List<AbsRichBoxMember> { new RbText(DssRef.todoLang.Hud_Play) },
                          new RbAction(() =>
                          {
                              var exitState = new ExitToLobby(true, false);
                              exitState.mapBackgroundLoading = new MapBackgroundLoading(state.generator) { customMap = true };
                              //if (customEditorMap)
                              //{
                              //    metaData.mapScale = generateSettings.mapScale;
                              //}

                          }), null, state.generator.currentPass >= Map2Pass.Icon));


                    break;
            }


            menu.Refresh(content);
        }

        //public void processMenu()
        //{
        //    menu.menuStack.Add("process");
        //    updateProcessPage();
        //}

        public void updateProcessPage()
        {
            RichBoxContent content = new RichBoxContent();

            if (Ref.steam.InWorkshopUploadProgress())
            {
                Ref.steam.WorkshopUploadToHud(content);
            }
            else
            {
                switch (state.process)
                {
                    case ProcessState.Loading:
                        content.text(DssRef.lang.Hud_Loading);
                        break;
                    case ProcessState.Saving:
                        content.text(DssRef.todoLang.Hud_Saving);
                        break;
                }
                
            }
            menu.Refresh(content);
        }

        //public void onProcessComplete()
        //{
        //    menu.menuStack.Clear();
        //    refreshMenu();
        //}

        private void tab_file(RichBoxContent content)
        {
            content.h2(DssRef.todoLang.Hud_Setup, HudLib.TitleColor_Head2);
            content.newLine();
            content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbText(DssRef.lang.MapGenerator_Terrain_CustomSize) }, state.generator.generateSettings.CustomSizeProperty));

            if (state.generator.generateSettings.mapScale.bCustomSize)
            {
                content.newLine();
                content.Add(new RbText(DssRef.lang.Hud_Vector_X + ":", HudLib.TitleColor_Label));
                content.space();
                RbDragButton.RbDragButtonGroup(content, MapSizeAdd, new DragButtonSettings(MapScale.CustomMapSize_Min, MapScale.CustomMapSize_Max, 8), state.generator.generateSettings.MapXProperty, false);

                content.newLine();
                content.Add(new RbText(DssRef.lang.Hud_Vector_Y + ":", HudLib.TitleColor_Label));
                content.space();
                RbDragButton.RbDragButtonGroup(content, MapSizeAdd, new DragButtonSettings(MapScale.CustomMapSize_Min, MapScale.CustomMapSize_Max, 8), state.generator.generateSettings.MapYProperty, false);

                content.text(state.generator.generateSettings.mapScale.SizeString(), HudLib.InfoYellow_Light);

            }
            else
            {

                DropDownBuilder mapSzOptions = new DropDownBuilder("mapSz");
                {
                    for (MapSizeCategory sz = 0; sz < MapSizeCategory.NUM; ++sz)
                    {
                        mapSzOptions.AddOption(new MapScale(sz).SizeString(), sz == state.generator.generateSettings.mapScale.sizeCategory, sz == MapSizeCategory.Medium,
                            new RbAction1Arg<MapSizeCategory>((MapSizeCategory selected) =>
                            {
                                state.generator.generateSettings.mapScale.sizeCategory = selected;
                                state.generator.generateSettings.mapScale.customMapSize = DssRef.storage.ruleset.mapSize.Size(false);
                                menu.CloseDropDown();

                            }, sz), null);
                    }
                    mapSzOptions.Build(content, SpriteName.NO_IMAGE, DssRef.lang.Lobby_MapSizeTitle, menu);
                }
            }
            content.newLine();
            content.Add(new ArtButton(RbButtonStyle.Primary,
                       new List<AbsRichBoxMember> { new RbText(DssRef.todoLang.MapEditor_NewMap) },
                       new RbAction2Arg<Map2Pass, Map2Pass>(state.generatePass, 0, Map2Pass.NodeGrid)));

            content.newParagraph();
            content.Add(new RbSeperationLine());

            content.h2(DssRef.todoLang.Hud_Storage, HudLib.TitleColor_Head2);
            content.newLine();
            var editButton = new ArtButton(RbButtonStyle.Outline, new List<AbsRichBoxMember> { new RbImage(SpriteName.InterfaceTextInput) },
                        new RbAction(beginEditName), null);
            content.Add(editButton);
            content.Add(new RbText(state.iconMeta.name, Color.LightYellow));
            content.space();
            DataStream.FilePath path, iconPath;
            state.storage.SavePath(state.iconMeta.name, out path, out iconPath);
            content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                new RbImage(SpriteName.WarsHudIconSave, 0.8f), new RbSpace(),
                new RbText(DssRef.lang.Hud_Save) }, new RbAction(state.saveIconMap),
                new RbTooltip_Text(LoadContent.CheckCharsSafety(path.CompleteDirectory, LoadedFont.Regular)), state.generator.currentPass >= Map2Pass.Icon));
            content.newLine();
            content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                new RbImage(SpriteName.WarsHudIconOpen, 0.8f), new RbSpace(),
                new RbText(DssRef.todoLang.Hud_Load) }, new RbAction(beginListSaves),
                new RbTooltip_Text(LoadContent.CheckCharsSafety(path.CompleteDirectory, LoadedFont.Regular)), true));


            content.newParagraph();
            content.Add(new RbSeperationLine());

            if (Ref.steam.isInitialized)
            {
                content.h2(DssRef.todoLang.ContentSource_Workshop, HudLib.TitleColor_Head2);
                content.newLine();
               
                content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                new RbImage(SpriteName.SteamIcon, 0.8f), new RbSpace(),
                new RbText(DssRef.todoLang.Workshop_Browse) }, new RbAction1Arg<string>(Ref.steam.OpenWorkshopFilteredByTag, DssWorkshop.IconMap_Tag),
                    new RbTooltip_Text(DssRef.lang.Steam_OpenSteamOverlay), true));

                content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                new RbImage(SpriteName.WarsHudIconImport, 0.8f), new RbSpace(),
                new RbText(DssRef.todoLang.Workshop_ListSubscriptions) }, new RbAction(beginListWorkshopItems),
                   null));

                content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                new RbImage(SpriteName.WarsHudIconExport, 0.8f), new RbSpace(),
                new RbText(DssRef.todoLang.Workshop_Upload) }, new RbAction(state.uploadIconMap),
                   null, state.generator.currentPass >= Map2Pass.Icon));

                content.newLine();
                content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbImage(SpriteName.SteamIcon), new RbSpace(), new RbText("Display upload") }, Ref.steam.DisplayAfterUploadProperty, null));
            }

            content.newParagraph();
            content.Add(new RbSeperationLine());
            content.Add(new ArtButton(RbButtonStyle.Primary,
                new List<AbsRichBoxMember> {
                   new RbImage(SpriteName.WarsHudIconExit, 0.7f),
                    new RbSpace(0.5f),new RbText(DssRef.lang.Lobby_ExitGame) }, new RbAction(exit)));
        }
        public void beginEditName()
        {
            var reciever = new TextInputState(state.iconMeta.name, NameEditEvent, null);
            SteamInputManager.tryOpenSteamKeyboard(reciever);
        }
        void NameEditEvent(string result, object tag)
        {
            state.iconMeta.name = result;
            menu.needRefresh = true;
        }

        private void tab_Icon(RichBoxContent content)
        {
            for (Map2GeneratorSubTab st = 0; st < Map2GeneratorSubTab.NUM; st++)
            {
                string caption;
                switch (st)
                {
                    default:
                    case Map2GeneratorSubTab.Generate:
                        caption = DssRef.lang.MapGenerator_GenerateAction;
                        break;
                    case Map2GeneratorSubTab.Paint:
                        caption = DssRef.todoLang.MapEditor_Tab_Paint;
                        break;
                    case Map2GeneratorSubTab.Heightmap:
                        caption = DssRef.todoLang.MapEditor_Tab_HeightMap;
                        break;
                    case Map2GeneratorSubTab.Processing:
                        caption = DssRef.todoLang.MapEditor_Tab_Processing;
                        break;

                }

                content.Add(new ArtButton(subTab ==  st? RbButtonStyle.SubTabSelected : RbButtonStyle.SubTabNotSelected,
                new List<AbsRichBoxMember> { new RbText(caption) },
                new RbAction1Arg<Map2GeneratorSubTab>((Map2GeneratorSubTab selected) =>
                {
                    subTab = selected;
                }, st, RbSoundType.Tab)));
            }


            content.newParagraph();
            switch (subTab)
            {
                case Map2GeneratorSubTab.Generate:
                    content.Add(new ArtButton(RbButtonStyle.Primary,
                       new List<AbsRichBoxMember> { new RbText(string.Format(DssRef.lang.Language_CatergoryDashUndercategory, DssRef.lang.MapGenerator_GenerateAction, "Keep layout")) },
                       new RbAction2Arg<Map2Pass, Map2Pass>(state.generatePass, Map2Pass.Icon, Map2Pass.IconNoise), null, state.generator.currentPass < Map2Pass.ScaleUp));
                    content.newLine();
                    content.Add(new ArtButton(RbButtonStyle.Primary,
                       new List<AbsRichBoxMember> { new RbText(string.Format(DssRef.lang.Language_CatergoryDashUndercategory, DssRef.lang.MapGenerator_GenerateAction, "New layout")) },
                       new RbAction2Arg<Map2Pass, Map2Pass>(state.generatePass, 0, Map2Pass.IconNoise), null, state.generator.currentPass < Map2Pass.ScaleUp));
                    break;

                case Map2GeneratorSubTab.Paint:
                    paintHud(content, false, true, true, true, true);
                    break;

                case Map2GeneratorSubTab.Heightmap:
                    tab_icon_heightmap(content);
                    break;
                case Map2GeneratorSubTab.Processing:
                    tab_icon_processing(content);
                    break;
            }
           
        }
        private void tab_icon_processing(RichBoxContent content)
        {
            content.h2(DssRef.todoLang.MapEditor_AdjustPlane, HudLib.TitleColor_Head2);

            content.newLine();
            content.Add(new RbText(DssRef.todoLang.MapEditor_FromHeight));
            content.newLine();
            RbDragButton.RbDragButtonGroup(content, new List<float> { 1, 0.5f, 0.25f },
                new DragButtonSettings(MapHeight2.WaterBottomY, MapHeight2.MountainPeekY, 0.05f), state.tool.planeEditFromProperty, false);
            
            content.newParagraph();
            content.Add(new RbText(DssRef.todoLang.MapEditor_ToHeight));
            content.newLine();
            RbDragButton.RbDragButtonGroup(content, new List<float> { 1, 0.5f, 0.25f },
                new DragButtonSettings(MapHeight2.WaterBottomY, MapHeight2.MountainPeekY, 0.05f), state.tool.planeEditToProperty, false);

            content.newParagraph();
            content.Add(new RbText(DssRef.todoLang.MapEditor_AdjustHeight, HudLib.TitleColor_Label2));
            content.newLine();
            var adjust = new List<float> { 0.5f, 0.1f, 0.05f };
            for (int i = 0; i < adjust.Count; ++i)
            {
                content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbText(TextLib.PlusMinus(adjust[i])) },
                   new RbAction1Arg<float>((float selected) => { state.tool.adjustPlane(selected); }, adjust[i]), null, true));
            }
            for (int i = adjust.Count-1; i >=0 ; --i)
            {
                content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbText(TextLib.PlusMinus(-adjust[i])) },
                   new RbAction1Arg<float>((float selected) => { state.tool.adjustPlane(selected); }, -adjust[i]), null, true));
            }
        }
        private void tab_icon_heightmap(RichBoxContent content)
        {
            var heightMap = state.generator.heightMapTexture;

            content.h2(DssRef.todoLang.MapEditor_LoadHeightMapTexture, HudLib.TitleColor_Head2);
            string explanation = string.Format(DssRef.todoLang.MapEditor_SupportedFiles, string.Join(", ", StreamLib.ValidTextureExtensions));
            content.text(explanation);

            content.newLine();
            content.Add(new ArtButton(RbButtonStyle.Primary,
               new List<AbsRichBoxMember> { new RbImage(SpriteName.WarsHudIconOpen), new RbSpace(0.5f), new RbText(DssRef.todoLang.MapEditor_SelectHeightMap) },
               new RbAction(beginListHeightMaps), null, state.generator.currentPass < Map2Pass.ScaleUp));

            if (heightMap != null)
            {
                content.text(heightMap.Name, HudLib.TitleColor_Name);
                content.text(LangLib.CanvasSize(heightMap.pixelTexture.Width.ToString(), heightMap.pixelTexture.Height.ToString()), HudLib.InfoYellow_Light);

                content.newParagraph();
                HudLib.Label(content, DssRef.lang.HUD_Scale);
                content.newLine();
                RbDragButton.EqualToButton(content, 2f, heightMap.scaleProperty);
                RbDragButton.EqualToButton(content, 1f, heightMap.scaleProperty);
                RbDragButton.EqualToButton(content, 0.5f, heightMap.scaleProperty);
                RbDragButton.EqualToButton(content, 0.25f, heightMap.scaleProperty);
                content.newLine();
                RbDragButton.RbDragButtonGroup(content, new List<float> { 0.5f, 0.1f, }, new DragButtonSettings(0.1f, 10f, 0.05f), heightMap.scaleProperty, false);

                content.newParagraph();
                HudLib.Label(content, DssRef.todoLang.MapEditor_OffsetX);
                content.newLine();
                offSetDragButton(heightMap.offSetXProperty, heightMap.pixelTexture.Width);

                content.newParagraph();
                HudLib.Label(content, DssRef.todoLang.MapEditor_OffsetY);
                content.newLine();
                offSetDragButton(heightMap.offSetYProperty, heightMap.pixelTexture.Height);

                content.newParagraph();
                content.Add(new ArtButton(RbButtonStyle.Primary,
                  new List<AbsRichBoxMember> { new RbText(DssRef.todoLang.MapEditor_FitCanvasToHeightMap) },
                  new RbAction(state.fitCanvasToHeightMap), null, true)
                { fillWidth = true });

                content.newParagraph();
                HudLib.Label(content, DssRef.todoLang.MapEditor_TopHeight);
                content.newLine();
                RbDragButton.EqualToButton(content, MapHeight2.MountainPeekY, heightMap.topHeightProperty);
                content.newLine();
                RbDragButton.RbDragButtonGroup(content, new List<float> { 0.1f, 0.05f }, new DragButtonSettings(MapHeight2.DefaultGroundY, MapHeight2.MountainPeekY + 0.2f, 0.01f), heightMap.topHeightProperty, false);

                content.newParagraph();
                HudLib.Label(content, DssRef.todoLang.MapEditor_BottomHeight);
                content.newLine();
                RbDragButton.EqualToButton(content, MapHeight2.WaterBottomY, heightMap.bottomHeightProperty);
                content.newLine();
                RbDragButton.RbDragButtonGroup(content, new List<float> { 0.1f, 0.05f }, new DragButtonSettings(MapHeight2.WaterBottomY, 0, 0.01f), heightMap.bottomHeightProperty, false);

                content.newParagraph();
                content.Add(new ArtButton(RbButtonStyle.Primary,
                   new List<AbsRichBoxMember> { new RbText(DssRef.lang.Hud_Apply) },
                   new RbAction(state.generateHeightMap), null, state.generator.currentPass < Map2Pass.ScaleUp)
                { fillWidth = true });

                void offSetDragButton(IntGetSetTag property, int textureSize)
                {
                    RbDragButton.EqualToButton(content, 0, property);
                    content.newLine();
                    var options = new List<float>(4);
                    options.Add(1);

                    if (textureSize >= 1000)
                    {
                        options.Add(1000);
                    }
                    if (textureSize >= 250)
                    {
                        options.Add(250);
                    }
                    if (textureSize >= 100)
                    {
                        options.Add(100);
                    }
                    if (textureSize >= 50)
                    {
                        options.Add(50);
                    }

                    RbDragButton.RbDragButtonGroup(content, options, new DragButtonSettings(-textureSize, textureSize, 1), property, true);

                }
            }
        }

        private void tab_nodes(RichBoxContent content)
        {
            content.newLine();
            HudLib.Label(content, DssRef.todoLang.MapEditor_Fill);
            content.Add(new RbTab(0.25f));
            RbDragButton.RbDragButtonGroup(content, new List<float> { 10 }, new DragButtonSettings(5, 80, 5), state.generator.generateSettings.nodeFillPercProperty, false);
            content.newLine();
            HudLib.Label(content, DssRef.todoLang.MapEditor_Connect);
            content.Add(new RbTab(0.25f));
            RbDragButton.RbDragButtonGroup(content, new List<float> { 10 }, new DragButtonSettings(10, 90, 1), state.generator.generateSettings.nodeConnectPercProperty, false);

            content.newLine();
            content.Add(new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember> {
                new RbImage(SpriteName.WarsHudIconReset),
                new RbSpace(0.5f),
                new RbText(DssRef.lang.Settings_ResetToDefault)
                }, new RbAction1Arg<Map2GeneratorTab>(state.generator.generateSettings.ResetToDefault, tab)));

            content.newParagraph();

            content.Add(new ArtButton(RbButtonStyle.Primary,
               new List<AbsRichBoxMember> { new RbText(DssRef.lang.MapGenerator_GenerateAction) },
               new RbAction2Arg<Map2Pass, Map2Pass>(state.generatePass, 0, Map2Pass.NodeGrid), null, true));
            

            if (state.generator.currentPass == Map2Pass.NodeGrid)
            {
                paintHud(content, false, true, true, true, false);
            }
        }

        private void paintHud(RichBoxContent content, bool bioms, bool clear, bool bAddType, bool bNoise, bool advancedPainting)
        {
            content.Add(new RbSeperationLine());

            content.h2(DssRef.todoLang.MapEditor_PaintTools, HudLib.TitleColor_Head2);

            if (bioms)
            {
                HudLib.Label(content, DssRef.lang.CityBiome_Title);
                content.newLine();
                for (BiomType tbiom = 0; tbiom < BiomType.NUM; tbiom++)
                {
                    content.Add(new ArtOption(tbiom == state.tool.biom, new List<AbsRichBoxMember> { new RbImage(SpriteName.WhiteArea_LFtiles, 0.9f, DssRef.map.bioms.bioms[(int)tbiom].colors_height[4].Color) },
                        new RbAction1Arg<BiomType>((BiomType selected) => { state.tool.biom = selected; }, tbiom)));
                }
                content.newParagraph();
            }

            
            content.newLine();
            HudLib.Label(content, DssRef.todoLang.MapEditor_Canvas);
            content.Add(new RbTab(0.25f));
            content.Add(new ArtButton(RbButtonStyle.Primary,
               new List<AbsRichBoxMember> { new RbText(DssRef.todoLang.MapEditor_Fill) }, new RbAction(state.tool.fill), null, true));
            if (clear)
            {
                content.Add(new RbTab(0.25f));

                content.Add(new ArtButton(RbButtonStyle.Primary,
                   new List<AbsRichBoxMember> { new RbText(DssRef.todoLang.MapEditor_Clear) }, new RbAction(state.tool.clear), null, true));
            }
            HudLib.Label(content, DssRef.todoLang.MapEditor_PenSize);
            content.Add(new RbTab(0.25f));
            RbDragButton.RbDragButtonGroup(content, new List<float> { 5 }, new DragButtonSettings(1, state.tool.toolSettings.maxPenSize, 1), state.tool.penSizeProperty, false);

            if (bAddType && (!advancedPainting || !state.tool.setHeightProperty(null, false, false)))
            {
                content.newLine();
                for (ToolAddType addType = 0; addType < ToolAddType.NUM_NONE; addType++)
                {
                    if (tab == Map2GeneratorTab.Icon && addType == ToolAddType.Toggle)
                    {
                        continue;
                    }

                    Ref.langOpt.ToolAddType(addType, out var addIcon, out var addCaption);
                    content.Add(new ArtOption(addType == state.tool.toolSettings.addType, new List<AbsRichBoxMember> { new RbImage(addIcon) },
                        new RbAction1Arg<ToolAddType>((ToolAddType selected) => { state.tool.toolSettings.addType = selected; }, addType),
                        new RbTooltip_Text(addCaption)));
                }
            }

            if (advancedPainting)
            {
                content.newLine();
                HudLib.Label(content, DssRef.todoLang.MapEditor_Height); content.Add(new RbTab(0.25f));
                RbDragButton.RbDragButtonGroup(content, new List<float> { 0.25f, 1f },  new DragButtonSettings(state.tool.setHeightProperty(null, false, false)? MapHeight2.WaterBottomY : 0.05f, MapHeight2.MountainPeekY, 0.05f),
                    state.tool.heightProperty, false);
                
                content.newLine();
                content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbText(DssRef.todoLang.MapEditor_SetHeight) }, state.tool.setHeightProperty, null));

                content.newLine();
                HudLib.Label(content, DssRef.todoLang.MapEditor_Flatness); content.Add(new RbTab(0.25f));
                RbDragButton.RbDragButtonGroup(content, new List<float> { 25 }, new DragButtonSettings(0, 100, 5),
                    state.tool.flatnessProperty, false);
            }

            content.newLine();
            for (PencilShape shape = 0; shape < PencilShape.NUM; shape++)
            {
                content.Add(new ArtOption(shape == state.tool.toolSettings.pencilShape, new List<AbsRichBoxMember> { new RbText(shape.ToString()) },
                    new RbAction1Arg<PencilShape>((PencilShape selected) => { state.tool.toolSettings.pencilShape = selected; }, shape),
                    new RbTooltip_Text(DssRef.todoLang.MapEditor_PenShape)));
            }

            if (bNoise)
            {
                content.newLine();
                content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { 
                    
                    new RbText(DssRef.todoLang.MapEditor_Noise) },state.tool.noiseProperty, null));
            }
        }

        void exit()
        {
            new ExitToLobby(false);
        }
        void beginListHeightMaps()
        {
            RichBoxContent content = new RichBoxContent();
            HudLib.returnButton(content, menu, true, null);


            //var saves = DssRef.storage.meta.listSaves();
            state.process = ProcessState.Loading;

            //content.Add(new RbText(DssRef.lang.Hud_Loading, HudLib.InfoYellow_Light));


            //menu.Refresh(content);
            new Timer.AsynchActionTrigger(loadHeightmapList_async, true);

        }

        void loadHeightmapList_async()
        {
            var list = DssRef.storage.meta.ListHeightMaps();

            List<TwoStrings> nameAndPath = new List<TwoStrings>(list.Count);
            for (int i = 0; i < list.Count; ++i)
            {
                nameAndPath.Add(new TwoStrings(list[i].Split(Path.DirectorySeparatorChar).Last(), list[i]));
            }

            new Timer.Action1ArgTrigger<List<TwoStrings>>(listHeightMaps, nameAndPath);
        }

        void listHeightMaps(List<TwoStrings> name_Path)
        {
            if (state.process != ProcessState.Loading)
            {
                return;
            }
            state.endProcess();
            menu.menuStack.Add("listhmaps");

            RichBoxContent content = new RichBoxContent();
            HudLib.returnButton(content, menu, true, null);

            
            for (int i = 0; i < name_Path.Count; ++i)
            {
                var save = name_Path[i];
                var btn = new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                                new RbImage(SpriteName.WarsHudIconImport),
                                new RbSpace(),
                                new RbText(LoadContent.CheckCharsSafety(save.String1, LoadedFont.Regular)),

                            },
            new RbAction1Arg<string>(importHeightMap, save.String2));

                btn.fillWidth = true;
                content.Add(btn);
                    
            }

            if (name_Path.Count == 0)
            {
                content.Add(new RbText(DssRef.lang.Hud_EmptyList, HudLib.InfoYellow_Light));
            }
            
            menu.Refresh(content);
        }

        void importHeightMap(string path)
        {
            state.generator.addHeightMap(new HeightMapTexture(path));
            state.generateHeightMap();
            DssRef.stats.import_heightmap.addOne();

        }

        void beginListWorkshopItems()
        {
            RichBoxContent content = new RichBoxContent();
            HudLib.returnButton(content, menu, true, null);

            state.process = ProcessState.Loading;
            menu.Refresh(content);

            Ref.steam.QuerySubscribedItems(OnWorkshopSubscribedItemsLoaded, DssWorkshop.IconMap_Tag);

        }

        void OnWorkshopSubscribedItemsLoaded(bool success, List<SubscribedWorkshopItem> items, int totalPages)
        {
            if (state.process != ProcessState.Loading)
            {
                return;
            }
            state.endProcess();
            menu.menuStack.Add("listsubscribes");


            RichBoxContent content = new RichBoxContent();
            HudLib.returnButton(content, menu, true, null);


            if (arraylib.HasMembers(items))
            {
                for (int i = 0; i < items.Count; ++i)
                {
                    //var save = items[i].item.FileName;
                    var btn = new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                                new RbImage(SpriteName.WarsHudIconImport),
                                new RbSpace(),
                                new RbText(LoadContent.CheckCharsSafety( items[i].item.title, LoadedFont.Regular)),

                            },
                    new RbAction1Arg<FilePath>(load, items[i].item.folderPath));

                    btn.fillWidth = true;
                    content.Add(btn);

                }
            }
            else
            {
                content.Add(new RbText(DssRef.lang.Hud_EmptyList, HudLib.InfoYellow_Light));
            }

            menu.Refresh(content);
        }

        void beginListSaves()
        {
            RichBoxContent content = new RichBoxContent();
            HudLib.returnButton(content, menu, true, null);

            state.process = ProcessState.Loading;
            new Timer.AsynchActionTrigger(listSaves_async, true);

        }

        void listSaves_async()
        {

            state.storage.SavePath(string.Empty, out var path, out _);
            var list = FilePath.ListFilesInStorageDir2(path);

            new Timer.Action1ArgTrigger<List<FilePath>>(listSaves, list);
        }


        void listSaves(List<FilePath> names)
        {
            if (state.process != ProcessState.Loading)
            {
                return;
            }
            state.endProcess();
            menu.menuStack.Add("listsaves");

            RichBoxContent content = new RichBoxContent();
            HudLib.returnButton(content, menu, true, null);

            
                for (int i = 0; i < names.Count; ++i)
                {
                    var save = names[i].FileName;
                    var btn = new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                                new RbImage(SpriteName.WarsHudIconImport),
                                new RbSpace(),
                                new RbText(LoadContent.CheckCharsSafety(save, LoadedFont.Regular)),

                            },
                new RbAction1Arg<FilePath>(load, names[i]));

                    btn.fillWidth = true;
                    content.Add(btn);

                }

                if (names.Count == 0)
                {
                    content.Add(new RbText(DssRef.lang.Hud_EmptyList, HudLib.InfoYellow_Light));
                }
            
            menu.Refresh(content);
        }


        void load(FilePath path)
        {
            if (path.pathArea == FilePathArea.DirectPath)
            {
                path.FindWorkshopFile(IconMapStorage.FileEnd);  
            }
            state.iconMeta.name = path.FileName;

            new Timer.Asynch2ArgTrigger<FilePath, Action<IconWorldData>>(state.storage.Load_Asynch,
                path, state.onLoad);
        }

        

    }

}
