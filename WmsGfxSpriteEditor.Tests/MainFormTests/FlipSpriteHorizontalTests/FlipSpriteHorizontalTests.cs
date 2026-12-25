using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.FlipSpriteHorizontalTests
{
    public sealed class FlipSpriteHorizontalTests
    {
        [WinFormsFact]
        public void Should_FlipActiveSpriteAndAllowUndo_When_SpriteIsActive()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.FlipSpriteHorizontal();

            Assert.Equal(["4321", "8765", "CBA9"], form.ActiveSprite!.GetRows());
            Assert.True(form.GetItem("mnuEditUndo").Enabled);
        }

        [WinFormsFact]
        public void Should_KeepChange_When_AnotherSpriteIsVisited()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.FlipSpriteHorizontal();
            form.SelectActiveSpriteByIndex(1);
            form.SelectActiveSpriteByIndex(0);

            Assert.Equal(["4321", "8765", "CBA9"], form.ActiveSprite!.GetRows());
        }
    }
}
