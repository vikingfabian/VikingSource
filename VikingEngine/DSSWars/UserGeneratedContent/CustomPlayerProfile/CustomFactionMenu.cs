using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using VikingEngine.Core.DSSWars.Data.Sound;
using VikingEngine.Core.DSSWars.UserGeneratedContent.CityProfile;
using VikingEngine.Core.DSSWars.UserGeneratedContent.CustomFaction;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.Players.Profile;
using VikingEngine.HUD.RichBox;
using VikingEngine.HUD.RichBox.Artistic;
using VikingEngine.HUD.RichMenu;
using VikingEngine.Input;
using VikingEngine.SteamWrapping;


namespace VikingEngine.Core.DSSWars.UserGeneratedContent.CustomPlayerProfile
{
    class CustomFactionMenu
    {
        const string EditProfileMenu = "edit_profile";
        RichMenu menu;
        public void ToHud(RichMenu menu, RichBoxContent content)
        {
            this.menu = menu;
            

            CustomPlayerProfileStorage profiles = DssRef.storage.customPlayerStorage;

            switch (menu.menuStack.Last())
            {
                default:
                    HudLib.returnButton(content, menu, false, (Ref.gamestate as MainMenuState).CloseCustomFactionEditor);
                    content.h1("Custom faction", HudLib.TitleColor_Head);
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
                            var profile = new PlayerProfile() { needsSave = true, id = Guid_8char.NewId() };
                            profile.name = DssRef.lang.UnitType_Faction + " " + profile.id.ToString();
                            profiles.profiles.Add(profile);
                            profiles.needsSave = true;
                            menu.menuStack.Add(EditProfileMenu);
                            SoundLib.add_item.Play();
                            DssRef.stats.create_custom_faction.addOne();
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

                case EditProfileMenu:
                    {
                        HudLib.returnButton(content, menu, true, null);
                        PlayerProfile profile = profiles.profiles.Sel();
                        content.h1(string.Format(DssRef.todoLang.Language_EditX, "Custom faction"), HudLib.TitleColor_Head);
                        content.text(string.Format(DssRef.lang.UnitId, profile.id), HudLib.SecondaryTextColor);

                        content.halfParagraph();
                        var editButton = new ArtButton(RbButtonStyle.Outline, new List<AbsRichBoxMember> { new RbImage(SpriteName.InterfaceTextInput) },
                       new RbAction(beginEditName), null);
                        content.Add(editButton);
                        content.Add(new RbText(profile.name, Color.LightYellow));

                        content.newLine();
                        RichBoxContent buttonCont = new RichBoxContent();
                        buttonCont.Add(new RbTexture(profile.flag.flagDesign.CreateTexture(profile.flag)));
                        buttonCont.hspace();
                        buttonCont.Add(new RbText(DssRef.lang.Lobby_FlagEdit));
                        content.Add(new ArtButton(RbButtonStyle.Primary, buttonCont, new RbAction(editFlag)));
                    }
                    break;
            }
        }

        public void beginEditName()
        {
            var reciever = new TextInputState(DssRef.storage.customPlayerStorage.profiles.Sel().name, NameEditEvent, null);
            SteamInputManager.tryOpenSteamKeyboard(reciever);
        }
        void NameEditEvent(string result, object tag)
        {
            if (string.IsNullOrEmpty(result) == false)
            {
                DssRef.storage.customPlayerStorage.profiles.SelRef().name = result;
            }
            menu.needRefresh = true;
        }

        void editFlag()
        {
            menu.menuStack.Add(MainMenuState.UnderMenu_ListFlags_CustomFaction);
        }

        void listAllProfiles(RichMenu menu, RichBoxContent content, CustomPlayerProfileStorage profiles)
        {
            for (int i = 0; i < profiles.profiles.Count; i++)
            {
                PlayerProfile profile = profiles.profiles[i];

                content.newLine();

                content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbImage(SpriteName.EditorToolOptionAdd) },
                           UseProperty, new RbTooltip_Text("Use this profile. Will be included in new games or map creations."))
                { propertyTag = i });

                RichBoxContent buttonCont = new RichBoxContent();
                buttonCont.Add(new RbTexture(profile.flag.flagDesign.CreateTexture(profile.flag)));
                buttonCont.hspace();
                buttonCont.Add(new RbText(profile.DisplayName(), HudLib.TitleColor_Name));

                content.Add(new ArtButton(RbButtonStyle.HoverArea, buttonCont, null, new RbTooltip(profileTooltip, profile)));

                content.Add(new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember> { new RbImage(SpriteName.WarsHudIconEditor) },
                        new RbAction1Arg<int>((int selected) =>
                        {
                            profiles.profiles.selIndex = selected;
                            profiles.profiles.SelRef().needsSave = true;
                            profiles.needsSave = true;
                            menu.menuStack.Add(EditProfileMenu);
                            SoundLib.option_select.Play();
                        }, i), new RbTooltip_Text(string.Format(DssRef.todoLang.Language_EditX, profile.name))));

                content.Add(new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember> { new RbImage(SpriteName.WarsHudIconCopy) },
                    new RbAction1Arg<int>((int selected) =>
                    {
                        var clone = profiles.profiles.array[selected].Clone();
                        profiles.profiles.Add(clone);
                        SoundLib.copy.Play();
                    }, i), new RbTooltip_Text(DssRef.lang.Hud_CopySetup)));


                if (profile.workshopPath == null)
                {
                    content.Add(new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember> {
                        new RbImage(SpriteName.SteamIcon),
                        new RbImage(SpriteName.WarsHudIconExport) },
                        new RbAction1Arg<int>((int selected) =>
                        {
                            new CustomFaction_WorkshopUploader(selected);
                        }, i), new RbTooltip_Text("Upload to steam workshop")));

                    content.Add(new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember> { new RbImage(SpriteName.EditorRemoveCross) },
                        new RbAction1Arg<int>((int selected) =>
                        {
                            profiles.destroyProfile(selected);
                            SoundLib.start_destroy_contruct.Play();
                        }, i), new RbTooltip_Text(string.Format(DssRef.lang.Edit_RemoveX, profile.name))));

                    content.newLine();
                }
            }
        }
        public bool UseProperty(object tag, bool set, bool value)
        {
            int index = (int)tag;
            if (set)
            {
                DssRef.storage.customPlayerStorage.profiles[index].useCustomProfile = value;
                DssRef.storage.customPlayerStorage.needsSave = true;
            }
            return DssRef.storage.customPlayerStorage.profiles[index].useCustomProfile;
        }

        void profileTooltip(RichBoxContent content, object tag)
        {
            PlayerProfile profile = (PlayerProfile)tag;
            ProfileOverviewDisplay(content, profile);
        }

        public static void ProfileOverviewDisplay(RichBoxContent content, PlayerProfile profile)
        {
            content.h1("Custom faction", HudLib.TitleColor_Head);
            content.text(profile.id.ToString(), HudLib.SecondaryTextColor);

            content.halfParagraph();
            content.Add(new RbTexture(profile.flag.flagDesign.CreateTexture(profile.flag)));
            content.hspace();
            content.Add(new RbText(profile.DisplayName(), HudLib.TitleColor_Name));

            content.newParagraph();
            HudLib.LabelAndText(content, SpriteName.NO_IMAGE, "Race", profile.flag.factionFlavorType.ToString());

        }
    }
}
