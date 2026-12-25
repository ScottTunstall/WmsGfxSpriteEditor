using WmsGfxSpriteEditor.Sprites;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.DefaultSpriteClipboardServiceTests.CopyTests
{
    public sealed class CopyTests
    {
        [StaFact]
        public void Should_PutPictureOnClipboard_When_SpriteIsGiven()
        {
            using ClipboardBackup backup = new();

            new DefaultSpriteClipboardService(new History.History()).Copy(TestSprite.Create("12", "3F"));

            using Bitmap bitmap = ClipboardRetry.GetBitmap();
            Assert.Equal(new Size(2, 2), bitmap.Size);
            Assert.Equal(TestSprite.Palette[1], bitmap.GetPixel(0, 0));
            Assert.Equal(TestSprite.Palette[2], bitmap.GetPixel(1, 0));
            Assert.Equal(TestSprite.Palette[3], bitmap.GetPixel(0, 1));
            Assert.Equal(TestSprite.Palette[15], bitmap.GetPixel(1, 1));
        }
    }
}
