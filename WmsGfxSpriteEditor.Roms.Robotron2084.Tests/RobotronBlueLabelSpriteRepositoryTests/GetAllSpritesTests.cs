using WmsGfxSpriteEditor.Roms.Robotron2084.Shared.Sprites;
using WmsGfxSpriteEditor.Sprites;

namespace WmsGfxSpriteEditor.Roms.Robotron2084.Tests.RobotronBlueLabelSpriteRepositoryTests
{
    public sealed class GetAllSpritesTests
    {
        private const int RomSize = 0x10000;
        private const int ExpectedSpriteCount = 220;
        private static readonly SpriteInfo _firstSprite = new(0, "familydeath", 1083, 6, 11, 4);
        private static readonly SpriteInfo _lastSprite = new(219, "largefontarrowleft", 61403, 3, 6, 4);

        [Fact]
        public void Should_NumberSpritesByPlaceInList_When_SpritesAreLoaded()
        {
            IReadOnlyCollection<SpriteInfo> sprites = new RobotronBlueLabelSpriteRepository().GetAllSprites();

            Assert.Equal(ExpectedSpriteCount, sprites.Count);
            Assert.Equal(_firstSprite, sprites.First());
            Assert.Equal(Enumerable.Range(0, sprites.Count), sprites.Select(sprite => sprite.Index));
        }

        [Fact]
        public void Should_ReturnOnlySpritesInsideTheRom_When_SpritesAreLoaded()
        {
            IReadOnlyCollection<SpriteInfo> sprites = new RobotronBlueLabelSpriteRepository().GetAllSprites();

            Assert.Equal(ExpectedSpriteCount, sprites.Count);
            Assert.Equal(_lastSprite, sprites.Last());
            Assert.All(sprites, sprite => Assert.InRange(sprite.Offset + (sprite.WidthInBytes * sprite.Height), 1, RomSize));
        }

        [Fact]
        public void Should_GiveEverySpriteAUniqueIndex_When_SpritesAreLoaded()
        {
            IReadOnlyCollection<SpriteInfo> sprites = new RobotronBlueLabelSpriteRepository().GetAllSprites();

            // Lists the sprites that share an index, so that a failure says which ones to put right
            IEnumerable<string> duplicates = sprites
                .GroupBy(sprite => sprite.Index)
                .Where(group => group.Count() > 1)
                .Select(group => $"{group.Key}: {string.Join(", ", group.Select(sprite => sprite.Name))}");

            Assert.NotEmpty(sprites);
            Assert.Empty(duplicates);
        }
    }
}
