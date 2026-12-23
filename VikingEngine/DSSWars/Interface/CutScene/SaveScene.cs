using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.Core.DSSWars.Data.Sound;
using VikingEngine.DSSWars.Data;
using VikingEngine.Engine;
using VikingEngine.HUD.RichBox;
using VikingEngine.Input;

namespace VikingEngine.DSSWars.Interface.CutScene
{
    abstract class AbsSaveScene : AbsCutScene
    {
        protected Graphics.TextG progress;
        protected Graphics.TextG pressAnyKey;
        protected Graphics.Image bg;
        protected SaveStateMeta meta;
        int updates = 0;
        bool complete = false;

        public AbsSaveScene()
             : base()
        {
            progress = new Graphics.TextG(LoadedFont.Bold, Screen.CenterScreen, Screen.TextTitleScale, Graphics.Align.CenterAll,
                string.Format(SaveString, "..."),
                Color.White, HudLib.CutContentLayer);

            VectorRect area = VectorRect.FromCenterSize(progress.position, progress.MeasureText());

            pressAnyKey = new Graphics.TextG(LoadedFont.Regular, VectorExt.AddY(progress.position, area.Height),
                Screen.TextBreadScale, Graphics.Align.CenterAll, DssRef.lang.Progressbar_PressAnyKey,
                Color.White, HudLib.CutContentLayer);
            pressAnyKey.Visible = false;

            area.Size.Y *= 2f;
            area.AddHeight(Screen.IconSize);
            area.AddXRadius(Screen.IconSize * 2);

            bg = new Graphics.Image(SpriteName.WhiteArea, area.Position, area.Size, HudLib.CutSceneBgLayer);
            bg.Color = Color.Black;
            bg.Opacity = 0.8f;

            
        }

        public override void Time_Update(float time)
        {
            if (!complete)
            {
                updates++;
                if (updates > 99)
                {
                    updates = 0;
                }
            }
            progress.TextString = string.Format(SaveString, SaveGamestate.MainProgress.ToString() + ":" + SaveGamestate.LoopProgress.ToString() + ":" + updates.ToString());
        }

        abstract protected string SaveString { get; }
        protected void displaySaveComplete()
        {
            complete = true;
            progress.TextString = string.Format(SaveString, DssRef.lang.Progressbar_ProgressComplete);
            progress.Color = Color.Gray;
            pressAnyKey.Visible = true;
        }
        public override void Close()
        {
            progress.DeleteMe();
            bg.DeleteMe();
            pressAnyKey.DeleteMe();

            base.Close();
        }
    }

    class SaveScene : AbsSaveScene, IStreamIOCallback
    {
        public bool ExitGame = false;
        int holdTime = 4;
        int state_0Hold_1Save_2meta_3Done = 0;

        SaveGamestate saveGamestate;
        bool autoSave;

        string customSave;

        public SaveScene(bool auto, string customSave)
            : base()
        {
            this.autoSave = auto;
            SoundLib.saving.Play();
            this.customSave = customSave;
        }

        protected override string SaveString => DssRef.lang.Progressbar_SaveProgress;

        /// <summary>
        /// Callback from meta save
        /// </summary>
        public void SaveComplete(bool save, int player, bool completed, byte[] value)
        {
            state_0Hold_1Save_2meta_3Done++;
            
            displaySaveComplete();
        }

        override public void Time_Update(float time)
        {
            base.Time_Update(time);

            if (StartupSettings.Saves)
            {

                switch (state_0Hold_1Save_2meta_3Done)
                {
                    case 0:
                        if (--holdTime <= 0)
                        {
                            //Begin save
                            state_0Hold_1Save_2meta_3Done++;
                            meta = new SaveStateMeta(autoSave, customSave);
                            meta.storageSetup();
                            saveGamestate = new SaveGamestate(meta);
                            saveGamestate.save();

                            DssRef.storage.Save(null);
                        }
                        break;
                    case 1:
                        if (saveGamestate.complete)
                        {
                            state_0Hold_1Save_2meta_3Done++;

                            DssRef.storage.meta.AddSave(meta, this);
                        }
                        break;
                    case 2:
                        //Wait for callback
                        break;

                    case 3:
                        if (ExitGame)
                        {
                            DssRef.state.beginExit();
                            Close();
                        }
                        else if (autoSave)
                        {
                            RichBoxContent content = new RichBoxContent();
                            content.h1(DssRef.lang.GameMenu_AutoSave);
                            DssRef.state.localPlayers[0].hud.messages.Add(content);

                            Close();
                        }
                        else
                        {
                            if (InputLib.AnyKeyDownEvent())
                            {
                                Close();
                            }
                        }
                        break;
                }
            }
            else
            {
                Close();
                if (ExitGame)
                {
                    DssRef.state.beginExit();
                }
                else
                {
                    DssRef.state.onSpeedChange();
                }
            }
        }
    }

    class LoadScene : AbsSaveScene
    {
        int state_0load_1complete = 0;
        SaveGamestate saveGamestate;
        public LoadScene(SaveStateMeta load)
            : base()
        {
            this.meta = load;
            saveGamestate = new SaveGamestate(load);
            saveGamestate.load();
            
        }

        public LoadScene(System.IO.BinaryReader readWorld)
            : base()
        {
            //var meta = new SaveStateMeta();
            //saveGamestate = new SaveGamestate(meta);

            //Ref.netsett.remoteHostSettings.read(readWorld);

            //saveGamestate.readNet(readWorld);
            //saveGamestate.complete = true;

            //DssRef.storage.ruleset_instance.read(readWorld, false);
            saveGamestate = PlayState.NetReadSendWorld(readWorld);
        }

        protected override string SaveString => DssRef.lang.Progressbar_LoadProgress;

        override public void Time_Update(float time)
        {
            //base.Time_Update(time);
            if (state_0load_1complete == 0)
            {
                if (saveGamestate.complete)
                {

                    displaySaveComplete();
                    DssRef.state.OnLoadComplete();
                    state_0load_1complete++;
                }
            }
            else
            {
                //if (InputLib.AnyKeyDownEvent() || Ref.netSession.IsClient)
                //{
                    Close();
                    //DssRef.state.menuSystem.pauseMenu();
                //}
            }
        }
    }
}
