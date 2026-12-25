using NSubstitute;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.CopyActivePaletteColourAsHexTests
{
    public sealed class CopyActivePaletteColourAsHexTests
    {
        [WinFormsFact]
        public void Should_CopyActiveColourAndReturnText_When_ColourIsActive()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ActivePaletteIndex = 1;
            form.PaletteService!.CopyAsHexString(form.ActivePalette[1]).Returns("the text");

            Assert.Equal("the text", form.CopyActivePaletteColourAsHex());
        }
    }
}
