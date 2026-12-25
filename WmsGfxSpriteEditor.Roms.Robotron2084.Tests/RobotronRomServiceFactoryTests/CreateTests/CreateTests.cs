namespace WmsGfxSpriteEditor.Roms.Robotron2084.Tests.RobotronRomServiceFactoryTests.CreateTests
{
    public sealed class CreateTests
    {
        [Theory]
        [InlineData(RobotronRomSetType.BlueLabel, RobotronRomSetNames.BlueLabel)]
        [InlineData(RobotronRomSetType.TieDieWDPU, RobotronRomSetNames.TieDieWDPU)]
        [InlineData(RobotronRomSetType.TieDieMAME, RobotronRomSetNames.TieDieMAME)]
        public void Should_CreateServiceForRomSet_When_RomSetTypeIsSupported(RobotronRomSetType romSetType, string expectedRomSetName)
        {
            Assert.Equal(expectedRomSetName, RobotronRomServiceFactory.Create(romSetType).RomSetName);
        }

        [Fact]
        public void Should_ThrowArgumentException_When_RomSetTypeIsNone()
        {
            Assert.Throws<ArgumentException>(() => RobotronRomServiceFactory.Create(RobotronRomSetType.None));
        }
    }
}
