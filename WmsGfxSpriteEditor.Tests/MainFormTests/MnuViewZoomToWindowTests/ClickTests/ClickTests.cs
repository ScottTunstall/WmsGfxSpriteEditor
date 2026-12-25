using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MnuViewZoomToWindowTests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_ZoomToFitWholeSprite_When_Clicked()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            int expectedZoomLevel = form.GetZoomLevelThatFits();

            form.ClickItem("mnuViewZoomToWindow");

            Assert.Equal(expectedZoomLevel, form.ZoomLevel);
        }
    }
}
