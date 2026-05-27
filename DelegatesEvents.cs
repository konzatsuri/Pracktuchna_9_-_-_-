using System.Text;

namespace StudentGroupManagement2;

public delegate void StudentOperation(Student student);
public delegate void GroupOperation(StudentGroup group);

public class StudentEventArgs : EventArgs
{
    public StudentEventArgs(Student student, string action)
    {
        Student = student;
        Action = action;
        EventTime = DateTime.Now;
    }

    public Student Student { get; }
    public string Action { get; }
    public DateTime EventTime { get; }
}

public class GroupReportEventArgs : EventArgs
{
    public GroupReportEventArgs(string reportName, string content)
    {
        ReportName = reportName;
        Content = content;
        EventTime = DateTime.Now;
    }

    public string ReportName { get; }
    public string Content { get; }
    public DateTime EventTime { get; }
}

public class GradeChangedEventArgs : EventArgs
{
    public GradeChangedEventArgs(Student student, double oldGrade, double newGrade)
    {
        Student = student;
        OldGrade = oldGrade;
        NewGrade = newGrade;
        EventTime = DateTime.Now;
    }

    public Student Student { get; }
    public double OldGrade { get; }
    public double NewGrade { get; }
    public DateTime EventTime { get; }
}

public class NotificationSystem
{
    private readonly List<string> _eventHistory = new();
    private readonly List<Action<string>> _loggers = new();

    public event EventHandler<StudentEventArgs>? StudentAdded;
    public event EventHandler<StudentEventArgs>? StudentRemoved;
    public event EventHandler<GroupReportEventArgs>? ReportGenerated;

    public IReadOnlyList<string> EventHistory => _eventHistory;

    public NotificationSystem()
    {
        _loggers.Add(message => _eventHistory.Add($"[{DateTime.Now:HH:mm:ss}] {message}"));
        _loggers.Add(message => Console.WriteLine($"  [NotificationSystem] {message}"));
    }

    public void AddLogger(Action<string> logger) => _loggers.Add(logger);

    public void NotifyStudentAdded(Student student)
    {
        Log($"Додано студента: {student.FullName} ({student.RecordBookNumber})");
        StudentAdded?.Invoke(this, new StudentEventArgs(student, "Added"));
    }

    public void NotifyStudentRemoved(Student student)
    {
        Log($"Видалено студента: {student.FullName} ({student.RecordBookNumber})");
        StudentRemoved?.Invoke(this, new StudentEventArgs(student, "Removed"));
    }

    public void NotifyReportGenerated(string reportName, string content)
    {
        Log($"Згенеровано звіт: {reportName}, символів: {content.Length}");
        ReportGenerated?.Invoke(this, new GroupReportEventArgs(reportName, content));
    }

    public void Log(string message)
    {
        foreach (Action<string> logger in _loggers)
        {
            logger(message);
        }
    }

    public string GetHistoryReport()
    {
        if (_eventHistory.Count == 0)
        {
            return "Історія подій порожня.";
        }

        var sb = new StringBuilder();
        sb.AppendLine("Історія подій:");
        foreach (string item in _eventHistory)
        {
            sb.AppendLine($"- {item}");
        }
        return sb.ToString();
    }
}
