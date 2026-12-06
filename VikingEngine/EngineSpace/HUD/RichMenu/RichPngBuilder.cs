using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.DataStream;
using VikingEngine.Engine;
using VikingEngine.Graphics;
using VikingEngine.HUD.RichBox;
using VikingEngine.Network;

namespace VikingEngine.Core.EngineSpace.HUD.RichMenu
{
    class RichPngBuilder
    {
        FilePath filePath;
        Texture2D texture;
        Action<object> callback; object callbackTag;
        public RichPngBuilder(Color clearColor, RichBoxContent content, RichBoxSettings settings, 
            IntVector2 imageSize, float renderWidth, FilePath filePath, Action<object> callback, object callbackTag)
        {
            this.callback = callback;
            this.callbackTag = callbackTag;
            this.filePath = filePath;
            float renderscale =  renderWidth / imageSize.X;
            RenderTargetDrawContainer renderList = new RenderTargetDrawContainer(Vector2.Zero, imageSize.Vec * renderscale, ImageLayers.Background0, new List<AbsDraw>());

            Ref.draw.AddToContainer = renderList;
            {
               var richBox = new RichBoxGroup(Vector2.Zero,
                    renderWidth, ImageLayers.Lay0, settings, content, true, true, false);
            }
            Ref.draw.AddToContainer = null;

            renderList.DrawToTarget();
            texture = Ref.draw.ShrinkTexture(clearColor,renderList.renderTarget, imageSize.X, imageSize.Y);
            renderList.DeleteMe();
            new Timer.AsynchActionTrigger(async_storeFile, true);
        }

        void async_storeFile()
        {
            StreamLib.saveTextureAsPNG(texture, filePath);
            callback?.Invoke(callbackTag);
        }
    }
}
