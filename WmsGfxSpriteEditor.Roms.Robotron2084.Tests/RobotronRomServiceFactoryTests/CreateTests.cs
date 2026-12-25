using WmsGfxSpriteEditor.Roms.Robotron2084.BlueLabel;
using WmsGfxSpriteEditor.Roms.Robotron2084.MAMETieDie;
using WmsGfxSpriteEditor.Roms.Robotron2084.WDPUTieDie;

namespace WmsGfxSpriteEditor.Roms.Robotron2084.Tests.RobotronRomServiceFactoryTests
{
    public sealed class CreateTests
    {
        [Theory]
        [InlineData(RobotronRomSetType.BlueLabel, RobotronRomSetNames.BlueLabel, typeof(RobotronBlueLabelRomService))]
        [InlineData(RobotronRomSetType.TieDieWDPU, RobotronRomSetNames.TieDieWDPU, typeof(RobotronWDPUTieDieRomService))]
        [InlineData(RobotronRomSetType.TieDieMAME, RobotronRomSetNames.TieDieMAME, typeof(RobotronMAMETieDieRomService))]
        public void Should_CreateServiceForRomSet_When_RomSetTypeIsSupported(RobotronRomSetType romSetType, string expectedRomSetName, Type expectedServiceType)
        {
            var service = RobotronRomServiceFactory.Create(romSetType);

            Assert.Equal(expectedRomSetName, service.RomSetName);
            Assert.Equal(expectedServiceType, service.GetType());
        }

        [Fact]
        public void Should_ThrowArgumentException_When_RomSetTypeIsNone()
        {
            ArgumentException exception = Assert.Throws<ArgumentException>(() => RobotronRomServiceFactory.Create(RobotronRomSetType.None));

            Assert.Equal("romSetType", exception.ParamName);
            Assert.Contains("Unsupported romSetType.", exception.Message);
        }
    }
}
