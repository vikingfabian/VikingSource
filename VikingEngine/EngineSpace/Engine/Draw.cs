using HardwareInstancing;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using VikingEngine.Core.BlackBolts.Data;
using VikingEngine.Graphics;
using VikingEngine.Input;
using VikingEngine.LootFest;

namespace VikingEngine.Engine
{
    public class Draw2D : Draw
    {
        public Draw2D()
            : base()
        { }

        protected override void drawEvent()
        {
            RenderBasic2D();
        } 
    }

    public class Draw
    {
        /* Readonly & const */
        const int NUM_RENDERTARGETS = 1;
        static readonly BlendState StandardBlendState = BlendState.AlphaBlend;

        /* Static */
        public static string DebugUpdateTimeText = TextLib.EmptyString;
        public static bool IsScreenshotRequested = false;
        public static bool IsScreenshotProcessed = false;
        public static int PreviousVertexBuffer =-1;
        public static RenderTargetImage RenderTargetImageBuffer;
        public static GraphicsDeviceManager graphicsDeviceManager;
        //public static GraphicsDevice GraphicsDevice;
        public static Viewport defaultViewport;
        //public static bool horizontalSplit = true;
        public static Effect effectBR, effectFlag, effectWaveXz, shadowEffect/*, oceanEffect*/;//effectSeaNoise;
        //public static Effect PixelShader;
        public static Graphics.CustomEffect[] TextureEffects;
        static protected RenderTarget2D MainRenderTarget;
       
        static Vector2 FPSpos;
        static IntVector2 targetSize;
        public static int MaxScreenSplit = 4;

        public DrawBatchCollection drawBatch;
       
        public static void Init()
        {
            LoadContent.WarmupDefaultEffects(graphicsDeviceManager.GraphicsDevice);

            //Set the technique names
            //Graphics.TextureEffectLib.Init();

            const int ScreenDivide = 1;
            targetSize = new IntVector2(Engine.Screen.Width, Engine.Screen.Height) / ScreenDivide;
            

            //defaultViewport = defaultView;

            Vector3 cameraPosition = new Vector3(0, 0, 1000);
            Vector3 cameraLookAt = Vector3.Zero;

            //3d stuff

            effectBR = LoadContent.LoadShader("Effect");
            effectFlag = LoadContent.LoadShader("FlagWaveEffect");
            effectWaveXz = LoadContent.LoadShader("WaveXzEffect");
            shadowEffect = Engine.LoadContent.LoadShader("ShadowEffect");
            DrawBatchCollection.LoadContent();
            //oceanEffect = Engine.LoadContent.LoadShader("OceanEffectFlat");

            //effectSeaNoise = LoadContent.LoadShader("SeaNoiseEffect");

            TextureEffects = new VikingEngine.Graphics.CustomEffect[(int)Graphics.TextureEffectType.NUM_NON];

            TextureEffects[(int)Graphics.TextureEffectType.Flat] = new Graphics.CustomEffect("Flat", false);
            TextureEffects[(int)Graphics.TextureEffectType.SeaNoise] = new Graphics.SeaNoiseEffect();
            TextureEffects[(int)Graphics.TextureEffectType.BillboardShadow] = new Graphics.CustomEffect("Shadow", false);
            //TextureEffects[(int)Graphics.TextureEffectType.MonoShadow] = new Graphics.CustomEffect("RenderTextured", false);
#if TOGG
            TextureEffects[(int)Graphics.TextureEffectType.FlatNoOpacity] = new Graphics.CustomEffect("FlatNoOpacity", false);
            
#endif
#if LOOTFEST
            TextureEffects[(int)Graphics.TextureEffectType.FixedLight] = new Graphics.CustomEffect("FixedLight", true);
#endif

            //PixelShader = LoadContent.LoadShader("PixelShader");

            //Post process
            FPSpos = Vector2.Zero;
            FPSpos = Engine.Screen.SafeArea.Position * 0.4f;//0.6f;

            AbsText.Init();
        }

        public CustomEffect getEffect(TextureEffectType type)
        {
            return TextureEffects[(int)type]; 
        }

        const int MinWidth = 800;
        const int MinHeigth = 600;

