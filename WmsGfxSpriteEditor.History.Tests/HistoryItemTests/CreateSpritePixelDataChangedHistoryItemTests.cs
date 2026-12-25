namespace WmsGfxSpriteEditor.History.Tests.HistoryItemTests
{
    public sealed class CreateSpritePixelDataChangedHistoryItemTests
    {
        private const int PixelDataHash = 99;
        private const int SpriteIndex = 7;

        [Fact]
        public void Should_CreateSnapshotItem_When_PixelDataIsGiven()
        {
            byte[] pixelData = [1, 2, 3];

            HistoryItem item = HistoryItem.CreateSpritePixelDataChangedHistoryItem(pixelData, PixelDataHash, SpriteIndex);

            Assert.Equal(OperationType.SpritePixelDataSnapshot, item.OperationType);
            Assert.Same(pixelData, item.PixelData);
            Assert.Equal((UInt128)PixelDataHash, item.PixelDataHash);
            Assert.Equal(SpriteIndex, item.SpriteIndex);
        }
    }
}
