using System.Drawing;
using WmsGfxSpriteEditor.Palettes;

namespace WmsGfxSpriteEditor.Roms.Robotron2084.Shared.Palettes
{
    /// <summary>
    /// Cycles palette entries 10 to 15 the way Robotron does while it is running. Entries 0 to 9 never change.
    /// </summary>
    /// <remarks>
    /// The tables and timings are from RRS22.ASM in the original source ($D981 to $DA50 in the disassembly).
    /// Labels from the original source are given beside each one.
    /// </remarks>
    public class RobotronPaletteAnimator : IPaletteAnimator
    {
        private const int LaserFlashPaletteIndex = 10;
        private const int LaserFlashWhiteFrames = 2;
        private const int LaserFlashRandomFrames = 6;

        // The game picks the random colour with ANDA #$1F, so the last 4 colours of the laser table are never picked.
        private const int LaserFlashRandomColourCount = 32;

        private const byte White = 0xff;

        // The arcade game changes colours in time with its 50 frames per second
        private static readonly TimeSpan _frameDuration = TimeSpan.FromMilliseconds(20);

        // The most to catch up in one go, so that a long pause (such as the PC sleeping) doesn't hold up the editor
        private static readonly TimeSpan _maxCatchUp = TimeSpan.FromSeconds(1);

        // COLTAB
        private static readonly byte[] _laserColours =
        [
            0x38, 0x39, 0x3a, 0x3b, 0x3c, 0x3d, 0x3e, 0x3f,
            0x37, 0x2f, 0x27, 0x1f, 0x17, 0x47, 0x47, 0x87,
            0x87, 0xc7, 0xc7, 0xc6, 0xc5, 0xcc, 0xcb, 0xca,
            0xda, 0xe8, 0xf8, 0xf9, 0xfa, 0xfb, 0xfd, 0xff,
            0xbf, 0x3f, 0x3e, 0x3c
        ];

        private static readonly RobotronColourCycle[] _colourCycles =
        [
            // RGB: green, red, blue
            new(11, 8, [0x38, 0x07, 0xc0]),

            // DECAY: from blue, through bright colours, fading to dark red
            new(12, 2,
            [
                0xc0, 0xc0, 0xd0, 0xe0, 0xf0, 0xf8, 0xfa, 0xba,
                0x7a, 0x3a, 0x34, 0x2d, 0x1f, 0x17, 0x0f, 0x07,
                0x06, 0x05, 0x04, 0x03, 0x02, 0x01
            ]),

            // LASER
            new(13, 2, _laserColours),

            // BPR: blue, purple, red
            new(14, 1,
            [
                0xc0, 0xc1, 0xc2, 0xc3, 0xc4, 0xc5, 0xc6, 0xc7,
                0x87, 0x87, 0x47, 0x47, 0x07, 0x07, 0x47, 0x47,
                0x87, 0x87, 0xc7, 0xc7, 0xc6, 0xc5, 0xc4, 0xc3,
                0xc2, 0xc1
            ]),

            // RGOLD: red, gold
            new(15, 6, [0x07, 0x07, 0x2f])
        ];

        private readonly Color[] _palette;
        private readonly Random _random;

        private long _frame;
        private TimeSpan _timeSinceFrame;

        /// <summary>
        /// Initializes a new instance of the RobotronPaletteAnimator class
        /// </summary>
        /// <param name="paletteService">Supplies the colours of the entries that never change.</param>
        /// <param name="random">Picks the random colours of the laser flash.</param>
        public RobotronPaletteAnimator(IPaletteService paletteService, Random random)
        {
            ArgumentNullException.ThrowIfNull(paletteService);
            ArgumentNullException.ThrowIfNull(random);

            // Copied, because the palette service's colours must stay as they are for the clipboard to work.
            _palette = [.. paletteService.GetPalette()];
            _random = random;

            UpdateColours();
        }

        /// <inheritdoc/>
        public void Advance(TimeSpan elapsed)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(elapsed, TimeSpan.Zero);

            _timeSinceFrame += elapsed < _maxCatchUp ? elapsed : _maxCatchUp;

            while (_timeSinceFrame >= _frameDuration)
            {
                _timeSinceFrame -= _frameDuration;
                _frame++;
                UpdateColours();
            }
        }

        /// <inheritdoc/>
        public Color[] GetPalette() => [.. _palette];

        private void UpdateColours()
        {
            UpdateLaserFlash();

            foreach (RobotronColourCycle cycle in _colourCycles)
            {
                _palette[cycle.PaletteIndex] = RobotronColour.FromByte(cycle.GetColourAtFrame(_frame));
            }
        }

        // LF: white, then a random colour, then white again
        private void UpdateLaserFlash()
        {
            long flashFrame = _frame % (LaserFlashWhiteFrames + LaserFlashRandomFrames);

            if (flashFrame == 0)
            {
                _palette[LaserFlashPaletteIndex] = RobotronColour.FromByte(White);
            }
            else if (flashFrame == LaserFlashWhiteFrames)
            {
                byte randomColour = _laserColours[_random.Next(LaserFlashRandomColourCount)];
                _palette[LaserFlashPaletteIndex] = RobotronColour.FromByte(randomColour);
            }
        }
    }
}
