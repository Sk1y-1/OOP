namespace CGW
{
    public class UpperCaseProcess : TextProcess 
    {
        public override string Name => "ВСЕ ВЕЛИКИМИ";
        public override string Process(string input) => input.ToUpper();

    }

    public class LowerCaseProcess : TextProcess
    {
        public override string Name => "все малими";
        public override string Process(string input) => input.ToLower();
    }

    public class WordCountProcess : TextProcess
    {
        public override string Name => "Підрахунок слів";
        public override string Process(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "Слів: 0, Символів: 0"; ;

            string[] words = input.Split([' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
            return $"Слів: {words.Length}, Символів: {input.Length}";

        }
    }

    public class SortLinesProcess : TextProcess
    {
        public override string Name => "Сортування ліній (А-Я)";
        public override string Process(string input) 
        {
            string[] lines = SplitLines(input);
            return string.Join(Environment.NewLine, lines.OrderBy(line => line));

        }
    }

    public class ReverseLinesProcess : TextProcess 
    {
        public override string Name => "senil esreveR";
        public override string Process(string input)
        {
            string[] lines = SplitLines(input);
            return string.Join(Environment.NewLine, lines.Reverse());
        }
    }

    public class ReplaceProcess : TextProcess
    {
        public string? FindText { get; set; }
        public string? ReplaceText { get; set; }
        public bool MatchCase { get; set; } = true;
        
        public override string Name => "Знайти та Замінити";
        public override string Process(string input)
        {
            StringComparison comparison;

            if (string.IsNullOrEmpty(FindText))
                return input;

            if (MatchCase)
                comparison = StringComparison.CurrentCulture;
            else
                comparison = StringComparison.CurrentCultureIgnoreCase;

            return input.Replace(FindText, ReplaceText ?? string.Empty, comparison);
        }
    }
}
