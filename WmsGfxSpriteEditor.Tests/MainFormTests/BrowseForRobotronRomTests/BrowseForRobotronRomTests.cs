using WmsGfxSpriteEditor.Roms.Robotron2084;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.BrowseForRobotronRomTests
{
    public sealed class BrowseForRobotronRomTests
    {
        [WinFormsFact]
        public void Should_StartEditing_When_RomSetIsChosen()
        {
            using TestableMainForm form = new();
            form.SetRomDataToLoad(TestRom.CreateBlankRobotronRomData());

            form.BrowseForRobotronRom("My label", RobotronRomSetType.BlueLabel);

            Assert.True(form.IsRomsetLoaded);
            Assert.Equal("My label", form.RequestedRomSetName);
            Assert.Equal(RobotronRomSetNames.BlueLabel, form.RequestedRomService!.RomSetName);
        }

        [WinFormsFact]
        public void Should_LoadNothing_When_UserCancels()
        {
            using TestableMainForm form = new();

            form.BrowseForRobotronRom("My label", RobotronRomSetType.BlueLabel);

            Assert.False(form.IsRomsetLoaded);
        }

        [WinFormsFact]
        public void Should_KeepOldRomSet_When_UserCancelsWithRomSetLoaded()
        {
            using TestableMainForm form = TestableMainForm.CreateWithRomLoaded();

            form.BrowseForRobotronRom("My label", RobotronRomSetType.BlueLabel);

            Assert.True(form.IsRomsetLoaded);
            Assert.Equal($"Sprite Editor - {TestRom.Name}", form.Text);
        }
    }
}
