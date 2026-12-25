using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MnuSpriteShiftRightTests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_ShiftSpriteRight_When_Clicked()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.ClickItem("mnuSpriteShiftRight");

            Assert.Equal(["0123", "0567", "09AB"], form.ActiveSprite!.GetRows());
        }
    }
}
