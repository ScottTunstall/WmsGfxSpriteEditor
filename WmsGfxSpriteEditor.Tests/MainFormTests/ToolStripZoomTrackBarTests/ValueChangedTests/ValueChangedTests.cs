using WmsGfxSpriteEditor.Controls;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.ToolStripZoomTrackBarTests.ValueChangedTests
{
    public sealed class ValueChangedTests
    {
        [WinFormsFact]
        public void Should_ZoomToSliderLevel_When_SliderIsMoved()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            ((ToolStripTrackBar)form.GetItem("toolStripZoomTrackBar")).Value = 7;

            Assert.Equal(7, form.ZoomLevel);
            Assert.Equal(7, form.SpriteDisplay.ZoomLevel);
        }
    }
}
