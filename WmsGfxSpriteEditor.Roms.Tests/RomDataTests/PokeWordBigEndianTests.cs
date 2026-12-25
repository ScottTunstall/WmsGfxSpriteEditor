using WmsGfxSpriteEditor.Roms.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Roms.Tests.RomDataTests
{
    public sealed class PokeWordBigEndianTests
    {
        private const ushort WordToWrite = 0xABCD;
        private const byte HighByte = 0xAB;
        private const byte LowByte = 0xCD;

        [Fact]
        public void Should_WriteMostSignificantByteFirst_When_WordIsGiven()
        {
            byte[] bytes = [1, 2, 3, 4];
            using RomData romData = TestRomData.Create(bytes);

            romData.PokeWordBigEndian(1, WordToWrite);

            Assert.Equal([1, HighByte, LowByte, 4], bytes);
        }
    }
}
