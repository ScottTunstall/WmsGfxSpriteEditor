using WmsGfxSpriteEditor.Roms.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Roms.Tests.RomDataTests.PokeWordBigEndianTests
{
    public sealed class PokeWordBigEndianTests
    {
        [Fact]
        public void Should_WriteMostSignificantByteFirst_When_WordIsGiven()
        {
            byte[] bytes = [1, 2, 3, 4];
            using RomData romData = TestRomData.Create(bytes);

            romData.PokeWordBigEndian(1, 0xABCD);

            Assert.Equal([1, 0xAB, 0xCD, 4], bytes);
        }
    }
}
