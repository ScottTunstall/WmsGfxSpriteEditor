using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MnuSpriteGoToPreviousSpriteTests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_SelectPreviousSprite_When_Clicked()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.SelectActiveSpriteByIndex(2);

            form.ClickItem("mnuSpriteGoToPreviousSprite");

            Assert.Equal(1, form.ActiveSpriteInfo!.Index);
        }
    }
}
