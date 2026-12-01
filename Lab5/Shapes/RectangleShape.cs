using System.Drawing.Drawing2D;

namespace Lab5
{
    public class RectangleShape : Shape
    {
        public bool isFilled { get; set; } = true;
        public RectangleShape(int x1, int y1, int x2, int y2) : base(x1, y1, x2, y2) { }
        public override string Name => "Прямокутник";
        public override void Draw(Graphics g, bool rubber)
        {
            Rectangle rect = new(
                Math.Min(X1, X2),
                Math.Min(Y1, Y2),
                Math.Abs(X2 - X1),
                Math.Abs(Y2 - Y1)
                );

            using Pen p = new(Color.Black);
            if (!rubber && isFilled) g.FillRectangle(Brushes.White, rect);
            if (rubber) p.DashStyle = DashStyle.Dash;
            g.DrawRectangle(p, rect);
        }
     }
 }

