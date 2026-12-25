using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Sprites.Tests.Sprite4BppTests.ShiftPixelsRightTests
{
    public sealed class ShiftPixelsRightTests
    {
        [Fact]
        public void Should_MoveRightAndBlankLeftColumn_When_SpriteHasPixels()
        {
            Sprite4Bpp sprite = TestSprite.Create("1234", "5678", "9ABC");

            sprite.ShiftPixelsRight();

            Assert.Equal(["0123", "0567", "09AB"], sprite.GetRows());
            Assert.True(sprite.IsPixelDataDirty);
        }

        [Fact]
        public void Should_NotSetDirtyFlag_When_NoPixelsChange()
        {
            Sprite4Bpp sprite = TestSprite.Create("0000", "0000");

            sprite.ShiftPixelsRight();

            Assert.False(sprite.IsPixelDataDirty);
        }
    }
}
