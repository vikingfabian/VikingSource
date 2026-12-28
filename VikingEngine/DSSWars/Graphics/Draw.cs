using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using VikingEngine.DSSWars.GameState.VoxelEditor;
using VikingEngine.DSSWars.Map.MapData;
using VikingEngine.DSSWars.Map.MapLayer;
using VikingEngine.Engine;
using VikingEngine.EngineSpace.Graphics.DeferredRendering;
using VikingEngine.EngineSpace.Graphics.DeferredRendering.Lights;
using VikingEngine.EngineSpace.Graphics.DrawProcess;
using VikingEngine.Graphics;
using VikingEngine.ToGG.Commander.UnitsData;
using VikingEngine.ToGG.ToggEngine;

namespace VikingEngine.DSSWars
{
    class DrawMenu : Engine.Draw
    {
        public DrawMenu()
            : base()
        {
        }

        protected override void drawEvent()
        {
            spriteBatch.GraphicsDevice.Clear(Ref.draw.ClrColor);
            Engine.Draw.graphicsDeviceManager.GraphicsDevice.BlendState = BlendState.AlphaBlend;
            Draw2d(0);
            Draw2d(1, BlendState.Additive);
        }
        protected override int renderLayerCount
        {
            get
            {
                return 2;
            }
        }
    }

    class DrawGame : Engine.Draw
    {
        RenderTarget2D overviewMapTarget;
        
        public const int NearLayer = 0;
        public const int MidLayer = 1;
        public const int FarLayer = 2;
        public const int WaterEffectLayer = 3;

        ShadowProcessor shadowProcessor = new ShadowProcessor();
        FilmGrainEffect filmGrain = new FilmGrainEffect();
        //OceanProcess oceanProcess;
        public DrawGame()
            : base()
        {
            ClrColor = DssLib.FogColor;

            using (Graphics.GpuResourceSync.Acquire())
            {
                overviewMapTarget = Graphics.GpuResourceSync.Track(new RenderTarget2D(graphicsDeviceManager.GraphicsDevice, MainRenderTarget.Width, MainRenderTarget.Height, false, SurfaceFormat.Color, DepthFormat.Depth24));
            }

            drawBatch = new DrawBatchCollection();

            if (DssRef.storage.playerCount > 1)
            {
                CreateMainTarget(true);
            }

            //filmGrain.GetSceneTarget(MainRenderTarget);
        }

        public void initMapShaders()
        {
            //oceanProcess = DssRef.state.detailMap.createOceanProcess();
        }

        public override void OnShaderChange(ShaderChangeType changeType)
        {
            switch (changeType)
            {
                case ShaderChangeType.ShadowMap:
                    shadowProcessor.refreshMapSize();
                    break;
            }
        }

        public override void DeleteMe()
        {
            base.DeleteMe();
            Graphics.GpuResourceSync.Release(overviewMapTarget);
            //filmGrain.DeleteMe();
        }

        bool renderShadows(float perc) 
        {
            if (Ref.gamesett.renderShadows)
            {
                return perc <= Ref.gamesett.shadowDistancePerc;
            }
            return false;
        }
       
