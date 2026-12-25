using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Sprites.Tests.Sprite4BppTests.GetPaletteIndexFromPixelTests
{
    public sealed class GetPaletteIndexFromPixelTests
    {
        [Theory]
        [InlineData(0, 0, 0x1)]
        [InlineData(1, 0, 0x2)]
        [InlineData(2, 1, 0xE)]
        [InlineData(3, 1, 0xF)]
        public void Should_ReturnPaletteIndex_When_PixelIsInSprite(int x, int y, int expectedPaletteIndex)
        {
            Assert.Equal(expectedPaletteIndex, TestSprite.Create("1234", "CDEF").GetPaletteIndexFromPixel(x, y));
        }
    }
}
