using NSubstitute;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.OnClipboardChangedTests
{
    public sealed class OnClipboardChangedTests
    {
        [WinFormsTheory]
        [InlineData(true)]
        [InlineData(false)]
        public void Should_SetWhetherPastingIsAllowed_When_ClipboardChanges(bool isCompatible)
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ClipboardService!.HasCompatibleBitmap(form.ActiveSprite!).Returns(isCompatible);

            form.OnClipboardChanged();

            Assert.Equal(isCompatible, form.GetItem("mnuEditPaste").Enabled);
        }

        [WinFormsFact]
        public void Should_NotAllowPasting_When_NoRomSetIsLoaded()
        {
            using TestableMainForm form = new();

            form.OnClipboardChanged();

            Assert.False(form.GetItem("mnuEditPaste").Enabled);
        }
    }
}
