using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests
{
    public sealed class StopColourCyclingTests
    {
        [WinFormsFact]
        public void Should_StopTimerAndShowSpritesOwnColours_When_ColourCyclingIsOn()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.StartColourCycling();

            form.StopColourCycling();

            Assert.False(form.IsColourCyclingTimerRunning);
            Assert.Null(form.SpriteDisplay.DisplayPalette);
        }
    }
}
