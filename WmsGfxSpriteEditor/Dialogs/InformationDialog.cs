namespace WmsGfxSpriteEditor.Dialogs
{
    internal class InformationDialog
    {
        public void ShowDialog(string text, string caption, IWin32Window? owner = null)
        {
            MessageBox.Show(owner, text, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
