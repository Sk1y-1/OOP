namespace Lab5
{
    public partial class MyTable : Form
    {
        public MyTable()
        {

            InitializeComponent();
        }
        public void ShowShapes(IReadOnlyList<Shape> shapes)
        {
            grid.Rows.Clear();
            foreach (Shape shape in shapes)
            {
                grid.Rows.Add(
                    shape.Name,
                    shape.X1,
                    shape.Y1,
                    shape.X2,
                    shape.Y2);
            }
        }
    }
}
