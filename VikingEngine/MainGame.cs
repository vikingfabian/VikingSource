using Microsoft.Win32;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
////xna
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using VikingEngine.Engine;
using VikingEngine.Sound;

namespace VikingEngine
{
   
    /// <summary>
    /// This is the main type for your game
    /// </summary>
    public class MainGame : Microsoft.Xna.Framework.Game
    {
        /* Static Properties */
        public static bool GameIsActive { get { return gameIsActive; } }

        public static int NextThreadIx { get { threadIndex++; return threadIndex; } }
#if PCGAME
        public static bool IsMainThread =>
            Thread.CurrentThread.ManagedThreadId == _mainThreadId;
#endif
        /* Static Fields */
        static bool gameIsActive = false;
        static int threadIndex = 0;
        private static int _mainThreadId;

        internal static void SetMainThreadForTest()
        {
            _mainThreadId = Thread.CurrentThread.ManagedThreadId;
            Graphics.GpuResourceSync.SetMainThread();
        }

        public bool criticalContentIsLoaded = false;

        /* Static Methods */
        static void AbortAllThreads()
        {
            TaskExt.CheckStorageQue();

            Ref.update.AbortThreads();

        }

        /* Fields */
        object stateObj = (object)"ERROR";
        bool halfUpdate = true;
        GameTime gameTime;
        DateTime start;
        int _updatesThisFrame = 0;
        //public TaskScheduler taskScheduler;

        /* Constructors */
        public MainGame()
        {
            Ref.main = this;

#if DEBUG
            //"en-US",  // English (United States)
            //"de-DE",  // German (Germany)
            //"fr-FR",  // French (France) /
            //"de-CH",  // German (Switzerland)
            //"pt-BR",  // Portuguese (Brazil)
            //"it-IT",  // Italian (Italy)
            //"es-ES",  // Spanish (Spain)
            //"nl-NL",  // Dutch (Netherlands)
            //"sv-SE",  // Swedish (Sweden)
            //"da-DK",  // Danish (Denmark)
            //"fi-FI",  // Finnish (Finland)
            //"ru-RU",  // Russian (Russia)/
            //"zh-CN",  // Chinese (Simplified, China)/
            //"ja-JP",  // Japanese (Japan)/
            //"ko-KR",  // Korean (Korea)
            //"ar-SA",  // Arabic (Saudi Arabia)/
            //"hi-IN",  // Hindi (India)
            //"th-TH",  // Thai (Thailand)
            //"he-IL",  // Hebrew (Israel)

            //CultureInfo culture = new CultureInfo("ar-SA");
            //CultureInfo.DefaultThreadCurrentCulture = culture;
            //CultureInfo.DefaultThreadCurrentUICulture = culture;

#endif 


        
            DebugExtensions.BlueScreen.TryCatch(init1_Construct, DebugExtensions.TryMethodType.Init1);
        }

        /* Family Methods */
        protected override void Initialize()
        {
            DebugExtensions.BlueScreen.TryCatch(init2_Initialize, DebugExtensions.TryMethodType.Init2);
        }
        protected override void LoadContent()
        {
            DebugExtensions.BlueScreen.TryCatch(init3_LoadContent, DebugExtensions.TryMethodType.Init3);
        }



        //private static string inputBuffer = "";

        //public static void RegisterFocusedButtonForTextInput(System.EventHandler<TextInputEventArgs> method)
        //{
        //    // Example `gw` reference; this must be your actual game window or framework's input object
        //    Ref.main.Window.TextInput += method;
        //}

        //private static void OnTextInput(object sender, TextInputEventArgs e)
        //{
        //    // Handle backspace
        //    if (e.Character == '\b' && inputBuffer.Length > 0)
        //    {
        //        inputBuffer = inputBuffer.Substring(0, inputBuffer.Length - 1);
        //    }
        //    else
        //    {
        //        // Append input to the buffer
        //        inputBuffer += e.Character;
        //    }

        //    Console.WriteLine($"Current input: {inputBuffer}");
        //}

        //// Usage in initialization
        //public static void InitializeTextInput()
        //{
        //    RegisterFocusedButtonForTextInput(OnTextInput);
        //}

        private void ProcessScreenshot(GameTime gameTime)
        {
            var isScreenshotKeyPressed =
                Input.Keyboard.KeyDownEvent(Keys.F9)
                || Input.Keyboard.KeyDownEvent(Keys.PrintScreen);

            if (Engine.Draw.IsScreenshotRequested)
            {
                if (!isScreenshotKeyPressed)
                {
                    Engine.Draw.IsScreenshotRequested = false;
                }
            }
            else
            {
                if (isScreenshotKeyPressed)
                {
                    Engine.Draw.IsScreenshotRequested = true;
                }
            }
        }

        private void ProcessDebugHotkeys(GameTime gameTime)
        {
            ProcessScreenshot(gameTime);

            if (Input.Keyboard.KeyDownEvent(Keys.F10))
            {
                PlatformSettings.DebugPerformanceText =
                    !PlatformSettings.DebugPerformanceText;
            }

            if (Input.Keyboard.KeyDownEvent(Keys.F8))
            {
                Ref.update?.DumpUpdateListToFile();
            }
        }

