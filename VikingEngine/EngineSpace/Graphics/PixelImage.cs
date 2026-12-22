using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.IO;

namespace VikingEngine.Graphics
{
    /// <summary>
    /// Image with easy access to change idividual pixels
    /// </summary>
    class PixelImage : ImageAdvanced
    {
        public PixelTexture pixelTexture;

        public PixelImage(Vector2 pos, Vector2 drawSize, ImageLayers layer, bool centerMidpoint, IntVector2 texureSize, bool addToRender)
            : base(SpriteName.NO_IMAGE, pos, drawSize, layer, centerMidpoint, addToRender)
        {
            pixelTexture = new PixelTexture(texureSize);
            ImageSource = new Rectangle(0, 0, Texture.Width, Texture.Height);
        }

        
    }

    class PixelTexture : Texture2D
    {
        public bool updateFlag = false;
        Color[] pixels;

        private PixelTexture(GpuResourceSync.Scope scope, GraphicsDevice gd, int width, int height)
            : base(gd, width, height)
        {
            try
            {
                GpuResourceSync.Track(this);
            }
            finally
            {
                scope.Dispose();
            }
        }

        public PixelTexture(IntVector2 texureSize)
            : this(GpuResourceSync.Acquire(), Engine.Draw.graphicsDeviceManager.GraphicsDevice, texureSize.X, texureSize.Y)
        {
            pixels = new Color[texureSize.X * texureSize.Y];
        }
        public PixelTexture(Texture2D sourceTexture)
            : this(GpuResourceSync.Acquire(), sourceTexture.GraphicsDevice, sourceTexture.Width, sourceTexture.Height)
        {
            pixels = new Color[sourceTexture.Width * sourceTexture.Height];

            using (GpuResourceSync.Acquire())
            {
                sourceTexture.GetData(pixels);
                this.SetData(pixels);
            }
        }
        public bool InBound(IntVector2 pos)
        {
            return pos.X >= 0 && pos.X < Width &&
                 pos.Y >= 0 && pos.Y < Height;
        }

        public bool InBound_TwoPixels(IntVector2 pos)
        {
            return pos.X >= 0 && pos.X + 1 < Width &&
                 pos.Y >= 0 && pos.Y + 1 < Height;
        }
        public void SetPixel(IntVector2 pos, Color col)
        {
            pixels[pos.X + pos.Y * Width] = col;
        }

        public void SetPixel(int x, int y, Color col)
        {
            pixels[x + y * Width] = col;
        }

        public Color GetPixel(int x, int y)
        {
            return pixels[x + y * Width];
        }

        public bool TryGetPixel(int x, int y, out Color color)
        {
            if (x >= 0 && x < Width &&
                y >= 0 && y < Height)
            {
                color = pixels[x + y * Width];
                return true;
            }

            color = ColorExt.Empty;
            return false;
        }

        public bool TryGetPixel(IntVector2 pos, out Color color)
        {
            if (pos.X >= 0 && pos.X < Width &&
                pos.Y >= 0 && pos.Y < Height)
            {
                color = pixels[pos.X + pos.Y * Width];
                return true;
            }

            color = ColorExt.Empty;
            return false;
        }

        public void TrySetPixel(IntVector2 pos, Color col)
        {
            if (pos.X >= 0 && pos.X < Width &&
                pos.Y >= 0 && pos.Y < Height)
            {
                pixels[pos.X + pos.Y * Width] = col;
            }
        }

        public void SetTwoPixels(IntVector2 pos, Color col1, Color col2)
        {
            int index = pos.X + pos.Y * Width;
            pixels[index] = col1;
            pixels[index + 1] = col2;
        }

        public void ApplyPixelsToTexture()
        {
            using (GpuResourceSync.Acquire())
            {
                SetData(pixels);
            }
        }
        public void ApplyPixelsToTexture(Color[] pixels)
        {
            this.pixels = pixels;
            using (GpuResourceSync.Acquire())
            {
                base.SetData(pixels);
            }
        }

        public void PullPixelsFromTexture()
        {
            using (GpuResourceSync.Acquire())
            {
                GetData(pixels);
            }
        }

        public void ClearPixelArray(Color color)
        {
            Array.Fill(pixels, color);
        }
        public void ClearPixelArray()
        {
            Array.Clear(pixels);
        }

        public void SaveAsPNG(string path)
        {
            DateTime date = DateTime.Now;
            Stream stream = File.Create(path + ".png");
            SaveAsPng(stream, Width, Height);
        }

        public IntVector2 Size()
        { 
            return new IntVector2(Width, Height);
        }
    }
}
