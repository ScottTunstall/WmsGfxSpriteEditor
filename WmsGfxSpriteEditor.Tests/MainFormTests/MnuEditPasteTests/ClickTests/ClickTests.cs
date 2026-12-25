using NSubstitute;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MnuEditPasteTests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_PasteOntoActiveSprite_When_Clicked()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ClipboardService!.HasCompatibleBitmap(form.ActiveSprite!).Returns(true);
            form.OnClipboardChanged();

            form.ClickItem("mnuEditPaste");

            form.ClipboardService!.Received(1).Paste(form.ActiveSprite!);
        }
    }
}
