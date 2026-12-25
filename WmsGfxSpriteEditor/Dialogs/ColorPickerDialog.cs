using System.ComponentModel;
using WmsGfxSpriteEditor.Controls;
using WmsGfxSpriteEditor.Extensions;
using WmsGfxSpriteEditor.Palette;

namespace WmsGfxSpriteEditor.Dialogs
{
    public class ColorPickerDialog : Form
    {
        private readonly DefaultPaletteClipboardService _paletteService = new();
        private ColorPickerPanel _colourPickerPanel;
        private TableLayoutPanel _footerPanel;
        private Panel _currentColourSwatch;
        private Label _currentColourLabel;
        private Button _copyColourButton;
        private ContextMenuStrip _contextMenu;
        private ToolStripMenuItem _copyRgbMenuItem;
        private ToolStripMenuItem _copyHexMenuItem;
        private IContainer _components;

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        public ColorPickerDialog()
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        {
            InitializeComponent();
        }

        public event EventHandler? SelectedColorChanged;

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public required Color[] Palette
        {
            get => _colourPickerPanel.Palette;
            set => _colourPickerPanel.Palette = value;
        }

        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public required int SelectedPaletteIndex
        {
            get => _colourPickerPanel.SelectedPaletteIndex;
            set => _colourPickerPanel.SelectedPaletteIndex = value;
        }

        public void ShrinkToFit()
        {
            Size pickerSize = _colourPickerPanel.GetPreferredClientSize();
            Size footerSize = _footerPanel.GetPreferredSize(Size.Empty);

            ClientSize = new Size(Math.Max(pickerSize.Width, footerSize.Width), pickerSize.Height + footerSize.Height);
        }

        protected override void OnResize(EventArgs e)
        {
            _colourPickerPanel.Invalidate();
            base.OnResize(e);
        }

