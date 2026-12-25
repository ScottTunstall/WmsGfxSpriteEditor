using WmsGfxSpriteEditor.Dialogs;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.ColorPickerDialogTests.CopyHexMenuItemTests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_CopySelectedColourInHexadecimal_When_Clicked()
        {
            using ClipboardBackup backup = new();
            using ColorPickerDialog dialog = new() { Palette = TestSprite.Palette, SelectedPaletteIndex = 1 };

            dialog.ClickContextMenuItem("_copyHexMenuItem");

            Color colour = TestSprite.Palette[1];
            Assert.Equal($"#{colour.R:X2}{colour.G:X2}{colour.B:X2}", ClipboardRetry.GetText());
        }

        [WinFormsFact]
        public void Should_CopyNothing_When_NoColourIsSelected()
        {
            using ClipboardBackup backup = new();
            using ColorPickerDialog dialog = new() { Palette = TestSprite.Palette, SelectedPaletteIndex = -1 };

            dialog.ClickContextMenuItem("_copyHexMenuItem");

            Assert.False(Clipboard.ContainsText());
        }
    }
}
