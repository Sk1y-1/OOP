
namespace CGW
{
    public abstract class TextProcess
    {
        public abstract string Name { get; }
        public abstract string Process(string input);
        public override string ToString() => Name;
        protected string[] SplitLines(string input, StringSplitOptions options = StringSplitOptions.None)
        {
            return input.Split(["\r\n", "\r", "\n"], options);
        }
    }
}
