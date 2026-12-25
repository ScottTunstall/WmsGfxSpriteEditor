using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MnuViewColourCyclingTests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_StartColourCycling_When_TurnedOn()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.ClickItem("mnuViewColourCycling");

            Assert.True(form.IsColourCyclingTimerRunning);
        }

        [WinFormsFact]
        public void Should_StopColourCycling_When_TurnedOff()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ClickItem("mnuViewColourCycling");

            form.ClickItem("mnuViewColourCycling");

            Assert.False(form.IsColourCyclingTimerRunning);
        }
    }
}
