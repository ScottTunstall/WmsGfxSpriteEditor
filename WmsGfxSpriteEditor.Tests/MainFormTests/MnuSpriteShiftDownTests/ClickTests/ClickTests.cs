using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MnuSpriteShiftDownTests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_ShiftSpriteDown_When_Clicked()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.ClickItem("mnuSpriteShiftDown");

            Assert.Equal(["0000", "1234", "5678"], form.ActiveSprite!.GetRows());
        }
    }
}
