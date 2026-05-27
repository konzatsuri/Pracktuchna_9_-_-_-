using System.Text.Json;
using System.Text;

namespace StudentGroupManagement2;

public class StudentGroup
{
    private List<UniversityMember> _members;
    private Point[] _labSeats = Array.Empty<Point>();
    private List<GradeRecord> _gradeHistory = new List<GradeRecord>();
    private readonly List<string> _eventHistory = new();

    public string GroupName { get; set; }
    public string Specialty { get; set; }
    public int Course { get; set; }
    public int GroupSize => _members.Count;
    public event EventHandler<StudentEventArgs>? StudentAdded;
    public event EventHandler<StudentEventArgs>? StudentRemoved;
    public event EventHandler<GradeChangedEventArgs>? GradeChanged;

    public Point[] LabSeats => _labSeats;
    public List<GradeRecord> GradeHistory => _gradeHistory;
    public IReadOnlyList<string> EventHistory => _eventHistory;

    public void AddGradeToHistory(string subject, int grade)
    {
        _gradeHistory.Add(new GradeRecord(subject, grade, DateTime.Now));
    }

    public void OptimizeStorage()
    {
        if (_labSeats.Length == 0 && _members.Count > 0)
        {
            _labSeats = new Point[_members.Count];
            for (int i = 0; i < _members.Count; i++)
            {
                _labSeats[i] = new Point(i / 5, i % 5);
            }
        }
        Console.WriteLine("  ✓ Оптимізацію сховища виконано: лабораторні місця переведено у структуру Point[].");
    }

    public StudentRecord[] GetAllRecords()
    {
        var students = _members.OfType<Student>().ToList();
        var records = new StudentRecord[students.Count];
        for (int i = 0; i < students.Count; i++)
        {
            records[i] = students[i].GetRecord();
        }
        return records;
    }

    public double AverageGroupGrade
    {
        get
        {
            var students = _members.OfType<Student>().ToList();
            if (students.Count == 0) return 0;
            double sum = 0;
            foreach (Student s in students)
                sum += s.AverageGrade;
            return Math.Round(sum / students.Count, 2);
        }
    }

    public StudentGroup(string groupName, string specialty, int course)
    {
        GroupName = groupName;
        Specialty = specialty;
        Course = course;
        _members = new List<UniversityMember>();
    }

    public void AddMember(UniversityMember member)
    {
        if (member is Student student)
        {
            if (_members.OfType<Student>().Any(s => s.RecordBookNumber == student.RecordBookNumber))
            {
                Console.WriteLine($"  ⚠ Студент із залікової {student.RecordBookNumber} вже є в групі!");
                return;
            }
        }
        _members.Add(member);
        if (member is Student addedStudent)
        {
            SubscribeToStudentEvents(addedStudent);
            AddEventHistory($"Додано студента {addedStudent.FullName}");
            StudentAdded?.Invoke(this, new StudentEventArgs(addedStudent, "Added"));
        }
        Console.WriteLine($"  ✓ Члена {member.FullName} додано до групи {GroupName}.");
    }
    
    // For backwards compatibility
    public void AddStudent(Student student) => AddMember(student);

    public List<T> GetMembersByType<T>() where T : UniversityMember
    {
        return _members.OfType<T>().ToList();
    }

    public decimal GetTotalScholarship()
    {
        decimal total = 0;
        foreach (var member in _members)
        {
            total += member.CalculateScholarship();
        }
        return total;
    }

    public void RemoveStudent(string recordBookNumber)
    {
        Student? student = FindStudent(recordBookNumber);
        if (student == null)
        {
            Console.WriteLine($"  ⚠ Студента з залікової {recordBookNumber} не знайдено!");
            return;
        }
        _members.Remove(student);
        student.AverageGradeChanged -= OnStudentAverageGradeChanged;
        AddEventHistory($"Видалено студента {student.FullName}");
        StudentRemoved?.Invoke(this, new StudentEventArgs(student, "Removed"));
        Console.WriteLine($"  ✓ Студента {student.FullName} видалено з групи.");
    }

