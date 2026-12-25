using WmsGfxSpriteEditor.History.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.History.Tests.HistoryTests.LastTests
{
    public sealed class LastTests
    {
        [Fact]
        public void Should_ReturnNewestMatch_When_SeveralItemsMatch()
        {
            History history = new();
            HistoryItem oldest = TestHistoryItem.Create(1);
            HistoryItem newest = TestHistoryItem.Create(1);
            history.Add(oldest);
            history.Add(newest);
            history.Add(TestHistoryItem.Create(2));

            Assert.Same(newest, history.Last(item => item.SpriteIndex == 1));
        }

        [Fact]
        public void Should_ReturnNull_When_NothingMatches()
        {
            History history = TestHistoryItem.CreateHistory(1, 2);

            Assert.Null(history.Last(item => item.SpriteIndex == 3));
        }

        [Fact]
        public void Should_ReturnNull_When_HistoryIsEmpty()
        {
            History history = new();

            Assert.Null(history.Last(_ => true));
        }

        [Fact]
        public void Should_IgnoreUndoneItems_When_UserHasGoneBack()
        {
            History history = TestHistoryItem.CreateHistory(1, 2);
            history.Back();

            Assert.Null(history.Last(item => item.SpriteIndex == 2));
        }

        [Fact]
        public void Should_IgnoreLaterItems_When_StartIndexIsGiven()
        {
            History history = TestHistoryItem.CreateHistory(1, 2, 3);

            Assert.Equal(2, history.Last(_ => true, 1)!.SpriteIndex);
        }

        [Fact]
        public void Should_ThrowArgumentOutOfRangeException_When_StartIndexIsPastTheEnd()
        {
            History history = TestHistoryItem.CreateHistory(1, 2);

            Assert.Throws<ArgumentOutOfRangeException>(() => history.Last(_ => true, 2));
        }
    }
}
