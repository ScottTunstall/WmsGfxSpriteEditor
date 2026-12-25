using WmsGfxSpriteEditor.Roms.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Roms.Tests.RomDataTests
{
    public sealed class AsMemoryTests
    {
        private const byte NewByteValue = 99;

        [Fact]
        public void Should_ReturnRequestedBytes_When_OffsetAndLengthAreGiven()
        {
            using RomData romData = TestRomData.Create(1, 2, 3, 4, 5);

            Assert.Equal([2, 3, 4], romData.AsMemory(1, 3).ToArray());
        }

        [Fact]
        public void Should_ChangeRomData_When_ReturnedMemoryIsChanged()
        {
            byte[] bytes = [1, 2, 3, 4, 5];
            using RomData romData = TestRomData.Create(bytes);

            romData.AsMemory(1, 3).Span[0] = NewByteValue;

            Assert.Equal([1, NewByteValue, 3, 4, 5], bytes);
        }
    }
}
