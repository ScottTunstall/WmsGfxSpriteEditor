using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.SpriteDisplayTests.GridCellMouseMoveTests
{
    public sealed class GridCellMouseMoveTests
    {
        [WinFormsFact]
        public void Should_DrawInActiveColour_When_LeftButtonIsDown()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ActivePaletteIndex = 0xF;
            form.SpriteDisplay.RaiseMouseDown(MouseButtons.Left, form.GetPixelCentre(2, 1));

            form.SpriteDisplay.RaiseMouseMove(MouseButtons.Left, form.GetPixelCentre(3, 1));

            Assert.Equal(["1234", "56FF", "9ABC"], form.ActiveSprite!.GetRows());
        }

        [WinFormsFact]
        public void Should_OnlyShowCoordinates_When_NoButtonIsDown()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ActivePaletteIndex = 0xF;

            form.SpriteDisplay.RaiseMouseMove(MouseButtons.None, form.GetPixelCentre(3, 1));

            Assert.Equal(TestRom.FirstSpriteRows, form.ActiveSprite!.GetRows());
            Assert.Equal("X: 4  Y: 2", form.GetItem("CoordinatesLabel").Text);
        }
    }
}
