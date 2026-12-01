using System.Reflection;

namespace Lab5
{
    public partial class Form1 : Form
    {
        private static readonly MyEditor editor = MyEditor.Instance;
        private readonly List<ToolStripItem> shapeToolItems = [];
        private MyTable? table;
        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;
            InitShapeTools();

            MouseDown += Form1_MouseDown;
            MouseMove += Form1_MouseMove;
            MouseUp += Form1_MouseUp;
            editor.TypeChanged += Editor_TypeChanged;
            UpdateToolChecks();
        }

        private void InitShapeTools()
        {
            foreach (ShapeInfo info in ShapeCatalog.Items)
            {
                ToolStripMenuItem menu = new(info.Name)
                {
                    Tag = info
                };
                menu.Click += ShapeTool_Click;
                objectToolStripMenuItem.DropDownItems.Add(menu);
                shapeToolItems.Add(menu);

                ToolStripButton toolButton = new()
                {
                    Image = LoadEmbeddedImage(info.Icon),
                    Size = new Size(23, 22),
                    Tag = info,
                    Text = info.Name,
                    ToolTipText = info.Name,
                    DisplayStyle = ToolStripItemDisplayStyle.Image
                };
                toolButton.Click += ShapeTool_Click;
                toolStrip2.Items.Add(toolButton);
                shapeToolItems.Add(toolButton);
            };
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
            if (sender is not ToolStripItem { Tag: ShapeInfo shapeInfo }) return;
            editor.CurrentShape = shapeInfo;
        }

        private void Editor_TypeChanged(object? sender, EventArgs e)
        {
            UpdateToolChecks();
        }

        private void UpdateToolChecks()
        {
            foreach (var item in shapeToolItems)
            {
                bool isSelected = item.Tag is ShapeInfo shapeInfo && shapeInfo == editor.CurrentShape;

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

