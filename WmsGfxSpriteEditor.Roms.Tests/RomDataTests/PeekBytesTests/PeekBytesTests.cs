using WmsGfxSpriteEditor.Roms.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Roms.Tests.RomDataTests.PeekBytesTests
{
    public sealed class PeekBytesTests
    {
        [Fact]
        public void Should_ReturnRequestedBytes_When_OffsetAndLengthAreGiven()
        {
            using RomData romData = TestRomData.Create(1, 2, 3, 4, 5);

            Assert.Equal([2, 3, 4], romData.PeekBytes(1, 3));
        }

        [Fact]
        public void Should_KeepRomData_When_ReturnedBytesAreChanged()
        {
            byte[] bytes = [1, 2, 3, 4, 5];
            using RomData romData = TestRomData.Create(bytes);

            romData.PeekBytes(1, 3)[0] = 99;

            Assert.Equal([1, 2, 3, 4, 5], bytes);
        }
    }
}
