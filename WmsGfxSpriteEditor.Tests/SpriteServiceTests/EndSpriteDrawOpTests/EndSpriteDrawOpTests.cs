using WmsGfxSpriteEditor.Sprites;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.SpriteServiceTests.EndSpriteDrawOpTests
{
    public sealed class EndSpriteDrawOpTests
    {
        [Fact]
        public void Should_SaveDrawnSprite_When_PixelsWereDrawn()
        {
            History.History history = new();
            SpriteService spriteService = new(history);
            Sprite4Bpp sprite = TestSprite.Create("1234");
            spriteService.BeginSpriteDrawOp(sprite, 0, 0, 0xF);
            spriteService.SpriteDrawOp(sprite, 1, 0, 0xF);

            spriteService.EndSpriteDrawOp(sprite);

            Assert.Equal(2, history.Count);
            Assert.Equal([0xFF, 0x34], history.Last(_ => true)!.PixelData);
            Assert.False(sprite.IsPixelDataDirty);
        }

        [Fact]
        public void Should_AddNothingToHistory_When_NothingChanged()
        {
            History.History history = new();
            SpriteService spriteService = new(history);
            Sprite4Bpp sprite = TestSprite.Create("1234");
            spriteService.BeginSpriteDrawOp(sprite, 0, 0, 1);

            spriteService.EndSpriteDrawOp(sprite);

            Assert.Equal(1, history.Count);
        }
    }
}
