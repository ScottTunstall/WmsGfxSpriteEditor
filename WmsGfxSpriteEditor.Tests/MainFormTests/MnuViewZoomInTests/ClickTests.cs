using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MnuViewZoomInTests
{
    public sealed class ClickTests
    {
        private const int MaxZoomLevel = 32;

        [WinFormsFact]
        public void Should_ZoomInByOneLevel_When_Clicked()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ZoomLevel = 5;

            form.ClickItem("mnuViewZoomIn");

            Assert.Equal(6, form.ZoomLevel);
        }

        [WinFormsFact]
        public void Should_KeepZoomLevel_When_AtHighestLevel()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ZoomLevel = MaxZoomLevel;

            form.ClickItem("mnuViewZoomIn");

            Assert.Equal(MaxZoomLevel, form.ZoomLevel);
            Assert.False(form.GetItem("mnuViewZoomIn").Enabled);
        }
    }
}
