using System.Diagnostics;
using System.Runtime.InteropServices;
using WmsGfxSpriteEditor.Cursors;
using WmsGfxSpriteEditor.Dialogs;
using WmsGfxSpriteEditor.Extensions;
using WmsGfxSpriteEditor.History;
using WmsGfxSpriteEditor.Palette;
using WmsGfxSpriteEditor.Palettes;
using WmsGfxSpriteEditor.Roms;
using WmsGfxSpriteEditor.Roms.Commands;
using WmsGfxSpriteEditor.Roms.Robotron2084;
using WmsGfxSpriteEditor.Sprites;
using WmsGfxSpriteEditor.Sprites.Commands;

namespace WmsGfxSpriteEditor
{
    public partial class MainForm : Form
    {
#pragma warning disable SYSLIB1054

        // Windows API constants
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool AddClipboardFormatListener(IntPtr hwnd);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RemoveClipboardFormatListener(IntPtr hwnd);

#pragma warning restore SYSLIB1054

        // Consts
        private const int MinZoomLevel = 1;

        private const int MaxZoomLevel = 32;
        private const int DefaultZoomLevel = 3;

        // Measures the time between colour cycling timer ticks, as the timer itself isn't accurate enough
        private readonly Stopwatch _colourCyclingStopwatch = new();

        // Only in the View menu while a ROM set that has colour cycling is loaded. See UpdateRomSpecificMenuItems.
        private readonly ToolStripMenuItem _mnuViewColourCycling;

        private Color _gridColor = Color.Gray;

        private bool _suppressControlChangeEvents;
        private Color[] _palette = default!;
        private IReadOnlyList<SpriteInfo> _availableSprites = [];
        private SpriteInfo? _activeSpriteInfo;
        private ISprite? _activeSprite;
        private int _zoomLevel = DefaultZoomLevel;
        private int _activePaletteIndex = -1;
        private string _romSetName = string.Empty;

        // Dialogs
        private ColorPickerDialog? _colorPickerDialog;

        public MainForm()
        {
            InitializeComponent();

            _suppressControlChangeEvents = true;

            _mnuViewColourCycling = new ToolStripMenuItem("&Colour Cycling", null, mnuViewColourCycling_Click, Keys.F9)
            {
                Name = "mnuViewColourCycling",
                CheckOnClick = true
            };
            components!.Add(_mnuViewColourCycling);

            Text = $"{Constants.AppTitle} - {Constants.NoRomsetLoaded}";

            spriteDisplay.Cursor = CrosshairCursor.CreateCrosshair(Color.White, Color.Black, 12);

            toolStripZoomTrackBar.Minimum = MinZoomLevel;
            toolStripZoomTrackBar.Maximum = MaxZoomLevel;
            toolStripZoomTrackBar.Value = ZoomLevel;

            _ = AddClipboardFormatListener(Handle);

            _suppressControlChangeEvents = false;
        }

        // Service dependencies (I may inject these in future. No need just now.)
        protected IHistory? History { get; private set; }

        protected IRomService? RomService { get; private set; }

        protected ISpriteGridRenderer? SpriteRenderer { get; private set; }

        protected ISpriteFactory? SpriteFactory { get; private set; }

        protected ISpriteService? SpriteService { get; private set; }

        protected ISpriteClipboardService? ClipboardService { get; private set; }

        protected IPaletteClipboardService? PaletteService { get; private set; }

        protected IPaletteAnimator? PaletteAnimator { get; private set; }

        // This code will need to be refactored. The individual sections defined by regions will need to be extracted to separate classes.
        // For now - disable the warning about ordering of elements

        // User selections
        protected bool IsRomsetLoaded { get; private set; }

        protected string RomSetName
        {
            get => _romSetName;
            private set
            {
                _romSetName = value;
                OnRomSetNameChanged();
            }
        }

        protected RomData? RomData { get; private set; }

        // Palette
        protected Color[] ActivePalette
        {
            get => _palette;
            private set
            {
                if (value.Length < 2)
                {
                    throw new ArgumentException($"{nameof(ActivePalette)} must have at least 2 colours.", nameof(value));
                }

                _palette = value;
                OnActivePaletteChanged();
            }
        }

        protected int ActivePaletteIndex
        {
            get => _activePaletteIndex;
            set
            {
                if (ActivePalette.Length == 0)
                {
                    throw new InvalidOperationException($"{nameof(ActivePalette)} must be initialised before {nameof(ActivePaletteIndex)} can be set.");
                }

                if (value < 0 || value >= ActivePalette.Length)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), $"Active palette index must be between 0 and {ActivePalette.Length - 1}.");
                }

