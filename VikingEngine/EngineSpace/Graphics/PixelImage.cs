using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.IO;
using System.Threading;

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
        private string releaseSite;
        private int invalidUseReported;
        private long lastUploadFrame = -1;
        private bool uploadPending;
        private int pendingMinY = int.MaxValue;
        private int pendingMaxY = -1;

        internal static bool ShouldDeferUpload(bool syncEnabled, bool isMainThread, long currentFrame, long lastUploadFrame)
        {
            return syncEnabled && !isMainThread && currentFrame == lastUploadFrame;
        }

        internal static void MergeRowSpan(int startY, int rowCount, int textureHeight, ref int pendingMinY, ref int pendingMaxY)
        {
            if (rowCount <= 0 || textureHeight <= 0)
            {
                return;
            }
            int clampedStart = Math.Max(0, startY);
            int clampedEnd = Math.Min(textureHeight - 1, startY + rowCount - 1);
            if (clampedEnd < clampedStart)
            {
                return;
            }
            if (clampedStart < pendingMinY)
            {
                pendingMinY = clampedStart;
            }
            if (clampedEnd > pendingMaxY)
            {
                pendingMaxY = clampedEnd;
            }
        }

        internal void RecordReleaseSite(string reason, bool includeStack)
        {
            string threadName = Thread.CurrentThread.Name;
            if (string.IsNullOrEmpty(threadName))
            {
                threadName = "Thread#" + Thread.CurrentThread.ManagedThreadId;
            }
            string site = reason + " on '" + threadName + "' at drawFrame " + GpuResourceSync.CurrentDrawFrame;
            if (includeStack)
            {
                site += ":\n" + Environment.StackTrace;
            }
            Volatile.Write(ref releaseSite, site);
        }

        private void reportInvalidGpuAccess(string operation)
        {
            if (Interlocked.Exchange(ref invalidUseReported, 1) == 0)
            {
                string texName = string.IsNullOrEmpty(Name) ? "unnamed" : Name;
                string threadName = Thread.CurrentThread.Name;
                if (string.IsNullOrEmpty(threadName))
                {
                    threadName = "Thread#" + Thread.CurrentThread.ManagedThreadId;
                }
                string recordedRelease = Volatile.Read(ref releaseSite) ?? "unknown (not released through GpuResourceSync)";
                Debug.LogError(
                    "PixelTexture '" + texName + "' (" + Width + "x" + Height + ") invalid GPU access in " + operation +
                    " (IsDisposed=" + IsDisposed + ", pixelsNull=" + (this.pixels == null) + ") on '" + threadName +
                    "'.\nReleased at: " + recordedRelease +
                    "\nUsed at:\n" + Environment.StackTrace);
            }
        }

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
                if (IsDisposed || this.pixels == null)
                {
                    reportInvalidGpuAccess(nameof(ApplyPixelsToTexture));
                    return;
                }
                long frame = GpuResourceSync.CurrentDrawFrame;
                if (ShouldDeferUpload(GpuResourceSync.Enabled, GpuResourceSync.IsMainThread, frame, lastUploadFrame))
                {
                    pendingMinY = 0;
                    pendingMaxY = Height - 1;
                    Volatile.Write(ref uploadPending, true);
                    return;
                }
                SetData(this.pixels);
                lastUploadFrame = frame;
                pendingMinY = int.MaxValue;
                pendingMaxY = -1;
                Volatile.Write(ref uploadPending, false);
            }
        }
        public void ApplyPixelsToTexture(Color[] pixels)
        {
            using (GpuResourceSync.Acquire())
            {
                this.pixels = pixels;
                if (IsDisposed || this.pixels == null)
                {
                    reportInvalidGpuAccess(nameof(ApplyPixelsToTexture));
                    return;
                }
                long frame = GpuResourceSync.CurrentDrawFrame;
                if (ShouldDeferUpload(GpuResourceSync.Enabled, GpuResourceSync.IsMainThread, frame, lastUploadFrame))
                {
                    pendingMinY = 0;
                    pendingMaxY = Height - 1;
                    Volatile.Write(ref uploadPending, true);
                    return;
                }
                base.SetData(this.pixels);
                lastUploadFrame = frame;
                pendingMinY = int.MaxValue;
                pendingMaxY = -1;
                Volatile.Write(ref uploadPending, false);
            }
        }

        public void ApplyPixelsToTextureRows(int startY, int rowCount)
        {
            if (rowCount <= 0)
            {
                return;
            }
            using (GpuResourceSync.Acquire())
            {
                if (IsDisposed || this.pixels == null)
                {
                    reportInvalidGpuAccess(nameof(ApplyPixelsToTextureRows));
                    return;
                }
                if (!Volatile.Read(ref uploadPending))
                {
                    pendingMinY = int.MaxValue;
                    pendingMaxY = -1;
                }
                MergeRowSpan(startY, rowCount, Height, ref pendingMinY, ref pendingMaxY);
                if (pendingMaxY < pendingMinY)
                {
                    return;
                }
                long frame = GpuResourceSync.CurrentDrawFrame;
                if (ShouldDeferUpload(GpuResourceSync.Enabled, GpuResourceSync.IsMainThread, frame, lastUploadFrame))
                {
                    Volatile.Write(ref uploadPending, true);
                    return;
                }
                int uploadRows = pendingMaxY - pendingMinY + 1;
                if (pendingMinY == 0 && uploadRows >= Height)
                {
                    SetData(this.pixels);
                }
                else
                {
                    Rectangle rect = new Rectangle(0, pendingMinY, Width, uploadRows);
                    SetData(0, rect, this.pixels, pendingMinY * Width, uploadRows * Width);
                }
                lastUploadFrame = frame;
                pendingMinY = int.MaxValue;
                pendingMaxY = -1;
                Volatile.Write(ref uploadPending, false);
            }
        }

        public void FlushPendingUpload()
        {
            if (!Volatile.Read(ref uploadPending))
            {
                return;
            }
            using (GpuResourceSync.Acquire())
            {
                if (IsDisposed || this.pixels == null)
                {
                    pendingMinY = int.MaxValue;
                    pendingMaxY = -1;
                    Volatile.Write(ref uploadPending, false);
                    reportInvalidGpuAccess(nameof(FlushPendingUpload));
                    return;
                }
                if (!Volatile.Read(ref uploadPending))
                {
                    return;
                }
                long frame = GpuResourceSync.CurrentDrawFrame;
                if (ShouldDeferUpload(GpuResourceSync.Enabled, GpuResourceSync.IsMainThread, frame, lastUploadFrame))
                {
                    return;
                }
                if (pendingMaxY >= pendingMinY)
                {
                    int uploadRows = pendingMaxY - pendingMinY + 1;
                    if (pendingMinY == 0 && uploadRows >= Height)
                    {
                        SetData(this.pixels);
                    }
                    else
                    {
                        Rectangle rect = new Rectangle(0, pendingMinY, Width, uploadRows);
                        SetData(0, rect, this.pixels, pendingMinY * Width, uploadRows * Width);
                    }
                    lastUploadFrame = frame;
                }
                pendingMinY = int.MaxValue;
                pendingMaxY = -1;
                Volatile.Write(ref uploadPending, false);
            }
        }

        public void PullPixelsFromTexture()
        {
            using (GpuResourceSync.Acquire())
            {
                if (IsDisposed || this.pixels == null)
                {
                    reportInvalidGpuAccess(nameof(PullPixelsFromTexture));
                    return;
                }
                GetData(this.pixels);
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

        public void ClearPixelRows(int startY, int rowCount)
        {
            if (rowCount <= 0 || Height <= 0)
            {
                return;
            }
            int clampedStart = Math.Max(0, startY);
            int clampedEnd = Math.Min(Height - 1, startY + rowCount - 1);
            int clampedCount = clampedEnd - clampedStart + 1;
            if (clampedCount > 0)
            {
                Array.Clear(pixels, clampedStart * Width, clampedCount * Width);
            }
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
