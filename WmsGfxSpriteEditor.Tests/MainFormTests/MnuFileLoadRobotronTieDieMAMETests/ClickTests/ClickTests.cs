using WmsGfxSpriteEditor.Roms.Robotron2084;
using WmsGfxSpriteEditor.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.MainFormTests.MnuFileLoadRobotronTieDieMAMETests.ClickTests
{
    public sealed class ClickTests
    {
        [WinFormsFact]
        public void Should_LoadRomSetNamedInMenu_When_Clicked()
        {
            using TestableMainForm form = new();
            form.SetRomDataToLoad(TestRom.CreateBlankRobotronRomData());

            form.ClickItem("mnuFileLoadRobotronTieDieMAME");

            Assert.True(form.IsRomsetLoaded);
            Assert.Equal(RobotronRomSetNames.TieDieMAME, form.RequestedRomSetName);
            Assert.Equal(RobotronRomSetNames.TieDieMAME, form.RequestedRomService!.RomSetName);
        }
    }
}
