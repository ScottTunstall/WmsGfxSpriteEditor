using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.ToggleColourPickerDialogTests
{
    public sealed class ToggleColourPickerDialogTests
    {
        [WinFormsFact]
        public void Should_ShowPalette_When_PaletteHasNotBeenShown()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.ToggleColourPickerDialog();

            Assert.True(form.ColourPickerDialog!.Visible);
        }

        [WinFormsFact]
        public void Should_HidePalette_When_PaletteIsShown()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ToggleColourPickerDialog();

            form.ToggleColourPickerDialog();

            Assert.False(form.ColourPickerDialog!.Visible);
        }

        [WinFormsFact]
        public void Should_ShowPaletteAgain_When_PaletteWasHidden()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ToggleColourPickerDialog();
            form.ToggleColourPickerDialog();

            form.ToggleColourPickerDialog();

            Assert.True(form.ColourPickerDialog!.Visible);
        }
    }
}
