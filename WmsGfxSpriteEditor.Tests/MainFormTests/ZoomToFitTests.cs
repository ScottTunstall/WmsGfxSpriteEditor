using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests
{
    public sealed class ZoomToFitTests
    {
        private const int MaxZoomLevel = 32;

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
        [InlineData(MaxZoomLevel)] // already at the highest level
        public void Should_StopAtHighestZoomLevel_When_WindowIsMuchBiggerThanSprite(int zoomLevel)
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ZoomLevel = zoomLevel;
            form.MagnificationPanel.Dock = DockStyle.None;
            form.MagnificationPanel.Size = new Size(4000, 4000);
            Assert.True(form.GetZoomLevelThatFits() > MaxZoomLevel);

            form.ZoomToFit();

            Assert.Equal(MaxZoomLevel, form.ZoomLevel);
            Assert.Equal(MaxZoomLevel, form.SpriteDisplay.ZoomLevel);
        }
    }
}
