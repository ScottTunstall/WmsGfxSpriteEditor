using System.ComponentModel;
using System.Reflection;
using NSubstitute;
using WmsGfxSpriteEditor.Controls;
using WmsGfxSpriteEditor.Dialogs;
using WmsGfxSpriteEditor.History;
using WmsGfxSpriteEditor.Palettes;
using WmsGfxSpriteEditor.Roms;
using WmsGfxSpriteEditor.Roms.Robotron2084;
using WmsGfxSpriteEditor.Sprites;
using WmsGfxSpriteEditor.Sprites.Tests.TestHelpers;

namespace WmsGfxSpriteEditor.Tests.TestHelpers
{
    /// <summary>
    /// The main form, with its protected members made public so that tests can call them. It asks for no folders, and
    /// once <see cref="CreateWithRomLoaded"/> has loaded its ROM set it leaves the real clipboard alone.
    /// </summary>
    [DesignerCategory("Code")]
    internal sealed class TestableMainForm : MainForm
    {
        private const BindingFlags NonPublicInstance = BindingFlags.Instance | BindingFlags.NonPublic;

        private RomData? _romDataToLoad;

        public SpriteDisplayControl SpriteDisplay => GetControl<SpriteDisplayControl>("spriteDisplay");

        public MagnificationPanel MagnificationPanel => GetControl<MagnificationPanel>("magnificationPanel");

        public ComboBox SpriteComboBox => GetControl<ComboBox>("cboSprite");

        public ColorPickerDialog? ColourPickerDialog => OwnedForms.OfType<ColorPickerDialog>().SingleOrDefault();

        public bool IsColourCyclingTimerRunning => ColourCyclingTimer.Enabled;

        /// <summary>
        /// The name of the ROM set that <see cref="LoadRomData"/> was last asked for.
        /// </summary>
        public string? RequestedRomSetName { get; private set; }

        /// <summary>
        /// The ROM service that <see cref="LoadRomData"/> was last given.
        /// </summary>
        public IRomService? RequestedRomService { get; private set; }

        public int SaveRomDataCallCount { get; private set; }

        public new IHistory? History => base.History;

        public new ISpriteClipboardService? ClipboardService => base.ClipboardService;

        public new IPaletteClipboardService? PaletteService => base.PaletteService;

        public new IPaletteAnimator? PaletteAnimator => base.PaletteAnimator;

        public new bool IsRomsetLoaded => base.IsRomsetLoaded;

        public new ISprite? ActiveSprite => base.ActiveSprite;

        public new SpriteInfo? ActiveSpriteInfo => base.ActiveSpriteInfo;

        public new Color ActivePaletteColour => base.ActivePaletteColour;

        public new Color[] ActivePalette => base.ActivePalette;

        public new int ActivePaletteIndex
        {
            get => base.ActivePaletteIndex;
            set => base.ActivePaletteIndex = value;
        }

        public new int ZoomLevel
        {
            get => base.ZoomLevel;
            set => base.ZoomLevel = value;
        }

        private System.Windows.Forms.Timer ColourCyclingTimer =>
            (System.Windows.Forms.Timer)typeof(MainForm).GetField("colourCyclingTimer", NonPublicInstance)!.GetValue(this)!;

        /// <summary>
        /// Makes a form with <see cref="TestRom"/> loaded, its first sprite selected, and nothing that can be pasted.
        /// </summary>
        public static TestableMainForm CreateWithRomLoaded()
        {
            return CreateWithRomLoaded(TestRom.CreatePaletteAnimator(TestSprite.Palette));
        }

        public static TestableMainForm CreateWithRomLoaded(IPaletteAnimator? paletteAnimator)
        {
            TestableMainForm form = new();
            form.OnBeginEdit(TestRom.Name, TestRom.CreateRomData(), TestRom.CreateDependencies(paletteAnimator));
            form.SetService(nameof(ClipboardService), Substitute.For<ISpriteClipboardService>());
            form.SetService(nameof(PaletteService), Substitute.For<IPaletteClipboardService>());
            form.OnClipboardChanged();
            return form;
        }

        public void SetPaletteAnimator(IPaletteAnimator? paletteAnimator)
        {
            SetService(nameof(PaletteAnimator), paletteAnimator);
        }

        /// <summary>
        /// Chooses what <see cref="LoadRomData"/> returns. If this isn't called, it acts as if the user cancelled.
        /// </summary>
        public void SetRomDataToLoad(RomData romData)
        {
            _romDataToLoad = romData;
        }

        public ToolStripItem GetItem(string name)
        {
            return GetItems().Single(item => item.Name == name);
        }

        public int CountItems(string name)
        {
            return GetItems().Count(item => item.Name == name);
        }

        /// <summary>
        /// Clicks a menu item or toolbar button. As in the real app, nothing happens if it is disabled.
        /// </summary>
        public void ClickItem(string name)
        {
            GetItem(name).PerformClick();
        }

        /// <summary>
        /// Gets the point in the middle of a pixel of the sprite, as it is shown on screen.
        /// </summary>
        public Point GetPixelCentre(int x, int y)
        {
            int pixelWidth = SpriteDisplay.Width / ActiveSprite!.Width;
            int pixelHeight = SpriteDisplay.Height / ActiveSprite.Height;
            return new Point((x * pixelWidth) + (pixelWidth / 2), (y * pixelHeight) + (pixelHeight / 2));
        }

