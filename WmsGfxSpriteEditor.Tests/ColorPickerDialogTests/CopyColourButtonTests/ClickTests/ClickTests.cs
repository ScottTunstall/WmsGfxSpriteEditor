using WmsGfxSpriteEditor.Dialogs;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.ColorPickerDialogTests.CopyColourButtonTests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_CopySwatchOfSelectedColour_When_Clicked()
        {
            using ClipboardBackup backup = new();
            using ColorPickerDialog dialog = new() { Palette = TestSprite.Palette, SelectedPaletteIndex = 1 };

            dialog.Controls.Find("_copyColourButton", true).Single().RaiseClick();

            using Bitmap swatch = ClipboardRetry.GetBitmap();
            Assert.Equal(TestSprite.Palette[1], swatch.GetPixel(0, 0));
        }
    }
}
