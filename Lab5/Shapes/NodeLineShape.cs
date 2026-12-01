
using System.Drawing.Drawing2D;


namespace Lab5
{
    public class NodeLineShape : Shape
    {
        public NodeLineShape(int x1, int y1, int x2, int y2) : base(x1, y1, x2, y2) { }
        public override string Name => "Лінія з кружечками";
        public override void Draw(Graphics g, bool rubber)
        {
            int r = 6;

            Shape[] parts =
            {
                new LineShape (X1, Y1, X2, Y2),
                new EllipseShape(X1, Y1, X1 + r, Y1 + r),
                new EllipseShape(X2, Y2, X2 + r, Y2 + r )
            };
          
            foreach (Shape part in parts)
            {
                part.Draw(g, rubber);
            }
        }
    }
}

