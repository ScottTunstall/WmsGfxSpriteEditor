using System.Drawing;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Sprites.Tests.Sprite4BppTests.IsAffectedByPaletteChangeTests
{
    public sealed class IsAffectedByPaletteChangeTests
    {
        [Theory]
        [InlineData(2, true)]
        [InlineData(3, false)]
        public void Should_ReturnWhetherSpriteUsesColour_When_PaletteColourChanges(int changedPaletteIndex, bool expected)
        {
            Color[] newPalette = [.. TestSprite.Palette];
            newPalette[changedPaletteIndex] = Color.HotPink;

            Assert.Equal(expected, TestSprite.Create("1112").IsAffectedByPaletteChange(TestSprite.Palette, newPalette));
        }
    }
}
