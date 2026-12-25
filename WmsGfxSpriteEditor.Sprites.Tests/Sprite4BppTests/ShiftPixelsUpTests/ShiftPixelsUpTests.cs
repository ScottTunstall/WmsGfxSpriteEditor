using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Sprites.Tests.Sprite4BppTests.ShiftPixelsUpTests
{
    public sealed class ShiftPixelsUpTests
    {
        [Fact]
        public void Should_MoveUpAndBlankBottomRow_When_SpriteHasPixels()
        {
            Sprite4Bpp sprite = TestSprite.Create("1234", "5678", "9ABC");

            sprite.ShiftPixelsUp();

            Assert.Equal(["5678", "9ABC", "0000"], sprite.GetRows());
            Assert.True(sprite.IsPixelDataDirty);
        }

        [Fact]
        public void Should_NotSetDirtyFlag_When_NoPixelsChange()
        {
            Sprite4Bpp sprite = TestSprite.Create("0000", "0000");

            sprite.ShiftPixelsUp();

            Assert.False(sprite.IsPixelDataDirty);
        }
    }
}
