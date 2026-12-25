using WmsGfxSpriteEditor.Controls;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.SpriteDisplayControlTests
{
    public sealed class ZoomTests
    {
        private const int RequestedZoomLevel = 9;

        // At zoom level 1, each pixel of the sprite is 8 pixels wide and high on screen: 32x24 for this 4x3 sprite
        [WinFormsTheory]
        [InlineData(320, 240, 10)]
        [InlineData(320, 120, 5)] // the height is what limits it
        [InlineData(96, 240, 3)] // the width is what limits it
        [InlineData(127, 240, 3)] // not quite wide enough for 4
        [InlineData(1, 1, 1)] // too small for any zoom level
        public void Should_PickBiggestZoomLevelThatFits_When_SizeIsGiven(int width, int height, int expectedZoomLevel)
        {
            using SpriteDisplayControl control = new() { Sprite = TestSprite.Create("1234", "5678", "9ABC") };

            control.Zoom(new Size(width, height), 32);

            Assert.Equal(expectedZoomLevel, control.ZoomLevel);
        }

        [WinFormsTheory]
        [InlineData(0, 240)]
        [InlineData(320, 0)]
        public void Should_ThrowArgumentException_When_SizeIsEmpty(int width, int height)
        {
            using SpriteDisplayControl control = new() { Sprite = TestSprite.Create("1234") };

            Assert.Throws<ArgumentException>(() => control.Zoom(new Size(width, height), 32));
        }

        [WinFormsFact]
        public void Should_ThrowInvalidOperationException_When_NoSpriteIsSet()
        {
            using SpriteDisplayControl control = new();

            Assert.Throws<InvalidOperationException>(() => control.Zoom(new Size(320, 240), 32));
        }

        [WinFormsFact]
        public void Should_StopAtHighestZoomLevel_When_MoreWouldFit()
        {
            using SpriteDisplayControl control = new() { Sprite = TestSprite.Create("1234", "5678", "9ABC") };

            control.Zoom(new Size(320, 240), RequestedZoomLevel);

            Assert.Equal(RequestedZoomLevel, control.ZoomLevel);
        }

        [WinFormsFact]
        public void Should_ThrowArgumentOutOfRangeException_When_HighestZoomLevelIsZero()
        {
            using SpriteDisplayControl control = new() { Sprite = TestSprite.Create("1234") };

            Assert.Throws<ArgumentOutOfRangeException>(() => control.Zoom(new Size(320, 240), 0));
        }
    }
}