        public static void ApplyScreenResolution()
        {
            graphicsDeviceManager.PreferredBackBufferWidth = Bound.Min(Screen.MonitorTargetResolution.X, MinWidth); //Screen.RenderingResolution.X;
            graphicsDeviceManager.PreferredBackBufferHeight = Bound.Min(Screen.MonitorTargetResolution.Y, MinHeigth);//Screen.RenderingResolution.Y;
            graphicsDeviceManager.ApplyChanges();
            defaultViewport = Engine.Draw.graphicsDeviceManager.GraphicsDevice.Viewport;

            CreateMainTarget(false);
        }

        protected static void CreateMainTarget(bool splitscreen)
        {
            var previousTarget = MainRenderTarget;
            using (Graphics.GpuResourceSync.Acquire())
            {
                MainRenderTarget = Graphics.GpuResourceSync.Track(new RenderTarget2D(graphicsDeviceManager.GraphicsDevice,
                     Bound.Min(Screen.RenderingResolution.X, MinWidth),
                     Bound.Min(Screen.RenderingResolution.Y, MinHeigth),
                    false, SurfaceFormat.Color, DepthFormat.Depth24, 0, splitscreen ? RenderTargetUsage.PreserveContents : RenderTargetUsage.DiscardContents));
            }
            Graphics.GpuResourceSync.Release(previousTarget);
        }

        /* Properties */
       // public LFHeightMap Heightmap { set { heightmap = value; } }
        public bool IsSplitScreen { get { return ActivePlayerScreens != null && ActivePlayerScreens.Count > 1; } }
        public int ScreenWidth  { get { return defaultViewport.Width;  } }
        public int ScreenHeight { get { return defaultViewport.Height; } }

        virtual protected int renderLayerCount { get { return 4; } }

        /*Fields */
        public ParticleSystem2 instancing; // NOTE(Martin): Particle system is in test phase only.
        public SpriteBatch spriteBatch;
       // public Mesh SkyDome;
        public AbsCamera Camera;
        public StaticList<PlayerData> ActivePlayerScreens = new StaticList<PlayerData>(MaxScreenSplit);
        public RenderList[] renderList;
        public int CurrentRenderLayer = 0;
        public Color ClrColor = Color.Black;
        public Matrix worldMatrix;
        public Matrix wvpMatrix;
        public bool DrawGround = true;
        //public SamplerState SamplerState = null;
        /// <summary>
        /// Will override the normal render list and collect the images in the container instead
        /// </summary>
        public IDrawContainer AddToContainer = null;
        public List<Graphics.IRenderTargetContainer> drawContainers = new List<Graphics.IRenderTargetContainer>();

        public Graphics.LFHeightMap heightmap;

        /* Constructors */
        public Draw()
        {
            renderList = new RenderList[renderLayerCount];
            for (int listIx = 0; listIx < renderList.Length; listIx++)
            {
                renderList[listIx] = new RenderList();
            }
            Camera = new VikingEngine.Graphics.TopViewCamera();
            spriteBatch = new SpriteBatch(graphicsDeviceManager.GraphicsDevice);
            spriteBatch.GraphicsDevice.DeviceLost += this.onLostSpiteBatch;

            //// TODO(Martin): This is test code
            //if (DebugSett.Debug3DParticles)
            //{
            //    instancing = new ParticleSystem2(new ParticleSystem2Data(Vector3.Zero, 6000, 0.5f, 500f));
            //    instancing.Initialize(graphicsDeviceManager.GraphicsDevice);
            //    instancing.Load();
            //}
            Input.Mouse.Reset();
            //refreshCursor();
        }

        //public void refreshCursor()
        //{
        //    //foreach (var ins in Input.Mouse.Instances)
        //    //{ 
        //    //    ins.RefreshMouseVisible();
        //    //}
        //    //customMousePointer = null;

