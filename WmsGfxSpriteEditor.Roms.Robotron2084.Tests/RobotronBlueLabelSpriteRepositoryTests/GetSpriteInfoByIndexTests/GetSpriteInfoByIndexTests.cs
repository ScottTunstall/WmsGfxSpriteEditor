using WmsGfxSpriteEditor.Roms.Robotron2084.Shared.Sprites;

namespace WmsGfxSpriteEditor.Roms.Robotron2084.Tests.RobotronBlueLabelSpriteRepositoryTests.GetSpriteInfoByIndexTests
{
    public sealed class GetSpriteInfoByIndexTests
    {
        [Fact]
        public void Should_ReturnSpriteWithIndex_When_IndexIsInRange()
        {
            Assert.Equal("1000", new RobotronBlueLabelSpriteRepository().GetSpriteInfoByIndex(1)!.Name);
        }

        [Fact]
        public void Should_ReturnNull_When_IndexIsOutOfRange()
        {
            RobotronBlueLabelSpriteRepository repository = new();

            Assert.Null(repository.GetSpriteInfoByIndex(-1));
            Assert.Null(repository.GetSpriteInfoByIndex(repository.Count));
        }

        [Fact]
        public void Should_ReturnTheSameSprite_When_GivenEachSpritesOwnIndex()
        {
            RobotronBlueLabelSpriteRepository repository = new();

            Assert.All(repository.GetAllSprites(), sprite => Assert.Same(sprite, repository.GetSpriteInfoByIndex(sprite.Index)));
        }
    }
}
