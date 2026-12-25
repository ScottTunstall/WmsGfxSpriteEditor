using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.GotoPreviousSpriteTests
{
    public sealed class GotoPreviousSpriteTests
    {
        [WinFormsFact]
        public void Should_SelectPreviousSprite_When_EarlierSpriteExists()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.SelectActiveSpriteByIndex(2);

            form.GotoPreviousSprite();

            Assert.Equal(1, form.SpriteComboBox.SelectedIndex);
            Assert.Equal(TestRom.SecondSpriteRows, form.ActiveSprite!.GetRows());
        }

        [WinFormsFact]
        public void Should_KeepActiveSprite_When_AtFirstSprite()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.GotoPreviousSprite();

            Assert.Equal(0, form.ActiveSpriteInfo!.Index);
            Assert.False(form.GetItem("mnuSpriteGoToPreviousSprite").Enabled);
        }
    }
}
