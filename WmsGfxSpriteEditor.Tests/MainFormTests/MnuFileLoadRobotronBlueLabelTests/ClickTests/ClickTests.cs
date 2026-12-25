using WmsGfxSpriteEditor.Roms.Robotron2084;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MnuFileLoadRobotronBlueLabelTests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_LoadRomSetNamedInMenu_When_Clicked()
        {
            using TestableMainForm form = new();
            form.SetRomDataToLoad(TestRom.CreateBlankRobotronRomData());

            form.ClickItem("mnuFileLoadRobotronBlueLabel");

            Assert.True(form.IsRomsetLoaded);
            Assert.Equal(RobotronRomSetNames.BlueLabel, form.RequestedRomSetName);
            Assert.Equal(RobotronRomSetNames.BlueLabel, form.RequestedRomService!.RomSetName);
        }
    }
}