        //    //if (Ref.gamesett.customCursor)
        //    //{
        //    //    customMousePointer = new Image(SpriteName.cmdPointer, Vector2.Zero, Engine.Screen.IconSizeV2, ImageLayers.AbsoluteTopLayer, true, false);
        //    //}
        //    //Input.Mouse.RefreshMouseVisible();// = !Ref.gamesett.customMouse;
        //}
        public Texture2D ShrinkTexture(Color clearColor, Texture2D originalTexture, int maxWidth, int maxHeight, Texture2D topTexture = null)
        {
            // 1. Calculate the new dimensions while preserving aspect ratio
            float widthRatio = (float)maxWidth / originalTexture.Width;
            float heightRatio = (float)maxHeight / originalTexture.Height;
            float scale = Math.Min(1f, Math.Min(widthRatio, heightRatio));

            // Only skip rendering if no scaling is needed AND there is no top texture to composite
            if (scale >= 1f && topTexture == null)
            {
                return originalTexture;
            }

            int newWidth = (int)(originalTexture.Width * scale);
            int newHeight = (int)(originalTexture.Height * scale);

            // 2. Create a RenderTarget2D to act as our new texture
            using (Graphics.GpuResourceSync.Acquire())
            {
                RenderTarget2D renderTarget = new RenderTarget2D(
                    graphicsDeviceManager.GraphicsDevice,
                    newWidth,
                    newHeight,
                    false,
                    originalTexture.Format,
                    DepthFormat.None
                );
                Graphics.GpuResourceSync.Track(renderTarget);

                // 3. Cache current render targets so we don't break the main game loop's rendering state
                RenderTargetBinding[] currentTargets = graphicsDeviceManager.GraphicsDevice.GetRenderTargets();

                // 4. Bind the new render target and clear it
                graphicsDeviceManager.GraphicsDevice.SetRenderTarget(renderTarget);
                graphicsDeviceManager.GraphicsDevice.Clear(clearColor);

                // 5. Draw the base texture, then the optional top texture above it
                // SpriteSortMode.Deferred preserves exact Draw() call order
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone);
                Rectangle destRect = new Rectangle(0, 0, newWidth, newHeight);
                spriteBatch.Draw(originalTexture, destRect, Color.White);
                if (topTexture != null)
                {
                    spriteBatch.Draw(topTexture, destRect, Color.White);
                }
                spriteBatch.End();

                // 6. Restore the original render targets back to the graphics device
                graphicsDeviceManager.GraphicsDevice.SetRenderTargets(currentTargets);

                return renderTarget;
            }
        }

        virtual public void DeleteMe()
        {
            spriteBatch.GraphicsDevice.DeviceLost -= this.onLostSpiteBatch;
        }

        void onLostSpiteBatch(object sender, EventArgs e)
        {
            ClrColor = Color.Orange;
        }


        /* Methods */
        /// <returns>Screen Index</returns>
        public int AddPlayerScreen(PlayerData p)
        {
            int index = ActivePlayerScreens.Add(p);
            p.view.ScreenIndex = index;
            return index;
            //PlayerIndexToScreenIndex[(int)p.Index] = index;
        }

        public void ListMeshes(HUD.Gui menu)
        {
            VikingEngine.HUD.GuiLayout layout = new HUD.GuiLayout("Models", menu);
            {
                //DataLib.DocFile file = new DataLib.DocFile();
                SpottedArrayCounter<AbsDraw> drawList = new SpottedArrayCounter<AbsDraw>(renderList[0].GetList(Graphics.DrawObjType.Mesh));
                while (drawList.Next())
                {
                    new HUD.GuiLabel(drawList.sel.ToString(), true, layout.gui.style.textFormatDebug, layout);
                }
                //return file;
            }
            layout.End();
        }
        public void ListGeneratedModels(HUD.Gui menu)
        {
            VikingEngine.HUD.GuiLayout layout = new HUD.GuiLayout("Generated Models", menu);
            {
                SpottedArrayCounter<AbsDraw> drawList = new SpottedArrayCounter<AbsDraw>(renderList[0].GetList(Graphics.DrawObjType.MeshGenerated));
                while (drawList.Next())
                {
                    string text = drawList.sel.ToString();
                    new HUD.GuiLabel(text, true, layout.gui.style.textFormatDebug, layout);
                }
            }
            layout.End();
        }

        public void Set2DTranslation(int layer, Vector2 value)
        {
            renderList[layer].Transform2D = value;
        }
        public Vector2 Get2DTranslation(int layer)
        {
            return renderList[layer].Transform2D;
        }
        public void Set2DScale(int layer, float value)
        {
            renderList[layer].Scale2D = value;
        }
        public Vector2 LayerToScreenPos(RenderLayer layer, Vector2 position)
        {
            RenderList lay = renderList[(int)layer];
            return (position + lay.Transform2D) * lay.Scale2D;
        }

