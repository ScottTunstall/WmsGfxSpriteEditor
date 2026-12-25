using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MnuEditUndoTests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_UndoLastChange_When_Clicked()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.FlipSpriteHorizontal();

            form.ClickItem("mnuEditUndo");

            Assert.Equal(TestRom.FirstSpriteRows, form.ActiveSprite!.GetRows());
        }
    }
}
