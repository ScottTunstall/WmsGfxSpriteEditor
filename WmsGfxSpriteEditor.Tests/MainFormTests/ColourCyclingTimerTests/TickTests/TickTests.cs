using NSubstitute;
using WmsGfxSpriteEditor.Palettes;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.ColourCyclingTimerTests.TickTests
{
    public sealed class TickTests
    {
        [WinFormsFact]
        public void Should_ShowNextColours_When_ColourCyclingIsOn()
        {
            Color[] firstPalette = TestRom.CreatePalette(Color.HotPink);
            Color[] secondPalette = TestRom.CreatePalette(Color.Lime);
            IPaletteAnimator paletteAnimator = TestRom.CreatePaletteAnimator(firstPalette, secondPalette);
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded(paletteAnimator);
            form.StartColourCycling();

            form.TickColourCyclingTimer();

            paletteAnimator.Received(1).Advance(Arg.Any<TimeSpan>());
            Assert.Same(secondPalette, form.SpriteDisplay.DisplayPalette);
        }
    }
}
