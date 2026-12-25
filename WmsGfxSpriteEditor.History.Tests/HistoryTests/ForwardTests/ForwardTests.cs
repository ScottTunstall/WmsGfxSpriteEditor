using WmsGfxSpriteEditor.History.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.History.Tests.HistoryTests.ForwardTests
{
    public sealed class ForwardTests
    {
        [Fact]
        public void Should_ReturnNextItem_When_LaterItemExists()
        {
            History history = TestHistoryItem.CreateHistory(1, 2, 3);
            history.Back();
            history.Back();

            Assert.Equal(2, history.Forward().SpriteIndex);
            Assert.Equal(3, history.Forward().SpriteIndex);
            Assert.Equal(2, history.Index);
        }

        [Fact]
        public void Should_ThrowInvalidOperationException_When_AtLastItem()
        {
            History history = TestHistoryItem.CreateHistory(1, 2);

            Assert.Throws<InvalidOperationException>(() => history.Forward());
        }

        [Fact]
        public void Should_ThrowInvalidOperationException_When_HistoryIsEmpty()
        {
            History history = new();

            Assert.Throws<InvalidOperationException>(() => history.Forward());
        }
    }
}
