namespace WmsGfxSpriteEditor.Roms.Tests.TestHelpers
{
    /// <summary>
    /// A ROM set of two files of 4 bytes, with a gap of 4 bytes between them.
    /// </summary>
    internal sealed class TwoFileRomService : RomServiceBase
    {
        public const string FirstFileName = "first.rom";
        public const string SecondFileName = "second.rom";

        public override string RomSetName => "Two files";

        protected override RomFileInfo[] RequiredRoms =>
        [
            new RomFileInfo(FirstFileName, 0, 4),
            new RomFileInfo(SecondFileName, 8, 4)
        ];
    }
}
