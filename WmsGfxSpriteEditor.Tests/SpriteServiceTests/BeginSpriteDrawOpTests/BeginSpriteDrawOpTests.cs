using WmsGfxSpriteEditor.Sprites;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.SpriteServiceTests.BeginSpriteDrawOpTests
{
    public sealed class BeginSpriteDrawOpTests
    {
        [Fact]
        public void Should_DrawFirstPixel_When_DrawingBegins()
        {
            Sprite4Bpp sprite = TestSprite.Create("1234", "5678");

            new SpriteService(new History.History()).BeginSpriteDrawOp(sprite, 2, 1, 0xF);

            Assert.Equal(["1234", "56F8"], sprite.GetRows());
        }

        [Fact]
        public void Should_SaveOriginalSprite_When_DrawingBegins()
        {
            History.History history = new();

            new SpriteService(history).BeginSpriteDrawOp(TestSprite.Create("1234"), 0, 0, 0xF);

            Assert.Equal(1, history.Count);
            Assert.Equal([0x12, 0x34], history.Last(_ => true)!.PixelData);
        }
    }
}
