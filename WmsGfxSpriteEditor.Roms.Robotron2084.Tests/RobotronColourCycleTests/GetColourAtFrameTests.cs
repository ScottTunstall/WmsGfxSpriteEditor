using WmsGfxSpriteEditor.Roms.Robotron2084.Shared.Palettes;

namespace WmsGfxSpriteEditor.Roms.Robotron2084.Tests.RobotronColourCycleTests
{
    public sealed class GetColourAtFrameTests
    {
        [Theory]
        [InlineData(0, 10, 10)]
        [InlineData(1, 10, 20)]
        [InlineData(2, 20, 20)]
        [InlineData(5, 30, 10)]
        [InlineData(6, 10, 10)] // back to the start
        public void Should_ReturnColourForFrame_When_CycleRunsAndRepeats(long frame, byte expectedColour, byte expectedNextColour)
        {
            RobotronColourCycle cycle = new(0, 2, [10, 20, 30]);

            Assert.Equal(expectedColour, cycle.GetColourAtFrame(frame));
            Assert.Equal(expectedNextColour, cycle.GetColourAtFrame(frame + 1));
        }
    }
}
