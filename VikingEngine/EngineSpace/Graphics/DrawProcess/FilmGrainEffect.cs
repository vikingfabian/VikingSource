using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using VikingEngine.Graphics;
using VikingEngine.ToGG.ToggEngine;

namespace VikingEngine.EngineSpace.Graphics.DrawProcess
{
    class FilmGrainEffect
    {
        //public const bool EnableFilmGrain = true;
        const float FilmGrainStrength = 0.02f;
        const float FilmGrainSize = 4f;
        const float FilmGrainPanScale = 0.85f;
        const float FilmBlurRadius = 0.35f;
        const float FilmEdgeBlurRadius = 1.6f;
        static readonly Vector3 FilmTintColor = new Vector3(0.8f, 0.9f, 1f);
        const float FilmTintStrength = 0.04f;
        const float FilmEdgeTintStrength = 0.4f;
        const float FilmEdgeDarkenStrength = 0.25f;

        //RenderTarget2D sceneRenderTarget;
        Effect effect;

        Vector2 panOffset;
        Vector2 prevCameraLookTarget;
        bool hasPrevCameraLookTarget;

        public FilmGrainEffect()
        {
            effect = Engine.LoadContent.LoadShader("FilmGrainEffect");
            effect.Parameters["TexelSize"]?.SetValue(new Vector2(1f / Engine.Screen.Width, 1f / Engine.Screen.Height));
            effect.Parameters["GrainStrength"]?.SetValue(FilmGrainStrength);
            effect.Parameters["GrainSize"]?.SetValue(FilmGrainSize);
            effect.Parameters["BlurRadius"]?.SetValue(FilmBlurRadius);
            effect.Parameters["EdgeBlurRadius"]?.SetValue(FilmEdgeBlurRadius);
            effect.Parameters["TintColor"]?.SetValue(FilmTintColor);
            effect.Parameters["TintStrength"]?.SetValue(FilmTintStrength);
            effect.Parameters["EdgeTintStrength"]?.SetValue(FilmEdgeTintStrength);
            effect.Parameters["EdgeDarkenStrength"]?.SetValue(FilmEdgeDarkenStrength);
        }

        public void Apply(RenderTarget2D source, AbsCamera camera)
        {

            //if (Ref.draw.ActivePlayerScreens.Count > 0)
            //{
                //var cam = Ref.draw.ActivePlayerScreens[0].view.Camera;
                //if (cam != null)
                //{
                    Vector2 lookTarget = camera.LookTargetXZ;
                    if (hasPrevCameraLookTarget)
                    {
                        Vector2 delta = lookTarget - prevCameraLookTarget;
                        float pixelsPerUnit = source.Height / Math.Max(camera.CurrentZoom, 1f);
                        panOffset += delta * (pixelsPerUnit * FilmGrainPanScale);
                        panOffset.X %= 4096f;
                        panOffset.Y %= 4096f;
                    }
                    prevCameraLookTarget = lookTarget;
                    hasPrevCameraLookTarget = true;
                //}
            //}

            var graphicsDevice = Engine.Draw.graphicsDeviceManager.GraphicsDevice;
            graphicsDevice.SetRenderTarget(source);
            graphicsDevice.Viewport = Engine.Draw.defaultViewport;

            //effect.Parameters["TexelSize"]?.SetValue(new Vector2(1f / source.Width, 1f / source.Height));
            effect.Parameters["GrainOffset"]?.SetValue(panOffset);

            var spriteBatch = Ref.draw.spriteBatch;
            spriteBatch.Begin(
                SpriteSortMode.Immediate,
                BlendState.Opaque,
                SamplerState.LinearClamp,
                DepthStencilState.None,
                RasterizerState.CullNone,
                effect);
            spriteBatch.Draw(source, new Rectangle(0, 0, source.Width, source.Height), Color.White);
            spriteBatch.End();
        }

        //public void DeleteMe()
        //{
        //    VikingEngine.Graphics.GpuResourceSync.Release(sceneRenderTarget);
        //}
    }
}
