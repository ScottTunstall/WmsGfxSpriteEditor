using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.SpriteDisplayTests.MouseUpTests
{
    public sealed class MouseUpTests
    {
        [WinFormsFact]
        public void Should_FinishDrawing_When_ButtonIsReleasedOutsideSprite()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ActivePaletteIndex = 0xF;
            form.SpriteDisplay.RaiseMouseDown(MouseButtons.Left, form.GetPixelCentre(2, 1));
            Assert.False(form.GetItem("mnuEditUndo").Enabled);

            form.SpriteDisplay.RaiseMouseUp(MouseButtons.Left, new Point(-10, -10));

            Assert.True(form.GetItem("mnuEditUndo").Enabled);
        }
    }
}
