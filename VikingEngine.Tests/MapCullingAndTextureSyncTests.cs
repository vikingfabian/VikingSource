using VikingEngine.DSSWars;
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
    }
}
