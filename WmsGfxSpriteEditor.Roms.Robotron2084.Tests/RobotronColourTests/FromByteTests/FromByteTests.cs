using System.Drawing;
using WmsGfxSpriteEditor.Roms.Robotron2084.Shared.Palettes;

namespace WmsGfxSpriteEditor.Roms.Robotron2084.Tests.RobotronColourTests.FromByteTests
{
    public sealed class FromByteTests
    {
        [Theory]
        [InlineData(0x00, 0, 0, 0)]
        [InlineData(0x07, 240, 0, 0)] // red is bits 0 to 2
        [InlineData(0x38, 0, 240, 0)] // green is bits 3 to 5
        [InlineData(0xC0, 0, 0, 240)] // blue is bits 6 and 7
        [InlineData(0xFF, 240, 240, 240)]
        [InlineData(0x49, 32, 32, 80)] // the darkest of each
        public void Should_ConvertToRgb_When_ByteHasRedGreenAndBlueParts(byte value, int red, int green, int blue)
        {
            Assert.Equal(Color.FromArgb(red, green, blue), RobotronColour.FromByte(value));
        }
    }
}
