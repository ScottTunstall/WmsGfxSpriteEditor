using WmsGfxSpriteEditor.Roms.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Roms.Tests.RomDataTests
{
    public sealed class PokeByteTests
    {
        private const byte NewByteValue = 99;

        [Fact]
        public void Should_ChangeOnlyThatByte_When_OffsetIsGiven()
        {
            byte[] bytes = [1, 2, 3];
            using RomData romData = TestRomData.Create(bytes);

            romData.PokeByte(1, NewByteValue);

            Assert.Equal([1, NewByteValue, 3], bytes);
        }
    }
}
