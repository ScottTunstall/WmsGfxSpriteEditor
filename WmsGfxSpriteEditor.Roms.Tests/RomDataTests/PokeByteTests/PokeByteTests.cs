using WmsGfxSpriteEditor.Roms.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Roms.Tests.RomDataTests.PokeByteTests
{
    public sealed class PokeByteTests
    {
        [Fact]
        public void Should_ChangeOnlyThatByte_When_OffsetIsGiven()
        {
            byte[] bytes = [1, 2, 3];
            using RomData romData = TestRomData.Create(bytes);

            romData.PokeByte(1, 99);

            Assert.Equal([1, 99, 3], bytes);
        }
    }
}
