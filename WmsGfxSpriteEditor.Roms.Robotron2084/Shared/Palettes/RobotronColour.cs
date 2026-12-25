// Credit to Sean Riddle for designing the algorithm which converts byte colour values to their RGB equivalent
// See: https://www.seanriddle.com/ripper.html

using System.Drawing;

namespace WmsGfxSpriteEditor.Roms.Robotron2084.Shared.Palettes
{
    /// <summary>
    /// Converts Robotron colour bytes, which are in BBGGGRRR format, to RGB.
    /// </summary>
    internal static class RobotronColour
    {
        // This code which converts bytes to RGB was ported from Sean Riddle's Williams Graphics Ripper
        public static Color FromByte(byte value)
        {
            // The red component is stored in bits 0-2
            int red = (value & 0x7) << 1;
            if (red > 6)
            {
                red++;
            }

            // The green component is stored in bits 3-5
            int green = (value & 0x38) >> 2;
            if (green > 6)
            {
                green++;
            }

            // The blue component is stored in the top 2 bits
            int blue = ((value & 0xc0) >> 6) * 5;

            // Ensure values are in valid range
            red = Math.Min(255, red << 4);
            green = Math.Min(255, green << 4);
            blue = Math.Min(255, blue << 4);

            return Color.FromArgb(255, red, green, blue);
        }
    }
}
