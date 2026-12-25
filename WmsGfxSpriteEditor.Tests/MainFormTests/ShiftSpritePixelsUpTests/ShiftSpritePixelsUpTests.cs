using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.ShiftSpritePixelsUpTests
{
    public sealed class ShiftSpritePixelsUpTests
    {
        [WinFormsFact]
        public void Should_ShiftActiveSpriteAndAllowUndo_When_SpriteIsActive()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.ShiftSpritePixelsUp();

            Assert.Equal(["5678", "9ABC", "0000"], form.ActiveSprite!.GetRows());
            Assert.True(form.GetItem("mnuEditUndo").Enabled);
        }

        [WinFormsFact]
        public void Should_KeepChange_When_AnotherSpriteIsVisited()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.ShiftSpritePixelsUp();
            form.SelectActiveSpriteByIndex(1);
            form.SelectActiveSpriteByIndex(0);

            Assert.Equal(["5678", "9ABC", "0000"], form.ActiveSprite!.GetRows());
        }
    }
}
