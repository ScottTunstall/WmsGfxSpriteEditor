using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MnuSpriteShiftLeftTests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_ShiftSpriteLeft_When_Clicked()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.ClickItem("mnuSpriteShiftLeft");

            Assert.Equal(["2340", "6780", "ABC0"], form.ActiveSprite!.GetRows());
        }
    }
}
