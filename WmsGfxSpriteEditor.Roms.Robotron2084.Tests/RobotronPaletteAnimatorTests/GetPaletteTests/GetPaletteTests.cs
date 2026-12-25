using System.Drawing;
using WmsGfxSpriteEditor.Roms.Robotron2084.Shared.Palettes;

namespace WmsGfxSpriteEditor.Roms.Robotron2084.Tests.RobotronPaletteAnimatorTests.GetPaletteTests
{
    public sealed class GetPaletteTests
    {
        [Fact]
        public void Should_KeepAnimatorsColours_When_ReturnedPaletteIsChanged()
        {
            RobotronPaletteAnimator animator = new(new RobotronPaletteService(), new Random(1));
            Color[] expectedPalette = animator.GetPalette();

            animator.GetPalette()[0] = Color.HotPink;

            Assert.Equal(expectedPalette, animator.GetPalette());
        }
    }
}
