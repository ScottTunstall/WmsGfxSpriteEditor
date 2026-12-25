using WmsGfxSpriteEditor.Roms.Robotron2084;
using WmsGfxSpriteEditor.Roms.Robotron2084.BlueLabel;
using WmsGfxSpriteEditor.Roms.Robotron2084.MAMETieDie;
using WmsGfxSpriteEditor.Roms.Robotron2084.WDPUTieDie;

namespace WmsGfxSpriteEditor.Tests.SpriteEditorDependenciesFactoryTests
{
    public sealed class CreateForRobotronTests
    {
        [Theory]
        [InlineData(RobotronRomSetType.BlueLabel, RobotronRomSetNames.BlueLabel, typeof(RobotronBlueLabelRomService))]
        [InlineData(RobotronRomSetType.TieDieWDPU, RobotronRomSetNames.TieDieWDPU, typeof(RobotronWDPUTieDieRomService))]
        [InlineData(RobotronRomSetType.TieDieMAME, RobotronRomSetNames.TieDieMAME, typeof(RobotronMAMETieDieRomService))]
        public void Should_CreateDependenciesForRomSet_When_RomSetTypeIsSupported(RobotronRomSetType romSetType, string expectedRomSetName, Type expectedRomServiceType)
        {
            SpriteEditorDependencies dependencies = SpriteEditorDependenciesFactory.CreateForRobotron(romSetType);

            Assert.Equal(expectedRomSetName, dependencies.RomService.RomSetName);
            Assert.Equal(expectedRomServiceType, dependencies.RomService.GetType());
            Assert.NotNull(dependencies.PaletteAnimator);
        }

        [Fact]
        public void Should_ThrowNotSupportedException_When_RomSetTypeIsNone()
        {
            NotSupportedException exception = Assert.Throws<NotSupportedException>(() => SpriteEditorDependenciesFactory.CreateForRobotron(RobotronRomSetType.None));

            Assert.Contains("Robotron ROM set type None is not supported.", exception.Message);
        }
    }
}
