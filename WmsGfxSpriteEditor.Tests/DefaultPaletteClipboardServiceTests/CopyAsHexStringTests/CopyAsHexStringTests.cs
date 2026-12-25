using WmsGfxSpriteEditor.Palette;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.DefaultPaletteClipboardServiceTests.CopyAsHexStringTests
{
    public sealed class CopyAsHexStringTests
    {
        [StaFact]
        public void Should_CopyAndReturnHexadecimalText_When_ColourIsGiven()
        {
            using ClipboardBackup backup = new();

            string text = new DefaultPaletteClipboardService().CopyAsHexString(Color.FromArgb(240, 0, 10));

            Assert.Equal("#F0000A", text);
            Assert.Equal("#F0000A", ClipboardRetry.GetText());
        }
    }
}
