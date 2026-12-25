using NSubstitute;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.CopySpriteToClipboardTests
{
    public sealed class CopySpriteToClipboardTests
    {
        [WinFormsFact]
        public void Should_CopyActiveSprite_When_SpriteIsActive()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.CopySpriteToClipboard();

            form.ClipboardService!.Received(1).Copy(form.ActiveSprite!);
        }
    }
}
