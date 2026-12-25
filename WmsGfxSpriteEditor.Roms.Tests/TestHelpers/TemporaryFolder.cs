namespace WmsGfxSpriteEditor.Roms.Tests.TestHelpers
{
    /// <summary>
    /// An empty folder that is deleted, with everything in it, at the end of the test.
    /// </summary>
    internal sealed class TemporaryFolder : IDisposable
    {
        public string FolderPath { get; } = Directory.CreateTempSubdirectory("WmsGfxSpriteEditor").FullName;

        public void WriteFile(string fileName, byte[] bytes)
        {
            File.WriteAllBytes(Path.Combine(FolderPath, fileName), bytes);
        }

        public byte[] ReadFile(string fileName)
        {
            return File.ReadAllBytes(Path.Combine(FolderPath, fileName));
        }

        public void Dispose()
        {
            Directory.Delete(FolderPath, true);
        }
    }
}
