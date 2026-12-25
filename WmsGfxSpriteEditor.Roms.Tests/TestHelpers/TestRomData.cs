namespace WmsGfxSpriteEditor.Roms.Tests.TestHelpers
{
    internal static class TestRomData
    {
        /// <summary>
        /// Makes ROM data that uses the array itself, not a copy, so that tests can see what is written to it.
        /// </summary>
        public static RomData Create(params byte[] bytes)
        {
            return new RomData(new MemoryStream(bytes, 0, bytes.Length, writable: true, publiclyVisible: true));
        }
    }
}
