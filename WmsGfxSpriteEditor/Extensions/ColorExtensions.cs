namespace WmsGfxSpriteEditor.Extensions
{
    internal static class ColorExtensions
    {
        /// <summary>
        /// Gets the color as a hexadecimal string (e.g., "#RRGGBB").
        /// </summary>
        public static string ToHexString(this Color color) => $"#{color.R:X2}{color.G:X2}{color.B:X2}";
    }
}
