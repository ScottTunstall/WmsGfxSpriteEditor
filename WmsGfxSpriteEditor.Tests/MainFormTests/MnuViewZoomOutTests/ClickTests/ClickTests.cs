using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MnuViewZoomOutTests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_ZoomOutByOneLevel_When_Clicked()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ZoomLevel = 5;

            form.ClickItem("mnuViewZoomOut");

            Assert.Equal(4, form.ZoomLevel);
        }

        [WinFormsFact]
        public void Should_KeepZoomLevel_When_AtLowestLevel()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ZoomLevel = 1;

            form.ClickItem("mnuViewZoomOut");

            Assert.Equal(1, form.ZoomLevel);
            Assert.False(form.GetItem("mnuViewZoomOut").Enabled);
        }
    }
}
