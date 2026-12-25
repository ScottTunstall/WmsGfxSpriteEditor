using WmsGfxSpriteEditor.Roms.Robotron2084.BlueLabel;
using WmsGfxSpriteEditor.Roms.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Roms.Robotron2084.Tests.RobotronBlueLabelRomServiceTests.LoadRomDataTests
{
    public sealed class LoadRomDataTests
    {
        private const int RomFileSize = 0x1000;

        [Theory]
        [InlineData(0xF473, new byte[] { 0xF4, 0x7C })] // the ROM checksum
        [InlineData(0x1B15, new byte[] { 0x20 })] // the protection
        [InlineData(0x5C8E, new byte[] { 0x20 })]
        [InlineData(0x6165, new byte[] { 0x20 })]
        [InlineData(0xDE3D, new byte[] { 0x20 })]
        public void Should_PatchOutChecksumAndProtection_When_RomFilesAreLoaded(int offset, byte[] expectedBytes)
        {
            using TemporaryFolder folder = new();
            RobotronBlueLabelRomService romService = new();
            WriteBlankRomFiles(romService, folder);

            using RomData romData = romService.LoadRomData(folder.FolderPath);

            Assert.Equal(expectedBytes, romData.PeekBytes(offset, expectedBytes.Length));
        }

        [Fact]
        public void Should_ChangeOnlyThePatchedBytes_When_RomFilesAreLoaded()
        {
            using TemporaryFolder folder = new();
            RobotronBlueLabelRomService romService = new();
            WriteBlankRomFiles(romService, folder);

            using RomData romData = romService.LoadRomData(folder.FolderPath);

            Assert.Equal(6, romData.PeekBytes(0, 0x10000).Count(value => value != 0));
        }

        private static void WriteBlankRomFiles(RobotronBlueLabelRomService romService, TemporaryFolder folder)
        {
            foreach (string fileName in romService.Audit(folder.FolderPath).MissingRomFiles)
            {
                folder.WriteFile(fileName, new byte[RomFileSize]);
            }
        }
    }
}
