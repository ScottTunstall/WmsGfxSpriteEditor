using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Sprites.Tests.Sprite4BppTests.ClonePixelDataTests
{
    public sealed class ClonePixelDataTests
    {
        [Fact]
        public void Should_ReturnIndependentCopy_When_SpriteIsChangedAfterwards()
        {
            Sprite4Bpp sprite = TestSprite.Create("1234");

            byte[] clone = sprite.ClonePixelData();
            sprite.SetPixelByPaletteIndex(0, 0, 0xF);

            Assert.Equal([0x12, 0x34], clone);
        }
    }
}
