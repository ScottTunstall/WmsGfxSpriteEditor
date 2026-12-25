using System.ComponentModel;
using WmsGfxSpriteEditor.Sprites;

namespace WmsGfxSpriteEditor.Controls
{
    /// <summary>
    /// Custom PictureBox control for displaying and interacting with sprites.
    /// </summary>
    public class SpriteDisplayControl : PictureBox
    {
        private const int CellSize = 8;

        // Required services

        private ISprite? _sprite;
        private Color[]? _displayPalette;

        private Color _gridColor = Color.Gray;
        private int _zoomLevel = 1;
        private int _zoomLevelGridThreshold = 3;

        /// <summary>
        /// Initializes a new instance of the <see cref="SpriteDisplayControl"/> class.
        /// </summary>
        public SpriteDisplayControl()
        {
            // Enable double buffering for smoother rendering
            DoubleBuffered = true;
        }

        /// <summary>
        /// Event fired when the mouse moves over a grid cell.
        /// </summary>
        public event EventHandler<SpriteGridMouseEventArgs>? GridCellMouseMove;

        /// <summary>
        /// Event fired when the mouse button is held down over a grid cell.
        /// </summary>
        public event EventHandler<SpriteGridMouseEventArgs>? GridCellMouseDown;

        /// <summary>
        /// Event fired when the mouse button is released over a grid cell.
        /// </summary>
        public event EventHandler<SpriteGridMouseEventArgs>? GridCellMouseUp;

        /// <summary>
        /// Event fired when a grid cell is clicked.
        /// </summary>
        public event EventHandler<SpriteGridMouseEventArgs>? GridCellClicked;

        /// <summary>
        /// Gets or sets the sprite grid renderer used for drawing the sprite.
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ISpriteGridRenderer SpriteRenderer { get; set; } = new DefaultSpriteGridRenderer();

        /// <summary>
        /// Gets or sets the sprite to render.
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ISprite? Sprite
        {
            get => _sprite;
            set
            {
                _sprite = value;
                UpdateSizeForZoom();
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets the colours to show the sprite in, or null to show it in its own palette.
        /// This only affects what is drawn on screen. The sprite's palette is not changed.
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color[]? DisplayPalette
        {
            get => _displayPalette;
            set
            {
                Color[]? oldPalette = _displayPalette ?? _sprite?.Palette;
                _displayPalette = value;
                Color[]? newPalette = _displayPalette ?? _sprite?.Palette;

                // Colour cycling sets this many times a second, so don't redraw a sprite that will look the same.
                if (_sprite?.IsAffectedByPaletteChange(oldPalette!, newPalette!) == true)
                {
                    Invalidate();
                }
            }
        }

        /// <summary>
        /// Gets or sets the grid color.
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Always)]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color GridColor
        {
            get => _gridColor;
            set
            {
                _gridColor = value;
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets the zoom level.
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Always)]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int ZoomLevel
        {
            get => _zoomLevel;
            set
            {
                if (value < 1)
                {
                    value = 1;
                }

                _zoomLevel = value;
                UpdateSizeForZoom();
                Invalidate();
            }
        }

