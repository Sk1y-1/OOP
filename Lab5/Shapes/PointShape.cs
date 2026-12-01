using System.Drawing;

namespace Lab5 
{ 
public class PointShape : Shape
{
	public PointShape(int x, int y) : base(x, y, x, y) { }
        public override string Name => "Крапка";
        public override void Draw(Graphics g, bool rubber)
{
        g.FillEllipse(Brushes.Black, X1 - 2, Y1 - 2, 4, 4);
    }
  }
}
