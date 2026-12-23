using Microsoft.Xna.Framework;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.DSSWars;

namespace VikingEngine.Core.DSSWars.Map.MapModels
{
    class FogPixelTexture
    {
        static readonly Color TerrainOnlyCol = Color.MultiplyAlpha(DssLib.FogColor, 0.25f);//new Color(byte.MinValue, byte.MinValue, byte.MinValue, (byte)100);
        static readonly Color FullViewCol = ColorExt.Empty;
        
        public Graphics.PixelTexture texture;
        volatile bool textureNeedsRefresh = false;

        public FogPixelTexture()
        {
            //initTexture();
        }

        public void Update_async()
        {
            var tex = texture;
            if (tex == null)
            {
                return;
            }
            if (textureNeedsRefresh)
            {
                textureNeedsRefresh = false;
                tex.ApplyPixelsToTexture();
            }
            else
            {
                tex.FlushPendingUpload();
            }
        }

        public void initTexture()
        {
            var previousTexture = texture;
            texture = new Graphics.PixelTexture(DssRef.world.sumtileGrid.Size);
            texture.Name = "FogPixelTexture";
            texture.ClearPixelArray(DssLib.FogColor);
            texture.ApplyPixelsToTexture();

            Graphics.GpuResourceSync.Release(previousTexture);
        }

        public void refreshWorld()
        {
            refreshArea(DssRef.world.sumtileGrid.Area);
            
        }

        public void refreshArea(Rectangle2 sumTileArea)
        {
            bool changed = false;
            ForXYLoop loop = new ForXYLoop(sumTileArea);
            while (loop.Next())
            {
                var tile = DssRef.world.sumtileGrid.Get(loop.Position);
                
                if (tile.fogExploreLevel > WorldData.FogOfWarView_None)
                {
                    Color targetCol = tile.fogExploreLevel > WorldData.FogOfWarView_TerrainOnly ? FullViewCol : TerrainOnlyCol;
                    if (texture.GetPixel(loop.Position.X, loop.Position.Y) != targetCol)
                    {
                        texture.SetPixel(loop.Position, targetCol);
                        changed = true;
                    }
                }
            }

            if (changed)
            {
                textureNeedsRefresh = true;
            }
        }
    }
}
