using System.Text;
namespace Lab5
{
    public static class ShapeSave
    {
        public static void Save(IReadOnlyList<Shape> shapes, string path)
        {
            List<string> lines = new();
            foreach (Shape shape in shapes)
            {
                lines.Add($"{shape.Name},{shape.X1},{shape.Y1},{shape.X2},{shape.Y2}");
            }
            File.WriteAllLines(path, lines, Encoding.UTF8);
        }
    }
}
