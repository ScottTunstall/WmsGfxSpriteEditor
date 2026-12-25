using System.Drawing;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Sprites.Tests.Sprite4BppTests.CreateBitmapFromSpriteTests
{
    public sealed class CreateBitmapFromSpriteTests
    {
        [Fact]
        public void Should_DrawEachPixelInItsPaletteColour_When_SpriteHasPixels()
        {
            using Bitmap bitmap = TestSprite.Create("12", "3F").CreateBitmapFromSprite();

            Assert.Equal(new Size(2, 2), bitmap.Size);
            Assert.Equal(TestSprite.Palette[1], bitmap.GetPixel(0, 0));
            Assert.Equal(TestSprite.Palette[2], bitmap.GetPixel(1, 0));
            Assert.Equal(TestSprite.Palette[3], bitmap.GetPixel(0, 1));
            Assert.Equal(TestSprite.Palette[15], bitmap.GetPixel(1, 1));
        }
    }
}