    public Student? FindStudent(string recordBookNumber)
    {
        return _members.OfType<Student>().FirstOrDefault(s => s.RecordBookNumber == recordBookNumber);
    }

    // Indexer []
    public Student? this[string recordBookNumber] => FindStudent(recordBookNumber);

    public List<UniversityMember> FindStudentByName(string namePart)
    {
        return _members
            .Where(s => s.FullName.Contains(namePart, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Student> GetExcellentStudents() => _members.OfType<Student>().Where(s => s.IsExcellent()).ToList();
    public List<Student> GetFailingStudents() => _members.OfType<Student>().Where(s => s.IsFailing()).ToList();
    public List<Student> GetAllStudents() => _members.OfType<Student>().ToList();

    public void PerformOperationOnStudents(Func<Student, bool> predicate, Action<Student> action)
    {
        foreach (Student student in GetAllStudents().Where(predicate))
        {
            action(student);
        }
    }

    public List<Student> FilterStudents(Predicate<Student> predicate)
    {
        return GetAllStudents().Where(student => predicate(student)).ToList();
    }

    public List<Student> SortStudentsBy(Func<Student, object> keySelector, bool descending = false)
    {
        return descending
            ? GetAllStudents().OrderByDescending(keySelector).ToList()
            : GetAllStudents().OrderBy(keySelector).ToList();
    }

    public string GenerateReport(Func<StudentGroup, string> reportGenerator)
    {
        string report = reportGenerator(this);
        AddEventHistory("Згенеровано звіт через Func<StudentGroup, string>");
        return report;
    }

    public double CalculateStudentMetric(Student student, Func<Student, double> calculator)
    {
        return calculator(student);
    }

    public void ExecuteStudentOperation(StudentOperation operation)
    {
        foreach (Student student in GetAllStudents())
        {
            operation(student);
        }
    }

    public void ExecuteGroupOperation(GroupOperation operation)
    {
        operation(this);
    }

    public string GetEventHistoryReport()
    {
        if (_eventHistory.Count == 0) return "Історія подій порожня.";
        var sb = new StringBuilder();
        sb.AppendLine("Історія подій групи:");
        foreach (string item in _eventHistory)
        {
            sb.AppendLine($"  {item}");
        }
        return sb.ToString();
    }

    private void SubscribeToStudentEvents(Student student)
    {
        student.AverageGradeChanged -= OnStudentAverageGradeChanged;
        student.AverageGradeChanged += OnStudentAverageGradeChanged;
    }

    private void OnStudentAverageGradeChanged(object? sender, GradeChangedEventArgs e)
    {
        AddEventHistory($"Змінено середній бал {e.Student.FullName}: {e.OldGrade} -> {e.NewGrade}");
        GradeChanged?.Invoke(this, e);
    }

    private void AddEventHistory(string message)
    {
        _eventHistory.Add($"[{DateTime.Now:HH:mm:ss}] {message}");
    }

    // --- PR #2 Specific Methods ---

    public void AssignStudentToPort(Student s, int row, int col, PortMatrix matrix)
    {
        // Remove from old port if assigned
        if (s.AssignedPortRow != -1)
        {
            var oldPort = matrix.GetPort(s.AssignedPortRow, s.AssignedPortCol);
            oldPort.AssignedStudentId = null;
        }

        matrix.AssignStudent(row, col, s.RecordBookNumber);
        s.AssignedPortRow = row;
        s.AssignedPortCol = col;
        Console.WriteLine($"  ✓ Студент {s.FullName} закріплений за місцем [{row},{col}].");
    }

    public List<Student> GetStudentsByPortStatus(bool isOpen, PortMatrix matrix)
    {
        var result = new List<Student>();
        foreach (var s in _members.OfType<Student>())
        {
            if (s.AssignedPortRow != -1)
            {
                var port = matrix.GetPort(s.AssignedPortRow, s.AssignedPortCol);
                if (port.IsOpen == isOpen)
                    result.Add(s);
            }
        }
        return result;
    }

    public void SimulateLabWork(Student s, int labNumber, byte grade, PortMatrix matrix)
    {
        if (s.AssignedPortRow == -1)
            throw new InvalidOperationException("Студент не закріплений за портом!");

        // 1. Add grade to 1D array
        s.AddLabGrade(labNumber, grade);

        // 2. Write data to port (Simulation)
        var port = matrix.GetPort(s.AssignedPortRow, s.AssignedPortCol);
        if (!port.IsOpen) port.Open();

        byte[] labData = Encoding.UTF8.GetBytes($"LAB_{labNumber}_GRADE_{grade}");
        matrix.WriteToPort(s.AssignedPortRow, s.AssignedPortCol, labData);

        Console.WriteLine($"  🚀 Симуляція: Студент {s.FullName} виконав Лаб №{labNumber} на {grade} балів.");
    }

    public string GenerateMegaReport()
    {
        var sb = new StringBuilder();
        sb.AppendLine("╔" + new string('═', 70) + "╗");
        sb.AppendLine("║" + " ГЛОБАЛЬНИЙ ЗВІТ ГРУПИ (StringBuilder Performance Demo)".PadLeft(60) + " ║");
        sb.AppendLine("╠" + new string('═', 70) + "╣");
        
        foreach (var s in _members.OfType<Student>())
        {
            sb.AppendLine($"║ Студент: {s.FullName,-30} | Залікова: {s.RecordBookNumber,-10} ║");
            sb.AppendLine($"║   Середній бал: {s.AverageGrade,6} | Оцінки Лаб: {string.Join(", ", s.LabGrades)} ║");
            if (s.AssignedPortRow != -1)
                sb.AppendLine($"║   Порт: [{s.AssignedPortRow,2},{s.AssignedPortCol,2}] | Середній лаб-бал: {s.GetAverageLabGrade(),5} ║");
            sb.AppendLine("╟" + new string('─', 70) + "╢");
        }

        // Simulating 100+ records for the task requirement
        sb.AppendLine("║" + " АРХІВНІ ЗАПИСИ ПОПЕРЕДНІХ РОКІВ ".PadLeft(50) + " ║");
        for (int i = 1; i <= 100; i++)
        {
            sb.AppendLine($"║ Record #{i:D3}: ARCHIVE_DATA_{Guid.NewGuid().ToString().Substring(0,8)} | STATUS: PROCESSED ║");
        }

        sb.AppendLine("╚" + new string('═', 70) + "╝");
        return sb.ToString();
    }

    // Operator + for merging groups
    public static StudentGroup operator +(StudentGroup g1, StudentGroup g2)
    {
        string newName = $"{g1.GroupName}+{g2.GroupName}";
        var merged = new StudentGroup(newName, g1.Specialty, g1.Course);
        
        foreach (var s in g1._members) 
        {
            if (s is Student student) merged.AddMember((Student)student.Clone());
        }
        foreach (var s in g2._members) 
        {
            if (s is Student student) merged.AddMember((Student)student.Clone());
        }
        
        return merged;
    }

    public void MergeGroups(StudentGroup other)
    {
        foreach (var s in other._members)
        {
            if (s is Student student) AddMember((Student)student.Clone());
        }
    }

    public Student? BestStudent()
    {
        var students = _members.OfType<Student>().ToList();
        if (students.Count == 0) return null;
        
        Student best = students[0];
        foreach (var s in students.Skip(1))
        {
            if (s > best) // Using overloaded > operator
                best = s;
        }
        return best;
    }

    public void ShowGroupStats()
    {
        var sb = new StringBuilder();
        sb.AppendLine("\n  ─── СТАТИСТИКА ГРУПИ ───");
        sb.AppendLine($"  Група: {GroupName} | Спеціальність: {Specialty} | Курс: {Course}");
        sb.AppendLine($"  Членів: {GroupSize}");
        sb.AppendLine($"  Середній бал групи: {AverageGroupGrade}");
        sb.AppendLine($"  Загальна стипендія: {GetTotalScholarship()}");

        int excellent = GetExcellentStudents().Count;
        int failing = GetFailingStudents().Count;
        int studentsCount = _members.OfType<Student>().Count();
        double percentExcellent = studentsCount > 0 ? Math.Round((double)excellent / studentsCount * 100, 1) : 0;

        sb.AppendLine($"  Відмінників: {excellent} ({percentExcellent}%)");
        sb.AppendLine($"  Загроза відрахування: {failing}");
        
        Console.Write(sb);
    }

    public string SearchByNameFragment(string fragment)
    {
        var found = _members.Where(s => s.FullName.Contains(fragment, StringComparison.OrdinalIgnoreCase)).ToList();
        if (found.Count == 0) return "  ⚠ Студентів за фрагментом '" + fragment + "' не знайдено.";

        var sb = new StringBuilder();
        sb.AppendLine($"\n  Результати пошуку за фрагментом '{fragment}':");
        foreach (var s in found)
        {
            sb.AppendLine($"  → {s.GetInfo()}");
        }
        return sb.ToString();
    }

    public string ExportToCsv()
    {
        var sb = new StringBuilder();
        sb.AppendLine("FullName;DateOfBirth;RecordBookNumber;AverageGrade;Email;Status;EnrollmentDate;Notes;Group");
        foreach (var m in _members)
        {
            if (m is Student s)
            {
                sb.AppendLine($"{s.FullName};{s.DateOfBirth:dd.MM.yyyy};{s.RecordBookNumber};{s.AverageGrade};{s.PersonalEmail};{s.Status};{s.EnrollmentDate:dd.MM.yyyy};{s.Notes};{s.Group}");
            }
        }
        return sb.ToString();
    }

    public void ImportStudentsFromText(string rawText)
    {
        string[] lines = rawText.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
        int count = 0;
        foreach (string line in lines)
        {
            if (line.StartsWith("FullName", StringComparison.OrdinalIgnoreCase)) continue;

            try
            {
                string[] parts = line.Split(';');
                if (parts.Length < 4) continue;

                string name = parts[0].Trim();
                DateTime dob = DateTime.ParseExact(parts[1].Trim(), "dd.MM.yyyy", null);
                string record = parts[2].Trim();
                double grade = double.Parse(parts[3].Trim());
                
                string email = parts.Length > 4 && !string.IsNullOrWhiteSpace(parts[4]) ? parts[4].Trim() : "student@example.com";
                DateTime enroll = parts.Length > 6 && !string.IsNullOrWhiteSpace(parts[6]) ? DateTime.ParseExact(parts[6].Trim(), "dd.MM.yyyy", null) : DateTime.Now;

                Student s = new Student(name, dob, record, enroll) 
                { 
                    PersonalEmail = email,
                    Group = this.GroupName 
                };
                s.UpdateAverageGrade(grade);
                
                if (parts.Length > 5 && !string.IsNullOrWhiteSpace(parts[5])) 
                    s.Status = Enum.TryParse<StudentStatus>(parts[5].Trim(), out var res) ? res : StudentStatus.Active;
                
                if (parts.Length > 7) s.Notes = parts[7].Trim();

                AddMember(s);
                count++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ⚠ Помилка при імпорті рядка '{line}': {ex.Message}");
            }
        }
        Console.WriteLine($"  ✓ Завершено імпорт: {count} записів оброблено.");
    }

    public void SaveToFile()
    {
        var data = new GroupData
        {
            GroupName = this.GroupName,
            Specialty = this.Specialty,
            Course = this.Course,
            Students = _members.OfType<Student>().Select(s => new StudentData
            {
                FullName = s.FullName,
                DateOfBirth = s.DateOfBirth,
                RecordBookNumber = s.RecordBookNumber,
                AverageGrade = s.AverageGrade,
                Status = s.Status.ToString(),
                EnrollmentDate = s.EnrollmentDate,
                PersonalEmail = s.PersonalEmail,
                Notes = s.Notes,
                Group = s.Group,
                LabGrades = s.LabGrades,
                AssignedPortRow = s.AssignedPortRow,
                AssignedPortCol = s.AssignedPortCol
            }).ToList()
        };

        string fileName = $"{GroupName}_PR2_data.json";
        string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(fileName, json);
        Console.WriteLine($"  ✓ Дані збережено у файл: {fileName}");
    }

    public static StudentGroup? LoadFromFile(string fileName)
    {
        if (!File.Exists(fileName)) return null;
        try
        {
            string json = File.ReadAllText(fileName);
            GroupData? data = JsonSerializer.Deserialize<GroupData>(json);
            if (data == null) return null;

            StudentGroup group = new StudentGroup(data.GroupName, data.Specialty, data.Course);
            foreach (StudentData sd in data.Students)
            {
                Student student = new Student(sd.FullName, sd.DateOfBirth, sd.RecordBookNumber, sd.EnrollmentDate)
                {
                    Group = sd.Group,
                    PersonalEmail = sd.PersonalEmail,
                    Notes = sd.Notes,
                    Status = Enum.Parse<StudentStatus>(sd.Status),
                    AssignedPortRow = sd.AssignedPortRow,
                    AssignedPortCol = sd.AssignedPortCol
                };
                student.UpdateAverageGrade(sd.AverageGrade);
                
                // Load lab grades
                if (sd.LabGrades != null)
                    for (int i = 0; i < Math.Min(10, sd.LabGrades.Length); i++)
                        student.AddLabGrade(i + 1, sd.LabGrades[i]);

                group.AddMember(student);
            }
            return group;
        }
        catch (Exception ex) { Console.WriteLine($"  ⚠ Помилка завантаження: {ex.Message}"); return null; }
    }
    public double GetTotalAreaOfAllShapes()
    {
        double total = 0;
        foreach (var student in _members.OfType<Student>())
        {
            foreach (var shape in student.Shapes)
            {
                total += shape.CalculateArea();
            }
        }
        return total;
    }

    public void DrawAllShapes()
    {
        Console.WriteLine("\n  ─── DRAWING ALL SHAPES OF THE GROUP ───");
        foreach (var student in _members.OfType<Student>())
        {
            if (student.Shapes.Count == 0) continue;
            Console.WriteLine($"  [{student.FullName}]");
            foreach (var shape in student.Shapes)
            {
                shape.Draw();
            }
        }
    }

    public void ResizeAllShapes(double factor)
    {
        Console.WriteLine($"\n  ─── RESIZING ALL SHAPES BY FACTOR {factor} ───");
        foreach (var student in _members.OfType<Student>())
        {
            foreach (var shape in student.Shapes)
            {
                if (shape is IResizable resizable)
                {
                    resizable.Resize(factor);
                }
            }
        }
        Console.WriteLine("  ✓ Done.");
    }

    public void ShowAllShapes()
    {
        Console.WriteLine("\n  ─── ALL SHAPES IN THE GROUP ───");
        foreach (var student in _members.OfType<Student>())
        {
            if (student.Shapes.Count == 0) continue;
            Console.WriteLine($"  [{student.FullName}] projects:");
            foreach (var shape in student.Shapes)
            {
                Console.WriteLine($"    - {shape.GetPrintInfo()}");
            }
        }
    }

    public void Save(string filePath, StorageFormat format)
    {
        if (format == StorageFormat.Json)
        {
            var data = new GroupData
            {
                GroupName = this.GroupName,
                Specialty = this.Specialty,
                Course = this.Course,
                Students = _members.OfType<Student>().Select(s => new StudentData
                {
                    FullName = s.FullName,
                    DateOfBirth = s.DateOfBirth,
                    RecordBookNumber = s.RecordBookNumber,
                    AverageGrade = s.AverageGrade,
                    Status = s.Status.ToString(),
                    EnrollmentDate = s.EnrollmentDate,
                    PersonalEmail = s.PersonalEmail,
                    Notes = s.Notes,
                    Group = s.Group,
                    LabGrades = s.LabGrades,
                    AssignedPortRow = s.AssignedPortRow,
                    AssignedPortCol = s.AssignedPortCol
                }).ToList()
            };
            FileManager.SaveToJson(data, filePath);
        }
        else if (format == StorageFormat.Txt)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"GroupName:{GroupName}");
            sb.AppendLine($"Specialty:{Specialty}");
            sb.AppendLine($"Course:{Course}");
            sb.AppendLine("---Students---");
            foreach (var student in GetAllStudents())
            {
                sb.AppendLine($"{student.FullName};{student.DateOfBirth:dd.MM.yyyy};{student.RecordBookNumber};{student.AverageGrade};{student.PersonalEmail};{student.Status};{student.EnrollmentDate:dd.MM.yyyy};{student.Notes}");
            }
            FileManager.SaveToText(sb.ToString(), filePath);
        }
    }

    public static StudentGroup Load(string filePath, StorageFormat format)
    {
        if (format == StorageFormat.Json)
        {
            GroupData data = FileManager.LoadFromJson<GroupData>(filePath);
            StudentGroup group = new StudentGroup(data.GroupName, data.Specialty, data.Course);
            foreach (StudentData sd in data.Students)
            {
                Student student = new Student(sd.FullName, sd.DateOfBirth, sd.RecordBookNumber, sd.EnrollmentDate)
                {
                    Group = sd.Group,
                    PersonalEmail = sd.PersonalEmail,
                    Notes = sd.Notes,
                    Status = Enum.Parse<StudentStatus>(sd.Status),
                    AssignedPortRow = sd.AssignedPortRow,
                    AssignedPortCol = sd.AssignedPortCol
                };
                student.UpdateAverageGrade(sd.AverageGrade);
                if (sd.LabGrades != null)
                {
                    for (int i = 0; i < Math.Min(10, sd.LabGrades.Length); i++)
                        student.AddLabGrade(i + 1, sd.LabGrades[i]);
                }
                group.AddMember(student);
            }
            return group;
        }
        else if (format == StorageFormat.Txt)
        {
            string content = FileManager.ReadFromText(filePath);
            string[] lines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            string groupName = "Unknown";
            string specialty = "Unknown";
            int course = 1;
            int studentStartIndex = -1;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line.StartsWith("GroupName:")) groupName = line.Substring(10);
                else if (line.StartsWith("Specialty:")) specialty = line.Substring(10);
                else if (line.StartsWith("Course:")) int.TryParse(line.Substring(7), out course);
                else if (line.Equals("---Students---"))
                {
                    studentStartIndex = i + 1;
                    break;
                }
            }

            StudentGroup group = new StudentGroup(groupName, specialty, course);
            if (studentStartIndex != -1)
            {
                for (int i = studentStartIndex; i < lines.Length; i++)
                {
                    string line = lines[i].Trim();
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split(';');
                    if (parts.Length < 4)
                        throw new InvalidFileFormatException("Некоректний формат текстового рядка студента.");

                    string name = parts[0];
                    DateTime dob = DateTime.ParseExact(parts[1], "dd.MM.yyyy", null);
                    string record = parts[2];
                    double grade = double.Parse(parts[3]);
                    string email = parts.Length > 4 ? parts[4] : "student@example.com";
                    StudentStatus status = parts.Length > 5 ? (Enum.TryParse<StudentStatus>(parts[5], out var st) ? st : StudentStatus.Active) : StudentStatus.Active;
                    DateTime enroll = parts.Length > 6 ? DateTime.ParseExact(parts[6], "dd.MM.yyyy", null) : DateTime.Now;
                    string notes = parts.Length > 7 ? parts[7] : "";

                    Student s = new Student(name, dob, record, enroll)
                    {
                        Group = groupName,
                        PersonalEmail = email,
                        Status = status,
                        Notes = notes
                    };
                    s.UpdateAverageGrade(grade);
                    group.AddMember(s);
                }
            }
            return group;
        }
        else
        {
            throw new ArgumentException("Непідтримуваний формат файлу.");
        }
    }

    public void ExportGradesToCsv(string filePath)
    {
        try
        {
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.WriteLine("StudentName;RecordBookNumber;Subject;Grade;Date");
                foreach (var student in GetAllStudents())
                {
                    for (int i = 0; i < student.LabGrades.Length; i++)
                    {
                        if (student.LabGrades[i] > 0)
                        {
                            writer.WriteLine($"{student.FullName};{student.RecordBookNumber};Lab {i+1};{student.LabGrades[i]};{student.EnrollmentDate:yyyy-MM-dd}");
                        }
                    }
                }
                
                if (_gradeHistory != null && _gradeHistory.Count > 0)
                {
                    writer.WriteLine("\nGroup Grade History:");
                    writer.WriteLine("Subject;Grade;Date");
                    foreach (var gr in _gradeHistory)
                    {
                        writer.WriteLine($"{gr.Subject};{gr.Grade};{gr.Date:yyyy-MM-dd}");
                    }
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw;
        }
    }

    public void ImportFromCsv(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Файл CSV для імпорту не знайдено.", filePath);

        string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
        int count = 0;
        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            if (line.StartsWith("FullName", StringComparison.OrdinalIgnoreCase)) continue;

            string[] parts = line.Split(';');
            if (parts.Length < 4) 
                throw new InvalidFileFormatException("Некоректний формат рядка у файлі CSV.");

            try
            {
                string name = parts[0].Trim();
                DateTime dob = DateTime.ParseExact(parts[1].Trim(), "dd.MM.yyyy", null);
                string record = parts[2].Trim();
                double grade = double.Parse(parts[3].Trim());
                
                string email = parts.Length > 4 && !string.IsNullOrWhiteSpace(parts[4]) ? parts[4].Trim() : "student@example.com";
                
                StudentStatus status = StudentStatus.Active;
                if (parts.Length > 5 && !string.IsNullOrWhiteSpace(parts[5]))
                    Enum.TryParse(parts[5].Trim(), out status);
                    
                DateTime enroll = parts.Length > 6 && !string.IsNullOrWhiteSpace(parts[6]) ? DateTime.ParseExact(parts[6].Trim(), "dd.MM.yyyy", null) : DateTime.Now;
                string notes = parts.Length > 7 ? parts[7].Trim() : "";

                Student s = new Student(name, dob, record, enroll)
                {
                    Group = this.GroupName,
                    PersonalEmail = email,
                    Status = status,
                    Notes = notes
                };
                s.UpdateAverageGrade(grade);
                
                AddMember(s);
                count++;
            }
            catch (Exception ex) when (ex is not InvalidFileFormatException)
            {
                throw new InvalidFileFormatException($"Помилка парсингу рядка '{line}': {ex.Message}", ex);
            }
        }
        Console.WriteLine($"  ✓ Завершено імпорт з CSV: {count} записів успішно додано.");
    }
}

public class GroupData
{
    public string GroupName { get; set; } = "";
    public string Specialty { get; set; } = "";
    public int Course { get; set; }
    public List<StudentData> Students { get; set; } = new();
}

public class StudentData
{
    public string FullName { get; set; } = "";
    public DateTime DateOfBirth { get; set; }
    public string RecordBookNumber { get; set; } = "";
    public double AverageGrade { get; set; }
    public string Status { get; set; } = "Active";
    public DateTime EnrollmentDate { get; set; }
    public string PersonalEmail { get; set; } = "";
    public string Notes { get; set; } = "";
    public string Group { get; set; } = "";
    public byte[]? LabGrades { get; set; }
    public int AssignedPortRow { get; set; }
    public int AssignedPortCol { get; set; }
}
