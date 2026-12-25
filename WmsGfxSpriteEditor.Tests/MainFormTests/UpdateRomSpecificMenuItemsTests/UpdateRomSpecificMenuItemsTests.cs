using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.UpdateRomSpecificMenuItemsTests
{
    public sealed class UpdateRomSpecificMenuItemsTests
    {
        private const string ColourCyclingItemName = "mnuViewColourCycling";

        [WinFormsFact]
        public void Should_AddColourCycling_When_RomSetHasColourCycling()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded(null);
            Assert.Equal(0, form.CountItems(ColourCyclingItemName));
            form.SetPaletteAnimator(TestRom.CreatePaletteAnimator(TestSprite.Palette));

            form.UpdateRomSpecificMenuItems();

            Assert.Equal(1, form.CountItems(ColourCyclingItemName));
        }

        [WinFormsFact]
        public void Should_NotAddColourCyclingAgain_When_AlreadyInMenu()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.UpdateRomSpecificMenuItems();

            Assert.Equal(1, form.CountItems(ColourCyclingItemName));
        }

        [WinFormsFact]
        public void Should_StopAndRemoveColourCycling_When_RomSetHasNoColourCycling()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.StartColourCycling();
            form.SetPaletteAnimator(null);

            form.UpdateRomSpecificMenuItems();

            Assert.Equal(0, form.CountItems(ColourCyclingItemName));
            Assert.False(form.IsColourCyclingTimerRunning);
        }
    }
}