        /// <summary>
        /// Gets or sets the threshold at which the grid is shown (when zoom level meets or exceeds this value).
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Always)]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int ZoomLevelThreshold
        {
            get => _zoomLevelGridThreshold;
            set => _zoomLevelGridThreshold = Math.Max(value, 0);
        }

        /// <summary>
        /// Sets the zoom level so the sprite fits best in the given available size.
        /// </summary>
        /// <param name="size">The available size to fit the sprite into.</param>
        /// <param name="maxZoomLevel">The highest zoom level to use, however much space there is.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="InvalidOperationException"></exception>
        public void Zoom(Size size, int maxZoomLevel)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(maxZoomLevel, 1);

            if (size.Width <= 0 || size.Height <= 0)
            {
                throw new ArgumentException("Invalid size", nameof(size));
            }

            if (_sprite == null)
            {
                throw new InvalidOperationException($"Set {nameof(Sprite)} property before calling {nameof(Zoom)}.");
            }

            // Calculate the maximum zoom level that fits the sprite in the available size
            int zoomX = size.Width / (_sprite.Width * CellSize);
            int zoomY = size.Height / (_sprite.Height * CellSize);
            ZoomLevel = Math.Clamp(Math.Min(zoomX, zoomY), 1, maxZoomLevel);
        }

        /// <summary>
        /// Handles the Paint event and draws the sprite and grid as appropriate.
        /// </summary>
        /// <param name="pe">The paint event arguments.</param>
        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);

            if (_sprite == null || _sprite.PixelData.Length == 0)
            {
                return;
            }

            if (_zoomLevel < _zoomLevelGridThreshold)
            {
                SpriteRenderer.RenderSpriteWithoutGrid(
                    pe.Graphics,
                    _sprite,
                    _displayPalette,
                    _zoomLevel * CellSize,
                    new(Point.Empty, Size)
                    );
            }
            else
            {
                SpriteRenderer.RenderSpriteWithGrid(
                    pe.Graphics,
                    _sprite,
                    _displayPalette,
                    _zoomLevel * CellSize,
                    _gridColor,
                    new(Point.Empty, Size));
            }
        }

        /// <summary>
        /// Handles the MouseMove event and raises the <see cref="GridCellMouseMove"/> event if appropriate.
        /// </summary>
        /// <param name="e">The mouse event arguments.</param>
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (GridCellMouseMove == null || _zoomLevel <= 0 || _sprite == null)
            {
                return;
            }

            GridCell cell = SpriteRenderer.GridCellFromClient(e.X, e.Y, CellSize * _zoomLevel, Size);

            // Ensure the coordinates are within sprite bounds
            if (_sprite.IsInBounds(cell.X, cell.Y))
            {
                GridCellMouseMove.Invoke(this, new(e.Button, e.Clicks, cell.X, cell.Y));
            }
        }

        /// <summary>
        /// Handles the MouseDown event and raises the <see cref="GridCellMouseDown"/> event if appropriate.
        /// </summary>
        /// <param name="e">The mouse event arguments.</param>
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (GridCellMouseDown == null || _zoomLevel <= 0 || _sprite == null)
            {
                return;
            }

            GridCell cell = SpriteRenderer.GridCellFromClient(e.X, e.Y, CellSize * _zoomLevel, Size);

            // Ensure the coordinates are within sprite bounds
            if (_sprite.IsInBounds(cell.X, cell.Y))
            {
                GridCellMouseDown.Invoke(this, new(e.Button, e.Clicks, cell.X, cell.Y));
            }
        }

        /// <summary>
        /// Handles the MouseUp event and raises the <see cref="GridCellMouseUp"/> event if appropriate.
        /// </summary>
        /// <param name="e">The mouse event arguments.</param>
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            if (GridCellMouseUp == null || _zoomLevel <= 0 || _sprite == null)
            {
                return;
            }

            GridCell cell = SpriteRenderer.GridCellFromClient(e.X, e.Y, CellSize * _zoomLevel, Size);

            // Ensure the coordinates are within sprite bounds
            if (_sprite.IsInBounds(cell.X, cell.Y))
            {
                GridCellMouseUp.Invoke(this, new(e.Button, e.Clicks, cell.X, cell.Y));
            }
        }

        /// <summary>
        /// Handles the MouseClick event and raises the <see cref="GridCellClicked"/> event if appropriate.
        /// </summary>
        /// <param name="e">The mouse event arguments.</param>
        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);

            if (GridCellClicked == null || _zoomLevel <= 0 || _sprite == null)
            {
                return;
            }

            GridCell cell = SpriteRenderer.GridCellFromClient(e.X, e.Y, CellSize * _zoomLevel, Size);

            // Ensure the coordinates are within sprite bounds
            if (_sprite.IsInBounds(cell.X, cell.Y))
            {
                GridCellClicked.Invoke(this, new(e.Button, e.Clicks, cell.X, cell.Y));
            }
        }

        /// <summary>
        /// Updates the control size based on sprite dimensions and zoom level.
        /// </summary>
        private void UpdateSizeForZoom()
        {
            if (_sprite == null)
            {
                return;
            }

            if (_sprite.Width > 0 && _sprite.Height > 0)
            {
                Size = SpriteRenderer.CalculateMinimumClientSize(_sprite.Width, _sprite.Height, _zoomLevel * CellSize);
            }
        }
    }
}