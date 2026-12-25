using WmsGfxSpriteEditor.Dialogs;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.ColorPickerDialogTests.CopyRgbMenuItemTests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_CopySelectedColourInDecimal_When_Clicked()
        {
            using ClipboardBackup backup = new();
            using ColorPickerDialog dialog = new() { Palette = TestSprite.Palette, SelectedPaletteIndex = 1 };

            dialog.ClickContextMenuItem("_copyRgbMenuItem");

            Color colour = TestSprite.Palette[1];
            Assert.Equal($"{colour.R},{colour.G},{colour.B}", ClipboardRetry.GetText());
        }

        [WinFormsFact]
        public void Should_CopyNothing_When_NoColourIsSelected()
        {
            using ClipboardBackup backup = new();
            using ColorPickerDialog dialog = new() { Palette = TestSprite.Palette, SelectedPaletteIndex = -1 };

            dialog.ClickContextMenuItem("_copyRgbMenuItem");

            Assert.False(Clipboard.ContainsText());
        }
    }
}
