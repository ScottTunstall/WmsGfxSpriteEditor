using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.SpriteDisplayTests.GridCellMouseDownTests
{
    public sealed class GridCellMouseDownTests
    {
        [WinFormsFact]
        public void Should_DrawInActiveColour_When_LeftButtonIsPressed()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ActivePaletteIndex = 0xF;

            form.SpriteDisplay.RaiseMouseDown(MouseButtons.Left, form.GetPixelCentre(2, 1));

            Assert.Equal(["1234", "56F8", "9ABC"], form.ActiveSprite!.GetRows());
            Assert.Equal("X: 3  Y: 2", form.GetItem("CoordinatesLabel").Text);
        }

        [WinFormsFact]
        public void Should_NotDraw_When_RightButtonIsPressed()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ActivePaletteIndex = 0xF;

            form.SpriteDisplay.RaiseMouseDown(MouseButtons.Right, form.GetPixelCentre(2, 1));

            Assert.Equal(TestRom.FirstSpriteRows, form.ActiveSprite!.GetRows());
        }
    }
}
