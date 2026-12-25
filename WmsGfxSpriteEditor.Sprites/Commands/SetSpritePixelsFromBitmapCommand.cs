using System.Drawing;
using System.Runtime.Versioning;
using WmsGfxSpriteEditor.History;

namespace WmsGfxSpriteEditor.Sprites.Commands;

public class SetSpritePixelsFromBitmapCommand
{
    private readonly UndoableSpriteHelper _undoHelper;

    public SetSpritePixelsFromBitmapCommand(IHistory history)
    {
        _undoHelper = new UndoableSpriteHelper(history);
    }

    [SupportedOSPlatform("windows")]
    public void Execute(Bitmap source, ISprite target)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);

        if (source.Width > target.Width || source.Height > target.Height)
        {
            throw new ArgumentException($"A {source.Width}x{source.Height} bitmap does not fit in a {target.Width}x{target.Height} sprite.", nameof(source));
        }

        // Done before changing any pixels, so a bitmap with a colour the sprite doesn't have leaves the sprite as it was
        int[,] paletteIndices = GetPaletteIndices(source, target.Palette);

        _undoHelper.ExecuteActionWithUndoRedo(target, () =>
        {
            for (int y = 0; y < source.Height; y++)
            {
                for (int x = 0; x < source.Width; x++)
                {
                    target.SetPixelByPaletteIndex(x, y, paletteIndices[x, y]);
                }
            }
        });
    }

    [SupportedOSPlatform("windows")]
    private static int[,] GetPaletteIndices(Bitmap source, Color[] palette)
    {
        int[,] paletteIndices = new int[source.Width, source.Height];

        for (int y = 0; y < source.Height; y++)
        {
            for (int x = 0; x < source.Width; x++)
            {
                Color pixelColor = source.GetPixel(x, y);

                // Careful - if the palette has duplicates this may select the wrong colour index!
                int paletteIndex = Array.IndexOf(palette, pixelColor);
                if (paletteIndex < 0)
                {
                    throw new ArgumentException($"The colour {pixelColor} at ({x}, {y}) is not in the sprite's palette.", nameof(source));
                }

                paletteIndices[x, y] = paletteIndex;
            }
        }

        return paletteIndices;
    }
}