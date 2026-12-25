using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.CboSpriteTests.SelectedIndexChangedTests
{
    public sealed class SelectedIndexChangedTests
    {
        [WinFormsFact]
        public void Should_SelectSprite_When_SpriteIsPickedInDropdown()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.SpriteComboBox.SelectedIndex = 2;

            Assert.Equal(2, form.ActiveSpriteInfo!.Index);
            Assert.Equal(TestRom.ThirdSpriteRows, form.ActiveSprite!.GetRows());
        }
    }
}