                if (value != _activePaletteIndex)
                {
                    _activePaletteIndex = value;
                    OnActivePaletteIndexChanged();
                }
            }
        }

        protected Color ActivePaletteColour { get; private set; } = Color.Black;

        /// <summary>
        /// The list of sprites that can be selected from the sprite dropdown.
        /// </summary>
        protected IReadOnlyList<SpriteInfo> AvailableSprites
        {
            get => _availableSprites;
            set
            {
                if (value.Count == 0)
                {
                    throw new ArgumentException($"{nameof(value)} must not be an empty collection.");
                }

                _availableSprites = value;
                OnAvailableSpritesChanged();
            }
        }

        /// <summary>
        /// Metadata for the currently selected sprite
        /// </summary>
        protected SpriteInfo? ActiveSpriteInfo
        {
            get => _activeSpriteInfo;
            set
            {
                if (value != _activeSpriteInfo)
                {
                    _activeSpriteInfo = value;
                    OnActiveSpriteInfoChanged();
                }
            }
        }

        /// <summary>
        /// Manifestation of the currently selected sprite, constructed from ROM data.
        /// </summary>
        protected ISprite? ActiveSprite
        {
            get => _activeSprite;
            private set
            {
                if (value != _activeSprite)
                {
                    _activeSprite = value;
                    _activeSprite?.ClearPixelDataDirtyFlag();
                    OnActiveSpriteChanged();
                }
            }
        }

        protected int ZoomLevel
        {
            get => _zoomLevel;
            set
            {
                if (value is < MinZoomLevel or > MaxZoomLevel)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), $"Zoom level must be between {MinZoomLevel} and {MaxZoomLevel}.");
                }

                if (value != _zoomLevel)
                {
                    _zoomLevel = value;
                    OnZoomLevelChanged();
                }
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WindowsMessages.WM_CLIPBOARDUPDATE)
            {
                OnClipboardChanged();
            }

            base.WndProc(ref m);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!IsRomsetLoaded)
            {
                base.OnFormClosing(e);
                return;
            }

            DialogResult result = MessageBox.Show(
                    "Are you sure you want to close the application? Any unsaved work will be lost.",
                    "Confirm Exit",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning
                );

            if (result != DialogResult.Yes)
            {
                e.Cancel = true; // Cancel the close operation
            }

            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _ = RemoveClipboardFormatListener(Handle);
            base.OnFormClosed(e);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            spriteDisplay.Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (disposing && (components != null))
                {
                    components.Dispose();
                }

                if (_colorPickerDialog?.IsDisposed == false)
                {
                    _colorPickerDialog.Dispose();
                }
                _colorPickerDialog = null;

                if (RomData != null)
                {
                    RomData.Dispose();
                    RomData = null;
                }
            }
            base.Dispose(disposing);
        }

