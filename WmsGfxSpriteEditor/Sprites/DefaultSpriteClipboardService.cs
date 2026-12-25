using System.Drawing.Imaging;
using WmsGfxSpriteEditor.History;
using WmsGfxSpriteEditor.Sprites.Commands;

namespace WmsGfxSpriteEditor.Sprites
{
    public class DefaultSpriteClipboardService : ISpriteClipboardService
    {
        private readonly IHistory _history;

        public DefaultSpriteClipboardService(IHistory history)
        {
            _history = history ?? throw new ArgumentNullException(nameof(history));
        }

        public void Copy(ISprite source)
        {
            ArgumentNullException.ThrowIfNull(source);

            using Bitmap bmp = source.CreateBitmapFromSprite();
            Clipboard.SetImage(bmp);
        }

        public void Paste(ISprite target)
        {
            ArgumentNullException.ThrowIfNull(target);

            using Bitmap bitmap = GetCompatibleBitmap(target)
                ?? throw new InvalidOperationException("No compatible image in clipboard.");

            new SetSpritePixelsFromBitmapCommand(_history).Execute(bitmap, target);
        }

        public bool HasCompatibleBitmap(ISprite target)
        {
            ArgumentNullException.ThrowIfNull(target);

            using Bitmap? bitmap = GetCompatibleBitmap(target);
            return bitmap != null;
        }

        /// <summary>
        /// Gets the image on the clipboard, if it can be pasted into the sprite. The caller must dispose it.
        /// </summary>
        private static Bitmap? GetCompatibleBitmap(ISprite target)
        {
            if (!Clipboard.ContainsImage())
            {
                return null;
            }

            Image? clipboardImage = Clipboard.GetImage();
            if (clipboardImage is Bitmap clipboardBmp && IsCompatible(clipboardBmp, target))
            {
                return clipboardBmp;
            }

            clipboardImage?.Dispose();
            return null;
        }

        private static bool IsCompatible(Bitmap clipboardBmp, ISprite target)
        {
            if (clipboardBmp.Width > target.Width || clipboardBmp.Height > target.Height)
            {
                return false; // Bitmap is too big to paste into target sprite
            }

            // Check palette compatibility
            HashSet<Color> targetPaletteSet = [.. target.Palette];
            Color[] imagePalette;
            if (clipboardBmp.PixelFormat is PixelFormat.Format1bppIndexed or PixelFormat.Format4bppIndexed or PixelFormat.Format8bppIndexed)
            {
                ColorPalette pal = clipboardBmp.Palette;
                imagePalette = pal.Entries;
            }
            else
            {
                // If not indexed, extract unique colours
                HashSet<Color> colourSet = [];
                for (int y = 0; y < clipboardBmp.Height; y++)
                {
                    for (int x = 0; x < clipboardBmp.Width; x++)
                    {
                        colourSet.Add(clipboardBmp.GetPixel(x, y));

                        // if there's more unique colours in the image than the target palette, the image can't be pasted
                        if (colourSet.Count > targetPaletteSet.Count)
                        {
                            return false;
                        }
                    }
                }

                imagePalette = colourSet.ToArray();
            }

            // Check if all colours in imagePalette exist in targetPalette (order doesn't matter)
            return imagePalette.All(colour => targetPaletteSet.Contains(colour));
        }
    }
}