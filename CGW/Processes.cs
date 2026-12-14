using System.Text;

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
                return "Слів: 0, Символів: 0";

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
        public override string Name => "икдяр інторовЗ";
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
         
            if (string.IsNullOrEmpty(FindText))
                return input;

            StringComparison comparison = MatchCase
            ?  StringComparison.CurrentCulture
            :  StringComparison.CurrentCultureIgnoreCase;

            return input.Replace(FindText, ReplaceText ?? string.Empty, comparison);
        }
    }
    public class RemoveDuplicateLinesProcess : TextProcess
    {
        public bool MatchCase { get; set; } = true;
        public override string Name => "Видалення дублікату рядку";
        public override string Process(string input)
        {

            string[] lines = SplitLines(input);
            StringComparer comparer = MatchCase
            ? StringComparer.CurrentCulture
            : StringComparer.CurrentCultureIgnoreCase;


            IEnumerable<string> unique = lines
            .Select(l => l.Trim())
            .Where(l => l.Length > 0)
            .Distinct(comparer);
            return string.Join(Environment.NewLine, unique);
        }
    }
    public class CompositeChainProcess : TextProcess 
    {
        private readonly List<TextProcess> steps;
        public override string Name => "Запуск процесів підряд";

        public CompositeChainProcess(params TextProcess[] steps )
        {
            this.steps = steps.ToList();
        }
        public override string Process(string input)
        {
            string res = input;
            
            foreach(TextProcess step in steps)
            {
                res = step.Process(res);
            }
            return res;
        }
    }
    public class Base64EncodeProcess : TextProcess
    {
        public override string Name => "Кодування тексту в Base64";
        public override string Process(string input)
        {
             byte[] bytes = Encoding.UTF8.GetBytes(input);
            return Convert.ToBase64String(bytes);
        }
    }
    public class Base64DecodeProcess : TextProcess
    {
        public override string Name => "Декодування Base64 в текст";
        public override string Process(string input)
        {
            try
            {
                byte[] decodeBytes = Convert.FromBase64String(input.Trim());
                return Encoding.UTF8.GetString(decodeBytes);
            }

            catch(FormatException)
            {
                return "Error: failed to read text";
            }
        }
    }
}
