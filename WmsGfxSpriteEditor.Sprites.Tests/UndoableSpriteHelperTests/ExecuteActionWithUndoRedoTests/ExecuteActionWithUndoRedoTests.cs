using WmsGfxSpriteEditor.Sprites.Commands;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Sprites.Tests.UndoableSpriteHelperTests.ExecuteActionWithUndoRedoTests
{
    public sealed class ExecuteActionWithUndoRedoTests
    {
        [Fact]
        public void Should_SaveSpriteBeforeAndAfter_When_ActionChangesSprite()
        {
            History.History history = new();
            Sprite4Bpp sprite = TestSprite.Create("1234");

            new UndoableSpriteHelper(history).ExecuteActionWithUndoRedo(sprite, sprite.XFlip);

            Assert.Equal(2, history.Count);
            Assert.Equal([0x12, 0x34], history.Back().PixelData);
            Assert.Equal([0x43, 0x21], history.Forward().PixelData);
        }

        [Fact]
        public void Should_SaveSpriteOnlyOnce_When_ActionChangesNothing()
        {
            History.History history = new();
            Sprite4Bpp sprite = TestSprite.Create("1221");

            new UndoableSpriteHelper(history).ExecuteActionWithUndoRedo(sprite, sprite.ClearPixelDataDirtyFlag);

            Assert.Equal(1, history.Count);
        }
    }
}
