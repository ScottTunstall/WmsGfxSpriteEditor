using WmsGfxSpriteEditor.Roms.Robotron2084.Shared.Sprites;

namespace WmsGfxSpriteEditor.Roms.Robotron2084.Tests.RobotronBlueLabelSpriteRepositoryTests.LoadTests
{
    public sealed class LoadTests
    {
        [Fact]
        public void Should_NotDuplicateSprites_When_SpritesAreAlreadyLoaded()
        {
            RobotronBlueLabelSpriteRepository repository = new();
            int expectedCount = repository.Count;

            repository.Load();

            Assert.Equal(expectedCount, repository.Count);
        }
    }
}
