using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MagnificationPanelTests
{
    public sealed class MouseWheelTests
    {
        private const int WheelUp = 120;
        private const int WheelDown = -120;
        private const int InitialZoomLevel = 5;

        [WinFormsTheory]
        [InlineData(5, WheelUp, 6)]
        [InlineData(5, WheelDown, 4)]
        [InlineData(32, WheelUp, 32)] // already the highest
        [InlineData(1, WheelDown, 1)] // already the lowest
        public void Should_ZoomWithinLimits_When_CtrlIsPressed(int zoomLevel, int delta, int expectedZoomLevel)
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ZoomLevel = zoomLevel;
            using ControlKey controlKey = ControlKey.Press();

            form.MagnificationPanel.RaiseMouseWheel(delta);

            Assert.Equal(expectedZoomLevel, form.ZoomLevel);
        }

        [WinFormsFact]
        public void Should_KeepZoomLevel_When_CtrlIsNotPressed()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ZoomLevel = InitialZoomLevel;
            using ControlKey controlKey = ControlKey.Release();

            form.MagnificationPanel.RaiseMouseWheel(WheelUp);

            Assert.Equal(InitialZoomLevel, form.ZoomLevel);
        }

        [WinFormsFact]
        public void Should_KeepZoomLevel_When_NoRomSetIsLoaded()
        {
            using TestableMainForm form = new();
            int expectedZoomLevel = form.ZoomLevel;
            using ControlKey controlKey = ControlKey.Press();

            form.MagnificationPanel.RaiseMouseWheel(WheelUp);

            Assert.Equal(expectedZoomLevel, form.ZoomLevel);
        }
    }
}
