using WmsGfxSpriteEditor.Roms.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Roms.Tests.RomServiceBaseTests.SaveRomDataTests
{
    public sealed class SaveRomDataTests
    {
        [Fact]
        public void Should_WriteEachFileFromItsOffset_When_FolderIsEmpty()
        {
            using TemporaryFolder folder = new();
            using RomData romData = TestRomData.Create(1, 2, 3, 4, 0, 0, 0, 0, 5, 6, 7, 8);

            new TwoFileRomService().SaveRomData(romData, folder.FolderPath);

            Assert.Equal([1, 2, 3, 4], folder.ReadFile(TwoFileRomService.FirstFileName));
            Assert.Equal([5, 6, 7, 8], folder.ReadFile(TwoFileRomService.SecondFileName));
        }

        [Fact]
        public void Should_ReplaceFiles_When_FilesAlreadyExist()
        {
            using TemporaryFolder folder = new();
            folder.WriteFile(TwoFileRomService.FirstFileName, [9, 9, 9, 9, 9, 9]);
            using RomData romData = TestRomData.Create(1, 2, 3, 4, 0, 0, 0, 0, 5, 6, 7, 8);

            new TwoFileRomService().SaveRomData(romData, folder.FolderPath);

            Assert.Equal([1, 2, 3, 4], folder.ReadFile(TwoFileRomService.FirstFileName));
        }
    }
}
