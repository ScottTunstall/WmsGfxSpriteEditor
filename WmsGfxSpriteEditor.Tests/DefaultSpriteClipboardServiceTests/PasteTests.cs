using WmsGfxSpriteEditor.Sprites;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.DefaultSpriteClipboardServiceTests
{
    public sealed class PasteTests
    {
        private const string BitmapRow1 = "ABCD";
        private const string BitmapRow2 = "EF01";

        [StaFact]
        public void Should_ReplaceSpriteWithPicture_When_ClipboardHasCompatiblePicture()
        {
            using ClipboardBackup backup = new();
            using Bitmap bitmap = TestSprite.CreateBitmap(BitmapRow1, BitmapRow2);
            Clipboard.SetImage(bitmap);
            Sprite4Bpp sprite = TestSprite.Create("1234", "5678");

            ClipboardRetry.Run(() => new DefaultSpriteClipboardService(new History.History()).Paste(sprite));

            Assert.Equal([BitmapRow1, BitmapRow2], sprite.GetRows());
        }

        [StaFact]
        public void Should_SaveOriginalSpriteForUndo_When_PictureIsPasted()
        {
            using ClipboardBackup backup = new();
            using Bitmap bitmap = TestSprite.CreateBitmap("ABCD");
            Clipboard.SetImage(bitmap);
            History.History history = new();

            ClipboardRetry.Run(() => new DefaultSpriteClipboardService(history).Paste(TestSprite.Create("1234")));

            Assert.Equal([0x12, 0x34], history.Back().PixelData);
        }

        [StaFact]
        public void Should_ThrowInvalidOperationException_When_ClipboardHasNoPicture()
        {
            using ClipboardBackup backup = new();
            Clipboard.SetText("not a picture");

            Assert.Throws<InvalidOperationException>(() => new DefaultSpriteClipboardService(new History.History()).Paste(TestSprite.Create("1234")));
        }
    }
}
