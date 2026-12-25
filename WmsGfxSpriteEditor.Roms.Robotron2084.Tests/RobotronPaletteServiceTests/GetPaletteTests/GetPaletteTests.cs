using System.Drawing;
using WmsGfxSpriteEditor.Roms.Robotron2084.Shared.Palettes;

namespace WmsGfxSpriteEditor.Roms.Robotron2084.Tests.RobotronPaletteServiceTests.GetPaletteTests
{
    public sealed class GetPaletteTests
    {
        [Fact]
        public void Should_ReturnSixteenDifferentColours_When_Called()
        {
            Color[] palette = new RobotronPaletteService().GetPalette();

            Assert.Equal(16, palette.Length);
            Assert.Distinct(palette);
        }
    }
}