        protected override void drawEvent()
        {
            //Viewport saveView = graphicsDeviceManager.GraphicsDevice.Viewport;
            bool hasFadingLayer = false;

            Engine.Draw.graphicsDeviceManager.GraphicsDevice.BlendState = BlendState.AlphaBlend;
            updateLights();

            for (int cameraIndex = 0; cameraIndex < ActivePlayerScreens.Count; ++cameraIndex)
            {
                Engine.PlayerData p = ActivePlayerScreens[cameraIndex];

                MapLayerManager drawUnits = MapLayerManager.CameraIndexToView[cameraIndex];
                if (drawUnits.prevLayer != null)
                {
                    hasFadingLayer = true;
                }
            }

            //DrawShadowMap(0);

            if (hasFadingLayer)
            { //Draw overview to rendertarget
                graphicsDeviceManager.GraphicsDevice.DepthStencilState = DepthStencilState.Default;
                SetRenderTarget(true, overviewMapTarget, Color.White);

                for (int cameraIndex = 0; cameraIndex < ActivePlayerScreens.Count; ++cameraIndex)
                {
                    EffectBasicVertexColor.Singleton.basicEffect.DirectionalLight1.DiffuseColor = DssRef.state.localPlayers[cameraIndex].ShaderThemeColor;

                    MapLayerManager drawUnits = MapLayerManager.CameraIndexToView[cameraIndex];
                    if (drawUnits.prevLayer != null)
                    {
                        drawDetailLayer(cameraIndex, drawUnits.prevLayer, overviewMapTarget);
                    }
                }
            }

            //var sceneTarget = filmGrain.GetSceneTarget(MainRenderTarget);

            graphicsDeviceManager.GraphicsDevice.SetRenderTarget(MainRenderTarget);
            graphicsDeviceManager.GraphicsDevice.Clear(ClrColor);

            for (int cameraIndex = 0; cameraIndex < ActivePlayerScreens.Count; ++cameraIndex)
            {
                
                    EffectBasicVertexColor.Singleton.basicEffect.DirectionalLight1.DiffuseColor = DssRef.state.localPlayers[cameraIndex].ShaderThemeColor;
                MapLayerManager drawUnits = MapLayerManager.CameraIndexToView[cameraIndex];

                    drawDetailLayer(cameraIndex, drawUnits.current, MainRenderTarget);
                
            }


            if (hasFadingLayer)
            { //Draw overview rendertarget
                //Engine.Draw.graphicsDeviceManager.GraphicsDevice.DepthStencilState = DepthStencilState.Default;
                Engine.Draw.graphicsDeviceManager.GraphicsDevice.BlendState = BlendState.AlphaBlend;

                for (int cameraIndex = 0; cameraIndex < ActivePlayerScreens.Count; ++cameraIndex)
                {

                    MapLayerManager drawUnits = MapLayerManager.CameraIndexToView[cameraIndex];
                        if (drawUnits.prevLayer != null)
                        {
                            Engine.PlayerData p = ActivePlayerScreens[cameraIndex];
                            graphicsDeviceManager.GraphicsDevice.Viewport = p.view.Viewport;
                            spriteBatch.Begin(SpriteSortMode.BackToFront, BlendState.AlphaBlend, null, null, null, null, renderList[0].TransformMatrix);
                            spriteBatch.Draw(overviewMapTarget,
                                new Rectangle(-p.view.DrawArea.X, -p.view.DrawArea.Y, Engine.Screen.Width, Engine.Screen.Height),
                                new Color(drawUnits.prevLayer.opacity, drawUnits.prevLayer.opacity, drawUnits.prevLayer.opacity, drawUnits.prevLayer.opacity));
                            spriteBatch.End();
                        }
                    
                }

            }


            //for (int cameraIndex = 0; cameraIndex < ActivePlayerScreens.Count; ++cameraIndex)
            //{
            //    DssRef.state.localPlayers[cameraIndex].bUpdateDetailLayer = DssRef.state.localPlayers[cameraIndex].bUnitDetailLayer_buffer;
            //}

            graphicsDeviceManager.GraphicsDevice.Viewport = defaultViewport;


            if (Ref.gamesett.filmGrainPostProcess && ActivePlayerScreens.Count == 1)
            {
                filmGrain.Apply(MainRenderTarget, ActivePlayerScreens[0].view.Camera);
            }
            
            Draw2d(0);

            //shadowProcessor.DrawDebug();
        }

        void updateLights()
        {
            if (Ref.gamesett.renderShadows)
            {
                shadowProcessor.light.SunColor = DssRef.time.shadow_SunColor;
                shadowProcessor.light.lightDirection = DssRef.time.shadow_LightDirection;
            }
            //else
            //{
                EffectBasicVertexColor.Singleton.basicEffect.AmbientLightColor = DssRef.time.ShaderDayLight_Objects;
                MapLayer1_Near.ModelEffect.SetColor(DssRef.time.ShaderDayLight_Map);
            //}
        }