        public void AddToRenderList(Graphics.AbsDraw obj)
        {
            Debug.CrashIfThreaded();

            if (obj == null)
                throw new Exception("Draw object is null");

#if DEBUG
            if (obj is DSSWars.VoxelModelInstance_Pooled)
                throw new Exception();
#endif

            if (AddToContainer == null)
            {
                obj.inRenderLayer = CurrentRenderLayer;
                renderList[CurrentRenderLayer].AddObj(obj);
            }
            else
            {
                AddToContainer.AddImage(obj);
            }
        }
        public void RemoveFromRenderList(Graphics.AbsDraw obj)
        {
            Debug.CrashIfThreaded();

            if (obj == null)
                throw new Exception("Draw object is null");

            if (AddToContainer == null)
            {
                renderList[obj.inRenderLayer].RemoveObj(obj);
            }
            else
            {
                AddToContainer.RemoveImage(obj);
            }
        }

        public void AddToRenderList(Graphics.AbsDraw obj, ref int renderListIndex, int layer, bool add)
        {
            Debug.CrashIfThreaded();

            if (obj == null)
                throw new Exception("Draw object is null");

            obj.inRenderLayer = layer;
            
            if (add)
            {
                renderListIndex = renderList[layer].AddObj(obj);
            }
            else
            {
                renderList[layer].RemoveObj(obj, renderListIndex);
            }            
        }

        public void ClearRenderLayer(RenderLayer layer)
        {
            renderList[(int)layer].Clear();
        }

        protected void SetRenderTarget(bool set, RenderTarget2D target, Color clrColor)
        {
            if (set)
            {
                graphicsDeviceManager.GraphicsDevice.SetRenderTarget(target);
                graphicsDeviceManager.GraphicsDevice.Clear(ClrColor);

            }
            else
            {
                graphicsDeviceManager.GraphicsDevice.SetRenderTarget(null);
            }
        }

        public void SetMainRenderTarget()
        {
            graphicsDeviceManager.GraphicsDevice.SetRenderTarget(MainRenderTarget);
        }

        public void settingsChanged2dImagesRefresh() 
        {
            SpottedArrayCounter<AbsDraw> renderList2D = new SpottedArrayCounter<AbsDraw>(renderList[0].GetList(Graphics.DrawObjType.Texture2D));
            while (renderList2D.Next())
            {
                renderList2D.sel.settingsChangedRefresh();
            }
        }

