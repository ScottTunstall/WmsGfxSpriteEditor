using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MnuSpriteFlipHorizontalTests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_FlipSpriteHorizontally_When_Clicked()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.ClickItem("mnuSpriteFlipHorizontal");

            Assert.Equal(["4321", "8765", "CBA9"], form.ActiveSprite!.GetRows());
        }
    }
}
