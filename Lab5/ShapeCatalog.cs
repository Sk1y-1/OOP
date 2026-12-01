
namespace Lab5
{
    public record ShapeInfo(string Name, string Icon, Func<int, int, int, int, Shape> Create);
    public static class ShapeCatalog
    {
        public static readonly IReadOnlyList<ShapeInfo> Items =
        [
          new ("Крапка", "Point.png", (x1, y1, _, _) => new PointShape(x1, y1)),
          new ("Лінія", "Line.png", (x1, y1, x2, y2) => new LineShape(x1, y1, x2, y2)),
          new ("Прямокутник", "Rectangle.png", (x1, y1, x2, y2) => new RectangleShape(x1, y1, x2, y2)),
          new ("Еліпс", "Ellipse.png", (x1, y1, x2, y2) => new EllipseShape(x1, y1, x2, y2)),
          new ("Лінія з вузлами", "NodeLine.png", (x1, y1, x2, y2) => new NodeLineShape(x1, y1, x2, y2)),
          new ("Куби каскадом", "CubeCascade.png", (x1, y1, x2, y2) => new CubeCascadeShape(x1, y1, x2, y2))
          
        ];
     }
}
