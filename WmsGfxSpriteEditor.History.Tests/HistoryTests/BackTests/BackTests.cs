using WmsGfxSpriteEditor.History.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.History.Tests.HistoryTests.BackTests
{
    public sealed class BackTests
    {
        [Fact]
        public void Should_ReturnPreviousItem_When_EarlierItemExists()
        {
            History history = TestHistoryItem.CreateHistory(1, 2, 3);

            Assert.Equal(2, history.Back().SpriteIndex);
            Assert.Equal(1, history.Back().SpriteIndex);
            Assert.Equal(0, history.Index);
        }

        [Fact]
        public void Should_KeepItemsForRedo_When_GoingBack()
        {
            History history = TestHistoryItem.CreateHistory(1, 2);

            history.Back();

            Assert.Equal(2, history.Count);
            Assert.True(history.CanGoForward);
        }

        [Fact]
        public void Should_ThrowInvalidOperationException_When_AtFirstItem()
        {
            History history = TestHistoryItem.CreateHistory(1);

            Assert.Throws<InvalidOperationException>(() => history.Back());
        }

        [Fact]
        public void Should_ThrowInvalidOperationException_When_HistoryIsEmpty()
        {
            History history = new();

            Assert.Throws<InvalidOperationException>(() => history.Back());
        }
    }
}
