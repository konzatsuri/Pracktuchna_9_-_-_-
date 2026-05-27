using System.Text;
using System.Text.RegularExpressions;

namespace StudentGroupManagement2;

public class TextProcessor
{
    public string Reverse(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        char[] array = input.ToCharArray();
        Array.Reverse(array);
        return new string(array);
    }

    public int CountWords(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return 0;
        return text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }

    public int CountCharacters(string text, bool ignoreWhitespace = true)
    {
        if (string.IsNullOrEmpty(text)) return 0;
        if (ignoreWhitespace)
        {
            return text.Count(c => !char.IsWhiteSpace(c));
        }
        return text.Length;
    }

    public string Normalize(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return "";
        // Replace multiple spaces/tabs/newlines with a single space and trim
        return Regex.Replace(text.Trim(), @"\s+", " ");
    }

    public bool IsPalindrome(string text, bool ignoreCase = true, bool ignoreSpaces = true)
    {
        if (string.IsNullOrEmpty(text)) return true;
        string processed = text;
        if (ignoreSpaces) processed = processed.Replace(" ", "");
        if (ignoreCase) processed = processed.ToLower();

        string reversed = Reverse(processed);
        return processed == reversed;
    }

    public string ReplaceMultiple(string text, Dictionary<string, string> replacements)
    {
        if (string.IsNullOrEmpty(text) || replacements == null) return text;
        StringBuilder sb = new StringBuilder(text);
        foreach (var replacement in replacements)
        {
            sb.Replace(replacement.Key, replacement.Value);
        }
        return sb.ToString();
    }

    public string[] SplitIntoSentences(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return Array.Empty<string>();
        // Simple regex for splitting into sentences (after . ! ?)
        return Regex.Split(text, @"(?<=[.!?])\s+");
    }

    public string BuildGroupReport(StudentGroup group)
    {
        var sb = new StringBuilder();
        sb.AppendLine("╔" + new string('═', 70) + "╗");
        sb.AppendLine("║" + $" ПОВНИЙ ЗВІТ ГРУПИ: {group.GroupName}".PadRight(70) + "║");
        sb.AppendLine("║" + $" Спеціальність: {group.Specialty}".PadRight(70) + "║");
        sb.AppendLine("║" + $" Курс: {group.Course}".PadRight(70) + "║");
        sb.AppendLine("╠" + new string('═', 70) + "╣");

        var students = group.GetAllStudents();
        if (students.Count == 0)
        {
            sb.AppendLine("║" + " ГРУПА ПОРОЖНЯ ".PadRight(70) + "║");
        }
        else
        {
            foreach (var s in students)
            {
                sb.AppendLine("║ " + s.GetFormattedInfo().PadRight(68) + " ║");
            }
        }

        sb.AppendLine("╠" + new string('═', 70) + "╣");
        sb.AppendLine("║" + $" Студентів: {group.GroupSize,-10} | Середній бал: {group.AverageGroupGrade,-10} ".PadRight(70) + "║");
        sb.AppendLine("╚" + new string('═', 70) + "╝");

        return sb.ToString();
    }

    public string ComparePerformance(int iterations)
    {
        var sbResult = new StringBuilder();
        sbResult.AppendLine($"\n  ─── ПОРІВНЯННЯ ПРОДУКТИВНОСТІ ({iterations} ітерацій) ───");

        // String Concatenation
        var sw = System.Diagnostics.Stopwatch.StartNew();
        string s = "";
        for (int i = 0; i < iterations; i++)
        {
            s += "a";
        }
        sw.Stop();
        sbResult.AppendLine($"  string (+=):      {sw.ElapsedMilliseconds} ms");

        // StringBuilder
        sw.Restart();
        var sb = new StringBuilder();
        for (int i = 0; i < iterations; i++)
        {
            sb.Append("a");
        }
        string res = sb.ToString();
        sw.Stop();
        sbResult.AppendLine($"  StringBuilder:    {sw.ElapsedMilliseconds} ms");

        if (sw.ElapsedMilliseconds == 0) 
            sbResult.AppendLine("  *Примітка: StringBuilder настільки швидкий, що час виконання близький до 0 мс.");

        return sbResult.ToString();
    }

    public string AnalyzeSentiment(StudentGroup group)
    {
        var keywords = new Dictionary<string, int>
        {
            { "відмінно", 0 },
            { "погано", 0 },
            { "проблема", 0 },
            { "відпустка", 0 },
            { "добре", 0 },
            { "чудово", 0 },
            { "жахливо", 0 }
        };

        var students = group.GetAllStudents();
        foreach (var s in students)
        {
            if (string.IsNullOrWhiteSpace(s.Notes)) continue;
            
            string notesLower = s.Notes.ToLower();
            foreach (var key in keywords.Keys.ToList())
            {
                if (notesLower.Contains(key))
                {
                    keywords[key]++;
                }
            }
        }

        var sb = new StringBuilder();
        sb.AppendLine("\n  ─── АНАЛІЗ НАСТРОЮ ГРУПИ (Варіант №2) ───");
        bool foundAny = false;
        foreach (var kvp in keywords)
        {
            if (kvp.Value > 0)
            {
                sb.AppendLine($"  {kvp.Key,-12}: {kvp.Value} разів");
                foundAny = true;
            }
        }
        
        if (!foundAny) sb.AppendLine("  (Ключових слів у нотатках не знайдено)");

        int positive = keywords["відмінно"] + keywords["добре"] + keywords["чудово"];
        int negative = keywords["погано"] + keywords["проблема"] + keywords["жахливо"];

        sb.AppendLine("\n  ЗАГАЛЬНИЙ ПІДСУМОК:");
        if (positive > negative) sb.AppendLine("  📈 Настрій у групі переважно позитивний!");
        else if (negative > positive) sb.AppendLine("  📉 У групі спостерігаються проблеми або негативний настрій.");
        else sb.AppendLine("  ⚖ Настрій у групі нейтральний.");

        return sb.ToString();
    }
}
