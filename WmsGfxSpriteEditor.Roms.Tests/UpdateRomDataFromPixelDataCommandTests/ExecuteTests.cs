using WmsGfxSpriteEditor.Roms.Commands;
using WmsGfxSpriteEditor.Roms.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Roms.Tests.UpdateRomDataFromPixelDataCommandTests
{
    public sealed class ExecuteTests
    {
        private const byte FirstPixelValue = 98;
        private const byte SecondPixelValue = 99;

        [Fact]
        public void Should_WritePixelData_When_OffsetIsGiven()
        {
            byte[] bytes = [1, 2, 3, 4];
            using RomData romData = TestRomData.Create(bytes);

            new UpdateRomDataFromPixelDataCommand(romData).Execute(1, [FirstPixelValue, SecondPixelValue]);

            Assert.Equal([1, FirstPixelValue, SecondPixelValue, 4], bytes);
        }
    }
}
