using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests
{
    public sealed class SelectActiveSpriteByIndexTests
    {
        private const int ThirdSpriteIndex = 2;

        [WinFormsFact]
        public void Should_SelectSpriteAndUpdateDropdown_When_ControlsAreSynced()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.SelectActiveSpriteByIndex(ThirdSpriteIndex);

            Assert.Equal(TestRom.ThirdSpriteRows, form.ActiveSprite!.GetRows());
            Assert.Equal(ThirdSpriteIndex, form.SpriteComboBox.SelectedIndex);
        }

        [WinFormsFact]
        public void Should_SelectSpriteAndKeepDropdown_When_ControlsAreNotSynced()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.SelectActiveSpriteByIndex(ThirdSpriteIndex, false);

            Assert.Equal(TestRom.ThirdSpriteRows, form.ActiveSprite!.GetRows());
            Assert.Equal(0, form.SpriteComboBox.SelectedIndex);
        }
    }
}
