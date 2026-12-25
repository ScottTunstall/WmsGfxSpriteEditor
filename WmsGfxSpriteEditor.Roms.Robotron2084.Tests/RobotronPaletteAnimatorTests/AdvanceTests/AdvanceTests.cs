using System.Drawing;
using WmsGfxSpriteEditor.Roms.Robotron2084.Shared.Palettes;

namespace WmsGfxSpriteEditor.Roms.Robotron2084.Tests.RobotronPaletteAnimatorTests.AdvanceTests
{
    public sealed class AdvanceTests
    {
        private const int BluePurpleRedPaletteIndex = 14; // changes on every arcade frame
        private const int FramesPerSecond = 50;

        private static readonly TimeSpan _frame = TimeSpan.FromMilliseconds(20);

        [Fact]
        public void Should_KeepPalette_When_LessThanAFrameHasPassed()
        {
            RobotronPaletteAnimator animator = CreateAnimator();
            Color[] oldPalette = animator.GetPalette();

            animator.Advance(TimeSpan.FromMilliseconds(19));

            Assert.Equal(oldPalette, animator.GetPalette());
        }

        [Fact]
        public void Should_ChangeColour_When_AFrameHasPassed()
        {
            RobotronPaletteAnimator animator = CreateAnimator();

            animator.Advance(_frame);

            Assert.Equal(RobotronColour.FromByte(0xC1), animator.GetPalette()[BluePurpleRedPaletteIndex]);
        }

        [Fact]
        public void Should_ChangeColour_When_ShortTimesAddUpToAFrame()
        {
            RobotronPaletteAnimator animator = CreateAnimator();

            animator.Advance(_frame / 2);
            animator.Advance(_frame / 2);

            Assert.Equal(RobotronColour.FromByte(0xC1), animator.GetPalette()[BluePurpleRedPaletteIndex]);
        }

        [Fact]
        public void Should_KeepFirstTenColours_When_ManyFramesHavePassed()
        {
            Color[] expectedColours = new RobotronPaletteService().GetPalette()[..10];
            RobotronPaletteAnimator animator = CreateAnimator();

            for (int i = 0; i < FramesPerSecond; i++)
            {
                animator.Advance(_frame);
                Assert.Equal(expectedColours, animator.GetPalette()[..10]);
            }
        }

        [Fact]
        public void Should_CatchUpByOnlyASecond_When_PauseIsLong()
        {
            RobotronPaletteAnimator pausedAnimator = CreateAnimator();
            RobotronPaletteAnimator expectedAnimator = CreateAnimator();

            pausedAnimator.Advance(TimeSpan.FromHours(1));
            expectedAnimator.Advance(TimeSpan.FromSeconds(1));

            Assert.Equal(expectedAnimator.GetPalette(), pausedAnimator.GetPalette());
        }

        [Fact]
        public void Should_ThrowArgumentOutOfRangeException_When_ElapsedTimeIsNegative()
        {
            RobotronPaletteAnimator animator = CreateAnimator();

            Assert.Throws<ArgumentOutOfRangeException>(() => animator.Advance(TimeSpan.FromTicks(-1)));
        }

        // The same seed every time, so that two animators pick the same random colours
        private static RobotronPaletteAnimator CreateAnimator()
        {
            return new RobotronPaletteAnimator(new RobotronPaletteService(), new Random(1));
        }
    }
}