        private void InitializeComponent()
        {
            _components = new Container();
            _colourPickerPanel = new ColorPickerPanel();
            _footerPanel = new TableLayoutPanel();
            _currentColourSwatch = new Panel();
            _currentColourLabel = new Label();
            _copyColourButton = new Button();
            _contextMenu = new ContextMenuStrip(_components);
            _copyRgbMenuItem = new ToolStripMenuItem();
            _copyHexMenuItem = new ToolStripMenuItem();
            _footerPanel.SuspendLayout();
            _contextMenu.SuspendLayout();
            SuspendLayout();
            //
            // _colourPickerPanel
            //
            _colourPickerPanel.ColorBoxMargin = 4;
            _colourPickerPanel.ColorBoxSize = 24;
            _colourPickerPanel.ColourContextMenuStrip = _contextMenu;
            _colourPickerPanel.Dock = DockStyle.Fill;
            _colourPickerPanel.Location = new Point(0, 0);
            _colourPickerPanel.Name = "_colourPickerPanel";
            _colourPickerPanel.SelectedPaletteIndex = -1;
            _colourPickerPanel.Size = new Size(284, 261);
            _colourPickerPanel.TabIndex = 0;
            _colourPickerPanel.SelectedColorChanged += OnSelectedColorChanged;
            _colourPickerPanel.CurrentColorChanged += OnCurrentColorChanged;
            //
            // _footerPanel
            //
            _footerPanel.AutoSize = true;
            _footerPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _footerPanel.ColumnCount = 2;
            _footerPanel.ColumnStyles.Add(new ColumnStyle());
            _footerPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _footerPanel.Controls.Add(_currentColourSwatch, 0, 0);
            _footerPanel.Controls.Add(_currentColourLabel, 1, 0);
            _footerPanel.Controls.Add(_copyColourButton, 0, 1);
            _footerPanel.Dock = DockStyle.Bottom;
            _footerPanel.Name = "_footerPanel";
            _footerPanel.RowCount = 2;
            _footerPanel.RowStyles.Add(new RowStyle());
            _footerPanel.RowStyles.Add(new RowStyle());
            _footerPanel.SetColumnSpan(_copyColourButton, 2);
            _footerPanel.TabIndex = 1;
            //
            // _currentColourSwatch
            //
            _currentColourSwatch.Anchor = AnchorStyles.Left;
            _currentColourSwatch.BorderStyle = BorderStyle.FixedSingle;
            _currentColourSwatch.Name = "_currentColourSwatch";
            _currentColourSwatch.Size = new Size(20, 20);
            _currentColourSwatch.TabIndex = 0;
            //
            // _currentColourLabel
            //
            _currentColourLabel.Anchor = AnchorStyles.Left;
            _currentColourLabel.AutoSize = true;
            _currentColourLabel.Name = "_currentColourLabel";
            _currentColourLabel.TabIndex = 1;
            //
            // _copyColourButton
            //
            _copyColourButton.AutoSize = true;
            _copyColourButton.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _copyColourButton.Dock = DockStyle.Fill;
            _copyColourButton.Name = "_copyColourButton";
            _copyColourButton.TabIndex = 2;
            _copyColourButton.Text = "&Copy Colour";
            _copyColourButton.UseVisualStyleBackColor = true;
            _copyColourButton.Click += CopyColourButton_Click;
            //
            // _contextMenu
            //
            _contextMenu.Items.AddRange(new ToolStripItem[] { _copyRgbMenuItem, _copyHexMenuItem });
            _contextMenu.Name = "_contextMenu";
            _contextMenu.Size = new Size(169, 26);
            //
            // _copyRgbMenuItem
            //
            _copyRgbMenuItem.Name = "_copyRgbMenuItem";
            _copyRgbMenuItem.ShortcutKeys = Keys.Control | Keys.R;
            _copyRgbMenuItem.Size = new Size(168, 22);
            _copyRgbMenuItem.Text = "Copy RGB";
            _copyRgbMenuItem.Click += CopyRgbMenuItem_Click;
            //
            // _copyHexMenuItem
            //
            _copyHexMenuItem.Name = "_copyHexMenuItem";
            _copyHexMenuItem.ShortcutKeys = Keys.Control | Keys.H;
            _copyHexMenuItem.Size = new Size(32, 19);
            _copyHexMenuItem.Text = "Copy RGB as Hex";
            _copyHexMenuItem.Click += CopyHexMenuItem_Click;
            //
            // ColorPickerDialog
            //
            ClientSize = new Size(284, 261);
            Controls.Add(_colourPickerPanel);
            Controls.Add(_footerPanel);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.SizableToolWindow;
            MinimumSize = new Size(128, 128);
            Name = "ColorPickerDialog";
            ShowInTaskbar = false;
            Text = "Palette";
            _footerPanel.ResumeLayout(false);
            _footerPanel.PerformLayout();
            _contextMenu.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private void CopyRgbMenuItem_Click(object? sender, EventArgs e)
        {
            int idx = _colourPickerPanel.SelectedPaletteIndex;
            if (idx >= 0 && idx < _colourPickerPanel.Palette.Length)
            {
                Color c = _colourPickerPanel.Palette[idx];
                _ = _paletteService.CopyAsRGBString(c);
            }
        }

        private void CopyHexMenuItem_Click(object? sender, EventArgs e)
        {
            int idx = _colourPickerPanel.SelectedPaletteIndex;
            if (idx >= 0 && idx < _colourPickerPanel.Palette.Length)
            {
                Color c = _colourPickerPanel.Palette[idx];
                _ = _paletteService.CopyAsHexString(c);
            }
        }

        private void CopyColourButton_Click(object? sender, EventArgs e)
        {
            if (_colourPickerPanel.SelectedColor is Color colour)
            {
                _paletteService.CopyAsColour(colour);
            }
        }

        private void OnCurrentColorChanged(object? sender, EventArgs e)
        {
            Color? colour = _colourPickerPanel.CurrentColor;

            _currentColourSwatch.BackColor = colour ?? BackColor;
            _currentColourLabel.Text = colour?.ToHexString() ?? string.Empty;
            _copyColourButton.Enabled = _colourPickerPanel.SelectedColor != null;
        }

        private void OnSelectedColorChanged(object? s, EventArgs e)
        {
            SelectedColorChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}