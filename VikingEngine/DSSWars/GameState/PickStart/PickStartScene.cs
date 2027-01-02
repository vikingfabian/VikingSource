using Steamworks;
using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.Core.DSSWars.GameState.MapEditor2.IconEditor;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.GameObject.ObjectPointer;
using VikingEngine.DSSWars.GameState;
using VikingEngine.DSSWars.Map.Generate;
using VikingEngine.DSSWars.Map.Map2;

namespace VikingEngine.Core.DSSWars.GameState.PickStart
{
    class PickStartScene : AbsDssState
    {
        bool host;
        MapBackgroundLoading loading;
        MapTextureDisplay map;
        IconMapGenerator icon;

        List<InputMap> controller;

        List2<PickStartOption> startOptions;
        PickStartMenu menu;

        public PickStartScene(bool host, MapBackgroundLoading loading)
            :base()
        {
            menu = new PickStartMenu(this);

            this.host = host;
            this.loading = loading;
            icon = loading.dataGenerate;
            icon.processTexturePixels(icon.iconWorld); //todo skip
            map = new MapTextureDisplay(menu.topRight, true);
            map.GenerateIcon(icon.iconWorld);
            map._zoom = 3;

            controller = new List<InputMap>{
                Ref.gamesett.keyboardMap,
            };

            startOptions = new List2<PickStartOption>(DssRef.world.cities.Count / 2);

            //var factionsC = DssRef.world.factions.counter();

            //while (factionsC.Next())
            //{
            //    if (factionsC.sel.availableForPlayer)
            //    {
            //        var city = factionsC.sel.mainCity;
            //        var pos = city.maptilePos.Vec / DssRef.world.Size.Vec;
            //        startOptions.Add(new PickStartOption(pos, city));
            //    }
            //}
            int RandomOffset = 64; //zero on known
            var citiesC = DssRef.world.cities.counter();
            while (citiesC.Next())
            {
                if (Ref.rnd.Chance(0.3))
                {
                    var pos = (citiesC.sel.maptilePos + new IntVector2(Ref.rnd.Plus_Minus(RandomOffset), Ref.rnd.Plus_Minus(RandomOffset))).Vec / DssRef.world.Size.Vec;
                    startOptions.Add(new PickStartOption(pos, citiesC.sel));
                }
            }
        }

        public override void Time_Update(float time)
        {
            base.Time_Update(time);

            //if (Input.Keyboard.KeyDownEvent(Microsoft.Xna.Framework.Input.Keys.Space))
            //{
            //    map.removeFog();
            //}

            bool mouseOverHud = false;

            menu.update(ref mouseOverHud);

            if (!mouseOverHud)
            {
                foreach (var input in controller)
                {
                    map.UserInput(input, mouseOverHud);


                    //PickStartOption startOption = null;
                    var area = map.area();
                    foreach (var opt in startOptions)
                    {
                        opt.update(area, out bool mouseOverOption);
                        if (mouseOverOption && input.mouseSelect.DownEvent)
                        {
                            PickStart(opt.city);
                            return;
                        }
                    }
                }
            }
        }

        public void RevealMap()
        {
            map.removeFog();
        }
        public void PickStart(City city)
        {
            PCity startCity = city == null? PCity.Empty: city.Pointer();
            for (int i = 0; i < DssRef.storage.playerCount; i++)
            {
                DssRef.storage.localPlayers[i].startCity = startCity;
            }

            if (map.IsRevealed())
            {
                DssRef.difficulty.pickStartOpt = PickStartOptionType.RevealMap;
            }
            else if (city != null)
            {
                DssRef.difficulty.pickStartOpt = PickStartOptionType.Hidden;                
            }
            else
            {
                DssRef.difficulty.pickStartOpt = PickStartOptionType.Random;
            }

            new StartGame(host, null, loading) { pickStart = false };
        }
    }
}
