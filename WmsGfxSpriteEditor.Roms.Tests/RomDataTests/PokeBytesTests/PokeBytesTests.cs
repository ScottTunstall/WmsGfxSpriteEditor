using WmsGfxSpriteEditor.Roms.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Roms.Tests.RomDataTests.PokeBytesTests
{
    public sealed class PokeBytesTests
    {
        [Fact]
        public void Should_ChangeOnlyThoseBytes_When_OffsetIsGiven()
        {
            byte[] bytes = [1, 2, 3, 4, 5];
            using RomData romData = TestRomData.Create(bytes);

            romData.PokeBytes(1, [97, 98, 99]);

            Assert.Equal([1, 97, 98, 99, 5], bytes);
        }

        [Fact]
        public void Should_ThrowArgumentException_When_BytesDoNotFit()
        {
            using RomData romData = TestRomData.Create(1, 2, 3);

            Assert.Throws<ArgumentException>(() => romData.PokeBytes(1, [97, 98, 99]));
        }
    }
}
