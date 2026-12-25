using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.ContinueSpriteDrawOpTests
{
    public sealed class ContinueSpriteDrawOpTests
    {
        [WinFormsFact]
        public void Should_DrawAnotherPixel_When_DrawingHasBegun()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.BeginSpriteDrawOp(1, 1, 0xF);

            form.ContinueSpriteDrawOp(2, 1, 0xF);

            Assert.Equal(["1234", "5FF8", "9ABC"], form.ActiveSprite!.GetRows());
        }
    }
}
