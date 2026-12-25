using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.ShiftSpriteDownTests
{
    public sealed class ShiftSpriteDownTests
    {
        [WinFormsFact]
        public void Should_ShiftActiveSpriteAndAllowUndo_When_SpriteIsActive()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.ShiftSpriteDown();

            Assert.Equal(["0000", "1234", "5678"], form.ActiveSprite!.GetRows());
            Assert.True(form.GetItem("mnuEditUndo").Enabled);
        }

        [WinFormsFact]
        public void Should_KeepChange_When_AnotherSpriteIsVisited()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.ShiftSpriteDown();
            form.SelectActiveSpriteByIndex(1);
            form.SelectActiveSpriteByIndex(0);

            Assert.Equal(["0000", "1234", "5678"], form.ActiveSprite!.GetRows());
        }
    }
}
