using System.Drawing;
using System.Drawing.Drawing2D;
namespace Lab5
{
    public class LineShape : Shape
    {
        public LineShape(int x1, int y1, int x2, int y2) : base(x1, y1, x2, y2) { }
        public override string Name => "Лінія";
        public override void Draw(Graphics g, bool rubber)

        {
            using Pen p = new(Color.Black);
            if (rubber) p.DashStyle = DashStyle.Dash;
            g.DrawLine(p, X1, Y1, X2, Y2);
        }
    }
}




