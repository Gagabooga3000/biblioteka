using System.Drawing.Drawing2D;
using CoffeeDarkMatterIS.UI;

namespace CoffeeDarkMatterIS.Controls;

public sealed class CaptchaPuzzleControl : UserControl
{
    private readonly Panel gridHost = new();
    private readonly TableLayoutPanel grid = new();
    private readonly List<PuzzleCell> cells = [];
    private readonly Random random = new();
    private PuzzleCell? selectedCell;

    public CaptchaPuzzleControl()
    {
        UiTheme.EnableDoubleBuffer(this);
        MinimumSize = new Size(220, 220);
        Dock = DockStyle.Fill;
        BackColor = UiTheme.Surface;

        gridHost.BackColor = UiTheme.Surface;
        gridHost.Dock = DockStyle.None;
        gridHost.Anchor = AnchorStyles.None;
        Controls.Add(gridHost);

        grid.Dock = DockStyle.Fill;
        grid.RowCount = 2;
        grid.ColumnCount = 2;
        grid.BackColor = UiTheme.Surface;
        grid.Padding = new Padding(4);
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        gridHost.Controls.Add(grid);

        for (var index = 0; index < 4; index++)
        {
            var cell = new PuzzleCell();
            cell.Click += (_, _) => SelectOrSwap(cell);
            cells.Add(cell);
            grid.Controls.Add(cell, index % 2, index / 2);
        }

        Resize += (_, _) => LayoutGrid();
        Shuffle();
    }

    public void Shuffle()
    {
        var assetDirectory = Path.Combine(AppContext.BaseDirectory, "Assets", "Captcha");
        var images = Enumerable.Range(1, 4)
            .Select(number => Image.FromFile(Path.Combine(assetDirectory, $"{number}.png")))
            .ToList();

        var order = Enumerable.Range(0, 4).OrderBy(_ => random.Next()).ToList();
        for (var position = 0; position < cells.Count; position++)
        {
            cells[position].SetImage(images[order[position]], order[position]);
        }

        selectedCell = null;
    }

    public bool IsSolved()
    {
        for (var position = 0; position < cells.Count; position++)
        {
            if (cells[position].OrderIndex != position)
            {
                return false;
            }
        }

        return true;
    }

    private void LayoutGrid()
    {
        var availableWidth = ClientSize.Width;
        var availableHeight = ClientSize.Height;
        var size = Math.Max(180, Math.Min(availableWidth, availableHeight));
        gridHost.Size = new Size(size, size);
        gridHost.Location = new Point(
            Math.Max(0, (availableWidth - size) / 2),
            Math.Max(0, (availableHeight - size) / 2));
    }

    private void SelectOrSwap(PuzzleCell cell)
    {
        if (selectedCell is null)
        {
            selectedCell = cell;
            cell.IsSelected = true;
            return;
        }

        if (ReferenceEquals(selectedCell, cell))
        {
            selectedCell.IsSelected = false;
            selectedCell = null;
            return;
        }

        selectedCell.SwapWith(cell);
        selectedCell.IsSelected = false;
        selectedCell = null;
    }

    private sealed class PuzzleCell : Panel
    {
        private Image? image;
        private bool isSelected;

        public int OrderIndex { get; private set; }

        public bool IsSelected
        {
            get => isSelected;
            set
            {
                isSelected = value;
                Invalidate();
            }
        }

        public PuzzleCell()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
            Dock = DockStyle.Fill;
            Margin = new Padding(4);
            BackColor = UiTheme.Surface;
            Cursor = Cursors.Hand;
        }

        public void SetImage(Image newImage, int orderIndex)
        {
            image = newImage;
            OrderIndex = orderIndex;
            isSelected = false;
            Invalidate();
        }

        public void SwapWith(PuzzleCell other)
        {
            (image, other.image) = (other.image, image);
            (OrderIndex, other.OrderIndex) = (other.OrderIndex, OrderIndex);
            Invalidate();
            other.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var bounds = ClientRectangle;
            if (bounds.Width <= 1 || bounds.Height <= 1)
            {
                return;
            }

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            var rect = new Rectangle(0, 0, bounds.Width - 1, bounds.Height - 1);
            var radius = UiTheme.ClampRadius(rect, UiTheme.RadiusSmall);
            using var path = UiTheme.CreateRoundedPath(rect, radius);
            using var fill = new SolidBrush(UiTheme.Surface);
            using var borderPen = new Pen(isSelected ? UiTheme.Primary : UiTheme.Border, isSelected ? 2 : 1);
            e.Graphics.FillPath(fill, path);
            e.Graphics.DrawPath(borderPen, path);

            if (image is null)
            {
                return;
            }

            var inset = isSelected ? 3 : 2;
            var imageRect = new Rectangle(
                inset,
                inset,
                bounds.Width - inset * 2 - 1,
                bounds.Height - inset * 2 - 1);
            var imageRadius = UiTheme.ClampRadius(imageRect, radius - 1);
            using var clip = UiTheme.CreateRoundedPath(imageRect, imageRadius);
            e.Graphics.SetClip(clip);
            e.Graphics.DrawImage(image, imageRect);
            e.Graphics.ResetClip();
        }
    }
}
