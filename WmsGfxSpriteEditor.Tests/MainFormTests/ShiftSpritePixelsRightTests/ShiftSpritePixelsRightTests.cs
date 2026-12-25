using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.ShiftSpritePixelsRightTests
{
    public sealed class ShiftSpritePixelsRightTests
    {
        [WinFormsFact]
        public void Should_ShiftActiveSpriteAndAllowUndo_When_SpriteIsActive()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.ShiftSpritePixelsRight();

            Assert.Equal(["0123", "0567", "09AB"], form.ActiveSprite!.GetRows());
            Assert.True(form.GetItem("mnuEditUndo").Enabled);
        }

        [WinFormsFact]
        public void Should_KeepChange_When_AnotherSpriteIsVisited()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.ShiftSpritePixelsRight();
            form.SelectActiveSpriteByIndex(1);
            form.SelectActiveSpriteByIndex(0);

            Assert.Equal(["0123", "0567", "09AB"], form.ActiveSprite!.GetRows());
        }
    }
}