#pragma warning disable IDE1006 // Element should begin with upper-case letter

        #region FILE MENU EVENT HANDLERS

        private void mnuFileLoadRobotronBlueLabel_Click(object sender, EventArgs e)
        {
            BrowseForRobotronRom(RobotronRomSetNames.BlueLabel, RobotronRomSetType.BlueLabel);
        }

        private void mnuFileLoadRobotronTieDieWDPU_Click(object sender, EventArgs e)
        {
            BrowseForRobotronRom(RobotronRomSetNames.TieDieWDPU, RobotronRomSetType.TieDieWDPU);
        }

        private void mnuFileLoadRobotronTieDieMAME_Click(object sender, EventArgs e)
        {
            BrowseForRobotronRom(RobotronRomSetNames.TieDieMAME, RobotronRomSetType.TieDieMAME);
        }

        private void mnuFileSave_Click(object sender, EventArgs e)
        {
            SaveRomData();
        }

        #endregion FILE MENU EVENT HANDLERS

        #region EDIT MENU EVENT HANDLERS

        private void mnuEditUndo_Click(object sender, EventArgs e)
        {
            Undo();
        }

        private void mnuEditRedo_Click(object sender, EventArgs e)
        {
            Redo();
        }

        private void mnuEditCopy_Click(object sender, EventArgs e)
        {
            CopySpriteToClipboard();
        }

        private void mnuEditPaste_Click(object sender, EventArgs e)
        {
            PasteSprite();
        }

        #endregion EDIT MENU EVENT HANDLERS

        #region VIEW MENU EVENT HANDLERS

        private void mnuViewZoomIn_Click(object sender, EventArgs e)
        {
            if (ZoomLevel < MaxZoomLevel)
            {
                ZoomLevel++;
            }
        }

        private void mnuViewZoomOut_Click(object sender, EventArgs e)
        {
            if (ZoomLevel > MinZoomLevel)
            {
                ZoomLevel--;
            }
        }

        // Handler for Zoom to Window
        private void mnuViewZoomToWindow_Click(object sender, EventArgs e)
        {
            ZoomToFit();
        }

        private void mnuViewPalette_Click(object sender, EventArgs e)
        {
            ShowColourPickerDialog();
        }

        private void mnuViewAutoZoomToWindow_Click(object sender, EventArgs e)
        {
            if (mnuViewAutoZoomToWindow.Checked)
            {
                ZoomToFit();
            }
        }

        private void mnuViewColourCycling_Click(object? sender, EventArgs e)
        {
            if (_mnuViewColourCycling.Checked)
            {
                StartColourCycling();
            }
            else
            {
                StopColourCycling();
            }
        }

        private void colourCyclingTimer_Tick(object? sender, EventArgs e)
        {
            AdvanceColourCycling();
        }

        #endregion VIEW MENU EVENT HANDLERS

        #region SPRITE MENU EVENT HANDLERS

        private void mnuSpriteGotoNextSprite_Click(object sender, EventArgs e)
        {
            GotoNextSprite();
        }

        private void mnuSpriteGoToPreviousSprite_Click(object sender, EventArgs e)
        {
            GotoPreviousSprite();
        }

        private void mnuSpriteFlipHorizontal_Click(object sender, EventArgs e)
        {
            FlipSpriteHorizontal();
        }

        private void mnuSpriteFlipVertical_Click(object sender, EventArgs e)
        {
            FlipSpriteVertical();
        }

        private void mnuSpriteShiftLeft_Click(object sender, EventArgs e)
        {
            ShiftSpritePixelsLeft();
        }

        private void mnuSpriteShiftRight_Click(object sender, EventArgs e)
        {
            ShiftSpritePixelsRight();
        }

        private void mnuSpriteShiftUp_Click(object sender, EventArgs e)
        {
            ShiftSpritePixelsUp();
        }

        private void mnuSpriteShiftDown_Click(object sender, EventArgs e)
        {
            ShiftSpriteDown();
        }

        #endregion SPRITE MENU EVENT HANDLERS

        #region PALETTE MENU EVENT HANDLERS

        // Handler for Copy Selected Colour as Hex
        private void mnuCopySelectedColourHex_Click(object sender, EventArgs e)
        {
            string hex = CopyActivePaletteColourAsHex();
            new InformationDialog().ShowDialog(
                $"Copied selected colour {hex} to clipboard as hex.",
                "Colour Copied",
                this
            );
        }

        // Handler for Copy Selected Colour as RGB
        private void mnuCopySelectedColourRgb_Click(object sender, EventArgs e)
        {
            string rgb = CopyActivePaletteColourAsRGB();
            new InformationDialog().ShowDialog(
                $"Copied selected colour {rgb} to clipboard as RGB.",
                "Colour Copied",
                this
            );
        }

        #endregion PALETTE MENU EVENT HANDLERS

        #region HELP MENU EVENT HANDLERS

        private void mnuHelpViewHelp_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = Constants.HelpUrl,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to open help URL.\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuHelpAbout_Click(object sender, EventArgs e)
        {
            ShowAboutDialog();
        }

        #endregion HELP MENU EVENT HANDLERS

        #region SPRITE COMBO BOX EVENT HANDLERS

        private void cboSprite_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressControlChangeEvents)
            {
                return;
            }

            SelectActiveSpriteByIndex(cboSprite.SelectedIndex, false);
        }

        #endregion SPRITE COMBO BOX EVENT HANDLERS

        #region TOOLSTRIP EVENT HANDLERS

        private void btnShowPalette_Click(object sender, EventArgs e)
        {
            ToggleColourPickerDialog();
        }

        #endregion TOOLSTRIP EVENT HANDLERS

        #region MAGNIFICATION PANEL EVENT HANDLERS

        private void MagnificationPanel_MouseWheel(object? sender, MouseEventArgs e)
        {
            if (ActiveSprite == null)
            {
                return;
            }

            if ((ModifierKeys & Keys.Control) != Keys.Control)
            {
                return;
            }

            if (e.Delta > 0)
            {
                if (ZoomLevel < MaxZoomLevel)
                {
                    ZoomLevel++;
                }
            }
            else if (e.Delta < 0)
            {
                if (ZoomLevel > MinZoomLevel)
                {
                    ZoomLevel--;
                }
            }
        }

        #endregion MAGNIFICATION PANEL EVENT HANDLERS

        #region SPRITE EDITOR EVENT HANDLERS

        private void spriteDisplay_GridCellMouseDown(object sender, SpriteGridMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }

            BeginSpriteDrawOp(e.GridCell.X, e.GridCell.Y, ActivePaletteIndex);
            UpdateStatusBarGridCoordinates(e.GridCell.X, e.GridCell.Y);
        }

        private void spriteDisplay_GridCellMouseMove(object sender, SpriteGridMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ContinueSpriteDrawOp(e.GridCell.X, e.GridCell.Y, ActivePaletteIndex);
            }

            UpdateStatusBarGridCoordinates(e.GridCell.X, e.GridCell.Y);
        }

        private void spriteDisplay_GridCellMouseUp(object sender, SpriteGridMouseEventArgs e)
        {
            UpdateStatusBarGridCoordinates(e.GridCell.X, e.GridCell.Y);
        }

        // GridCellMouseUp isn't raised outside the sprite, but releasing the button there must still finish the drawing
        private void spriteDisplay_MouseUp(object? sender, MouseEventArgs e)
        {
            EndSpriteDrawOp();
        }

        #endregion SPRITE EDITOR EVENT HANDLERS

        #region STATUS BAR EVENT HANDLERS

        private void toolStripTrackBar_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressControlChangeEvents)
            {
                return;
            }

            ZoomLevel = toolStripZoomTrackBar.Value;
        }

        #endregion STATUS BAR EVENT HANDLERS

        #region FILE MENU INVOKED FUNCS

        protected void BrowseForRobotronRom(string label, RobotronRomSetType romSetType)
        {
            SpriteEditorDependencies dependencies = SpriteEditorDependenciesFactory.CreateForRobotron(romSetType);

            RomData? romData = LoadRomData(label, dependencies.RomService);
            if (romData == null)
            {
                return;
            }

            OnBeginEdit(label, romData, dependencies);
        }

        protected virtual RomData? LoadRomData(string romSetName, IRomService romService)
        {
            string? directory = new LoadRomDialog().BrowseForFolder(romSetName);
            if (directory == null)
            {
                return null;
            }

            RomFileAuditInfo auditInfo = romService.Audit(directory);

            if (auditInfo.MissingRomFiles.Length > 0)
            {
                new MissingFilesDialog().ShowDialog(romSetName, auditInfo.MissingRomFiles, this);
                return null;
            }

            RomData romData = romService.LoadRomData(directory);

            new InformationDialog().ShowDialog($"Loaded {romSetName} ROM files successfully.", "Success", this);
            return romData;
        }

        protected virtual void SaveRomData()
        {
            string? directory = new SaveRomDialog().BrowseForFolder(RomSetName);
            if (directory == null)
            {
                return;
            }

            RomService!.SaveRomData(RomData!, directory);

            new InformationDialog().ShowDialog($"Saved {RomSetName} ROM files successfully.", "Success", this);
        }

        protected virtual void OnBeginEdit(string romSetName, RomData romData, SpriteEditorDependencies editorDependencies)
        {
            _suppressControlChangeEvents = true;

            RomSetName = romSetName;

            // The active sprite's pixels are in the old ROM data, so it can't be kept, even if the same sprite is selected next
            ActiveSpriteInfo = null;

            RomData?.Dispose();
            RomData = romData;

            History = new History.History();
            SpriteService = new SpriteService(History);
            ClipboardService = new DefaultSpriteClipboardService(History);
            PaletteService = new DefaultPaletteClipboardService();

            RomService = editorDependencies.RomService;
            SpriteFactory = editorDependencies.SpriteFactory;
            ActivePalette = editorDependencies.PaletteService.GetPalette();
            PaletteAnimator = editorDependencies.PaletteAnimator;
            UpdateRomSpecificMenuItems();

            SpriteRenderer = editorDependencies.SpriteRenderer;
            spriteDisplay.SpriteRenderer = SpriteRenderer;
            spriteDisplay.GridColor = _gridColor;
            spriteDisplay.ZoomLevel = ZoomLevel;

            AvailableSprites = [.. editorDependencies.SpriteRepository.GetAllSprites()];

            // The new history is empty, so there is nothing to undo or redo yet
            OnSpritePixelsMaybeChanged();

            mnuFileSave.Enabled = true;
            cboSprite.Enabled = true;
            spriteDisplay.Visible = true;

            _suppressControlChangeEvents = false;

            IsRomsetLoaded = true;

            OnReadyToEdit();
        }

        /// <summary>
        /// Adds the menu items that the loaded ROM set supports, and removes the ones it doesn't.
        /// </summary>
        protected virtual void UpdateRomSpecificMenuItems()
        {
            bool isColourCyclingInMenu = mnuView.DropDownItems.Contains(_mnuViewColourCycling);

            if (PaletteAnimator != null && !isColourCyclingInMenu)
            {
                mnuView.DropDownItems.Add(_mnuViewColourCycling);
            }
            else if (PaletteAnimator == null && isColourCyclingInMenu)
            {
                StopColourCycling();
                _mnuViewColourCycling.Checked = false;
                mnuView.DropDownItems.Remove(_mnuViewColourCycling);
            }
        }

        #endregion FILE MENU INVOKED FUNCS

        #region EDIT MENU INVOKED FUNCS

        /// <summary>
        /// Undoes the last edit. If the sprite that was edited isn't the active one, this only switches to it, so that the user can
        /// see the sprite before the edit is undone.
        /// </summary>
        protected void Undo()
        {
            ThrowIfNoHistory();

            if (!History!.CanGoBack)
            {
                throw new InvalidOperationException("No history item to undo.");
            }

            // Where the history goes from one sprite to another there is no edit to undo
            while (History.CanGoBack && GetHistorySpriteIndex(History.Index - 1) != GetHistorySpriteIndex(History.Index))
            {
                History.Back();
            }

            if (!History.CanGoBack || SwitchToSpriteInHistory())
            {
                OnSpritePixelsMaybeChanged();
                return;
            }

            SetStateFromHistory(History.Back());
        }

        /// <summary>
        /// Makes the last edit that was undone again. If the sprite that was edited isn't the active one, this only switches to it,
        /// as <see cref="Undo"/> does.
        /// </summary>
        protected void Redo()
        {
            ThrowIfNoHistory();

            if (!History!.CanGoForward)
            {
                throw new InvalidOperationException("No history item to redo.");
            }

            // Where the history goes from one sprite to another there is no edit to redo
            while (History.CanGoForward && GetHistorySpriteIndex(History.Index + 1) != GetHistorySpriteIndex(History.Index))
            {
                History.Forward();
            }

            if (!History.CanGoForward || SwitchToSpriteInHistory())
            {
                OnSpritePixelsMaybeChanged();
                return;
            }

            SetStateFromHistory(History.Forward());
        }

        protected void CopySpriteToClipboard()
        {
            ThrowIfNoActiveSprite();

            ClipboardService!.Copy(ActiveSprite!);
        }

        protected void PasteSprite()
        {
            ThrowIfNoActiveSprite();

            ClipboardService!.Paste(ActiveSprite!);
            OnSpritePixelsMaybeChanged();
        }

        #endregion EDIT MENU INVOKED FUNCS

        #region VIEW MENU INVOKED FUNCS

        protected void ZoomToFit()
        {
            spriteDisplay.Zoom(magnificationPanel.ClientSize, MaxZoomLevel);
            ZoomLevel = spriteDisplay.ZoomLevel;
        }

        protected void ToggleColourPickerDialog()
        {
            if (_colorPickerDialog?.Visible != true)
            {
                ShowColourPickerDialog();
            }
            else
            {
                HideColourPickerDialog();
            }
        }

        protected void ShowColourPickerDialog()
        {
            if (_colorPickerDialog?.IsDisposed == false)
            {
                _colorPickerDialog.Show();
                _colorPickerDialog.BringToFront();
                OnColourPickerDialogShown();
            }
            else
            {
                _colorPickerDialog = new ColorPickerDialog()
                {
                    Palette = ActivePalette,
                    SelectedPaletteIndex = ActivePaletteIndex,
                    StartPosition = FormStartPosition.Manual,
                };

                _colorPickerDialog.ShrinkToFit();

                _colorPickerDialog.Location = new Point(
                    Location.X + ((Width - _colorPickerDialog.Width) / 2),
                    Location.Y + ((Height - _colorPickerDialog.Height) / 2)
                );

                _colorPickerDialog.SelectedColorChanged += (s, args) =>
                    ActivePaletteIndex = _colorPickerDialog.SelectedPaletteIndex;

                _colorPickerDialog.Shown += (s, args) =>
                    OnColourPickerDialogShown();

                _colorPickerDialog.FormClosing += (s, args) =>
                {
                    if (args.CloseReason != CloseReason.FormOwnerClosing)
                    {
                        args.Cancel = true;
                        _colorPickerDialog.Hide();
                        OnColourPickerDialogHidden();
                    }
                };

                _colorPickerDialog.Show(this);
            }
        }

        protected void HideColourPickerDialog()
        {
            _colorPickerDialog?.Hide();
        }

        protected void StartColourCycling()
        {
            ThrowIfNoPaletteAnimator();

            spriteDisplay.DisplayPalette = PaletteAnimator!.GetPalette();
            _colourCyclingStopwatch.Restart();
            colourCyclingTimer.Start();
        }

        protected void StopColourCycling()
        {
            colourCyclingTimer.Stop();
            _colourCyclingStopwatch.Reset();
            spriteDisplay.DisplayPalette = null;
        }

        private void AdvanceColourCycling()
        {
            ThrowIfNoPaletteAnimator();

            TimeSpan elapsed = _colourCyclingStopwatch.Elapsed;
            _colourCyclingStopwatch.Restart();

            // Only what is shown on screen cycles. The palette used for editing, copying and pasting never changes.
            PaletteAnimator!.Advance(elapsed);
            spriteDisplay.DisplayPalette = PaletteAnimator.GetPalette();
        }

        #endregion VIEW MENU INVOKED FUNCS

        #region SPRITE MENU INVOKED FUNCS

        protected void GotoNextSprite()
        {
            ThrowIfNoAvailableSprites();

            if (ActiveSpriteInfo!.Index < AvailableSprites.Count - 1)
            {
                SelectActiveSpriteByIndex(ActiveSpriteInfo.Index + 1);
            }
        }

        protected void GotoPreviousSprite()
        {
            ThrowIfNoAvailableSprites();

            if (ActiveSpriteInfo!.Index > 0)
            {
                SelectActiveSpriteByIndex(ActiveSpriteInfo!.Index - 1);
            }
        }

        protected void FlipSpriteHorizontal()
        {
            ThrowIfNoActiveSprite();
            SpriteService!.FlipSpriteHorizontal(ActiveSprite!);
            OnSpritePixelsMaybeChanged();
        }

        protected void FlipSpriteVertical()
        {
            ThrowIfNoActiveSprite();
            ThrowIfNoSpriteService();

            SpriteService!.FlipSpriteVertical(ActiveSprite!);

            OnSpritePixelsMaybeChanged();
        }

        protected void ShiftSpritePixelsLeft()
        {
            ThrowIfNoActiveSprite();
            ThrowIfNoSpriteService();

            SpriteService!.ShiftSpritePixelsLeft(ActiveSprite!);

            OnSpritePixelsMaybeChanged();
        }

        protected void ShiftSpritePixelsRight()
        {
            ThrowIfNoActiveSprite();
            ThrowIfNoSpriteService();

            SpriteService!.ShiftSpritePixelsRight(ActiveSprite!);

            OnSpritePixelsMaybeChanged();
        }

        protected void ShiftSpritePixelsUp()
        {
            ThrowIfNoActiveSprite();
            ThrowIfNoSpriteService();

            SpriteService!.ShiftSpritePixelsUp(ActiveSprite!);

            OnSpritePixelsMaybeChanged();
        }

        protected void ShiftSpriteDown()
        {
            ThrowIfNoActiveSprite();
            ThrowIfNoSpriteService();

            SpriteService!.ShiftSpritePixelsDown(ActiveSprite!);

            OnSpritePixelsMaybeChanged();
        }

        #endregion SPRITE MENU INVOKED FUNCS

        #region PALETTE MENU INVOKED FUNCS

        protected string CopyActivePaletteColourAsHex()
        {
            ThrowIfNoPaletteService();

            return PaletteService!.CopyAsHexString(ActivePaletteColour);
        }

        protected string CopyActivePaletteColourAsRGB()
        {
            ThrowIfNoPaletteService();
            return PaletteService!.CopyAsRGBString(ActivePaletteColour);
        }

        #endregion PALETTE MENU INVOKED FUNCS

        #region HELP MENU INVOKED FUNCS

        private void ShowAboutDialog()
        {
            new AboutDialog().ShowDialog(this);
        }

        #endregion HELP MENU INVOKED FUNCS

        #region SPRITE SELECT COMBO BOX INVOKED FUNCS

        protected void SelectActiveSpriteByIndex(int index, bool syncControls = true)
        {
            ActiveSpriteInfo = AvailableSprites[index];

            if (syncControls)
            {
                SetSpriteSelectComboBox(index);
            }
        }

        private void SetSpriteSelectComboBox(int index = 0)
        {
            bool oldValue = _suppressControlChangeEvents;
            _suppressControlChangeEvents = true;
            cboSprite.SelectedIndex = index;
            _suppressControlChangeEvents = oldValue;
        }

        #endregion SPRITE SELECT COMBO BOX INVOKED FUNCS

        #region SPRITE GRID INVOKED FUNCS

        protected virtual void BeginSpriteDrawOp(int startX, int startY, int paletteIndex)
        {
            ThrowIfNoActiveSprite();
            ThrowIfNoSpriteService();

            SpriteService!.BeginSpriteDrawOp(ActiveSprite!, startX, startY, paletteIndex);
            OnSpritePixelsMaybeChanged();
        }

        protected virtual void ContinueSpriteDrawOp(int x, int y, int paletteIndex)
        {
            ThrowIfNoActiveSprite();
            ThrowIfNoSpriteService();

            SpriteService!.SpriteDrawOp(ActiveSprite!, x, y, paletteIndex);
            OnSpritePixelsMaybeChanged();
        }

        protected virtual void EndSpriteDrawOp()
        {
            ThrowIfNoActiveSprite();
            ThrowIfNoSpriteService();

            SpriteService!.EndSpriteDrawOp(ActiveSprite!);
            OnSpritePixelsMaybeChanged();
        }

        #endregion SPRITE GRID INVOKED FUNCS

        #region HISTORY

        private int GetHistorySpriteIndex(int historyIndex)
        {
            return History!.Last(_ => true, historyIndex)!.SpriteIndex;
        }

        /// <summary>
        /// Makes the sprite of the current history item the active one.
        /// </summary>
        /// <returns>True if a different sprite was active; otherwise, false.</returns>
        private bool SwitchToSpriteInHistory()
        {
            int spriteIndex = GetHistorySpriteIndex(History!.Index);
            if (ActiveSpriteInfo?.Index == spriteIndex)
            {
                return false;
            }

            SelectActiveSpriteByIndex(spriteIndex);
            return true;
        }

        protected virtual void SetStateFromHistory(HistoryItem item)
        {
            if (item.OperationType == OperationType.SpritePixelDataSnapshot)
            {
                RestoreSpriteFromHistoryItem(item);
            }
        }

        private void RestoreSpriteFromHistoryItem(HistoryItem item)
        {
            int offset = AvailableSprites[item.SpriteIndex].Offset;

            new UpdateRomDataFromPixelDataCommand(RomData!).Execute(offset, item.PixelData!);
            SelectActiveSpriteByIndex(item.SpriteIndex, true);
            OnSpritePixelsMaybeChanged();
        }

        #endregion HISTORY

        #region STATUS BAR

        /// <summary>
        /// Updates the status bar with complete sprite information
        /// </summary>
        private void UpdateStatusBarSpriteInfo()
        {
            if (ActiveSpriteInfo == null)
            {
                StatusLabel.Text = "No sprite selected.";
            }
            else
            {
                // Include the sprite offset in both hex and decimal format
                StatusLabel.Text = $"Sprite: {ActiveSpriteInfo.Name} | Offset: 0x{ActiveSpriteInfo.Offset:X4} ({ActiveSpriteInfo.Offset}) | " +
                                   $"Size: {ActiveSpriteInfo.WidthInPixels}x{ActiveSpriteInfo.Height} pixels " +
                                   $"({ActiveSpriteInfo.WidthInBytes} bytes x {ActiveSpriteInfo.Height} rows) | " +
                                   $"Format: {(ActiveSpriteInfo.IsLinear ? "Linear" : "Non-linear")}";
            }
        }

        private void UpdateStatusBarGridCoordinates(int x, int y)
        {
            // Convert zero based coordinates to 1 based
            CoordinatesLabel.Text = $"X: {x + 1}  Y: {y + 1}";
        }

        #endregion STATUS BAR

        // Called when the ROM is loaded and sprites can be edited. Override this method to perform any additional setup.
        protected virtual void OnReadyToEdit()
        {
        }

        protected virtual void OnClipboardChanged()
        {
            if (!IsRomsetLoaded)
            {
                return;
            }

            if (ActiveSprite == null)
            {
                mnuEditPaste.Enabled = false;
                return;
            }

            // If we have an active sprite but no clipboard service, something has gone wrong in the app.
            ThrowIfNoClipboardService();

            mnuEditPaste.Enabled = ClipboardService!.HasCompatibleBitmap(ActiveSprite!);
        }

        protected virtual void OnRomSetNameChanged()
        {
            Text = $"{Constants.AppTitle} - {RomSetName}";
        }

        protected virtual void OnActivePaletteChanged()
        {
            ThrowIfNoActivePalette();

            mnuViewPalette.Enabled = true;
            btnShowPalette.Enabled = true;

            if (_colorPickerDialog?.IsDisposed == false)
            {
                _colorPickerDialog.Palette = ActivePalette;
            }

            ActivePaletteIndex = 0;
        }

        protected virtual void OnActivePaletteIndexChanged()
        {
            ThrowIfNoActivePalette();
            ThrowIfActivePaletteIndexInvalid();

            mnuCopySelectedColour.Enabled = true;
            mnuCopySelectedColourHex.Enabled = true;
            mnuCopySelectedColourRgb.Enabled = true;

            ActivePaletteColour = ActivePalette[ActivePaletteIndex];

            if (_colorPickerDialog?.IsDisposed == false)
            {
                _colorPickerDialog.SelectedPaletteIndex = ActivePaletteIndex;
            }
        }

        protected virtual void OnColourPickerDialogShown()
        {
            ThrowIfNoActivePalette();

            btnShowPalette.Checked = true;
        }

        protected virtual void OnColourPickerDialogHidden()
        {
            ThrowIfNoActivePalette();

            btnShowPalette.Checked = false;
        }

        protected virtual void OnAvailableSpritesChanged()
        {
            cboSprite.DisplayMember = "ToString";
            cboSprite.ValueMember = "Offset";
            cboSprite.DataSource = AvailableSprites;
            cboSprite.Enabled = AvailableSprites.Count > 0;
            SelectActiveSpriteByIndex(0, true); // safety measure to ensure we have a valid sprite selected
        }

        protected virtual void OnActiveSpriteInfoChanged()
        {
            bool haveSpriteInfo = ActiveSpriteInfo != null;
            int spriteIndex = haveSpriteInfo ? ActiveSpriteInfo!.Index : -1;

            // Sprite menu
            mnuSpriteGoToPreviousSprite.Enabled = spriteIndex > 0;
            mnuSpriteGotoNextSprite.Enabled = spriteIndex < AvailableSprites.Count - 1;
            mnuSprite.Enabled = mnuSprite.DropDownItems.Any(item => item.Enabled);

            ActiveSprite = haveSpriteInfo ? CreateSpriteFromRomData() : null;

            UpdateStatusBarSpriteInfo();
        }

        protected virtual void OnActiveSpriteChanged()
        {
            bool haveSprite = ActiveSprite != null;

            // Edit menu
            mnuEditCopy.Enabled = haveSprite;
            mnuCopySprite.Enabled = haveSprite;
            mnuEditPaste.Enabled = haveSprite && ClipboardService!.HasCompatibleBitmap(ActiveSprite!);
            mnuEdit.Enabled = mnuEdit.DropDownItems.Any(item => item.Enabled);

            // View menu
            mnuViewZoomIn.Enabled = haveSprite && ZoomLevel < MaxZoomLevel;
            mnuViewZoomOut.Enabled = haveSprite && ZoomLevel > MinZoomLevel;
            mnuViewZoomToWindow.Enabled = haveSprite;
            mnuViewAutoZoomToWindow.Enabled = haveSprite;
            mnuView.Enabled = mnuView.DropDownItems.Any(item => item.Enabled);

            // Sprite menu
            mnuSpriteFlipHorizontal.Enabled = haveSprite;
            mnuSpriteFlipVertical.Enabled = haveSprite;
            mnuSpriteShiftUp.Enabled = haveSprite;
            mnuSpriteShiftDown.Enabled = haveSprite;
            mnuSpriteShiftLeft.Enabled = haveSprite;
            mnuSpriteShiftRight.Enabled = haveSprite;
            mnuSprite.Enabled = mnuSprite.DropDownItems.Any(item => item.Enabled);

            // Trackbar zoom control
            toolStripZoomTrackBar.Enabled = haveSprite;
            btnZoomIn.Enabled = haveSprite && ZoomLevel < MaxZoomLevel;
            btnZoomOut.Enabled = haveSprite && ZoomLevel > MinZoomLevel;

            // Coordinate label on status bar
            CoordinatesLabel.Enabled = haveSprite;

            // Zoom label on status bar
            ZoomLabel.Enabled = haveSprite;
            ZoomLabel.Text = haveSprite ? $"{ZoomLevel}x" : string.Empty;

            // Sprite grid
            spriteDisplay.Sprite = ActiveSprite;
            spriteDisplay.Visible = haveSprite;

            // Auto zoom if enabled
            if (haveSprite && mnuViewAutoZoomToWindow.Checked)
            {
                ZoomToFit();
            }
        }

        /// <summary>
        /// Called when the sprite pixel data may have changed.
        /// </summary>
        protected virtual void OnSpritePixelsMaybeChanged()
        {
            ThrowIfNoHistory();

            mnuEditUndo.Enabled = History!.CanGoBack;
            mnuEditRedo.Enabled = History.CanGoForward;

            spriteDisplay.Invalidate();
        }

        protected virtual void OnZoomLevelChanged()
        {
            ThrowIfNoActiveSprite();

            // Zoom menu items
            mnuViewZoomIn.Enabled = ZoomLevel < MaxZoomLevel;
            mnuViewZoomOut.Enabled = ZoomLevel > MinZoomLevel;

            // Zoom buttons on status strip
            btnZoomIn.Enabled = ZoomLevel < MaxZoomLevel;
            btnZoomOut.Enabled = ZoomLevel > MinZoomLevel;

            bool oldValue = _suppressControlChangeEvents;

            _suppressControlChangeEvents = true;

            if (toolStripZoomTrackBar.Value != ZoomLevel)
            {
                toolStripZoomTrackBar.Value = ZoomLevel;
            }

            ZoomLabel.Text = $"{ZoomLevel}x";

            spriteDisplay.ZoomLevel = ZoomLevel;
            _suppressControlChangeEvents = oldValue;
            spriteDisplay.Invalidate();
        }

        private void DisableEditingControls()
        {
            cboSprite.Enabled = false;
            cboSprite.DataSource = null;
            cboSprite.SelectedIndex = -1;

            spriteDisplay.Visible = false;
        }

        #region ROM

        /// <summary>
        /// Create a Sprite to render from the sprite info
        /// </summary>
        private ISprite CreateSpriteFromRomData()
        {
            return new CreateSpriteFromRomDataCommand(RomData!, SpriteFactory!).Execute(ActiveSpriteInfo!, ActivePalette);
        }

        #endregion ROM

