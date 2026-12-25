using NSubstitute;
using WmsGfxSpriteEditor.Palettes;
using WmsGfxSpriteEditor.Roms;
using WmsGfxSpriteEditor.Roms.Robotron2084;
using WmsGfxSpriteEditor.Roms.Robotron2084.Shared.Palettes;
using WmsGfxSpriteEditor.Roms.Tests.TestHelpers;
using WmsGfxSpriteEditor.Sprites;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.TestHelpers
{
    /// <summary>
    /// A small ROM set with three sprites, each 4 pixels wide and 3 high.
    /// </summary>
    internal static class TestRom
    {
        public const string Name = "Test ROM set";
        public const int BytesPerSprite = 6;

        public static string[] FirstSpriteRows => ["1234", "5678", "9ABC"];

        public static string[] SecondSpriteRows => ["DEF1", "2345", "6789"];

        public static string[] ThirdSpriteRows => ["1111", "2222", "3333"];

        public static RomData CreateRomData()
        {
            return TestRomData.Create(TestSprite.GetPixelData([.. FirstSpriteRows, .. SecondSpriteRows, .. ThirdSpriteRows]));
        }

        /// <summary>
        /// Makes ROM data that is all zeros, and big enough for every sprite in Robotron.
        /// </summary>
        public static RomData CreateBlankRobotronRomData()
        {
            return TestRomData.Create(new byte[0x10000]);
        }

        public static SpriteEditorDependencies CreateDependencies(IPaletteAnimator? paletteAnimator)
        {
            ISpriteRepository spriteRepository = Substitute.For<ISpriteRepository>();
            spriteRepository.GetAllSprites().Returns(
            [
                new SpriteInfo(0, "first", 0, 2, 3, 4),
                new SpriteInfo(1, "second", BytesPerSprite, 2, 3, 4),
                new SpriteInfo(2, "third", BytesPerSprite * 2, 2, 3, 4)
            ]);

            return new SpriteEditorDependencies(
                Substitute.For<IRomService>(),
                new RobotronPaletteService(),
                paletteAnimator,
                spriteRepository,
                new RobotronSpriteFactory(),
                new DefaultSpriteGridRenderer());
        }

        /// <summary>
        /// Makes a palette animator that shows one palette after another, and then stays on the last.
        /// </summary>
        public static IPaletteAnimator CreatePaletteAnimator(params Color[][] palettes)
        {
            IPaletteAnimator paletteAnimator = Substitute.For<IPaletteAnimator>();
            paletteAnimator.GetPalette().Returns(palettes[0], palettes[1..]);
            return paletteAnimator;
        }

        /// <summary>
        /// Makes a palette that is all one colour.
        /// </summary>
        public static Color[] CreatePalette(Color colour)
        {
            return [.. Enumerable.Repeat(colour, 16)];
        }
    }
}
