using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.EndSpriteDrawOpTests
{
    public sealed class EndSpriteDrawOpTests
    {
        [WinFormsFact]
        public void Should_MakeWholeDrawingOneUndoStep_When_SeveralPixelsWereDrawn()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.BeginSpriteDrawOp(1, 1, 0xF);
            form.ContinueSpriteDrawOp(2, 1, 0xF);

            form.EndSpriteDrawOp();
            Assert.True(form.GetItem("mnuEditUndo").Enabled);

            form.Undo();
            Assert.Equal(TestRom.FirstSpriteRows, form.ActiveSprite!.GetRows());
            Assert.False(form.GetItem("mnuEditUndo").Enabled);
        }
    }
}
