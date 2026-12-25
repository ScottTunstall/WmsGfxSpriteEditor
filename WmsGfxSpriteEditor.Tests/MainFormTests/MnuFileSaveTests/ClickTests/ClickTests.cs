using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MnuFileSaveTests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_SaveRomData_When_Clicked()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.ClickItem("mnuFileSave");

            Assert.Equal(1, form.SaveRomDataCallCount);
        }
    }
}
