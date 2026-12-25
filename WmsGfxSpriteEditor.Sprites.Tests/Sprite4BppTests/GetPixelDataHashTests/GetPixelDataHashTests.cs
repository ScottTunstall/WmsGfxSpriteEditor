using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Sprites.Tests.Sprite4BppTests.GetPixelDataHashTests
{
    public sealed class GetPixelDataHashTests
    {
        [Fact]
        public void Should_ReturnSameHash_When_PixelsAreTheSame()
        {
            Assert.Equal(TestSprite.Create("1234").GetPixelDataHash(), TestSprite.Create("1234").GetPixelDataHash());
        }

        [Fact]
        public void Should_ReturnDifferentHash_When_PixelsAreDifferent()
        {
            Assert.NotEqual(TestSprite.Create("1234").GetPixelDataHash(), TestSprite.Create("1235").GetPixelDataHash());
        }
    }
}
