using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.Map.MapLayer;
using VikingEngine.Graphics;
using Xunit;

namespace VikingEngine.Tests
{
    public class MapCullingAndTextureSyncTests
    {
        [Fact]
        public void MaptileAreaToChunkArea_EmptyOrNegativeSize_ReturnsZero()
        {
            Assert.Equal(Rectangle2.Zero, WP.MaptileAreaToChunkArea(Rectangle2.Zero));
            Assert.Equal(Rectangle2.Zero, WP.MaptileAreaToChunkArea(new Rectangle2(16, 16, 0, 8)));
            Assert.Equal(Rectangle2.Zero, WP.MaptileAreaToChunkArea(new Rectangle2(16, 16, 8, -4)));
        }

        [Fact]
        public void MaptileAreaToChunkArea_OriginSingleChunk_ReturnsChunkZero()
        {
            Rectangle2 maptiles = new Rectangle2(0, 0, 8, 8);
            Rectangle2 chunks = WP.MaptileAreaToChunkArea(maptiles);

            Assert.Equal(new Rectangle2(0, 0, 1, 1), chunks);
        }

        [Theory]
        [InlineData(-8, 16)]
        [InlineData(-3, 12)]
        public void MaptileAreaToChunkArea_NegativeNorthWestStart_ClampsToChunkZero(int start, int size)
        {
            Rectangle2 chunkGridArea = new Rectangle2(IntVector2.Zero, new IntVector2(16, 16));
            Rectangle2 maptiles = new Rectangle2(start, start, size, size);

            Rectangle2 chunks = WP.MaptileAreaToChunkArea(maptiles);
            chunks.SetBounds(chunkGridArea);

            Assert.Equal(0, chunks.X);
            Assert.Equal(0, chunks.Y);
            Assert.True(chunks.Width > 0);
            Assert.True(chunks.Height > 0);
        }

        [Fact]
        public void MaptileAreaToChunkArea_InteriorCrossBoundary_CoversBothChunks()
        {
            Rectangle2 maptiles = new Rectangle2(7, 7, 2, 2);
            Rectangle2 chunks = WP.MaptileAreaToChunkArea(maptiles);

            Assert.Equal(new Rectangle2(0, 0, 2, 2), chunks);
        }

        [Fact]
        public void MaptileAreaToChunkArea_EastSouthEdge_IncludesLastChunkWhenClamped()
        {
            const int chunkCount = 16;
            const int mapSize = chunkCount * 8;
            Rectangle2 chunkGridArea = new Rectangle2(IntVector2.Zero, new IntVector2(chunkCount, chunkCount));
            Rectangle2 maptiles = new Rectangle2(mapSize - 8, mapSize - 8, 16, 16);

            Rectangle2 chunks = WP.MaptileAreaToChunkArea(maptiles);
            chunks.SetBounds(chunkGridArea);

            Assert.Equal(chunkCount - 1, chunks.RightTile);
            Assert.Equal(chunkCount - 1, chunks.BottomTile);
            Assert.Equal(chunkCount - 1, chunks.X);
            Assert.Equal(chunkCount - 1, chunks.Y);
            Assert.Equal(1, chunks.Width);
            Assert.Equal(1, chunks.Height);
        }

        [Fact]
        public void ShouldDeferUpload_MainThread_NeverDefers()
        {
            Assert.False(PixelTexture.ShouldDeferUpload(syncEnabled: true, isMainThread: true, currentFrame: 5, lastUploadFrame: 5));
            Assert.False(PixelTexture.ShouldDeferUpload(syncEnabled: true, isMainThread: true, currentFrame: 0, lastUploadFrame: 0));
        }

        [Fact]
        public void ShouldDeferUpload_SyncDisabled_NeverDefers()
        {
            Assert.False(PixelTexture.ShouldDeferUpload(syncEnabled: false, isMainThread: false, currentFrame: 5, lastUploadFrame: 5));
        }

        [Fact]
        public void ShouldDeferUpload_BackgroundThread_DefersOnlyOnSameFrame()
        {
            Assert.False(PixelTexture.ShouldDeferUpload(syncEnabled: true, isMainThread: false, currentFrame: 0, lastUploadFrame: -1));
            Assert.False(PixelTexture.ShouldDeferUpload(syncEnabled: true, isMainThread: false, currentFrame: 6, lastUploadFrame: 5));
            Assert.True(PixelTexture.ShouldDeferUpload(syncEnabled: true, isMainThread: false, currentFrame: 5, lastUploadFrame: 5));
        }

