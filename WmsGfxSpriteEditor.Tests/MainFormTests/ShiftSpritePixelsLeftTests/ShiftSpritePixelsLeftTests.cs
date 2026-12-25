using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.ShiftSpritePixelsLeftTests
{
    public sealed class ShiftSpritePixelsLeftTests
    {
        [WinFormsFact]
        public void Should_ShiftActiveSpriteAndAllowUndo_When_SpriteIsActive()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.ShiftSpritePixelsLeft();

            Assert.Equal(["2340", "6780", "ABC0"], form.ActiveSprite!.GetRows());
            Assert.True(form.GetItem("mnuEditUndo").Enabled);
        }

        [WinFormsFact]
        public void Should_KeepChange_When_AnotherSpriteIsVisited()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.ShiftSpritePixelsLeft();
            form.SelectActiveSpriteByIndex(1);
            form.SelectActiveSpriteByIndex(0);

            Assert.Equal(["2340", "6780", "ABC0"], form.ActiveSprite!.GetRows());
        }
    }
}
