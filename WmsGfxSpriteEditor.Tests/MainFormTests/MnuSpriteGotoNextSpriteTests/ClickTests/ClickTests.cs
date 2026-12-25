using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MnuSpriteGotoNextSpriteTests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_SelectNextSprite_When_Clicked()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.ClickItem("mnuSpriteGotoNextSprite");

            Assert.Equal(1, form.ActiveSpriteInfo!.Index);
        }
    }
}
