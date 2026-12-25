using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.BtnShowPaletteTests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_ShowPalette_When_PaletteIsHidden()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.ClickItem("btnShowPalette");

            Assert.True(form.ColourPickerDialog!.Visible);
        }

        [WinFormsFact]
        public void Should_HidePalette_When_PaletteIsShown()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ClickItem("btnShowPalette");

            form.ClickItem("btnShowPalette");

            Assert.False(form.ColourPickerDialog!.Visible);
        }
    }
}
