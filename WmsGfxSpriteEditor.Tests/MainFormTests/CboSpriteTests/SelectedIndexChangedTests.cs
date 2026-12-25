using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.CboSpriteTests
{
    public sealed class SelectedIndexChangedTests
    {
        private const int ThirdSpriteIndex = 2;

        [WinFormsFact]
        public void Should_SelectSprite_When_SpriteIsPickedInDropdown()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.SpriteComboBox.SelectedIndex = ThirdSpriteIndex;

            Assert.Equal(ThirdSpriteIndex, form.ActiveSpriteInfo!.Index);
            Assert.Equal(TestRom.ThirdSpriteRows, form.ActiveSprite!.GetRows());
        }
    }
}
