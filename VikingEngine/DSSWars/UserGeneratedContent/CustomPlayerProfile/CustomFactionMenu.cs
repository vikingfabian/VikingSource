using System;
using System.Collections.Generic;
using System.Linq;
using VikingEngine.Core.DSSWars.UserGeneratedContent.CityProfile;
using VikingEngine.Core.DSSWars.UserGeneratedContent.CustomFaction;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.Players.Profile;
using VikingEngine.HUD.RichBox;
using VikingEngine.HUD.RichBox.Artistic;
using VikingEngine.HUD.RichMenu;
using VikingEngine.ToGG.MoonFall;

namespace VikingEngine.Core.DSSWars.UserGeneratedContent.CustomPlayerProfile
{
    class CustomFactionMenu
    {
        const string EditProfileMenu = "edit_profile";

        public void ToHud(RichMenu menu, RichBoxContent content)
        {
            HudLib.returnButton(content, menu, true, null);

            CustomPlayerProfileStorage profiles = DssRef.storage.customPlayerStorage;

            switch (menu.menuStack.Last())
            {
                default:
                    content.h1("City Profile", HudLib.TitleColor_Head);
                    content.newParagraph();
                    if (profiles.profiles.Count == 0)
                    {
                        content.text(DssRef.lang.Hud_EmptyList, HudLib.InfoYellow_Light);
                    }
                    else
                    {
                        listAllProfiles(menu, content, profiles);
                    }

                    content.newParagraph();
                    content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                        new RbImage(SpriteName.WarsHudIconAdd),
                        new RbSpace(0.5f),
                        new RbText("Add Custom Faction") }, new RbAction(() =>
                        {
                            profiles.profiles.selIndex = profiles.profiles.Count;
                            profiles.profiles.Add(new PlayerProfile() { needsSave = true });
                            profiles.needsSave = true;
                            menu.menuStack.Add(EditProfileMenu);
                            SoundLib.add_item.Play();
                        })));

                    if (Ref.steam.isInitialized)
                    {
                        content.newParagraph();
                        content.h2("steam workshop", HudLib.TitleColor_Head2);
                        Ref.steam.optionsToHud(content, false);
                        Ref.steam.browseToHud(content, DssWorkshop.CustomFaction_Tag);
                        content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember>{
                            new RbImage(SpriteName.WarsHudIconReset),
                            new RbSpace(0.5f),
                            new RbText("Reload")},
                            new RbAction(DssRef.storage.customPlayerStorage.LoadWorkshopProfiles)));
                    }
                    break;
            }
        }

        void listAllProfiles(RichMenu menu, RichBoxContent content, CustomPlayerProfileStorage profiles)
        {
            for (int i = 0; i < profiles.profiles.Count; i++)
            {
                PlayerProfile profile = profiles.profiles[i];
                RichBoxContent buttonCont = new RichBoxContent();
                buttonCont.Add(new RbTexture(profile.flag.flagDesign.CreateTexture(profile.flag)));
            }
        }

        public static void ProfileOverviewDisplay(RichBoxContent content, PlayerProfile profile)
        {
            content.h1("Custom faction", HudLib.TitleColor_Head);
            content.text(profile.id.ToString(), HudLib.SecondaryTextColor);

            HudLib.LabelAndText(content, SpriteName.NO_IMAGE, "Race", profile.flag.factionFlavorType.ToString());

        }
    }
}
