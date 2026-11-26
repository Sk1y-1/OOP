namespace Lab3
{
    public partial class Form1 : Form
    {
        private readonly MyEditor editor = new();
        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;

            miPoint.Tag = MyEditor.ShapeType.Point;
            miPoint.Click += ShapeTool_Click;
            miLine.Tag = MyEditor.ShapeType.Line;
            miLine.Click += ShapeTool_Click;

            miEllipse.Tag = MyEditor.ShapeType.Ellipse;
            miEllipse.Click += ShapeTool_Click;

            miRectangle.Tag = MyEditor.ShapeType.Rectangle;
            miRectangle.Click += ShapeTool_Click;

            tbsPoint.Tag = MyEditor.ShapeType.Point;
            tbsPoint.Click += ShapeTool_Click;

            tbsLine.Tag = MyEditor.ShapeType.Line;
            tbsLine.Click += ShapeTool_Click;

            tbsEllipse.Tag = MyEditor.ShapeType.Ellipse;
            tbsEllipse.Click += ShapeTool_Click;

            tbsRectangle.Tag = MyEditor.ShapeType.Rectangle;
            tbsRectangle.Click += ShapeTool_Click;

            MouseDown += Form1_MouseDown;
            MouseMove += Form1_MouseMove;
            MouseUp += Form1_MouseUp;
            editor.TypeChanged += Editor_TypeChanged;
            UpdateToolChecks();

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
            ToolStripItem[] toolItems = [
            miPoint, miLine, miEllipse, miRectangle,
           tbsPoint, tbsLine, tbsEllipse, tbsRectangle ];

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
    }
}



