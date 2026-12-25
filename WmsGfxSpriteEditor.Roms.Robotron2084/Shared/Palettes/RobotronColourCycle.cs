namespace WmsGfxSpriteEditor.Roms.Robotron2084.Shared.Palettes
{
    /// <summary>
    /// A palette entry that steps through a table of colours, returning to the start when it reaches the end.
    /// </summary>
    /// <param name="PaletteIndex">The palette entry that changes colour.</param>
    /// <param name="FramesPerColour">How many arcade frames each colour is shown for.</param>
    /// <param name="Colours">The colours to step through, in BBGGGRRR format.</param>
    internal sealed record RobotronColourCycle(int PaletteIndex, int FramesPerColour, byte[] Colours)
    {
        /// <summary>
        /// Gets the colour shown on an arcade frame.
        /// </summary>
        /// <param name="frame">The number of arcade frames since the cycle started.</param>
        public byte GetColourAtFrame(long frame) => Colours[frame / FramesPerColour % Colours.Length];
    }
}