        [Fact]
        public void SortChunksCenterOutward_OrdersByDistanceFromCenter()
        {
            IntVector2 center = new IntVector2(5, 5);
            List<IntVector2> chunks = new List<IntVector2>
            {
                new IntVector2(7, 7),
                new IntVector2(5, 5),
                new IntVector2(6, 6),
                new IntVector2(5, 4),
                new IntVector2(6, 5),
            };

            MapLayer1_Near.SortChunksCenterOutward(chunks, center);

            Assert.Equal(center, chunks[0]);
            Assert.Equal(new IntVector2(5, 4), chunks[1]);
            Assert.Equal(new IntVector2(6, 5), chunks[2]);
            Assert.Equal(new IntVector2(6, 6), chunks[3]);
            Assert.Equal(new IntVector2(7, 7), chunks[4]);
        }

        [Fact]
        public void VerticeDrawOrderData_Recycle_ReusesAndGrows16BitArray()
        {
            VerticeDrawOrderData drawOrder = new VerticeDrawOrderData(2, 0, 0);
            Assert.Equal(IndexElementSize.SixteenBits, drawOrder.bitSize);

            drawOrder.Recycle(10, 0, 0);
            ushort[] firstPooled = drawOrder.indexDrawOrder16;
            Assert.NotNull(firstPooled);
            Assert.True(firstPooled.Length >= 4096);
            Assert.True(firstPooled.Length < ushort.MaxValue);

            drawOrder.Recycle(50, 0, 0);
            Assert.Same(firstPooled, drawOrder.indexDrawOrder16);
            Assert.Equal(300, drawOrder.indexDrawOrderLength);

            drawOrder.Recycle(1000, 0, 0);
            Assert.NotSame(firstPooled, drawOrder.indexDrawOrder16);
            Assert.Equal(6000, drawOrder.indexDrawOrderLength);
            Assert.True(drawOrder.indexDrawOrder16.Length >= 6000);
            Assert.True(drawOrder.indexDrawOrder16.Length < ushort.MaxValue);
        }

        [Fact]
        public void BuildVDFromPolygons_WritesExpected16BitQuadIndices()
        {
            List<PolygonColor> polys = new List<PolygonColor>
            {
                new PolygonColor(),
                new PolygonColor(),
            };

            VerticeDataColorTexture vd = PolygonLib.BuildVDFromPolygons(new PolygonsAndTrianglesColor(polys, null));
            ushort[] expected = new ushort[] { 0, 1, 2, 2, 1, 3, 4, 5, 6, 6, 5, 7 };

            Assert.Equal(IndexElementSize.SixteenBits, vd.DrawData.bitSize);
            Assert.Equal(expected.Length, vd.DrawData.indexDrawOrderLength);
            for (int i = 0; i < expected.Length; ++i)
            {
                Assert.Equal(expected[i], vd.DrawData.indexDrawOrder16[i]);
            }
        }

        [Fact]
        public void MergeRowSpan_MergesAndClampsRowBounds()
        {
            int minY = int.MaxValue;
            int maxY = -1;

            PixelTexture.MergeRowSpan(-5, 10, 100, ref minY, ref maxY);
            Assert.Equal(0, minY);
            Assert.Equal(4, maxY);

            PixelTexture.MergeRowSpan(80, 50, 100, ref minY, ref maxY);
            Assert.Equal(0, minY);
            Assert.Equal(99, maxY);

            minY = 20;
            maxY = 30;
            PixelTexture.MergeRowSpan(10, 5, 100, ref minY, ref maxY);
            Assert.Equal(10, minY);
            Assert.Equal(30, maxY);

            PixelTexture.MergeRowSpan(120, 10, 100, ref minY, ref maxY);
            Assert.Equal(10, minY);
            Assert.Equal(30, maxY);

            PixelTexture.MergeRowSpan(50, 0, 100, ref minY, ref maxY);
            Assert.Equal(10, minY);
            Assert.Equal(30, maxY);
        }
    }
}
