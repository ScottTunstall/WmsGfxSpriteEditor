using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Sprites.Tests.Sprite4BppTests.ShiftPixelsLeftTests
{
    public sealed class ShiftPixelsLeftTests
    {
        [Fact]
        public void Should_MoveLeftAndBlankRightColumn_When_SpriteHasPixels()
        {
            Sprite4Bpp sprite = TestSprite.Create("1234", "5678", "9ABC");

            sprite.ShiftPixelsLeft();

            Assert.Equal(["2340", "6780", "ABC0"], sprite.GetRows());
            Assert.True(sprite.IsPixelDataDirty);
        }

        [Fact]
        public void Should_NotSetDirtyFlag_When_NoPixelsChange()
        {
            Sprite4Bpp sprite = TestSprite.Create("0000", "0000");

            sprite.ShiftPixelsLeft();

            Assert.False(sprite.IsPixelDataDirty);
        }
    }
}
