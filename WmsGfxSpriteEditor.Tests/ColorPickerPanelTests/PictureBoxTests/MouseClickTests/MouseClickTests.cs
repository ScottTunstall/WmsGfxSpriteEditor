using WmsGfxSpriteEditor.Controls;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.ColorPickerPanelTests.PictureBoxTests.MouseClickTests
{
    public sealed class MouseClickTests
    {
        [WinFormsFact]
        public void Should_SelectColour_When_ColourIsClicked()
        {
            using ColorPickerPanel panel = new(TestSprite.Palette);
            int selectedColorChangedCount = 0;
            panel.SelectedColorChanged += (_, _) => selectedColorChangedCount++;

            panel.ClickColour(1);

            Assert.Equal(1, panel.SelectedPaletteIndex);
            Assert.Equal(1, selectedColorChangedCount);
        }

        [WinFormsFact]
        public void Should_KeepSelection_When_ClickIsBetweenColours()
        {
            using ColorPickerPanel panel = new(TestSprite.Palette) { SelectedPaletteIndex = 2 };
            int selectedColorChangedCount = 0;
            panel.SelectedColorChanged += (_, _) => selectedColorChangedCount++;

            panel.Controls[0].RaiseMouseClick(MouseButtons.Left, Point.Empty);

            Assert.Equal(2, panel.SelectedPaletteIndex);
            Assert.Equal(0, selectedColorChangedCount);
        }
    }
}
