using WmsGfxSpriteEditor.Palette;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.DefaultPaletteClipboardServiceTests.CopyAsRGBStringTests
{
    public sealed class CopyAsRGBStringTests
    {
        [StaFact]
        public void Should_CopyAndReturnDecimalText_When_ColourIsGiven()
        {
            using ClipboardBackup backup = new();

            string text = new DefaultPaletteClipboardService().CopyAsRGBString(Color.FromArgb(240, 0, 10));

            Assert.Equal("240,0,10", text);
            Assert.Equal("240,0,10", ClipboardRetry.GetText());
        }
    }
}
