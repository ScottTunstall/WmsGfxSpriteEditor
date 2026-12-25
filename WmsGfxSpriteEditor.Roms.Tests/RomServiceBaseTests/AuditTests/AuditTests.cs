using WmsGfxSpriteEditor.Roms.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Roms.Tests.RomServiceBaseTests.AuditTests
{
    public sealed class AuditTests
    {
        [Fact]
        public void Should_ListPresentAndMissingFiles_When_SomeFilesAreMissing()
        {
            using TemporaryFolder folder = new();
            folder.WriteFile(TwoFileRomService.SecondFileName, [1, 2, 3, 4]);

            RomFileAuditInfo auditInfo = new TwoFileRomService().Audit(folder.FolderPath);

            Assert.Equal([TwoFileRomService.SecondFileName], auditInfo.PresentRomFiles);
            Assert.Equal([TwoFileRomService.FirstFileName], auditInfo.MissingRomFiles);
        }
    }
}