        void drawDetailLayer(int cameraIndex, MapLayer lay, RenderTarget2D previousTarget)
        {
            var localPlayer = DssRef.state.localPlayers[cameraIndex];
            Engine.PlayerData p = ActivePlayerScreens[cameraIndex];

            Camera = p.view.Camera;
            
            graphicsDeviceManager.GraphicsDevice.Viewport = p.view.Viewport;

            switch (lay.type)
            {
                case MapDetailLayerType.Layer1_Near:

                    //SHADOW
                    if (renderShadows(lay.zoom.GetValuePercentPos(Camera.CurrentZoom)))
                    {
                        var area = DssRef.state.culling.players[p.localPlayerIndex].GetState().enterArea;
                        shadowProcessor.light.updateScene(Camera, area.Width * MapTile1_1.ModelScale, area.Height * MapTile1_1.ModelScale);
                        shadowProcessor.BeginShadowMapPass();
                        {
                            shadowProcessor.DrawRenderListMembersDepthOnly(NearLayer, DrawObjType.MeshGenerated, cameraIndex);
                            DssRef.state.mapLayerNear.updateAndDraw(true, shadowProcessor.shader, shadowProcessor.light, cameraIndex, localPlayer);
                            drawBatch.DrawDepth(cameraIndex, shadowProcessor.light, shadowProcessor.shader);
                        }
                        graphicsDeviceManager.GraphicsDevice.SetRenderTarget(previousTarget);
                        graphicsDeviceManager.GraphicsDevice.Viewport = p.view.Viewport;

                        shadowProcessor.DrawModelsWithShadow(NearLayer, Graphics.DrawObjType.MeshGenerated, Camera, cameraIndex);
                        DssRef.state.mapLayerNear.drawWithShadow(cameraIndex, Camera, shadowProcessor.shader, shadowProcessor.light);
                        drawBatch.RemoveAndDraw(true, cameraIndex, Camera, shadowProcessor.shader, shadowProcessor.light);
                    }
                    else
                    {
                        DrawGenerated(NearLayer, cameraIndex);
                        DssRef.state.mapLayerNear.updateAndDraw(false, shadowProcessor.shader, shadowProcessor.light, cameraIndex, localPlayer);
                        drawBatch.RemoveAndDraw(false, cameraIndex, Camera, null, shadowProcessor.light);
                    }
                    graphicsDeviceManager.GraphicsDevice.DepthStencilState = DepthStencilState.Default;
                    graphicsDeviceManager.GraphicsDevice.BlendState = BlendState.AlphaBlend;
                    DssRef.state.mapLayerNear.drawCrossMap(cameraIndex, localPlayer);
                    Draw3d(NearLayer, cameraIndex);
                    //oceanProcess.draw(UnitDetailLayer, Camera, cameraIndex, shadowProcessor.light, shadowProcessor._shadowMap);

                    if (Ref.gamesett.waterFoam)
                    {
                        graphicsDeviceManager.GraphicsDevice.BlendState = BlendState.Additive;
                        DssRef.state.mapLayerNear.drawWaterEdges(cameraIndex);
                        //Draw3d(WaterEffectLayer, cameraIndex);
                        WaveXzEffect.GetWaveSingletonSafe().DrawMeshes(WaterEffectLayer, cameraIndex);
                        graphicsDeviceManager.GraphicsDevice.BlendState = BlendState.AlphaBlend;
                    } 
                    localPlayer.DrawDetalLayer_Mesh(cameraIndex);
                    
                    Engine.ParticleHandler.Draw(p.view.Camera);
                    //Engine.Draw.graphicsDeviceManager.GraphicsDevice.BlendState = BlendState.AlphaBlend;
                    //graphicsDeviceManager.GraphicsDevice.SetRenderTarget(previousTarget);
                    break;

                case MapDetailLayerType.Layer2_Mid:
                    //graphicsDeviceManager.GraphicsDevice.SetRenderTarget(previousTarget);
                    Engine.Draw.graphicsDeviceManager.GraphicsDevice.BlendState = BlendState.Opaque;
                    DssRef.state.mapLayerNear.Update_outOfFocus();
                   
                    DrawGenerated(MidLayer, cameraIndex);
                    Engine.Draw.graphicsDeviceManager.GraphicsDevice.BlendState = BlendState.AlphaBlend;

                    DssRef.state.mapLayerMid.Draw(cameraIndex, localPlayer);
                    Engine.Draw.TextureEffects?[(int)Graphics.TextureEffectType.Flat]?.flushBuffer();
                    Draw3d(MidLayer, cameraIndex);
                    //Draw3d(FarLayer, cameraIndex);
                    localPlayer.DrawMidLayer_Mesh(cameraIndex);
                    break;

                case MapDetailLayerType.Layer4_VeryFar:
                case MapDetailLayerType.Layer3_Far:
                    Engine.Draw.graphicsDeviceManager.GraphicsDevice.BlendState = BlendState.Opaque;
                    DssRef.state.mapLayerNear.Update_outOfFocus();
                    DrawGenerated(FarLayer, cameraIndex);
                    Engine.Draw.graphicsDeviceManager.GraphicsDevice.BlendState = BlendState.AlphaBlend;
                    DssRef.state.mapLayerFar.Draw(cameraIndex, localPlayer);
                    Engine.Draw.TextureEffects?[(int)Graphics.TextureEffectType.Flat]?.flushBuffer();
                    Draw3d(FarLayer, cameraIndex);
                    //Draw3d(FarLayer, cameraIndex);
                    break;                    
            }

            
        }

        protected override int renderLayerCount
        {
            get
            {
                return 4;
            }
        }
    }

}
