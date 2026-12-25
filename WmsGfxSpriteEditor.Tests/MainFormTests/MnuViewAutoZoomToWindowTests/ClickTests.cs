using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MnuViewAutoZoomToWindowTests
{
    public sealed class ClickTests
    {
        private const int InitialZoomLevel = 2;

        [WinFormsFact]
        public void Should_ZoomToFit_When_TurnedOn()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            int expectedZoomLevel = form.GetZoomLevelThatFits();

            form.ClickItem("mnuViewAutoZoomToWindow");

            Assert.Equal(expectedZoomLevel, form.ZoomLevel);
        }

        [WinFormsFact]
        public void Should_KeepZoomLevel_When_TurnedOff()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ClickItem("mnuViewAutoZoomToWindow");
            form.ZoomLevel = InitialZoomLevel;

            form.ClickItem("mnuViewAutoZoomToWindow");

            Assert.Equal(InitialZoomLevel, form.ZoomLevel);
        }
    }
}
