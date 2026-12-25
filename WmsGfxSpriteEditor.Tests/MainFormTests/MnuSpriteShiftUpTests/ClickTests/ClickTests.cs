using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MnuSpriteShiftUpTests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_ShiftSpriteUp_When_Clicked()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.ClickItem("mnuSpriteShiftUp");

            Assert.Equal(["5678", "9ABC", "0000"], form.ActiveSprite!.GetRows());
        }
    }
}
