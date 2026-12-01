using System.Drawing;
using System.Drawing.Drawing2D;
namespace Lab5
{
    public class CubeCascadeShape : Shape
    {
        public CubeCascadeShape(int x1, int y1, int x2, int y2) : base(x1, y1, x2, y2) { }
        public override string Name => "Кубічний каскад";
        public override void Draw(Graphics g, bool rubber)
        {
            int dx = 30,
                dy = -30;

            Point[] fc =
            {
                new Point(X1, Y1),
                new Point(X2, Y1),
                new Point(X2, Y2),
                new Point(X1, Y2)
            };

            Point[] bc =
            {
                new Point(X1 + dx, Y1 + dy),
                new Point(X2 + dx, Y1 + dy),
                new Point(X2 + dx, Y2 + dy),
                new Point(X1 + dx, Y2 + dy)
            };

            List<Shape> parts = new()
        {
            new RectangleShape(X1 + dx, Y1 + dy, X2 + dx, Y2 + dy) { isFilled = false }

        };
            for (int i = 0; i < 4; i++)
            {
                parts.Add(new LineShape(fc[i].X, fc[i].Y, bc[i].X, bc[i].Y));


            }
            parts.Add(new RectangleShape(X1, Y1, X2, Y2) { isFilled = false });

            foreach (Shape part in parts)
            {
                part.Draw(g, rubber);
            }
        }
    }
}