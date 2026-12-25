using WmsGfxSpriteEditor.Palettes;
using WmsGfxSpriteEditor.Roms;
using WmsGfxSpriteEditor.Sprites;

namespace WmsGfxSpriteEditor
{
    // PaletteAnimator is null for games which don't have colour cycling.
    public record SpriteEditorDependencies(IRomService RomService, IPaletteService PaletteService, IPaletteAnimator? PaletteAnimator, ISpriteRepository SpriteRepository, ISpriteFactory SpriteFactory, ISpriteGridRenderer SpriteRenderer);
}
