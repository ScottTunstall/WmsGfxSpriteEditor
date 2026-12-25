using System.Drawing;
using WmsGfxSpriteEditor.Palettes;

namespace WmsGfxSpriteEditor.Roms.Robotron2084.Shared.Palettes
{
    /// <summary>
    /// Provides the color palette from the Robotron arcade game
    /// Colours are stored as a byte, in BBGGGRRR format
    /// </summary>
    public class RobotronPaletteService : IPaletteService
    {
        // Original color values from Robotron ROM - as supplied by Sean Riddle
        // and present in my disassembly at $DA51.

        // private static readonly byte[] _colorValues =
        // [
        //     0x00, 0x07, 0x17, 0xc7, 0x1f, 0x3f, 0x38, 0xc0,
        //     0xa4, 0xff, 0x38, 0x17, 0xcc, 0x81, 0x81, 0x07
        // ];

        // Modified to prevent duplicate colours, which would break the clipboard|paste functionality in the sprite editor.
        // NB: Colour index 10 (zero based index) onwards are used for colour cycling in game.
        private static readonly byte[] _colorValues =
        [
            0x00, 0x07, 0x17, 0xc7, 0x1f, 0x3f, 0x38, 0xc0,
            0xa4, 0xff,
            // Cycling colours that I can't really map, so given unique values
            0xc4, 0xf4, 0xcc, 0x81, 0x45, 0x2f
        ];

        // The actual RGB colors derived from the hardware values
        private readonly Color[] _palette;

        /// <summary>
        /// Initializes a new instance of the RobotronPalette class
        /// </summary>
        public RobotronPaletteService()
        {
            _palette = new Color[16];

            // Convert the color values to RGB colors
            for (int i = 0; i < 16; i++)
            {
                _palette[i] = RobotronColour.FromByte(_colorValues[i]);
            }
        }

        /// <summary>
        /// Gets the color palette
        /// </summary>
        /// <returns>An array of 16 colors</returns>
        public Color[] GetPalette() => _palette;
    }
}