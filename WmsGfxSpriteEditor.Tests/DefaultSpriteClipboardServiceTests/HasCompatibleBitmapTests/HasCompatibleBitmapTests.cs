using WmsGfxSpriteEditor.Sprites;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.DefaultSpriteClipboardServiceTests.HasCompatibleBitmapTests
{
    public sealed class HasCompatibleBitmapTests
    {
        [StaTheory]
        [InlineData(4, 2, true)]
        [InlineData(2, 1, true)]
        [InlineData(5, 2, false)]
        [InlineData(4, 3, false)]
        public void Should_ReturnWhetherPictureFits_When_ClipboardHasPicture(int width, int height, bool expected)
        {
            using ClipboardBackup backup = new();
            using Bitmap bitmap = TestSprite.CreateBitmap(width, height, TestSprite.Palette[1]);
            Clipboard.SetImage(bitmap);

            // A picture that fits may need a second try, but one that doesn't fit is never compatible
            Assert.Equal(expected, expected ? ClipboardRetry.WaitUntil(HasCompatibleBitmap) : HasCompatibleBitmap());
        }

        [StaFact]
        public void Should_ReturnFalse_When_PictureHasAColourNotInPalette()
        {
            using ClipboardBackup backup = new();
            using Bitmap bitmap = TestSprite.CreateBitmap("1234");
            bitmap.SetPixel(3, 0, Color.HotPink);
            Clipboard.SetImage(bitmap);

            Assert.False(HasCompatibleBitmap());
        }

        [StaFact]
        public void Should_ReturnFalse_When_ClipboardHasNoPicture()
        {
            using ClipboardBackup backup = new();
            Clipboard.SetText("not a picture");

            Assert.False(HasCompatibleBitmap());
        }

        private static bool HasCompatibleBitmap()
        {
            return new DefaultSpriteClipboardService(new History.History()).HasCompatibleBitmap(TestSprite.Create("1234", "5678"));
        }
    }
}
