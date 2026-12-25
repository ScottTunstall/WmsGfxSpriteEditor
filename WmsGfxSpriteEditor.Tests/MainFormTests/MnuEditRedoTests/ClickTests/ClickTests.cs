using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MnuEditRedoTests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_RedoLastChange_When_Clicked()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.FlipSpriteHorizontal();
            form.Undo();

            form.ClickItem("mnuEditRedo");

            Assert.Equal(["4321", "8765", "CBA9"], form.ActiveSprite!.GetRows());
        }
    }
}
