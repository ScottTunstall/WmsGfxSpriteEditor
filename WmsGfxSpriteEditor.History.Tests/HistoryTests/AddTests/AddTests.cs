using WmsGfxSpriteEditor.History.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.History.Tests.HistoryTests.AddTests
{
    public sealed class AddTests
    {
        [Fact]
        public void Should_MakeNewItemCurrent_When_ItemIsAdded()
        {
            History history = new();

            history.Add(TestHistoryItem.Create(1));
            history.Add(TestHistoryItem.Create(2));

            Assert.Equal(2, history.Count);
            Assert.Equal(1, history.Index);
        }

        [Fact]
        public void Should_ReplaceUndoneItems_When_UserHasGoneBack()
        {
            History history = TestHistoryItem.CreateHistory(1, 2, 3);
            history.Back();
            history.Back();

            history.Add(TestHistoryItem.Create(4));

            Assert.Equal(2, history.Count);
            Assert.False(history.CanGoForward);
            Assert.Equal(1, history.Back().SpriteIndex);
        }
    }
}
