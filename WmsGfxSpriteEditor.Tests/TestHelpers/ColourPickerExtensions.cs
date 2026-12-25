using WmsGfxSpriteEditor.Controls;
using WmsGfxSpriteEditor.Dialogs;

namespace WmsGfxSpriteEditor.Tests.TestHelpers
{
    /// <summary>
    /// Uses the colour picker as if the user had used the mouse on it.
    /// </summary>
    internal static class ColourPickerExtensions
    {
        public static ColorPickerPanel GetColourPickerPanel(this ColorPickerDialog dialog)
        {
            return dialog.Controls.OfType<ColorPickerPanel>().Single();
        }

        /// <summary>
        /// Clicks a colour that is in the top row.
        /// </summary>
        public static void ClickColour(this ColorPickerPanel panel, int paletteIndex)
        {
            int x = panel.ColorBoxMargin + (paletteIndex * (panel.ColorBoxSize + panel.ColorBoxMargin)) + (panel.ColorBoxSize / 2);
            int y = panel.ColorBoxMargin + (panel.ColorBoxSize / 2);
            panel.Controls[0].RaiseMouseClick(MouseButtons.Left, new Point(x, y));
        }

        public static void ClickContextMenuItem(this ColorPickerDialog dialog, string name)
        {
            dialog.GetColourPickerPanel().ColourContextMenuStrip!.Items[name]!.PerformClick();
        }
    }
}
