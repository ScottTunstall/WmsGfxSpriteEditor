using WmsGfxSpriteEditor.Dialogs;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.ShowColourPickerDialogTests
{
    public sealed class ShowColourPickerDialogTests
    {
        [WinFormsFact]
        public void Should_ShowPaletteWithActiveColourSelected_When_DialogHasNotBeenShown()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ActivePaletteIndex = 5;

            form.ShowColourPickerDialog();

            ColorPickerDialog dialog = form.ColourPickerDialog!;
            Assert.True(dialog.Visible);
            Assert.Same(form.ActivePalette, dialog.Palette);
            Assert.Equal(5, dialog.SelectedPaletteIndex);
        }

        [WinFormsFact]
        public void Should_ChangeActiveColour_When_ColourIsSelectedInDialog()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ShowColourPickerDialog();

            form.ColourPickerDialog!.GetColourPickerPanel().ClickColour(1);

            Assert.Equal(1, form.ActivePaletteIndex);
            Assert.Equal(form.ActivePalette[1], form.ActivePaletteColour);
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
