using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.SelectActiveSpriteByIndexTests
{
    public sealed class SelectActiveSpriteByIndexTests
    {
        [WinFormsFact]
        public void Should_SelectSpriteAndUpdateDropdown_When_ControlsAreSynced()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.SelectActiveSpriteByIndex(2);

            Assert.Equal(TestRom.ThirdSpriteRows, form.ActiveSprite!.GetRows());
            Assert.Equal(2, form.SpriteComboBox.SelectedIndex);
        }

        [WinFormsFact]
        public void Should_SelectSpriteAndKeepDropdown_When_ControlsAreNotSynced()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.SelectActiveSpriteByIndex(2, false);

            Assert.Equal(TestRom.ThirdSpriteRows, form.ActiveSprite!.GetRows());
            Assert.Equal(0, form.SpriteComboBox.SelectedIndex);
        }
    }
}
