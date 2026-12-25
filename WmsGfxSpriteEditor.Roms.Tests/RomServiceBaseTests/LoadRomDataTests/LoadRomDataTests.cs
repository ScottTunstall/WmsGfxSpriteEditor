using WmsGfxSpriteEditor.Roms.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Roms.Tests.RomServiceBaseTests.LoadRomDataTests
{
    public sealed class LoadRomDataTests
    {
        [Fact]
        public void Should_PutEachFileAtItsOffset_When_AllFilesArePresent()
        {
            using TemporaryFolder folder = new();
            folder.WriteFile(TwoFileRomService.FirstFileName, [1, 2, 3, 4]);
            folder.WriteFile(TwoFileRomService.SecondFileName, [5, 6, 7, 8]);

            using RomData romData = new TwoFileRomService().LoadRomData(folder.FolderPath);

            Assert.Equal([1, 2, 3, 4, 0, 0, 0, 0, 5, 6, 7, 8], romData.PeekBytes(0, 12));
        }

        [Fact]
        public void Should_ThrowDirectoryNotFoundException_When_FolderDoesNotExist()
        {
            using TemporaryFolder folder = new();
            string missingFolderPath = Path.Combine(folder.FolderPath, "missing");

            Assert.Throws<DirectoryNotFoundException>(() => new TwoFileRomService().LoadRomData(missingFolderPath));
        }

        [Fact]
        public void Should_ThrowFileNotFoundExceptionWithFileName_When_FileIsMissing()
        {
            using TemporaryFolder folder = new();
            folder.WriteFile(TwoFileRomService.FirstFileName, [1, 2, 3, 4]);

            FileNotFoundException exception = Assert.Throws<FileNotFoundException>(() => new TwoFileRomService().LoadRomData(folder.FolderPath));

            Assert.Equal(TwoFileRomService.SecondFileName, exception.FileName);
        }

        [Theory]
        [InlineData(3)]
        [InlineData(5)]
        public void Should_ThrowInvalidDataException_When_FileIsTheWrongSize(int size)
        {
            using TemporaryFolder folder = new();
            folder.WriteFile(TwoFileRomService.FirstFileName, [1, 2, 3, 4]);
            folder.WriteFile(TwoFileRomService.SecondFileName, new byte[size]);

            Assert.Throws<InvalidDataException>(() => new TwoFileRomService().LoadRomData(folder.FolderPath));
        }
    }
}
