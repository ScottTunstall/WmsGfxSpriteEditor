using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.OnBeginEditTests
{
    public sealed class OnBeginEditTests
    {
        [WinFormsFact]
        public void Should_SelectFirstSprite_When_RomSetIsLoaded()
        {
            using TestableMainForm form = new();

            form.OnBeginEdit(TestRom.Name, TestRom.CreateRomData(), TestRom.CreateDependencies(null));

            Assert.Equal(0, form.ActiveSpriteInfo!.Index);
            Assert.Equal(TestRom.FirstSpriteRows, form.ActiveSprite!.GetRows());
            Assert.Same(form.ActiveSprite, form.SpriteDisplay.Sprite);
            Assert.Equal(3, form.SpriteComboBox.Items.Count);
        }

        [WinFormsFact]
        public void Should_ShowRomSetNameAndAllowSaving_When_RomSetIsLoaded()
        {
            using TestableMainForm form = new();
            Assert.False(form.GetItem("mnuFileSave").Enabled);

            form.OnBeginEdit(TestRom.Name, TestRom.CreateRomData(), TestRom.CreateDependencies(null));

            Assert.Equal($"Sprite Editor - {TestRom.Name}", form.Text);
            Assert.True(form.GetItem("mnuFileSave").Enabled);
        }

        [WinFormsFact]
        public void Should_ForgetOldRomSet_When_AnotherRomSetIsLoaded()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.FlipSpriteHorizontal();

            form.OnBeginEdit("Another ROM set", TestRom.CreateRomData(), TestRom.CreateDependencies(null));

            Assert.Equal(TestRom.FirstSpriteRows, form.ActiveSprite!.GetRows());
            Assert.Equal(0, form.History!.Count);
            Assert.False(form.GetItem("mnuEditUndo").Enabled);
        }

        [WinFormsFact]
        public void Should_SelectActiveColourInPalette_When_AnotherRomSetIsLoaded()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();
            form.ShowColourPickerDialog();
            form.ColourPickerDialog!.GetColourPickerPanel().ClickColour(1);

            form.OnBeginEdit("Another ROM set", TestRom.CreateRomData(), TestRom.CreateDependencies(null));

            Assert.Equal(0, form.ActivePaletteIndex);
            Assert.Equal(0, form.ColourPickerDialog!.SelectedPaletteIndex);
            Assert.Same(form.ActivePalette, form.ColourPickerDialog!.Palette);
        }
    }
}
