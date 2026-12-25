using WmsGfxSpriteEditor.Palette;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.DefaultPaletteClipboardServiceTests
{
    public sealed class CopyAsHexStringTests
    {
        private const string ExpectedHexText = "#F0000A";

        [StaFact]
        public void Should_CopyAndReturnHexadecimalText_When_ColourIsGiven()
        {
            using ClipboardBackup backup = new();

            string text = new DefaultPaletteClipboardService().CopyAsHexString(Color.FromArgb(240, 0, 10));

            Assert.Equal(ExpectedHexText, text);
            Assert.Equal(ExpectedHexText, ClipboardRetry.GetText());
        }
    }
}
