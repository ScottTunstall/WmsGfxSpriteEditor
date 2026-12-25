using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.ZoomToFitTests
{
    public sealed class ZoomToFitTests
    {
        [WinFormsFact]
        public void Should_ZoomToFitWholeSprite_When_SpriteIsActive()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            int expectedZoomLevel = form.GetZoomLevelThatFits();
            Assert.NotEqual(expectedZoomLevel, form.ZoomLevel);

            form.ZoomToFit();

            Assert.Equal(expectedZoomLevel, form.ZoomLevel);
            Assert.Equal(expectedZoomLevel, form.SpriteDisplay.ZoomLevel);
            Assert.Equal($"{expectedZoomLevel}x", form.GetItem("ZoomLabel").Text);
        }

        [WinFormsTheory]
        [InlineData(5)]
        [InlineData(32)] // already at the highest level
        public void Should_StopAtHighestZoomLevel_When_WindowIsMuchBiggerThanSprite(int zoomLevel)
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ZoomLevel = zoomLevel;
            form.MagnificationPanel.Dock = DockStyle.None;
            form.MagnificationPanel.Size = new Size(4000, 4000);
            Assert.True(form.GetZoomLevelThatFits() > 32);

            form.ZoomToFit();

            Assert.Equal(32, form.ZoomLevel);
            Assert.Equal(32, form.SpriteDisplay.ZoomLevel);
        }
    }
}
