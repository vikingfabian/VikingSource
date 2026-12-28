using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.Core.DSSWars.GameState.MapEditor2.IconEditor;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.GameState;
using VikingEngine.DSSWars.Map.Generate;
using VikingEngine.DSSWars.Map.Map2;

namespace VikingEngine.Core.DSSWars.GameState
{
    class PickStartScene : AbsDssState
    {
        MapBackgroundLoading loading;
        MapTextureDisplay map;
        IconMapGenerator icon;

        List<InputMap> controller;

        public PickStartScene(MapBackgroundLoading loading)
            :base()
        {
            this.loading = loading;
            icon = loading.dataGenerate;
            icon.processTexturePixels(icon.iconWorld); //todo skip
            map = new MapTextureDisplay(Engine.Screen.SafeArea.Position, true);
            map.GenerateIcon(icon.iconWorld);

            controller = new List<InputMap>{
                Ref.gamesett.keyboardMap,
            };
        }

        public override void Time_Update(float time)
        {
            base.Time_Update(time);

            if (Input.Keyboard.KeyDownEvent(Microsoft.Xna.Framework.Input.Keys.Space))
            {
                map.removeFog();
            }

            bool mouseOverHud = false;
           
            if (!mouseOverHud)
            {
                foreach (var input in controller)
                {
                    map.UserInput(input, mouseOverHud);
                }
            }
        }
    }
}
