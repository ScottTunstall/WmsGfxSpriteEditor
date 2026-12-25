using WmsGfxSpriteEditor.Roms.Robotron2084.Shared.Palettes;

namespace WmsGfxSpriteEditor.Roms.Robotron2084.Tests.RobotronColourCycleTests.GetColourAtFrameTests
{
    public sealed class GetColourAtFrameTests
    {
        [Theory]
        [InlineData(0, 10)]
        [InlineData(1, 10)]
        [InlineData(2, 20)]
        [InlineData(5, 30)]
        [InlineData(6, 10)] // back to the start
        public void Should_ReturnColourForFrame_When_CycleRunsAndRepeats(long frame, byte expectedColour)
        {
            RobotronColourCycle cycle = new(0, 2, [10, 20, 30]);

            Assert.Equal(expectedColour, cycle.GetColourAtFrame(frame));
        }
    }
}
