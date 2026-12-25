using System.Drawing;
using WmsGfxSpriteEditor.Roms.Tests.TestHelpers;
using WmsGfxSpriteEditor.Sprites;

namespace WmsGfxSpriteEditor.Roms.Robotron2084.Tests.RobotronSpriteFactoryTests
{
    public sealed class CreateSpriteFromRomDataTests
    {
        private const int SpriteIndex = 5;
        private const int SpriteHeight = 3;
        private const string SpriteName = "sprite";

        private static readonly Color[] _palette = [Color.Black, Color.White];

        [Fact]
        public void Should_CreateSpriteAsDescribed_When_SpriteInfoIsGiven()
        {
            using RomData romData = TestRomData.Create(new byte[10]);

            ISprite sprite = new RobotronSpriteFactory().CreateSpriteFromRomData(romData, new SpriteInfo(SpriteIndex, SpriteName, 1, 2, SpriteHeight, 4), _palette);

            Assert.Equal(SpriteIndex, sprite.SpriteIndex);
            Assert.Equal(new Size(4, SpriteHeight), sprite.Size);
            Assert.Same(_palette, sprite.Palette);
        }

        [Fact]
        public void Should_ShareMemoryWithRomData_When_SpriteIsDrawnOn()
        {
            byte[] bytes = new byte[10];
            using RomData romData = TestRomData.Create(bytes);
            ISprite sprite = new RobotronSpriteFactory().CreateSpriteFromRomData(romData, new SpriteInfo(0, SpriteName, 1, 2, SpriteHeight, 4), _palette);

            sprite.SetPixelByPaletteIndex(0, 0, 0xF);

            Assert.Equal([0, 0xF0, 0, 0, 0, 0, 0, 0, 0, 0], bytes);
        }

        [Fact]
        public void Should_ThrowArgumentException_When_PaletteIsEmpty()
        {
            using RomData romData = TestRomData.Create(new byte[10]);

            Assert.Throws<ArgumentException>(() => new RobotronSpriteFactory().CreateSpriteFromRomData(romData, new SpriteInfo(0, SpriteName, 1, 2, SpriteHeight, 4), []));
        }
    }
}
