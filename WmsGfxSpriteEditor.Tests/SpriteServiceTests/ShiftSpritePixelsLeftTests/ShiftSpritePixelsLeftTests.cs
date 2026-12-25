using WmsGfxSpriteEditor.Sprites;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.SpriteServiceTests.ShiftSpritePixelsLeftTests
{
    public sealed class ShiftSpritePixelsLeftTests
    {
        [Fact]
        public void Should_MoveLeftAndBlankRightColumn_When_SpriteHasPixels()
        {
            Sprite4Bpp sprite = TestSprite.Create("1234", "5678", "9ABC");

            new SpriteService(new History.History()).ShiftSpritePixelsLeft(sprite);

            Assert.Equal(["2340", "6780", "ABC0"], sprite.GetRows());
        }

        [Fact]
        public void Should_SaveSpriteBeforeAndAfter_When_SpriteChanges()
        {
            History.History history = new();

            new SpriteService(history).ShiftSpritePixelsLeft(TestSprite.Create("1234", "5678", "9ABC"));

            Assert.Equal(2, history.Count);
            Assert.Equal([0x12, 0x34, 0x56, 0x78, 0x9A, 0xBC], history.Back().PixelData);
            Assert.Equal([0x23, 0x40, 0x67, 0x80, 0xAB, 0xC0], history.Forward().PixelData);
        }
    }
}
