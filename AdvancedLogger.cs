using System.Text;

namespace StudentGroupManagement2;

public class AdvancedLogger
{
    private StringBuilder _logBuffer;

    public AdvancedLogger()
    {
        _logBuffer = new StringBuilder();
    }

    public void Log(string level, string message)
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        _logBuffer.AppendLine($"[{timestamp}] [{level.ToUpper()}] {message}");
    }

    public void SaveToFile(string path)
    {
        try
        {
            File.WriteAllText(path, _logBuffer.ToString());
            Log("INFO", $"Логи збережено у файл: {path}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ⚠ Помилка збереження логів: {ex.Message}");
        }
    }

    public string GetLogsByLevel(string level)
    {
        string[] lines = _logBuffer.ToString().Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        var sb = new StringBuilder();
        string searchTag = $"[{level.ToUpper()}]";
        foreach (var line in lines)
        {
            if (line.Contains(searchTag))
            {
                sb.AppendLine(line);
            }
        }
        return sb.ToString();
    }

    public void Clear()
    {
        _logBuffer.Clear();
        Log("INFO", "Лог очищено.");
    }

    public string GetLast(int count)
    {
        string[] lines = _logBuffer.ToString().Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        int start = Math.Max(0, lines.Length - count);
        var sb = new StringBuilder();
        for (int i = start; i < lines.Length; i++)
        {
            sb.AppendLine(lines[i]);
        }
        return sb.ToString();
    }

    public string GetFullLog()
    {
        if (_logBuffer.Length == 0) return "  Лог порожній.";
        return _logBuffer.ToString();
    }
}
