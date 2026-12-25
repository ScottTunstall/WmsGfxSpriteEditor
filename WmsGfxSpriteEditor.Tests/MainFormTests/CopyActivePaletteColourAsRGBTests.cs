using NSubstitute;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests
{
    public sealed class CopyActivePaletteColourAsRGBTests
    {
        private const string ExpectedCopyText = "the text";

        [WinFormsFact]
        public void Should_CopyActiveColourAndReturnText_When_ColourIsActive()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ActivePaletteIndex = 1;
            form.PaletteService!.CopyAsRGBString(form.ActivePalette[1]).Returns(ExpectedCopyText);

            Assert.Equal(ExpectedCopyText, form.CopyActivePaletteColourAsRGB());
        }
    }
}
