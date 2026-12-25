using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.GotoNextSpriteTests
{
    public sealed class GotoNextSpriteTests
    {
        [WinFormsFact]
        public void Should_SelectNextSprite_When_LaterSpriteExists()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.GotoNextSprite();

            Assert.Equal(1, form.SpriteComboBox.SelectedIndex);
            Assert.Equal(TestRom.SecondSpriteRows, form.ActiveSprite!.GetRows());
        }

        [WinFormsFact]
        public void Should_KeepActiveSprite_When_AtLastSprite()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.SelectActiveSpriteByIndex(2);

            form.GotoNextSprite();

            Assert.Equal(2, form.ActiveSpriteInfo!.Index);
            Assert.False(form.GetItem("mnuSpriteGotoNextSprite").Enabled);
        }
    }
}
