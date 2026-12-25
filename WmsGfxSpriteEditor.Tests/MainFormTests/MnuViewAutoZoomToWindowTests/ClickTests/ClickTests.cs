using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MnuViewAutoZoomToWindowTests.ClickTests
{
    public sealed class ClickTests
    {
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
            form.ZoomLevel = 2;

            form.ClickItem("mnuViewAutoZoomToWindow");

            Assert.Equal(2, form.ZoomLevel);
        }
    }
}
