using WmsGfxSpriteEditor.Dialogs;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests
{
    public sealed class ShowColourPickerDialogTests
    {
        private const int ActivePaletteIndex = 5;
        private const int SelectedPaletteIndex = 1;

        [WinFormsFact]
        public void Should_ShowPaletteWithActiveColourSelected_When_DialogHasNotBeenShown()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ActivePaletteIndex = ActivePaletteIndex;

            form.ShowColourPickerDialog();

            ColorPickerDialog dialog = form.ColourPickerDialog!;
            Assert.True(dialog.Visible);
            Assert.Same(form.ActivePalette, dialog.Palette);
            Assert.Equal(ActivePaletteIndex, dialog.SelectedPaletteIndex);
        }

        [WinFormsFact]
        public void Should_ChangeActiveColour_When_ColourIsSelectedInDialog()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ShowColourPickerDialog();

            form.ColourPickerDialog!.GetColourPickerPanel().ClickColour(SelectedPaletteIndex);

            Assert.Equal(SelectedPaletteIndex, form.ActivePaletteIndex);
            Assert.Equal(form.ActivePalette[SelectedPaletteIndex], form.ActivePaletteColour);
        }

        [WinFormsFact]
        public void Should_KeepSameDialog_When_DialogIsAlreadyShown()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ShowColourPickerDialog();
            ColorPickerDialog dialog = form.ColourPickerDialog!;

            form.ShowColourPickerDialog();

            Assert.Same(dialog, form.ColourPickerDialog);
            Assert.True(dialog.Visible);
        }

        [WinFormsFact]
        public void Should_OnlyHideDialog_When_UserClosesDialog()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ShowColourPickerDialog();
            ColorPickerDialog dialog = form.ColourPickerDialog!;

            dialog.Close();

            Assert.False(dialog.Visible);
            Assert.False(dialog.IsDisposed);
        }
    }
}