        public void DebugDrawRenderTarget(RenderTarget2D renderTarget, Rectangle destination)
        {
            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Opaque);
            spriteBatch.Draw(renderTarget, destination, Color.White);
            spriteBatch.End();
        }

        public void Draw2d(int layer)
        {
#if DEBUG
            if (Input.Keyboard.Ctrl)
            {
                lib.DoNothing();
            }
#endif

            spriteBatch.Begin(SpriteSortMode.BackToFront, BlendState.AlphaBlend, SamplerState.LinearClamp, null, null, null, renderList[layer].TransformMatrix);

            KeepDraw2D(layer);

            spriteBatch.End();
        }

        public void Draw2d(int layer, BlendState blendState)
        {
            spriteBatch.Begin(SpriteSortMode.BackToFront, blendState, SamplerState.LinearClamp, null, null, null, renderList[layer].TransformMatrix);

            KeepDraw2D(layer);

            spriteBatch.End();
        }

        public void KeepDraw2D(int layer)
        {
            SpottedArrayCounter<AbsDraw> renderList2D = new SpottedArrayCounter<AbsDraw>(renderList[layer].GetList(Graphics.DrawObjType.Texture2D));

            while (renderList2D.Next())
            {
                renderList2D.sel.Draw(0);
            }
        }

        public void DrawGenerated(int layer, int cameraIndex)
        {
            graphicsDeviceManager.GraphicsDevice.DepthStencilState = DepthStencilState.Default;
#if DEBUG
            int activeRenderCount = 0;

            //var detailLayerMesh = renderList[0].GetList(DrawObjType.Mesh).toList();

#endif
            SpottedArrayCounter<AbsDraw> drawList = new SpottedArrayCounter<AbsDraw>(renderList[layer].GetList(Graphics.DrawObjType.MeshGenerated));
            while (drawList.Next())
            {
                drawList.sel.Draw(cameraIndex);
#if DEBUG
                ++activeRenderCount;
#endif
            }
            Engine.Draw.PreviousVertexBuffer = -1;
#if DEBUG
            ++activeRenderCount;
#endif
        }

        

        protected void Draw3d(int layer, int cameraIndex)
        {
            //Debug.TimeMeasure time = new Debug.TimeMeasure("Draw3d " + layer.ToString());

            //BeginDraw3D();

            SpottedArrayCounter<AbsDraw> drawList = new SpottedArrayCounter<AbsDraw>(renderList[layer].GetList(Graphics.DrawObjType.Mesh));
            while (drawList.Next())
            {
                drawList.sel.Draw(cameraIndex);
            }

           // time.EndMeasure();

            //System.Threading.Thread.Sleep(1);
        }
        
        public void RenderBasicOneLayer()
        {
            Ref.draw.AddToContainer = null;

            spriteBatch.GraphicsDevice.Clear(ClrColor);
            Draw2d((int)RenderLayer.Layer2);

            Camera.RecalculateMatrices();
            Camera.updateBillboard();
            DrawGenerated(0, 0);

            Draw3d(0, 0);

            ParticleHandler.Draw(Camera);
           
            Draw2d(0);
        }

        public void RenderBasic2D()
        {
            Ref.draw.AddToContainer = null;

            spriteBatch.GraphicsDevice.Clear(ClrColor);

            if (spriteBatch.IsDisposed)
            {
                ClrColor = Color.Green;
            }
            
            Draw2d(0);
        }

        public void MainDrawLoop()
        {
            if (Engine.Screen.ScreenIsReady && Engine.LoadContent.BaseContentLoaded)
            {
                StateHandler.RenderLoop();

                var startTimestamp = Stopwatch.GetTimestamp();
                drawInContainersEvent();

                graphicsDeviceManager.GraphicsDevice.SetRenderTarget(MainRenderTarget);
                //Engine.Draw.TextureEffects?[(int)Graphics.TextureEffectType.Flat]?.flushBuffer();
                drawEvent();

                var frameRenderTimeInMs = (float)Stopwatch.GetElapsedTime(startTimestamp).TotalMilliseconds;
                StateHandler.RenderTimePass(frameRenderTimeInMs);

                if (PlatformSettings.DebugPerformanceText)
                {
                    int stdCalls = drawBatch != null ? drawBatch.LastFrameStandardDrawCalls : 0;
                    int instCalls = drawBatch != null ? drawBatch.LastFrameInstancedDrawCalls : 0;
                    int instUnits = drawBatch != null ? drawBatch.LastFrameRenderedInstances : 0;
                    int batches = drawBatch != null ? drawBatch.LastFrameBatchCount : 0;
                    int slices = drawBatch != null ? drawBatch.LastFrameFrameSlices : 0;
                    long uploadedBytes = drawBatch != null ? drawBatch.LastFrameUploadedBytes : 0;
                    float prepMs = drawBatch != null ? drawBatch.LastFramePrepBatchesTimeMs : 0f;
                    float depthMs = drawBatch != null ? drawBatch.LastFrameDrawDepthTimeMs : 0f;
                    float litMs = drawBatch != null ? drawBatch.LastFrameDrawLitTimeMs : 0f;

                    DebugExtensions.RenderOverlay.Instance.RecordFrame(
                        frameRenderTimeInMs,
                        prepBatchesTimeMs: prepMs,
                        drawDepthTimeMs: depthMs,
                        drawLitTimeMs: litMs,
                        standardDrawCalls: stdCalls,
                        instancedDrawCalls: instCalls,
                        renderedInstances: instUnits,
                        batchCount: batches,
                        frameSliceCount: slices,
                        uploadedBytes: uploadedBytes
                    );

                    DrawOutlinedDebugText(4);
                }
                if (Update.SlowDownMarker > 0)
                {
                    spriteBatch.Begin(SpriteSortMode.BackToFront, StandardBlendState);
                    spriteBatch.Draw(Engine.LoadContent.Texture(LoadedTexture.WhiteArea), new Rectangle(20, 20, 40, 40), Color.Red);
                    spriteBatch.End();
                    --Update.SlowDownMarker;
                }

                if (IsScreenshotRequested)
                {
                    if (!IsScreenshotProcessed)
                    {
                        IsScreenshotProcessed = true;
                        SaveScreenshot(MainRenderTarget);
                    }
                }
                else
                {
                    if (IsScreenshotProcessed)
                    {
                        IsScreenshotProcessed = false;
                    }
                }

                graphicsDeviceManager.GraphicsDevice.SetRenderTarget(null);

                spriteBatch.Begin(SpriteSortMode.Immediate);
                spriteBatch.Draw(MainRenderTarget, Screen.MonitorTargetRect, Color.White);
                foreach (var ins in Input.Mouse.Instances)
                {
                    ins.Draw();
                }
                spriteBatch.End();
            }
            else
            {

                graphicsDeviceManager.GraphicsDevice.SetRenderTarget(null);
                graphicsDeviceManager.GraphicsDevice.Clear(ClrColor);
                Draw2d(0);
                
            }
        }

        private void SaveScreenshot(RenderTarget2D renderTarget)
        {
            try
            {
                string baseDir = VikingEngine.DataStream.FilePath.StorageDirectory();
                if (string.IsNullOrEmpty(baseDir))
                {
                    baseDir = System.IO.Directory.GetCurrentDirectory();
                }

                string dir = System.IO.Path.Combine(baseDir, "Screenshots");
                if (!System.IO.Directory.Exists(dir))
                {
                    System.IO.Directory.CreateDirectory(dir);
                }

                string fileName = $"Screenshot_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.png";
                string filePath = System.IO.Path.Combine(dir, fileName);

                using (var stream = new System.IO.FileStream(filePath, System.IO.FileMode.Create))
                {
                    renderTarget.SaveAsPng(stream, renderTarget.Width, renderTarget.Height);
                }

                VikingEngine.Debug.Log($"Screenshot saved: {filePath}");
            }
            catch (Exception ex)
            {
                VikingEngine.Debug.LogError($"Screenshot failed: {ex.Message}");
            }
        }

        private void DrawOutlinedDebugText(int outlineThickness)
        {
            spriteBatch.Begin(SpriteSortMode.Deferred, StandardBlendState);

            var shadowColor = new Color(0, 0, 0, 32);
            var scale = 0.8f;//0.6f;//0.5f;
            for (var x = -outlineThickness; x <= outlineThickness; x++)
            {
                for (var y = -outlineThickness; y <= outlineThickness; y++)
                {
                    if (x == 0 && y == 0)
                    {
                        continue;
                    }

                    spriteBatch.DrawString(
                        LoadContent.Font(LoadedFont.Console),
                        DebugUpdateTimeText,
                        FPSpos + new Vector2(x, y),
                        shadowColor,
                        0,
                        Vector2.Zero,
                        scale,
                        SpriteEffects.None,
                        0);
                }
            }

            spriteBatch.DrawString(
                LoadContent.Font(LoadedFont.Console),
                DebugUpdateTimeText,
                FPSpos,
                Color.White,
                0,
                Vector2.Zero,
                scale,
                SpriteEffects.None,
                0);

            spriteBatch.End();
        }

        protected void clearDepthBuffer()
        {
            MainRenderTarget.GraphicsDevice.Clear(ClearOptions.DepthBuffer, ColorExt.Empty, 1f, 0);
        }

        virtual protected void drawInContainersEvent()
        {
            for (int i = 0; i < drawContainers.Count; ++i)
            {
                drawContainers[i].DrawToTarget();
            }
        }

        virtual public void OnShaderChange(ShaderChangeType changeType)
        { }

        virtual protected void drawEvent()
        {
            RenderBasicOneLayer();
        }

        #region UNUSED
        public void AddToRenderList(Graphics.AbsDraw obj, bool add, int layer)
        {
#if PCGAME
            if (obj == null)
                throw new Exception("Draw object is null");
#endif

            if (add)
            {
                obj.inRenderLayer = layer;
                renderList[layer].AddObj(obj);
            }
            else
            {
                renderList[layer].RemoveObj(obj);
            }
        }

        public void RenderMultilayer2D()
        {
            spriteBatch.GraphicsDevice.Clear(ClrColor);
            Draw2d(2);
            Draw2d(1);
            Draw2d(0);
        }

        public Vector2 From3DToScreenPos(Vector3 objectPos)
        {
            Vector3 pos = graphicsDeviceManager.GraphicsDevice.Viewport.Project(
                Vector3.Zero, Camera.Projection,
                Camera.ViewMatrix, Matrix.CreateTranslation(objectPos));
            Vector2 ret = Vector2.Zero;
            ret.X = pos.X;
            ret.Y = pos.Y;
            return ret;
        }

        public void RenderDebug(List<AbsDraw2D> images)
        {
            spriteBatch.GraphicsDevice.Clear(Color.Black);
            spriteBatch.Begin(SpriteSortMode.BackToFront, BlendState.AlphaBlend);

            foreach (AbsDraw2D img in images)
            {
                img.Draw(0);
            }
            spriteBatch.End();
        }
        #endregion
    }
    
    public class RenderList
    {
        public Matrix TransformMatrix { get; private set; }
        Vector2 store2Dtrans = Vector2.Zero;
        float scale = 1;

        public Vector2 Transform2D
        {
            set
            {
                store2Dtrans = value;
                updateTransformMatrix();
            }
            get
            {
                return store2Dtrans;
            }
        }
        public float Scale2D
        {
            set
            {
                scale = value;
                updateTransformMatrix();
            }
            get { return scale; }
        }

        void updateTransformMatrix()
        {
            Vector3 translate = Vector3.Zero;
            translate.X = store2Dtrans.X;
            translate.Y = store2Dtrans.Y;
            TransformMatrix = Matrix.CreateTranslation(translate) * Matrix.CreateScale(new Vector3(scale, scale, 1f));
        }

        SpottedArray<Graphics.AbsDraw>[] render = new SpottedArray<Graphics.AbsDraw>[(int)Graphics.DrawObjType.NUM];

        public RenderList()
        {
            TransformMatrix = Matrix.Identity;
            for (int i = 0; i < (int)Graphics.DrawObjType.NUM; i++)
            {
                render[i] = new SpottedArray<Graphics.AbsDraw>();
            }
        }
        public int AddObj(Graphics.AbsDraw obj)
        {
            return render[(int)obj.DrawType].Add(obj);
        }
        public void RemoveObj(Graphics.AbsDraw obj)
        {
            render[(int)obj.DrawType].Remove(obj);
        }

        public void RemoveObj(Graphics.AbsDraw obj, int index)
        {
            render[(int)obj.DrawType].RemoveAt_EqualSafeCheck(obj, index);
        }

        public SpottedArray<Graphics.AbsDraw> GetList(Graphics.DrawObjType type)
        { return render[(int)type]; }
        
        public void Clear()
        {
            for (int i = 0; i < (int)Graphics.DrawObjType.NUM; i++)
            {
                render[i].Clear();
            }

            store2Dtrans = Vector2.Zero;
            scale = 1;
            updateTransformMatrix();
        }
        public override string ToString()
        {
            string result = TextLib.EmptyString;
            for (Graphics.DrawObjType type = (Graphics.DrawObjType)0; type < Graphics.DrawObjType.NUM; type++)
            {
                result += type.ToString() + render[(int)type].Count.ToString() + ", ";
            }
            return result;
        }
    }
    public struct GroundTexturePart
    {
        public List<Graphics.Image> Images;
        int myIndex;

        public GroundTexturePart(int index)
        {
            myIndex = index;
            Images = new List<VikingEngine.Graphics.Image>();
        }
        
    }
    public class AddDrawObj : OneTimeTrigger
    {
        Graphics.AbsDraw obj; bool add;
        public AddDrawObj(Graphics.AbsDraw obj, bool add)
            : base(false)
        {
            Debug.LogError("Adding draw obj during thread:" + obj.ToString() + ", add:" + add.ToString());

            this.obj = obj;
            this.add = add;
            AddToOrRemoveFromUpdateList(true);

        }
        public override void Time_Update(float time)
        {
            if (add)
            {
                Ref.draw.AddToRenderList(obj);
            }
           else
            {
                Ref.draw.RemoveFromRenderList(obj);
            }
        }
    }
    public struct AddToRenderObj
    {
        public AbsDraw img;
        public int layer;
        public bool add;
        public AddToRenderObj(AbsDraw img, bool add)
        {
            this.img = img;
            this.add = add;
            this.layer = Ref.draw.CurrentRenderLayer;
        }
    }

    public enum ShaderChangeType
    {
        ShadowMap,
    }
}
