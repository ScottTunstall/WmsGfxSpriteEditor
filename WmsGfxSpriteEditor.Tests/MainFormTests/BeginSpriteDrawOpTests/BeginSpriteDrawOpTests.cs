using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.BeginSpriteDrawOpTests
{
    public sealed class BeginSpriteDrawOpTests
    {
        [WinFormsFact]
        public void Should_DrawOnActiveSprite_When_RomSetIsLoaded()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.BeginSpriteDrawOp(1, 1, 0xF);

            Assert.Equal(["1234", "5F78", "9ABC"], form.ActiveSprite!.GetRows());
        }
    }
}
