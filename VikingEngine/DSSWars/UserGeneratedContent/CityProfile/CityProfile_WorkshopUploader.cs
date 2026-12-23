using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.Core.DSSWars.Data.Sound;
using VikingEngine.DSSWars;
using VikingEngine.HUD.RichBox;

namespace VikingEngine.Core.DSSWars.UserGeneratedContent.CityProfile
{

    class CityProfile_WorkshopUploader : AbsUpdateable
    {
        bool iconSaved = false, fileSaved = false;
        int profileIndex;
        public CityProfile_WorkshopUploader(int profileIndex)
            : base(true)
        {
            this.profileIndex = profileIndex;

            message(true, true);

            if (DssRef.storage.cityProfileStorage.profiles[profileIndex].needsSave)
            {
                DssRef.storage.cityProfileStorage.SaveProfile(profileIndex, profileSaveCallback);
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
                CityProfile profile = DssRef.storage.cityProfileStorage.profiles[profileIndex];
                var item = new SteamWrapping.WorkshopItem()
                {
                    title = profile.name,
                    folderPath = DssRef.storage.cityProfileStorage.ProfilePath(profileIndex, out var iconPath),
                    iconpath = iconPath,
                    tags = new List<string>() { DssWorkshop.CityProfile_Tag },
                    description =
                        CityProfileMenu.WorkshopDescription(profile) + Environment.NewLine + string.Format(HudLib.EngineVersionString, Engine.LoadContent.EngineVersion),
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
            CityProfile profile = DssRef.storage.cityProfileStorage.profiles[profileIndex];

            RichBoxContent content = new RichBoxContent();

            content.h2(SpriteName.WarsHudIconExport, begin ? "Upload started" : "Upload complete", HudLib.TitleColor_Head);

            content.newLine();

            content.text(profile.name, HudLib.TitleColor_Name);
            if (!begin)
            {
                content.text(success ? "Success" : "Fail", success ? HudLib.AvailableColor : HudLib.NotAvailableColor);
            }

            DssRef.state.LocalHost().hud.messages.Add(content, begin ? SoundLib.saving : SoundLib.processComplete);
        }
    }
}
