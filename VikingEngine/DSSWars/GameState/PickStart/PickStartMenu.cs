using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.GameState;
using VikingEngine.Engine;
using VikingEngine.HUD.RichBox;
using VikingEngine.HUD.RichBox.Artistic;
using VikingEngine.HUD.RichMenu;

namespace VikingEngine.Core.DSSWars.GameState.PickStart
{
    class PickStartMenu
    {
        public RichMenu menu;
        public Vector2 topRight;

        PickStart.PickStartScene scene;
        public PickStartMenu(PickStart.PickStartScene scene)
        {
            this.scene = scene; 
            var area = Screen.SafeArea;
            area.Width = Screen.IconSize * 8;

            topRight = area.RightTop;
            topRight.X += Engine.Screen.BorderWidth;
            menu = new RichMenu(HudLib.RbSettings, area, new Vector2(10), RichMenu.DefaultRenderEdge, ImageLayers.Top2, new PlayerData(PlayerData.AllPlayers));
            menu.addBackground(HudLib.HudMenuBackground, ImageLayers.Top2_Back);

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
            RichBoxContent content = new RichBoxContent();

            content.h1(DssRef.todoLang.PickStart_Title, HudLib.TitleColor_Head);

            content.newLine();
            content.Add(new ArtButton(RbButtonStyle.Primary,
                new List<AbsRichBoxMember> { new RbText(DssRef.todoLang.PickStart_PickRandom) }, new RbAction1Arg<City>(scene.PickStart, null)));
            content.newLine();
            content.Add(new ArtButton(RbButtonStyle.Secondary,
                new List<AbsRichBoxMember> { new RbText(DssRef.todoLang.PickStart_RevealMap) }, new RbAction(scene.RevealMap)));

            content.newParagraph();
            content.Add(new ArtButton(RbButtonStyle.Primary,
                new List<AbsRichBoxMember> {
                    new RbImage(SpriteName.WarsHudIconExit, 0.7f),
                    new RbSpace(0.5f),
                    new RbText(DssRef.lang.Lobby_ExitGame) }, new RbAction(exit)));

            menu.Refresh(content);
        }

        void exit()
        {
            new ExitToLobby(false);
        }
    }
}
