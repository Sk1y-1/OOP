using System.Drawing;
namespace Lab3 {
	public class EllipseShape : Shape
	{
		public EllipseShape(int x1, int y1, int x2, int y2) : base(x1, y1, x2, y2) { }
		public override void Draw(Graphics g, bool rubber)
		{
			int
            dx = Math.Abs(X2 - X1),
            dy = Math.Abs(Y2 - Y1),
            left = X1 - dx,
            top = Y1 - dy,
            width = dx * 2,
            height = dy * 2;

            using var pen = new Pen(Color.Black);
            g.DrawEllipse(pen, left, top, width, height);
        }
		 }
	 }
