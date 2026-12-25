using NSubstitute;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.PasteSpriteTests
{
    public sealed class PasteSpriteTests
    {
        [WinFormsFact]
        public void Should_PasteOntoActiveSprite_When_SpriteIsActive()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.PasteSprite();

            form.ClipboardService!.Received(1).Paste(form.ActiveSprite!);
        }
    }
}
