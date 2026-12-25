using WmsGfxSpriteEditor.Sprites.Commands;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Sprites.Tests.UndoableSpriteHelperTests.SnapshotPixelDataIfChangedTests
{
    public sealed class SnapshotPixelDataIfChangedTests
    {
        [Fact]
        public void Should_SavePixelData_When_NotSavedYet()
        {
            History.History history = new();

            new UndoableSpriteHelper(history).SnapshotPixelDataIfChanged(TestSprite.Create("1234"));

            Assert.Equal([0x12, 0x34], history.Last(_ => true)!.PixelData);
        }

        [Fact]
        public void Should_AddNothing_When_PixelDataIsAlreadySaved()
        {
            History.History history = new();
            Sprite4Bpp sprite = TestSprite.Create("1234");
            UndoableSpriteHelper helper = new(history);
            helper.SnapshotPixelDataIfChanged(sprite);

            helper.SnapshotPixelDataIfChanged(sprite);

            Assert.Equal(1, history.Count);
        }

        [Fact]
        public void Should_SavePixelDataAgain_When_AnotherSpriteWasSavedSince()
        {
            History.History history = new();
            Sprite4Bpp sprite = TestSprite.CreateWithIndex(0, "1234");
            UndoableSpriteHelper helper = new(history);
            helper.SnapshotPixelDataIfChanged(sprite);
            helper.SnapshotPixelDataIfChanged(TestSprite.CreateWithIndex(1, "5678"));

            helper.SnapshotPixelDataIfChanged(sprite);

            Assert.Equal(3, history.Count);
            Assert.Equal(0, history.Last(_ => true)!.SpriteIndex);
        }
    }
}
