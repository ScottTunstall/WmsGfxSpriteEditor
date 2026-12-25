using NSubstitute;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.CopyActivePaletteColourAsRGBTests
{
    public sealed class CopyActivePaletteColourAsRGBTests
    {
        [WinFormsFact]
        public void Should_CopyActiveColourAndReturnText_When_ColourIsActive()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ActivePaletteIndex = 1;
            form.PaletteService!.CopyAsRGBString(form.ActivePalette[1]).Returns("the text");

            Assert.Equal("the text", form.CopyActivePaletteColourAsRGB());
        }
    }
}
