using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Sprites.Tests.Sprite4BppTests.ShiftPixelsDownTests
{
    public sealed class ShiftPixelsDownTests
    {
        [Fact]
        public void Should_MoveDownAndBlankTopRow_When_SpriteHasPixels()
        {
            Sprite4Bpp sprite = TestSprite.Create("1234", "5678", "9ABC");

            sprite.ShiftPixelsDown();

            Assert.Equal(["0000", "1234", "5678"], sprite.GetRows());
            Assert.True(sprite.IsPixelDataDirty);
        }

        [Fact]
        public void Should_NotSetDirtyFlag_When_NoPixelsChange()
        {
            Sprite4Bpp sprite = TestSprite.Create("0000", "0000");

            sprite.ShiftPixelsDown();

            Assert.False(sprite.IsPixelDataDirty);
        }
    }
}
