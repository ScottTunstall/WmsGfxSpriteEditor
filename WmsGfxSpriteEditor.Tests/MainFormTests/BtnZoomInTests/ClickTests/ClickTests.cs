using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.BtnZoomInTests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_ZoomInByOneLevel_When_Clicked()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ZoomLevel = 5;

            form.ClickItem("btnZoomIn");

            Assert.Equal(6, form.ZoomLevel);
        }

        [WinFormsFact]
        public void Should_KeepZoomLevel_When_AtHighestLevel()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ZoomLevel = 32;

            form.ClickItem("btnZoomIn");

            Assert.Equal(32, form.ZoomLevel);
            Assert.False(form.GetItem("btnZoomIn").Enabled);
        }
    }
}
