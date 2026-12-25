using WmsGfxSpriteEditor.Roms.Commands;
using WmsGfxSpriteEditor.Roms.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Roms.Tests.UpdateRomDataFromPixelDataCommandTests.ExecuteTests
{
    public sealed class ExecuteTests
    {
        [Fact]
        public void Should_WritePixelData_When_OffsetIsGiven()
        {
            byte[] bytes = [1, 2, 3, 4];
            using RomData romData = TestRomData.Create(bytes);

            new UpdateRomDataFromPixelDataCommand(romData).Execute(1, [98, 99]);

            Assert.Equal([1, 98, 99, 4], bytes);
        }
    }
}
