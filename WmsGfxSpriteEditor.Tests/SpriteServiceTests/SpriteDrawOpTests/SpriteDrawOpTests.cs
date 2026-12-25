using WmsGfxSpriteEditor.Sprites;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.SpriteServiceTests.SpriteDrawOpTests
{
    public sealed class SpriteDrawOpTests
    {
        [Fact]
        public void Should_DrawPixelWithoutAddingToHistory_When_DrawingContinues()
        {
            History.History history = new();
            Sprite4Bpp sprite = TestSprite.Create("1234", "5678");

            new SpriteService(history).SpriteDrawOp(sprite, 2, 1, 0xF);

            Assert.Equal(["1234", "56F8"], sprite.GetRows());
            Assert.Equal(0, history.Count);
        }
    }
}
