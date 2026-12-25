using System.ComponentModel;
using WmsGfxSpriteEditor.Extensions;

namespace WmsGfxSpriteEditor.Controls
{
    public class ColorPickerPanel : Panel
    {
        private static readonly Color _dark = Color.FromArgb(255, 40, 40, 40); // dark
        private static readonly Color _white = Color.FromArgb(255, 255, 255, 255); // white
        private static readonly Color _gold = Color.FromArgb(255, 255, 215, 0); // gold

        private Color[] _palette = [];
        private int _selectedPaletteIndex = -1;
        private int _hoveredIndex = -1;
        private ToolTip _toolTip = null!;
        private PictureBox _pictureBox = null!;

        public ColorPickerPanel()
        {
            InitialiseComponent();
        }

        public ColorPickerPanel(Color[] palette) : this()
        {
            Palette = palette;
        }

        public event EventHandler? SelectedColorChanged;

        /// <summary>
        /// Event fired when <see cref="CurrentColor"/> may have changed.
        /// </summary>
        public event EventHandler? CurrentColorChanged;

        [EditorBrowsable(EditorBrowsableState.Always)]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color[] Palette
        {
            get => _palette;
            set
            {
                _palette = value;
                if (_selectedPaletteIndex >= _palette.Length)
                {
                    _selectedPaletteIndex = _palette.Length - 1;
                }

                _pictureBox.Invalidate();
                OnCurrentColorChanged();
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedPaletteIndex
        {
            get => _selectedPaletteIndex;
            set
            {
                _selectedPaletteIndex = value;
                _pictureBox.Invalidate();
                OnCurrentColorChanged();
            }
        }

        [EditorBrowsable]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int ColorBoxSize
        {
            get;
            set;
        } = 24;

        [EditorBrowsable]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int ColorBoxMargin
        {
            get;
            set;
        } = 4;

        [EditorBrowsable(EditorBrowsableState.Never)]
        [Browsable(false)]
        public Color? SelectedColor => (_selectedPaletteIndex >= 0 && _selectedPaletteIndex < _palette.Length) ? _palette[_selectedPaletteIndex] : null;

        /// <summary>
        /// Gets the color under the mouse or, if the mouse isn't over a color, the selected color.
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Browsable(false)]
        public Color? CurrentColor => (_hoveredIndex >= 0 && _hoveredIndex < _palette.Length) ? _palette[_hoveredIndex] : SelectedColor;

        [EditorBrowsable(EditorBrowsableState.Always)]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public ContextMenuStrip? ColourContextMenuStrip
        {
            get;
            set;
        }

        public Size GetPreferredClientSize()
        {
            if (_palette.Length == 0)
            {
                return Size.Empty;
            }

            int columns = (int)Math.Ceiling(Math.Sqrt(_palette.Length));
            int rows = (int)Math.Ceiling(_palette.Length / (double)columns);

            int width = (ColorBoxMargin * 2) + (columns * (ColorBoxSize + ColorBoxMargin));
            int height = (ColorBoxMargin * 2) + (rows * (ColorBoxSize + ColorBoxMargin));

            return new Size(width, height);
        }

        private void PictureBox_Paint(object? sender, PaintEventArgs e)
        {
            for (int i = 0; i < _palette.Length; i++)
            {
                Rectangle rect = GetColorRect(i);
                using (Brush b = new SolidBrush(_palette[i]))
                {
                    e.Graphics.FillRectangle(b, rect);
                }

                if (i == _selectedPaletteIndex)
                {
                    Color highlight = GetHighlightColor(_palette[i]);
                    using Pen p = new(highlight, 3);
                    e.Graphics.DrawRectangle(p, Rectangle.Inflate(rect, -1, -1));
                }
                else if (i == _hoveredIndex)
                {
                    using Pen p = new(Color.Gray, 2);
                    e.Graphics.DrawRectangle(p, Rectangle.Inflate(rect, -1, -1));
                }
            }
        }

        private void PictureBox_MouseMove(object? sender, MouseEventArgs e)
        {
            int idx = HitTest(e.Location);

            if (idx != _hoveredIndex)
            {
                _hoveredIndex = idx;
                _pictureBox.Invalidate();
                OnCurrentColorChanged();
            }

            if (idx >= 0 && idx < _palette.Length)
            {
                Cursor = System.Windows.Forms.Cursors.Hand;
                Color c = _palette[idx];
                string hex = c.ToHexString();
                string dec = $"R:{c.R}, G:{c.G}, B:{c.B}";
                _toolTip.SetToolTip(_pictureBox, $"{hex}\n{dec}");
            }
            else
            {
                Cursor = System.Windows.Forms.Cursors.Default;
                _toolTip.SetToolTip(_pictureBox, string.Empty);
            }
        }

        private void PictureBox_MouseLeave(object? sender, EventArgs e)
        {
            _hoveredIndex = -1;
            Cursor = System.Windows.Forms.Cursors.Default;
            _toolTip.SetToolTip(_pictureBox, string.Empty);
            _pictureBox.Invalidate();
            OnCurrentColorChanged();
        }

        private void OnCurrentColorChanged()
        {
            CurrentColorChanged?.Invoke(this, EventArgs.Empty);
        }

        private void PictureBox_MouseClick(object? sender, MouseEventArgs e)
        {
            int idx = HitTest(e.Location);
            if (idx < 0 || idx >= _palette.Length)
            {
                return;
            }

            SelectedPaletteIndex = idx;
            SelectedColorChanged?.Invoke(this, EventArgs.Empty);
        }

        private void PictureBox_MouseUp(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || ColourContextMenuStrip == null)
            {
                return;
            }

            int idx = HitTest(e.Location);
            if (idx >= 0 && idx < _palette.Length)
            {
                SelectedPaletteIndex = idx;
                ColourContextMenuStrip.Show(_pictureBox, e.Location);
            }
        }

        private int HitTest(Point location)
        {
            for (int i = 0; i < _palette.Length; i++)
            {
                if (GetColorRect(i).Contains(location))
                {
                    return i;
                }
            }

            return -1;
        }

        private Rectangle GetColorRect(int index)
        {
            int cols = (ClientSize.Width - (ColorBoxMargin * 2)) / (ColorBoxSize + ColorBoxMargin);
            int row = index / cols;
            int col = index % cols;
            int x = ColorBoxMargin + (col * (ColorBoxSize + ColorBoxMargin));
            int y = ColorBoxMargin + (row * (ColorBoxSize + ColorBoxMargin));
            return new Rectangle(x, y, ColorBoxSize, ColorBoxSize);
        }

        private static Color GetHighlightColor(Color color)
        {
            int brightness = (int)((color.R * 0.299) + (color.G * 0.587) + (color.B * 0.114));
            return brightness switch
            {
                > 180 => _dark,
                < 75 => _white,
                _ => _gold
            };
        }

        private void InitialiseComponent()
        {
            DoubleBuffered = true;

            _toolTip = new()
            {
                ShowAlways = true
            };

            _pictureBox = new PictureBox
            {
                Location = new Point(0, 0),
                ClientSize = ClientSize,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Color.Transparent,
                SizeMode = PictureBoxSizeMode.Normal
            };

            _pictureBox.Paint += PictureBox_Paint;
            _pictureBox.MouseMove += PictureBox_MouseMove;
            _pictureBox.MouseLeave += PictureBox_MouseLeave;
            _pictureBox.MouseClick += PictureBox_MouseClick;
            _pictureBox.MouseUp += PictureBox_MouseUp;

            Controls.Add(_pictureBox);
        }
    }
}