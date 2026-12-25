using WmsGfxSpriteEditor.Dialogs;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests
{
    public sealed class HideColourPickerDialogTests
    {
        [WinFormsFact]
        public void Should_HideDialog_When_DialogIsShown()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ShowColourPickerDialog();
            ColorPickerDialog dialog = form.ColourPickerDialog!;

            form.HideColourPickerDialog();

            Assert.False(dialog.Visible);
        }

        [WinFormsFact]
        public void Should_DoNothing_When_DialogHasNeverBeenShown()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.HideColourPickerDialog();

            Assert.Null(form.ColourPickerDialog);
        }
    }
}
