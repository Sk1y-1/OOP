
namespace Lab5 { 
public sealed class MyEditor
{
        private static readonly Lazy<MyEditor> lazy = new(() => new MyEditor()); // Singleton pattern with lazy initialization
        public static MyEditor Instance => lazy.Value;
        private readonly Shape[] shapes = new Shape[120];
        private int count;
        public IReadOnlyList<Shape> Shapes => new ArraySegment<Shape>(shapes, 0, count);
        public event EventHandler? TypeChanged;
        private ShapeInfo currentShape = ShapeCatalog.Items[1];
        private Shape? current;
        private bool drawing;
        private MyEditor() { }


        public ShapeInfo CurrentShape
        {
            get => currentShape;
            set
            {
                if (currentShape == value) return;
                currentShape = value;
                TypeChanged?.Invoke(this, EventArgs.Empty);
            }
        }
        public void MouseDown(int x, int y)
        {
            current = currentShape.Create(x, y, x, y);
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

