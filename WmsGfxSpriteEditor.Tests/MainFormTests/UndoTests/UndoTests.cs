using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.UndoTests
{
    public sealed class UndoTests
    {
        [WinFormsFact]
        public void Should_RestoreSprite_When_SpriteWasChanged()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.FlipSpriteHorizontal();

            form.Undo();

            Assert.Equal(TestRom.FirstSpriteRows, form.ActiveSprite!.GetRows());
            Assert.False(form.GetItem("mnuEditUndo").Enabled);
            Assert.True(form.GetItem("mnuEditRedo").Enabled);
        }

        [WinFormsFact]
        public void Should_ThrowInvalidOperationException_When_NothingToUndo()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            Assert.Throws<InvalidOperationException>(form.Undo);
        }

        [WinFormsFact]
        public void Should_UndoOnlyTheLastEdit_When_SpritesWereEditedInTurn()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.FlipSpriteHorizontal();
            form.SelectActiveSpriteByIndex(1);
            form.FlipSpriteHorizontal();
            form.SelectActiveSpriteByIndex(0);
            form.FlipSpriteVertical();

            form.Undo();

            Assert.Equal(0, form.ActiveSpriteInfo!.Index);
            Assert.Equal(["4321", "8765", "CBA9"], form.ActiveSprite!.GetRows());

            form.SelectActiveSpriteByIndex(1);
            Assert.Equal(["1FED", "5432", "9876"], form.ActiveSprite!.GetRows());
        }

        [WinFormsFact]
        public void Should_OnlySwitchToChangedSprite_When_AnotherSpriteIsActive()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.FlipSpriteHorizontal();
            form.SelectActiveSpriteByIndex(1);

            form.Undo();

            Assert.Equal(0, form.ActiveSpriteInfo!.Index);
            Assert.Equal(0, form.SpriteComboBox.SelectedIndex);
            Assert.Equal(["4321", "8765", "CBA9"], form.ActiveSprite!.GetRows());
            Assert.True(form.GetItem("mnuEditUndo").Enabled);
        }

        [WinFormsFact]
        public void Should_RestoreSprite_When_LastUndoSwitchedToIt()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.FlipSpriteHorizontal();
            form.SelectActiveSpriteByIndex(1);
            form.Undo();

            form.Undo();

            Assert.Equal(TestRom.FirstSpriteRows, form.ActiveSprite!.GetRows());
            Assert.False(form.GetItem("mnuEditUndo").Enabled);
        }

        [WinFormsFact]
        public void Should_OnlySwitchToEarlierSprite_When_EditsOfActiveSpriteAreAllUndone()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.FlipSpriteHorizontal();
            form.SelectActiveSpriteByIndex(1);
            form.FlipSpriteHorizontal();
            form.Undo();
            Assert.Equal(TestRom.SecondSpriteRows, form.ActiveSprite!.GetRows());

            form.Undo();

            Assert.Equal(0, form.ActiveSpriteInfo!.Index);
            Assert.Equal(["4321", "8765", "CBA9"], form.ActiveSprite!.GetRows());
        }

        [WinFormsFact]
        public void Should_RestoreSprite_When_UserHasAlreadySwitchedToIt()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.FlipSpriteHorizontal();
            form.SelectActiveSpriteByIndex(1);
            form.FlipSpriteHorizontal();
            form.Undo();
            form.SelectActiveSpriteByIndex(0);

            form.Undo();

            Assert.Equal(TestRom.FirstSpriteRows, form.ActiveSprite!.GetRows());
        }

        [WinFormsFact]
        public void Should_SkipSprite_When_ItWasDrawnOnWithoutChangingIt()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.FlipSpriteHorizontal();
            form.SelectActiveSpriteByIndex(1);
            form.BeginSpriteDrawOp(0, 0, 0xD); // the colour it is already
            form.EndSpriteDrawOp();
            form.SelectActiveSpriteByIndex(0);

            form.Undo();

            Assert.Equal(TestRom.FirstSpriteRows, form.ActiveSprite!.GetRows());
        }
    }
}
