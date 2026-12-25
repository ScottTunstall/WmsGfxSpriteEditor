using WmsGfxSpriteEditor.Roms.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Roms.Tests.RomDataTests
{
    public sealed class PokeBytesTests
    {
        private const byte FirstByteToWrite = 97;
        private const byte SecondByteToWrite = 98;
        private const byte ThirdByteToWrite = 99;

        [Fact]
        public void Should_ChangeOnlyThoseBytes_When_OffsetIsGiven()
        {
            byte[] bytes = [1, 2, 3, 4, 5];
            using RomData romData = TestRomData.Create(bytes);

            romData.PokeBytes(1, [FirstByteToWrite, SecondByteToWrite, ThirdByteToWrite]);

            Assert.Equal([1, FirstByteToWrite, SecondByteToWrite, ThirdByteToWrite, 5], bytes);
        }

        [Fact]
        public void Should_ThrowArgumentException_When_BytesDoNotFit()
        {
            using RomData romData = TestRomData.Create(1, 2, 3);

            Assert.Throws<ArgumentException>(() => romData.PokeBytes(1, [FirstByteToWrite, SecondByteToWrite, ThirdByteToWrite]));
        }
    }
}
