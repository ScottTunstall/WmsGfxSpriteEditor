using WmsGfxSpriteEditor.Sprites;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.SpriteServiceTests.FlipSpriteVerticalTests
{
    public sealed class FlipSpriteVerticalTests
    {
        [Fact]
        public void Should_SwapTopAndBottom_When_SpriteHasPixels()
        {
            Sprite4Bpp sprite = TestSprite.Create("1234", "5678", "9ABC");

            new SpriteService(new History.History()).FlipSpriteVertical(sprite);

            Assert.Equal(["9ABC", "5678", "1234"], sprite.GetRows());
        }

        [Fact]
        public void Should_SaveSpriteBeforeAndAfter_When_SpriteChanges()
        {
            History.History history = new();

            new SpriteService(history).FlipSpriteVertical(TestSprite.Create("1234", "5678", "9ABC"));

            Assert.Equal(2, history.Count);
            Assert.Equal([0x12, 0x34, 0x56, 0x78, 0x9A, 0xBC], history.Back().PixelData);
            Assert.Equal([0x9A, 0xBC, 0x56, 0x78, 0x12, 0x34], history.Forward().PixelData);
        }
    }
}