        protected override void Update(GameTime gameTime)
        {
            ProcessDebugHotkeys(gameTime);

            _updatesThisFrame++;
            long startTimestamp = 0;
            if (PlatformSettings.DebugPerformanceText)
            {
                startTimestamp = Stopwatch.GetTimestamp();
            }

            this.gameTime = gameTime;
            gameIsActive = IsActive;
            halfUpdate = !halfUpdate;

            Engine.Update.IsRunningSlow = gameTime.IsRunningSlowly;
            DebugExtensions.BlueScreen.TryCatch(updateLoop, DebugExtensions.TryMethodType.U);
            DebugExtensions.BlueScreen.CatchThreadExeception();

            if (PlatformSettings.DebugPerformanceText && startTimestamp > 0)
            {
                var updateTimeMs = (float)Stopwatch.GetElapsedTime(startTimestamp).TotalMilliseconds;
                DebugExtensions.RenderOverlay.Instance.RecordUpdate(updateTimeMs);
                Engine.StateHandler.UpdateTimePass(updateTimeMs);
            }

            base.Update(gameTime);
        }

        private bool _gpuFrameLock;

        protected override void Draw(GameTime gameTime)
        {
            _gpuFrameLock = Graphics.GpuResourceSync.EnterFrame();
            try
            {
                if (PlatformSettings.DebugPerformanceText)
                {
                    DebugExtensions.RenderOverlay.Instance.RecordUpdatesPerFrame(_updatesThisFrame);
                }
                _updatesThisFrame = 0;

                DebugExtensions.BlueScreen.TryCatch(Ref.draw.MainDrawLoop, DebugExtensions.TryMethodType.D);
                
                base.Draw(gameTime);
            }
            catch
            {
                Graphics.GpuResourceSync.ExitFrame(_gpuFrameLock);
                _gpuFrameLock = false;
                throw;
            }
        }

        protected override void EndDraw()
        {
            try
            {
                long startTimestamp = 0;
                if (PlatformSettings.DebugPerformanceText)
                {
                    startTimestamp = Stopwatch.GetTimestamp();
                }
                
                base.EndDraw();
                
                if (PlatformSettings.DebugPerformanceText && startTimestamp > 0)
                {
                    var presentMs = (float)Stopwatch.GetElapsedTime(startTimestamp).TotalMilliseconds;
                    DebugExtensions.RenderOverlay.Instance.RecordPresent(presentMs);
                }
            }
            finally
            {
                Graphics.GpuResourceSync.ExitFrame(_gpuFrameLock);
                _gpuFrameLock = false;
            }
        }

       

        /* Novelty Methods */
        void init1_Construct()
        {   
            Debug.Init();
            Engine.Draw.graphicsDeviceManager = new GraphicsDeviceManager(this);
            Engine.Draw.graphicsDeviceManager.IsFullScreen = false;
                     
            Content = new Engine.SyncContentManager(Services, "Content");            
        }
        
        void init2_Initialize()
        {
            int targetFrameRate = 60;
#if PCGAME
            _mainThreadId = System.Threading.Thread.CurrentThread.ManagedThreadId;
#endif
            Graphics.GpuResourceSync.SetMainThread();
            var sett = new GameSettings();
            new Network.NetworkSettings();

            if (PlatformSettings.PC_platform)
            {
                targetFrameRate = sett.FrameRate;
            }

            Engine.Update.SetFrameRate(targetFrameRate);


            //taskScheduler = new TaskScheduler(,);
            this.IsMouseVisible = true;
            base.Initialize();

            int loops = 0;
            while (Engine.Draw.graphicsDeviceManager.GraphicsDevice == null)
            {
                Thread.Sleep(100);
                if (loops++ > 20)
                {
                    throw new Exception("Empty GraphicsDevice");
                }
            }

        }

        void init3_LoadContent()
        {
            Engine.LoadContent.Init(Content);
           
            bootUp();
        }

        public void baseContentLoad(ref int part)
        {
            Engine.LoadContent.BaseContentLoad();
            part++;

            DataLib.SpriteCollection.Init();
            part++;

            Engine.Draw.Init();
            part++;
            
            Input.InputLib.Init(this);
            part++;
#if XBOX
            Engine.Screen.ApplyScreenSettings();
            new XboxWrapping.XboxManager();
#endif
            Engine.XGuide.Init(this);
            part++;

            DataLib.SaveLoad.Init();
            part++;
        }
        protected override void UnloadContent()
        {
            //Ref.analytics.onExit();
            Ref.update.exitApplication = true;
            AbortAllThreads();

            Ref.music?.Dispose();
            Engine.XGuide.OnSuspend(true);
            //Ref.gamestate.onClosingApplication();
            base.UnloadContent();

            //Input.PlayerInputMap.StopAllVibration();
            Input.Mouse.Reset();//.Visible = true;

            Ref.steam.OnShutdown();

            System.Threading.Tasks.Task.Delay(500).Wait();
            //Call if one of the threads arent close after some time
            if (Ref.update.HaveLiveThreads())
            {
                try
                {
                    //System.ExecutionEngineException
#if !DEBUG
                    Environment.FailFast("Forces shutdown on threads");
#endif

                }
                catch
                { 
                    
                }
            }
        }

        void bootUp()
        {
            GameIntroState(false);
        }

        public void GameIntroState(bool isReset)
        {
#if PJ
            new PJ.StartScreen(isReset);
#elif DSS
            //new DeadState();
            new DSSWars.IntroState(isReset);
#elif TOGG
            new ToGG.IntroState(isReset);
#elif SPECIAL
            new Voxels.CreateTexState();
#else
            new LootFest.GameState.IntroScene(isReset);
#endif

        }
        
        void updateLoop()
        {
            if (Ref.update.MainUpdate(gameTime))
            {
                AbortAllThreads();
                this.ExitGame();
            }
        }

        public void beginExit()
        {
            Ref.update.exitApplication = true;
        }

        public void ExitGame()
        {
            this.Exit();
        }
        public void FormTitle(string text)
        {
            Window.Title = text;
        }
    }
}
