using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.SpriteDisplayTests.GridCellMouseUpTests
{
    public sealed class GridCellMouseUpTests
    {
        [WinFormsFact]
        public void Should_ShowCoordinates_When_ButtonIsReleasedOverSprite()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.SpriteDisplay.RaiseMouseUp(MouseButtons.Left, form.GetPixelCentre(2, 1));

            Assert.Equal("X: 3  Y: 2", form.GetItem("CoordinatesLabel").Text);
        }
    }
}
