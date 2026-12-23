using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.Core.DSSWars.UserGeneratedContent.CityProfile;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.Players.Profile;
using VikingEngine.HUD.RichBox;

namespace VikingEngine.Core.DSSWars.UserGeneratedContent.CustomPlayerProfile
{
    class CustomFaction_WorkshopUploader : AbsUpdateable
    {
        bool iconSaved = false, fileSaved = false;
        int profileIndex;
        public CustomFaction_WorkshopUploader(int profileIndex)
            : base(true)
        {
            this.profileIndex = profileIndex;

            message(true, true);

            if (DssRef.storage.customPlayerStorage.profiles[profileIndex].needsSave)
            {
                DssRef.storage.customPlayerStorage.SaveProfile(profileIndex, profileSaveCallback);
            }
            else
            {
                iconSaved = true; fileSaved = true;
            }
        }

        void profileSaveCallback(object icon)
        {
            if ((bool)icon)
            {
                iconSaved = true;
            }
            else
            {
                fileSaved = true;
            }
        }
        public override void Time_Update(float time_ms)
        {
            if (iconSaved && fileSaved)
            {
                PlayerProfile profile = DssRef.storage.customPlayerStorage.profiles[profileIndex];
                var item = new SteamWrapping.WorkshopItem()
                {
                    title = profile.name,
                    folderPath = DssRef.storage.customPlayerStorage.ProfilePath(profile.id, out var iconPath),
                    iconpath = iconPath,
                    tags = new List<string>() { DssWorkshop.CustomFaction_Tag },
                    description =
                        /*CustomFactionMenu.WorkshopDescription(profile) + Environment.NewLine +*/ string.Format(HudLib.EngineVersionString, Engine.LoadContent.EngineVersion),
                };


                Ref.steam.BeginUpload(item, OnUploadComplete, null);
                DeleteMe();
            }
        }
        void OnUploadComplete(bool success, object tag)
        {
            message(false, success);
        }

        void message(bool begin, bool success)
        {
            //PlayerProfile profile = DssRef.storage.customPlayerStorage.profiles[profileIndex];

            //RichBoxContent content = new RichBoxContent();

            //content.h2(SpriteName.WarsHudIconExport, begin ? "Upload started" : "Upload complete", HudLib.TitleColor_Head);

            //content.newLine();

            //content.text(profile.name, HudLib.TitleColor_Name);
            //if (!begin)
            //{
            //    content.text(success ? "Success" : "Fail", success ? HudLib.AvailableColor : HudLib.NotAvailableColor);
            //}

            //DssRef.state.LocalHost().hud.messages.Add(content, begin ? SoundLib.saving : SoundLib.processComplete);
        }
    }
}
