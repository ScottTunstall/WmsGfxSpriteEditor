using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Sprites.Tests.Sprite4BppTests.IsInBoundsTests
{
    public sealed class IsInBoundsTests
    {
        [Theory]
        [InlineData(0, 0, true)]
        [InlineData(3, 1, true)]
        [InlineData(-1, 0, false)]
        [InlineData(0, -1, false)]
        [InlineData(4, 0, false)]
        [InlineData(0, 2, false)]
        public void Should_ReturnWhetherPixelIsInsideSprite_When_CoordinatesAreGiven(int x, int y, bool expected)
        {
            Assert.Equal(expected, TestSprite.Create("1234", "5678").IsInBounds(x, y));
        }
    }
}
