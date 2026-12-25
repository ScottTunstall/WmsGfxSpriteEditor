using WmsGfxSpriteEditor.Sprites;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.SpriteServiceTests.FlipSpriteHorizontalTests
{
    public sealed class FlipSpriteHorizontalTests
    {
        [Fact]
        public void Should_SwapLeftAndRight_When_SpriteHasPixels()
        {
            Sprite4Bpp sprite = TestSprite.Create("1234", "5678", "9ABC");

            new SpriteService(new History.History()).FlipSpriteHorizontal(sprite);

            Assert.Equal(["4321", "8765", "CBA9"], sprite.GetRows());
        }

        [Fact]
        public void Should_SaveSpriteBeforeAndAfter_When_SpriteChanges()
        {
            History.History history = new();

            new SpriteService(history).FlipSpriteHorizontal(TestSprite.Create("1234", "5678", "9ABC"));

            Assert.Equal(2, history.Count);
            Assert.Equal([0x12, 0x34, 0x56, 0x78, 0x9A, 0xBC], history.Back().PixelData);
            Assert.Equal([0x43, 0x21, 0x87, 0x65, 0xCB, 0xA9], history.Forward().PixelData);
        }
    }
}
