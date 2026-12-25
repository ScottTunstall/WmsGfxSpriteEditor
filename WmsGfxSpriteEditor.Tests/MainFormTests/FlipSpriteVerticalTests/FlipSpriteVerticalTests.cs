using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.FlipSpriteVerticalTests
{
    public sealed class FlipSpriteVerticalTests
    {
        [WinFormsFact]
        public void Should_FlipActiveSpriteAndAllowUndo_When_SpriteIsActive()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.FlipSpriteVertical();

            Assert.Equal(["9ABC", "5678", "1234"], form.ActiveSprite!.GetRows());
            Assert.True(form.GetItem("mnuEditUndo").Enabled);
        }

        [WinFormsFact]
        public void Should_KeepChange_When_AnotherSpriteIsVisited()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.FlipSpriteVertical();
            form.SelectActiveSpriteByIndex(1);
            form.SelectActiveSpriteByIndex(0);

            Assert.Equal(["9ABC", "5678", "1234"], form.ActiveSprite!.GetRows());
        }
    }
}
