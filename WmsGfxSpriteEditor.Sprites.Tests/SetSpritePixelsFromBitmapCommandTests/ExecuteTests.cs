using System.Drawing;
using WmsGfxSpriteEditor.Sprites.Commands;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Sprites.Tests.SetSpritePixelsFromBitmapCommandTests
{
    public sealed class ExecuteTests
    {
        private const string BitmapRow1 = "ABCD";
        private const string BitmapRow2 = "EF01";

        [Fact]
        public void Should_ReplaceWholeSprite_When_BitmapIsTheSameSize()
        {
            Sprite4Bpp sprite = TestSprite.Create("1234", "5678");
            using Bitmap bitmap = TestSprite.CreateBitmap(BitmapRow1, BitmapRow2);

            new SetSpritePixelsFromBitmapCommand(new History.History()).Execute(bitmap, sprite);

            Assert.Equal([BitmapRow1, BitmapRow2], sprite.GetRows());
        }

        [Fact]
        public void Should_ReplaceTopLeftCorner_When_BitmapIsSmaller()
        {
            Sprite4Bpp sprite = TestSprite.Create("1234", "5678");
            using Bitmap bitmap = TestSprite.CreateBitmap("AB");

            new SetSpritePixelsFromBitmapCommand(new History.History()).Execute(bitmap, sprite);

            Assert.Equal(["AB34", "5678"], sprite.GetRows());
        }

        [Fact]
        public void Should_SaveSpriteBeforeAndAfter_When_BitmapChangesSprite()
        {
            History.History history = new();
            using Bitmap bitmap = TestSprite.CreateBitmap("ABCD");

            new SetSpritePixelsFromBitmapCommand(history).Execute(bitmap, TestSprite.Create("1234"));

            Assert.Equal(2, history.Count);
            Assert.Equal([0x12, 0x34], history.Back().PixelData);
            Assert.Equal([0xAB, 0xCD], history.Forward().PixelData);
        }

        [Theory]
        [InlineData(5, 1)]
        [InlineData(4, 2)]
        public void Should_ThrowArgumentException_When_BitmapIsBiggerThanSprite(int width, int height)
        {
            using Bitmap bitmap = TestSprite.CreateBitmap(width, height, TestSprite.Palette[1]);

            Assert.Throws<ArgumentException>(() => new SetSpritePixelsFromBitmapCommand(new History.History()).Execute(bitmap, TestSprite.Create("1234")));
        }

        [Fact]
        public void Should_ThrowArgumentExceptionAndKeepSprite_When_BitmapHasAColourNotInPalette()
        {
            Sprite4Bpp sprite = TestSprite.Create("1234");
            using Bitmap bitmap = TestSprite.CreateBitmap("ABCD");
            bitmap.SetPixel(3, 0, Color.HotPink);

            Assert.Throws<ArgumentException>(() => new SetSpritePixelsFromBitmapCommand(new History.History()).Execute(bitmap, sprite));

            Assert.Equal(["1234"], sprite.GetRows());
        }
    }
}
