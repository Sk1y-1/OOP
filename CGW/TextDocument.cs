
namespace CGW
{
    public class TextDocument
    {
        public  string LoadFile(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("No such path or file");


            if (!File.Exists(path))
                throw new FileNotFoundException("No such file", path);
            return File.ReadAllText(path);
        }

        public  void SaveFile(string path, string content)
        {
                File.WriteAllText(path, content);
        }
    }
}
