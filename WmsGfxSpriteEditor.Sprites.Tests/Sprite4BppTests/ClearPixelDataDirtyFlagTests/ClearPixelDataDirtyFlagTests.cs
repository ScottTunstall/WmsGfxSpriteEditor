using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Sprites.Tests.Sprite4BppTests.ClearPixelDataDirtyFlagTests
{
    public sealed class ClearPixelDataDirtyFlagTests
    {
        [Fact]
        public void Should_ClearDirtyFlag_When_SpriteHasChanged()
        {
            Sprite4Bpp sprite = TestSprite.Create("12", "34");
            sprite.SetPixelByPaletteIndex(0, 0, 0xF);

            sprite.ClearPixelDataDirtyFlag();

            Assert.False(sprite.IsPixelDataDirty);
        }
    }
}