        /// <summary>
        /// Gets the highest zoom level at which the whole of the active sprite can be seen.
        /// </summary>
        public int GetZoomLevelThatFits()
        {
            const int ScreenPixelsPerZoomLevel = 8;

            Size size = MagnificationPanel.ClientSize;
            return Math.Min(
                size.Width / (ActiveSprite!.Width * ScreenPixelsPerZoomLevel),
                size.Height / (ActiveSprite.Height * ScreenPixelsPerZoomLevel));
        }

        public void TickColourCyclingTimer()
        {
            typeof(System.Windows.Forms.Timer).GetMethod("OnTick", NonPublicInstance)!
                .Invoke(ColourCyclingTimer, BindingFlags.DoNotWrapExceptions, null, [EventArgs.Empty], null);
        }

        public new string CopyActivePaletteColourAsHex()
        {
            return base.CopyActivePaletteColourAsHex();
        }

        public new string CopyActivePaletteColourAsRGB()
        {
            return base.CopyActivePaletteColourAsRGB();
        }

        public new void BrowseForRobotronRom(string label, RobotronRomSetType romSetType)
        {
            base.BrowseForRobotronRom(label, romSetType);
        }

        public new void OnBeginEdit(string romSetName, RomData romData, SpriteEditorDependencies editorDependencies)
        {
            base.OnBeginEdit(romSetName, romData, editorDependencies);
        }

        public new void UpdateRomSpecificMenuItems()
        {
            base.UpdateRomSpecificMenuItems();
        }

        public new void Undo()
        {
            base.Undo();
        }

        public new void Redo()
        {
            base.Redo();
        }

        public new void CopySpriteToClipboard()
        {
            base.CopySpriteToClipboard();
        }

        public new void PasteSprite()
        {
            base.PasteSprite();
        }

        public new void ZoomToFit()
        {
            base.ZoomToFit();
        }

        public new void ToggleColourPickerDialog()
        {
            base.ToggleColourPickerDialog();
        }

        public new void ShowColourPickerDialog()
        {
            base.ShowColourPickerDialog();
        }

        public new void HideColourPickerDialog()
        {
            base.HideColourPickerDialog();
        }

        public new void StartColourCycling()
        {
            base.StartColourCycling();
        }

        public new void StopColourCycling()
        {
            base.StopColourCycling();
        }

        public new void GotoNextSprite()
        {
            base.GotoNextSprite();
        }

        public new void GotoPreviousSprite()
        {
            base.GotoPreviousSprite();
        }

        public new void FlipSpriteHorizontal()
        {
            base.FlipSpriteHorizontal();
        }

        public new void FlipSpriteVertical()
        {
            base.FlipSpriteVertical();
        }

        public new void ShiftSpritePixelsLeft()
        {
            base.ShiftSpritePixelsLeft();
        }

        public new void ShiftSpritePixelsRight()
        {
            base.ShiftSpritePixelsRight();
        }

        public new void ShiftSpritePixelsUp()
        {
            base.ShiftSpritePixelsUp();
        }

        public new void ShiftSpriteDown()
        {
            base.ShiftSpriteDown();
        }

        public new void SelectActiveSpriteByIndex(int index, bool syncControls = true)
        {
            base.SelectActiveSpriteByIndex(index, syncControls);
        }

        public new void BeginSpriteDrawOp(int startX, int startY, int paletteIndex)
        {
            base.BeginSpriteDrawOp(startX, startY, paletteIndex);
        }

        public new void ContinueSpriteDrawOp(int x, int y, int paletteIndex)
        {
            base.ContinueSpriteDrawOp(x, y, paletteIndex);
        }

        public new void EndSpriteDrawOp()
        {
            base.EndSpriteDrawOp();
        }

        public new void SetStateFromHistory(HistoryItem item)
        {
            base.SetStateFromHistory(item);
        }

        public new void OnClipboardChanged()
        {
            base.OnClipboardChanged();
        }

        protected override RomData? LoadRomData(string romSetName, IRomService romService)
        {
            RequestedRomSetName = romSetName;
            RequestedRomService = romService;
            return _romDataToLoad;
        }

        protected override void SaveRomData()
        {
            SaveRomDataCallCount++;
        }

        private static IEnumerable<ToolStripItem> GetItems(ToolStripItemCollection items)
        {
            foreach (ToolStripItem item in items)
            {
                yield return item;

                if (item is ToolStripDropDownItem dropDownItem)
                {
                    foreach (ToolStripItem child in GetItems(dropDownItem.DropDownItems))
                    {
                        yield return child;
                    }
                }
            }
        }

        private IEnumerable<ToolStripItem> GetItems()
        {
            string[] toolStripNames = ["menuStrip", "statusStrip", "toolStripQuickAccess"];
            return toolStripNames.SelectMany(name => GetItems(GetControl<ToolStrip>(name).Items));
        }

        private T GetControl<T>(string name) where T : Control
        {
            return (T)Controls.Find(name, true).Single();
        }

        // The form makes its own services when a ROM set is loaded, so they can only be replaced afterwards
        private void SetService(string propertyName, object? service)
        {
            typeof(MainForm).GetProperty(propertyName, NonPublicInstance)!.SetValue(this, service);
        }
    }
}
