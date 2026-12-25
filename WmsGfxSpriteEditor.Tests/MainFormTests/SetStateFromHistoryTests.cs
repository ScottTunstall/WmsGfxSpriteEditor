using WmsGfxSpriteEditor.History;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests
{
    public sealed class SetStateFromHistoryTests
    {
        private const int SnapshotSpriteIndex = 1;
        private const string SnapshotRow1 = "AAAA";
        private const string SnapshotRow2 = "BBBB";
        private const string SnapshotRow3 = "CCCC";

        [WinFormsFact]
        public void Should_RestoreSprite_When_ItemIsSnapshot()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            byte[] pixelData = TestSprite.GetPixelData(SnapshotRow1, SnapshotRow2, SnapshotRow3);

            form.SetStateFromHistory(HistoryItem.CreateSpritePixelDataChangedHistoryItem(pixelData, 0, SnapshotSpriteIndex));

            Assert.Equal(SnapshotSpriteIndex, form.ActiveSpriteInfo!.Index);
            Assert.Equal([SnapshotRow1, SnapshotRow2, SnapshotRow3], form.ActiveSprite!.GetRows());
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
