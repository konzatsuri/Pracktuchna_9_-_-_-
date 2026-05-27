using System.Text;

namespace StudentGroupManagement2;

public enum StudentStatus
{
    Active,
    AcademicLeave,
    Expelled,
    Graduated
}

public class Student : UniversityMember, ICloneable
{
    private string _recordBookNumber = "";
    private double _averageGrade;
    public event EventHandler<GradeChangedEventArgs>? AverageGradeChanged;

    // --- Lab Grades (1D Array) ---
    public byte[] LabGrades { get; private set; } = new byte[10];
    public List<Shape> Shapes { get; set; } = new List<Shape>();
    public int CourseProgress { get; set; } = 0;
    public int AssignedPortRow { get; set; } = -1;
    public int AssignedPortCol { get; set; } = -1;

    public Student(string fullName, DateTime dateOfBirth, string recordBookNumber, DateTime enrollmentDate)
        : base(fullName, dateOfBirth)
    {
        RecordBookNumber = recordBookNumber;
        EnrollmentDate = enrollmentDate;

        Status = StudentStatus.Active;
        _averageGrade = 0;
        Notes = "";
        LabGrades = new byte[10];
    }

    // FullName is in Person

    public string RecordBookNumber
    {
        get => _recordBookNumber;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Номер залікової не може бути порожнім!");
            if (value.Length != 3 || !value.All(char.IsDigit))
                throw new ArgumentException("Номер залікової має містити рівно 3 цифр! Наприклад: 001");
            _recordBookNumber = value;
        }
    }

    public double AverageGrade
    {
        get => _averageGrade;
        set
        {
            if (value < 0 || value > 100)
                throw new ArgumentException("Середній бал має бути від 0 до 100!");
            _averageGrade = Math.Round(value, 1);
        }
    }

    // PersonalEmail is in Person

    public StudentStatus Status { get; set; }
    public DateTime EnrollmentDate { get; init; }
    public int GradeChangeCount { get; private set; }
    public required string Group { get; set; }

    public int YearOfStudy
    {
        get
        {
            int years = DateTime.Today.Year - EnrollmentDate.Year;
            if (EnrollmentDate.Date > DateTime.Today.AddYears(-years)) years--;
            return years + 1;
        }
    }

    // --- Lab Grade Methods ---
    public void AddLabGrade(int labNumber, byte grade)
    {
        if (labNumber < 1 || labNumber > 10)
            throw new IndexOutOfRangeException($"Номер лабораторної має бути від 1 до 10, отримано: {labNumber}");
        if (grade > 100)
            throw new ArgumentException("Оцінка за лабораторну має бути від 0 до 100!");

        LabGrades[labNumber - 1] = grade;
    }

    public double GetAverageLabGrade()
    {
        int count = 0;
        double sum = 0;
        foreach (byte g in LabGrades)
        {
            if (g > 0) { sum += g; count++; }
        }
        return count == 0 ? 0 : Math.Round(sum / count, 2);
    }

    public byte[] GetSortedLabGrades()
    {
        byte[] copy = (byte[])LabGrades.Clone();
        Array.Sort(copy);
        return copy;
    }

    public void UpdateAverageGrade(double newGrade)
    {
        if (newGrade < 0 || newGrade > 100)
        {
            Console.WriteLine("Помилка: бал має бути від 0 до 100!");
            return;
        }
        double oldGrade = _averageGrade;
        AverageGrade = newGrade;
        GradeChangeCount++;
        AverageGradeChanged?.Invoke(this, new GradeChangedEventArgs(this, oldGrade, AverageGrade));
        Console.WriteLine($"Бал оновлено: {oldGrade} → {AverageGrade}");
    }

    public bool IsExcellent() => AverageGrade >= 90;
    public bool IsFailing() => AverageGrade < 60 && AverageGrade > 0;

    public bool ContainsKeyword(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword)) return false;
        return FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
               Notes.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
               RecordBookNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase);
    }

    public int CalculateAge() => Age;
    public int GetYearsToGraduation() => Math.Max(0, 4 - YearOfStudy);

    private string GetStatusText() => Status switch
    {
        StudentStatus.Active => "Активний",
        StudentStatus.AcademicLeave => "Академічна відпустка",
        StudentStatus.Expelled => "Відрахований",
        StudentStatus.Graduated => "Випускник",
        _ => "Невідомо"
    };

    public string GetFormattedInfo(bool detailed = false)
    {
        var sb = new StringBuilder();
        if (detailed)
        {
            sb.AppendLine("\n" + new string('=', 55));
            sb.AppendLine("  ІНФОРМАЦІЯ ПРО СТУДЕНТА");
            sb.AppendLine(new string('=', 55));
            sb.AppendLine($"  ПІБ:               {FullName}");
            sb.AppendLine($"  Група:             {Group}");
            sb.AppendLine($"  Дата народження:   {DateOfBirth:dd.MM.yyyy}");
            sb.AppendLine($"  Вік:               {Age} років");
            sb.AppendLine($"  Залікова книжка:   {RecordBookNumber}");
            sb.AppendLine($"  Email:             {PersonalEmail}");
            sb.AppendLine($"  Дата зарахування:  {EnrollmentDate:dd.MM.yyyy}");
            sb.AppendLine($"  Курс:              {YearOfStudy}");
            sb.AppendLine($"  Статус:            {GetStatusText()}");
            sb.AppendLine($"  Середній бал:      {AverageGrade}");
            sb.AppendLine($"  Оцінка змінена:    {GradeChangeCount} разів");

            sb.AppendLine($"  --- Оцінки за лабораторні ---");
            for (int i = 0; i < LabGrades.Length; i++)
            {
                string gradeStr = LabGrades[i] == 0 ? "не здано" : LabGrades[i].ToString();
                sb.AppendLine($"  Лаб.{i + 1,2}: {gradeStr}");
            }
            sb.AppendLine($"  Середній бал (лаби): {GetAverageLabGrade()}");

            if (AssignedPortRow >= 0)
                sb.AppendLine($"  Лабораторне місце: порт [{AssignedPortRow},{AssignedPortCol}]");

            if (!string.IsNullOrWhiteSpace(Notes))
                sb.AppendLine($"  Нотатки: {Notes}");

            sb.AppendLine(new string('=', 55));

            if (IsExcellent()) sb.AppendLine("  ★ ВІДМІННИК!");
            else if (IsFailing()) sb.AppendLine("  ⚠ ЗАГРОЗА ВІДРАХУВАННЯ (бал < 60)");
        }
        else
        {
            sb.Append($"{FullName} | Залікова: {RecordBookNumber} | Бал: {AverageGrade} | {GetStatusText()}");
        }
        return sb.ToString();
    }

    public void ShowDetailedInfo()
    {
        Console.Write(GetFormattedInfo(true));
    }

    public override string ToString()
    {
        return $"{FullName} | Залікова: {RecordBookNumber} | Бал: {AverageGrade} | Прогрес: {CourseProgress}% | {GetStatusText()}";
    }

    // Comparison Operators (by AverageGrade and CourseProgress)
    public static bool operator >(Student s1, Student s2)
    {
        if (s1.AverageGrade != s2.AverageGrade) return s1.AverageGrade > s2.AverageGrade;
        return s1.CourseProgress > s2.CourseProgress;
    }

    public static bool operator <(Student s1, Student s2)
    {
        if (s1.AverageGrade != s2.AverageGrade) return s1.AverageGrade < s2.AverageGrade;
        return s1.CourseProgress < s2.CourseProgress;
    }

    public static bool operator >=(Student s1, Student s2) => !(s1 < s2);
    public static bool operator <=(Student s1, Student s2) => !(s1 > s2);

    public static bool operator ==(Student? s1, Student? s2)
    {
        if (ReferenceEquals(s1, s2)) return true;
        if (s1 is null || s2 is null) return false;
        return s1.RecordBookNumber == s2.RecordBookNumber;
    }

    public static bool operator !=(Student? s1, Student? s2) => !(s1 == s2);

    // Operator + for "team" profile
    public static Student operator +(Student s1, Student s2)
    {
        string teamName = $"Команда: {s1.FullName.Split(' ')[0]} & {s2.FullName.Split(' ')[0]}";
        var teamStudent = new Student(teamName, DateTime.Now, "000", DateTime.Now)
        {
            Group = s1.Group,
            AverageGrade = Math.Round((s1.AverageGrade + s2.AverageGrade) / 2, 1),
            CourseProgress = (s1.CourseProgress + s2.CourseProgress) / 2,
            Notes = $"Сформовано з {s1.FullName} та {s2.FullName}"
        };
        return teamStudent;
    }

    public override bool Equals(object? obj) => obj is Student s && s == this;
    public override int GetHashCode() => RecordBookNumber.GetHashCode();

    // ICloneable
    public object Clone()
    {
        Student clone = new Student(FullName, DateOfBirth, RecordBookNumber, EnrollmentDate)
        {
            Group = this.Group,
            Status = this.Status,
            Notes = this.Notes,
            AssignedPortRow = this.AssignedPortRow,
            AssignedPortCol = this.AssignedPortCol
        };
        clone.PersonalEmail = this.PersonalEmail;
        clone._averageGrade = this._averageGrade;
        clone.LabGrades = (byte[])this.LabGrades.Clone();
        return clone;
    }

    public override decimal CalculateScholarship()
    {
        if (AverageGrade >= 90) return 2000m;
        if (AverageGrade >= 75) return 1500m;
        return 0m;
    }

    public StudentRecord GetRecord()
    {
        return new StudentRecord(RecordBookNumber, FullName, AverageGrade);
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()} | Залікова: {RecordBookNumber} | Середній бал: {AverageGrade} | Статус: {GetStatusText()}";
    }
}
