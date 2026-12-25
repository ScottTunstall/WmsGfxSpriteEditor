using WmsGfxSpriteEditor.Palette;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.DefaultPaletteClipboardServiceTests
{
    public sealed class CopyAsRGBStringTests
    {
        private const string ExpectedRgbText = "240,0,10";

        [StaFact]
        public void Should_CopyAndReturnDecimalText_When_ColourIsGiven()
        {
            using ClipboardBackup backup = new();

            string text = new DefaultPaletteClipboardService().CopyAsRGBString(Color.FromArgb(240, 0, 10));

            Assert.Equal(ExpectedRgbText, text);
            Assert.Equal(ExpectedRgbText, ClipboardRetry.GetText());
        }
    }
}
