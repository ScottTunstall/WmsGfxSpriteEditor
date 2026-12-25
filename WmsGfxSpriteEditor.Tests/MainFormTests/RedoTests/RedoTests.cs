using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.RedoTests
{
    public sealed class RedoTests
    {
        [WinFormsFact]
        public void Should_MakeChangeAgain_When_ChangeWasUndone()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.FlipSpriteHorizontal();
            form.Undo();

            form.Redo();

            Assert.Equal(["4321", "8765", "CBA9"], form.ActiveSprite!.GetRows());
            Assert.True(form.GetItem("mnuEditUndo").Enabled);
            Assert.False(form.GetItem("mnuEditRedo").Enabled);
        }

        [WinFormsFact]
        public void Should_ThrowInvalidOperationException_When_NothingToRedo()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            Assert.Throws<InvalidOperationException>(form.Redo);
        }

        [WinFormsFact]
        public void Should_RedoTheLastEdit_When_SpritesWereEditedInTurn()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.FlipSpriteHorizontal();
            form.SelectActiveSpriteByIndex(1);
            form.FlipSpriteHorizontal();
            form.SelectActiveSpriteByIndex(0);
            form.FlipSpriteVertical();
            form.Undo();
            Assert.Equal(["4321", "8765", "CBA9"], form.ActiveSprite!.GetRows());

            form.Redo();

            Assert.Equal(0, form.ActiveSpriteInfo!.Index);
            Assert.Equal(["CBA9", "8765", "4321"], form.ActiveSprite!.GetRows());
        }

        [WinFormsFact]
        public void Should_OnlySwitchToChangedSprite_When_AnotherSpriteIsActive()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.FlipSpriteHorizontal();
            form.Undo();
            form.SelectActiveSpriteByIndex(1);

            form.Redo();

            Assert.Equal(0, form.ActiveSpriteInfo!.Index);
            Assert.Equal(TestRom.FirstSpriteRows, form.ActiveSprite!.GetRows());
            Assert.True(form.GetItem("mnuEditRedo").Enabled);
        }

        [WinFormsFact]
        public void Should_MakeChangeAgain_When_LastRedoSwitchedToSprite()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.FlipSpriteHorizontal();
            form.Undo();
            form.SelectActiveSpriteByIndex(1);
            form.Redo();

            form.Redo();

            Assert.Equal(["4321", "8765", "CBA9"], form.ActiveSprite!.GetRows());
            Assert.False(form.GetItem("mnuEditRedo").Enabled);
        }

        [WinFormsFact]
        public void Should_OnlySwitchToLaterSprite_When_EditsOfActiveSpriteAreAllRedone()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.FlipSpriteHorizontal();
            form.SelectActiveSpriteByIndex(1);
            form.FlipSpriteHorizontal();
            form.Undo();
            form.Undo();
            form.Undo();
            form.Redo();
            Assert.Equal(["4321", "8765", "CBA9"], form.ActiveSprite!.GetRows());

            form.Redo();
            Assert.Equal(1, form.ActiveSpriteInfo!.Index);
            Assert.Equal(TestRom.SecondSpriteRows, form.ActiveSprite!.GetRows());
        }
    }
}
