using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Sprites.Tests.Sprite4BppTests.SetPixelByPaletteIndexTests
{
    public sealed class SetPixelByPaletteIndexTests
    {
        [Theory]
        [InlineData(2, "12F4")]
        [InlineData(3, "123F")]
        public void Should_ChangeOnlyThatPixel_When_ColourIsDifferent(int x, string expectedRow)
        {
            Sprite4Bpp sprite = TestSprite.Create("1234", "5678");

            sprite.SetPixelByPaletteIndex(x, 0, 0xF);

            Assert.Equal([expectedRow, "5678"], sprite.GetRows());
            Assert.True(sprite.IsPixelDataDirty);
        }

        [Fact]
        public void Should_NotSetDirtyFlag_When_PixelIsAlreadyThatColour()
        {
            Sprite4Bpp sprite = TestSprite.Create("1234");

            sprite.SetPixelByPaletteIndex(0, 0, 1);

            Assert.False(sprite.IsPixelDataDirty);
        }
    }
}
