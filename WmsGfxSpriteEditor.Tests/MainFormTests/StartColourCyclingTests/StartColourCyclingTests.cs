using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.StartColourCyclingTests
{
    public sealed class StartColourCyclingTests
    {
        [WinFormsFact]
        public void Should_ShowAnimatedColoursAndStartTimer_When_RomSetHasColourCycling()
        {
            Color[] animatedPalette = TestRom.CreatePalette(Color.HotPink);
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded(TestRom.CreatePaletteAnimator(animatedPalette));

            form.StartColourCycling();

            Assert.True(form.IsColourCyclingTimerRunning);
            Assert.Same(animatedPalette, form.SpriteDisplay.DisplayPalette);
        }

        [WinFormsFact]
        public void Should_KeepDrawingColours_When_ColourCyclingStarts()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded(TestRom.CreatePaletteAnimator(TestRom.CreatePalette(Color.HotPink)));
            Color[] expectedPalette = [.. form.ActivePalette];

            form.StartColourCycling();

            Assert.Equal(expectedPalette, form.ActivePalette);
            Assert.Equal(expectedPalette, form.ActiveSprite!.Palette);
        }
    }
}
