using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Sprites.Tests.Sprite4BppTests.XFlipTests
{
    public sealed class XFlipTests
    {
        [Fact]
        public void Should_SwapLeftAndRight_When_SpriteHasPixels()
        {
            Sprite4Bpp sprite = TestSprite.Create("1234", "5678", "9ABC");

            sprite.XFlip();

            Assert.Equal(["4321", "8765", "CBA9"], sprite.GetRows());
            Assert.True(sprite.IsPixelDataDirty);
        }

        [Fact]
        public void Should_NotSetDirtyFlag_When_NoPixelsChange()
        {
            Sprite4Bpp sprite = TestSprite.Create("0000", "0000");

            sprite.XFlip();

            Assert.False(sprite.IsPixelDataDirty);
        }
    }
}