#pragma warning restore IDE1006 // Element should begin with upper-case letter


        // The properties below in the Throw() methods should sanity check themselves for correct values.
        // When I'm developing, I may miss something so these give me peace of mind.
        [Conditional("DEBUG")]
        [Conditional("PRODBUGFIX")]
        protected void ThrowIfNoHistory()
        {
            if (History == null)
            {
                throw new InvalidOperationException($"{nameof(History)} is null.");
            }
        }

        [Conditional("DEBUG")]
        [Conditional("PRODBUGFIX")]
        protected void ThrowIfNoClipboardService()
        {
            if (ClipboardService == null)
            {
                throw new InvalidOperationException($"{nameof(ClipboardService)} is null.");
            }
        }

        [Conditional("DEBUG")]
        [Conditional("PRODBUGFIX")]
        protected void ThrowIfNoPaletteService()
        {
            if (PaletteService == null)
            {
                throw new InvalidOperationException($"{nameof(PaletteService)} is null.");
            }
        }

        [Conditional("DEBUG")]
        [Conditional("PRODBUGFIX")]
        protected void ThrowIfNoPaletteAnimator()
        {
            if (PaletteAnimator == null)
            {
                throw new InvalidOperationException($"{nameof(PaletteAnimator)} is null.");
            }
        }

        [Conditional("DEBUG")]
        [Conditional("PRODBUGFIX")]
        protected void ThrowIfNoSpriteService()
        {
            if (SpriteService == null)
            {
                throw new InvalidOperationException($"{nameof(SpriteService)} is null.");
            }
        }

        [Conditional("DEBUG")]
        [Conditional("PRODBUGFIX")]
        protected void ThrowIfNoAvailableSprites()
        {
            if (AvailableSprites.Count == 0)
            {
                throw new InvalidOperationException("No sprites available to select.");
            }
        }

        [Conditional("DEBUG")]
        [Conditional("PRODBUGFIX")]
        protected void ThrowIfNoActiveSprite()
        {
            if (ActiveSprite == null)
            {
                throw new InvalidOperationException("Operation cannot be performed without an active sprite");
            }
        }

        [Conditional("DEBUG")]
        [Conditional("PRODBUGFIX")]
        protected void ThrowIfNoActivePalette()
        {
            if (ActivePalette.Length < 2)
            {
                throw new InvalidOperationException("Operation cannot be performed without an active palette");
            }
        }

        [Conditional("DEBUG")]
        [Conditional("PRODBUGFIX")]
        protected void ThrowIfActivePaletteIndexInvalid()
        {
            if (ActivePaletteIndex < 0 || ActivePaletteIndex >= ActivePalette.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(ActivePaletteIndex), "Active palette index is out of range.");
            }
        }
    }

}