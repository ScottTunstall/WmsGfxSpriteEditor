using NSubstitute;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests
{
    public sealed class CopyActivePaletteColourAsHexTests
    {
        private const string ExpectedCopyText = "the text";

        [WinFormsFact]
        public void Should_CopyActiveColourAndReturnText_When_ColourIsActive()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ActivePaletteIndex = 1;
            form.PaletteService!.CopyAsHexString(form.ActivePalette[1]).Returns(ExpectedCopyText);

            Assert.Equal(ExpectedCopyText, form.CopyActivePaletteColourAsHex());
        }
    }
}
