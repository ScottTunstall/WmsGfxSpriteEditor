using WmsGfxSpriteEditor.Sprites;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.SpriteServiceTests.ShiftSpritePixelsRightTests
{
    public sealed class ShiftSpritePixelsRightTests
    {
        [Fact]
        public void Should_MoveRightAndBlankLeftColumn_When_SpriteHasPixels()
        {
            Sprite4Bpp sprite = TestSprite.Create("1234", "5678", "9ABC");

            new SpriteService(new History.History()).ShiftSpritePixelsRight(sprite);

            Assert.Equal(["0123", "0567", "09AB"], sprite.GetRows());
        }

        [Fact]
        public void Should_SaveSpriteBeforeAndAfter_When_SpriteChanges()
        {
            History.History history = new();

            new SpriteService(history).ShiftSpritePixelsRight(TestSprite.Create("1234", "5678", "9ABC"));

            Assert.Equal(2, history.Count);
            Assert.Equal([0x12, 0x34, 0x56, 0x78, 0x9A, 0xBC], history.Back().PixelData);
            Assert.Equal([0x01, 0x23, 0x05, 0x67, 0x09, 0xAB], history.Forward().PixelData);
        }
    }
}
