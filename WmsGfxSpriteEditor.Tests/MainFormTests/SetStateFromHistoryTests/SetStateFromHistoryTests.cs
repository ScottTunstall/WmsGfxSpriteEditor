using WmsGfxSpriteEditor.History;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.SetStateFromHistoryTests
{
    public sealed class SetStateFromHistoryTests
    {
        [WinFormsFact]
        public void Should_RestoreSprite_When_ItemIsSnapshot()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            byte[] pixelData = TestSprite.GetPixelData("AAAA", "BBBB", "CCCC");

            form.SetStateFromHistory(HistoryItem.CreateSpritePixelDataChangedHistoryItem(pixelData, 0, 1));

            Assert.Equal(1, form.ActiveSpriteInfo!.Index);
            Assert.Equal(["AAAA", "BBBB", "CCCC"], form.ActiveSprite!.GetRows());
        }

        [WinFormsFact]
        public void Should_DoNothing_When_ItemIsNotSnapshot()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.SetStateFromHistory(new HistoryItem { OperationType = OperationType.None, SpriteIndex = 1 });

            Assert.Equal(0, form.ActiveSpriteInfo!.Index);
            Assert.Equal(TestRom.FirstSpriteRows, form.ActiveSprite!.GetRows());
        }
    }
}
