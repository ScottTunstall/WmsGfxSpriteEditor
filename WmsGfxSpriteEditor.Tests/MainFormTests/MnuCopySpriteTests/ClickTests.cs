using NSubstitute;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MnuCopySpriteTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_CopyActiveSprite_When_Clicked()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.ClickItem("mnuCopySprite");

            form.ClipboardService!.Received(1).Copy(form.ActiveSprite!);
        }
    }
}
