using WmsGfxSpriteEditor.History.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.History.Tests.HistoryTests.ClearTests
{
    public sealed class ClearTests
    {
        [Fact]
        public void Should_LeaveNothingToUndoOrRedo_When_HistoryHasItems()
        {
            History history = TestHistoryItem.CreateHistory(1, 2, 3);
            history.Back();

            history.Clear();

            Assert.Equal(0, history.Count);
            Assert.Equal(-1, history.Index);
            Assert.False(history.CanGoBack);
            Assert.False(history.CanGoForward);
        }
    }
}
