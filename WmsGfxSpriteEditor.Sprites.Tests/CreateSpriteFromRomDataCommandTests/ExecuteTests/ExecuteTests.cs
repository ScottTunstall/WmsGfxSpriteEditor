using NSubstitute;
using WmsGfxSpriteEditor.Roms;
using WmsGfxSpriteEditor.Sprites.Commands;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Sprites.Tests.CreateSpriteFromRomDataCommandTests.ExecuteTests
{
    public sealed class ExecuteTests
    {
        [Fact]
        public void Should_ReturnSpriteFromFactory_When_SpriteInfoIsGiven()
        {
            using RomData romData = new(new MemoryStream());
            SpriteInfo spriteInfo = new(0, "sprite", 0, 2, 1, 4);
            ISprite expectedSprite = TestSprite.Create("1234");
            ISpriteFactory spriteFactory = Substitute.For<ISpriteFactory>();
            spriteFactory.CreateSpriteFromRomData(romData, spriteInfo, TestSprite.Palette).Returns(expectedSprite);

            ISprite sprite = new CreateSpriteFromRomDataCommand(romData, spriteFactory).Execute(spriteInfo, TestSprite.Palette);

            Assert.Same(expectedSprite, sprite);
        }
    }
}
