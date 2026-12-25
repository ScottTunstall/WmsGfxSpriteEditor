using System.Drawing;

namespace WmsGfxSpriteEditor.Palettes
{
    /// <summary>
    /// Interface for classes that animate a palette the way a game does while it is running (colour cycling).
    /// </summary>
    public interface IPaletteAnimator
    {
        /// <summary>
        /// Moves the animation on.
        /// </summary>
        /// <param name="elapsed">The time that has passed since the last call. After a long pause, some of it may be skipped.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="elapsed"/> is negative.</exception>
        void Advance(TimeSpan elapsed);

        /// <summary>
        /// Gets the colours the game would be showing at this point in the animation.
        /// </summary>
        /// <returns>A new array of colours, in the same order as <see cref="IPaletteService.GetPalette"/>.</returns>
        Color[] GetPalette();
    }
}
