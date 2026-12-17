using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.Core.DSSWars.Data.Sound;

namespace VikingEngine.DSSWars.GameState.MapEditor
{
    class MapEditorUserStorage
    {

        public bool viewAdvancedSettings = false;
        public bool ViewAdvancedProperty(object tag, bool set, bool value)
        {
            if (set)
            {
                viewAdvancedSettings = value;
                (value ? SoundLib.click : SoundLib.back).Play();
            }
            return viewAdvancedSettings;
        }
    }
}
