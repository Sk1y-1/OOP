
namespace Lab5 { 
public sealed class MyEditor
{
        private static readonly Lazy<MyEditor> lazy = new(() => new MyEditor()); // Singleton pattern with lazy initialization
        public static MyEditor Instance => lazy.Value;
        public enum ShapeType { Point, Line, Rectangle, Ellipse, NodeLine, CubeCascade }
        private readonly Shape[] shapes = new Shape[120];
        private int count;
        public IReadOnlyList<Shape> Shapes => new ArraySegment<Shape>(shapes, 0, count);
        public event EventHandler? TypeChanged;
        private ShapeType currentType = ShapeType.Line;
        private Shape? current;
        private bool drawing;
        

        private readonly Dictionary<ShapeType, Func<int, int, int, int, Shape>> factories;

        private MyEditor() => factories = new Dictionary<ShapeType, Func<int, int, int, int, Shape>>
            {
                [ShapeType.Point] = (x1, y1, _, _) => new PointShape(x1, y1),
                [ShapeType.Line] = (x1, y1, x2, y2) => new LineShape(x1, y1, x2, y2),
                [ShapeType.Rectangle] = (x1, y1, x2, y2) => new RectangleShape(x1, y1, x2, y2),
                [ShapeType.Ellipse] = (x1, y1, x2, y2) => new EllipseShape(x1, y1, x2, y2),
                [ShapeType.NodeLine] = (x1, y1, x2, y2) => new NodeLineShape (x1, y1, x2, y2),
                [ShapeType.CubeCascade] = (x1, y1, x2, y2) => new CubeCascadeShape(x1, y1, x2, y2)
            };

        public ShapeType CurrentType
        {
            get => currentType;
            set
            {
                if (currentType == value) return;
                currentType = value;
                TypeChanged?.Invoke(this, EventArgs.Empty);


            }
        }
        public void MouseDown(int x, int y)
        {
            current = factories[currentType](x, y, x, y);
            drawing = true;
        }
        public bool MouseMove(int x, int y)
        {
            if (!drawing || current == null) return false;

            current.X2 = x;
            current.Y2 = y;
            return true;

        }
        public void MouseUp(int x, int y)
        {
            if (!drawing || current == null) return;

            current.X2 = x;
            current.Y2 = y;
            if (count < shapes.Length)
                shapes[count++] = current;
            current = null;
            drawing = false;
        }
        public void Draw(Graphics g)
        {
            for (int i = 0; i < count; i++)
                shapes[i].Draw(g, false);

            if (drawing) current?.Draw(g, true);
        }
    }
}

