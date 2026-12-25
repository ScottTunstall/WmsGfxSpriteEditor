namespace WmsGfxSpriteEditor.History.Tests.HistoryItemTests.CreateSpritePixelDataChangedHistoryItemTests
{
    public sealed class CreateSpritePixelDataChangedHistoryItemTests
    {
        [Fact]
        public void Should_CreateSnapshotItem_When_PixelDataIsGiven()
        {
            byte[] pixelData = [1, 2, 3];

            HistoryItem item = HistoryItem.CreateSpritePixelDataChangedHistoryItem(pixelData, 99, 7);

            Assert.Equal(OperationType.SpritePixelDataSnapshot, item.OperationType);
            Assert.Same(pixelData, item.PixelData);
            Assert.Equal((UInt128)99, item.PixelDataHash);
            Assert.Equal(7, item.SpriteIndex);
        }
    }
}
