using System.Reflection;

namespace Lab5
{
    public partial class Form1 : Form
    {
        private static readonly MyEditor editor = MyEditor.Instance;
        private MyTable? table;
        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;
            LoadToolIcons();

            miPoint.Tag = MyEditor.ShapeType.Point;
            miPoint.Click += ShapeTool_Click;
            miLine.Tag = MyEditor.ShapeType.Line;
            miLine.Click += ShapeTool_Click;

            miEllipse.Tag = MyEditor.ShapeType.Ellipse;
            miEllipse.Click += ShapeTool_Click;

            miRectangle.Tag = MyEditor.ShapeType.Rectangle;
            miRectangle.Click += ShapeTool_Click;

            miNodeLine.Tag = MyEditor.ShapeType.NodeLine;
            miNodeLine.Click += ShapeTool_Click;

            miCubeCascade.Tag = MyEditor.ShapeType.CubeCascade;
            miCubeCascade.Click += ShapeTool_Click;

            tbsPoint.Tag = MyEditor.ShapeType.Point;
            tbsPoint.Click += ShapeTool_Click;

            tbsLine.Tag = MyEditor.ShapeType.Line;
            tbsLine.Click += ShapeTool_Click;

            tbsEllipse.Tag = MyEditor.ShapeType.Ellipse;
            tbsEllipse.Click += ShapeTool_Click;

            tbsRectangle.Tag = MyEditor.ShapeType.Rectangle;
            tbsRectangle.Click += ShapeTool_Click;

            tbsNodeLine.Tag = MyEditor.ShapeType.NodeLine;
            tbsNodeLine.Click += ShapeTool_Click;

            tbsCubeCascade.Tag = MyEditor.ShapeType.CubeCascade;
            tbsCubeCascade.Click += ShapeTool_Click;

            MouseDown += Form1_MouseDown;
            MouseMove += Form1_MouseMove;
            MouseUp += Form1_MouseUp;
            editor.TypeChanged += Editor_TypeChanged;
            UpdateToolChecks();
        }

        private void LoadToolIcons()
        {
            tbsPoint.Image = LoadEmbeddedImage("Point.png");
            tbsLine.Image = LoadEmbeddedImage("Line.png");
            tbsEllipse.Image = LoadEmbeddedImage("Ellipse.png");
            tbsRectangle.Image = LoadEmbeddedImage("Rectangle.png");
            tbsNodeLine.Image = LoadEmbeddedImage("NodeLine.png");
            tbsCubeCascade.Image = LoadEmbeddedImage("CubeCascade.png");
        }

        private static Image LoadEmbeddedImage(string fileName)
        {
            Assembly a = Assembly.GetExecutingAssembly();
            string resourceName = $"Lab5.Shapes_png.{fileName}";
            using Stream stream = a.GetManifestResourceStream(resourceName)
                ?? throw new FileNotFoundException($"Embedded resource not found: {resourceName}");
            using MemoryStream memory = new();
            stream.CopyTo(memory);
            memory.Position = 0;
            return Image.FromStream(memory);
        }

        public void Form1_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            editor.MouseDown(e.X, e.Y);
        }

        public void Form1_MouseMove(object? sender, MouseEventArgs e)
        {
            if (editor.MouseMove(e.X, e.Y))
                Invalidate();
        }

        public void Form1_MouseUp(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            editor.MouseUp(e.X, e.Y);
            Invalidate();
            if (table != null && table.Visible)
                table.ShowShapes(editor.Shapes);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            editor.Draw(e.Graphics);
        }

        private void ShapeTool_Click(object? sender, EventArgs e)
        {
            if (sender is not ToolStripItem { Tag: MyEditor.ShapeType shapeType }) return;
            editor.CurrentType = shapeType;
        }

        private void Editor_TypeChanged(object? sender, EventArgs e)
        {
            UpdateToolChecks();
        }

        private void UpdateToolChecks()
        {
            ToolStripItem[] toolItems =
            [
                miPoint, miLine, miEllipse, miRectangle, miNodeLine, miCubeCascade,
                tbsPoint, tbsLine, tbsEllipse, tbsRectangle, tbsNodeLine, tbsCubeCascade
            ];

            foreach (var item in toolItems)
            {
                bool isSelected = item.Tag is MyEditor.ShapeType type && type == editor.CurrentType;

                switch (item)
                {
                    case ToolStripMenuItem menuItem:
                        menuItem.Checked = isSelected;
                        break;

                    case ToolStripButton button:
                        button.Checked = isSelected;
                        break;
                }
            }
        }

        private void objectToolStripMenuItem_DropDownOpening(object? sender, EventArgs e)
        {
            UpdateToolChecks();
        }

        private void таблицяToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (table == null || !table.Visible)
            {
                table = new();
                table.Show(this);
                table.ShowShapes(editor.Shapes);
            }
            else table.Close();
        }

        private void зберегтиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using SaveFileDialog sfd = new();
            sfd.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ShapeSave.Save(editor.Shapes, sfd.FileName);
            }
        }
    }
}

