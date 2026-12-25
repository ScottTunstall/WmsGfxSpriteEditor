using WmsGfxSpriteEditor.Roms.Robotron2084;

namespace WmsGfxSpriteEditor.Tests.SpriteEditorDependenciesFactoryTests.CreateForRobotronTests
{
    public sealed class CreateForRobotronTests
    {
        [Theory]
        [InlineData(RobotronRomSetType.BlueLabel, RobotronRomSetNames.BlueLabel)]
        [InlineData(RobotronRomSetType.TieDieWDPU, RobotronRomSetNames.TieDieWDPU)]
        [InlineData(RobotronRomSetType.TieDieMAME, RobotronRomSetNames.TieDieMAME)]
        public void Should_CreateDependenciesForRomSet_When_RomSetTypeIsSupported(RobotronRomSetType romSetType, string expectedRomSetName)
        {
            SpriteEditorDependencies dependencies = SpriteEditorDependenciesFactory.CreateForRobotron(romSetType);

            Assert.Equal(expectedRomSetName, dependencies.RomService.RomSetName);
            Assert.NotNull(dependencies.PaletteAnimator);
        }

        [Fact]
        public void Should_ThrowNotSupportedException_When_RomSetTypeIsNone()
        {
            Assert.Throws<NotSupportedException>(() => SpriteEditorDependenciesFactory.CreateForRobotron(RobotronRomSetType.None));
        }
    }
}
