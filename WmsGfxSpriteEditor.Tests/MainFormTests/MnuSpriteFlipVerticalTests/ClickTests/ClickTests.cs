using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MnuSpriteFlipVerticalTests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_FlipSpriteVertically_When_Clicked()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.ClickItem("mnuSpriteFlipVertical");

            Assert.Equal(["9ABC", "5678", "1234"], form.ActiveSprite!.GetRows());
        }
    }
}
