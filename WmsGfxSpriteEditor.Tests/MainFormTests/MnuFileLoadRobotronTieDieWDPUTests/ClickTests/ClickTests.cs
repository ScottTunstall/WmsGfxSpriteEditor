using WmsGfxSpriteEditor.Roms.Robotron2084;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MnuFileLoadRobotronTieDieWDPUTests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_LoadRomSetNamedInMenu_When_Clicked()
        {
            using TestableMainForm form = new();
            form.SetRomDataToLoad(TestRom.CreateBlankRobotronRomData());

            form.ClickItem("mnuFileLoadRobotronTieDieWDPU");

            Assert.True(form.IsRomsetLoaded);
            Assert.Equal(RobotronRomSetNames.TieDieWDPU, form.RequestedRomSetName);
            Assert.Equal(RobotronRomSetNames.TieDieWDPU, form.RequestedRomService!.RomSetName);
        }
    }
}
