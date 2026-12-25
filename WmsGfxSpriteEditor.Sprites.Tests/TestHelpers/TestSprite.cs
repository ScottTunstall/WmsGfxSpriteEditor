using System.Drawing;

namespace WmsGfxSpriteEditor.Sprites.Tests.TestHelpers
{
    /// <summary>
    /// Makes and reads sprites as rows of text. Each character is one pixel: its palette index, in hexadecimal.
    /// </summary>
    internal static class TestSprite
    {
        /// <summary>
        /// Sixteen different colours.
        /// </summary>
        public static Color[] Palette { get; } = [.. Enumerable.Range(0, 16).Select(i => Color.FromArgb(i * 16, 255 - (i * 16), 128))];

        public static Sprite4Bpp Create(params string[] rows)
        {
            return CreateWithIndex(0, rows);
        }

        public static Sprite4Bpp CreateWithIndex(int spriteIndex, params string[] rows)
        {
            return new Sprite4Bpp(spriteIndex, GetPixelData(rows), rows[0].Length / 2, rows.Length, Palette);
        }

        public static byte[] GetPixelData(params string[] rows)
        {
            return Convert.FromHexString(string.Concat(rows));
        }

        public static string[] GetRows(this ISprite sprite)
        {
            return [.. Convert.ToHexString(sprite.PixelData.Span).Chunk(sprite.Width).Select(row => new string(row))];
        }

        /// <summary>
        /// Makes a bitmap in the colours of <see cref="Palette"/>.
        /// </summary>
        public static Bitmap CreateBitmap(params string[] rows)
        {
            return Create(rows).CreateBitmapFromSprite();
        }

        /// <summary>
        /// Makes a bitmap that is all one colour.
        /// </summary>
        public static Bitmap CreateBitmap(int width, int height, Color colour)
        {
            Bitmap bitmap = new(width, height);
            using Graphics graphics = Graphics.FromImage(bitmap);
            graphics.Clear(colour);
            return bitmap;
        }
    }
}
