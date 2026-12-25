using WmsGfxSpriteEditor.Controls;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.ToolStripZoomTrackBarTests
{
    public sealed class ValueChangedTests
    {
        private const int ZoomLevel = 7;

        [WinFormsFact]
        public void Should_ZoomToSliderLevel_When_SliderIsMoved()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            ((ToolStripTrackBar)form.GetItem("toolStripZoomTrackBar")).Value = ZoomLevel;

            Assert.Equal(ZoomLevel, form.ZoomLevel);
            Assert.Equal(ZoomLevel, form.SpriteDisplay.ZoomLevel);
        }
    }
}
