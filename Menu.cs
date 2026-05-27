using System.Text;

namespace StudentGroupManagement2;

public class Menu
{
    private StudentGroup _group;
    private PortMatrix _matrix;
    private AdvancedLogger _logger;
    private TextProcessor _textProcessor;
    private NotificationSystem _notifications;

    public Menu()
    {
        _logger = new AdvancedLogger();
        _group = new StudentGroup("КІ-22", "Комп'ютерна інженерія", 2);
        _matrix = new PortMatrix(_logger);
        _textProcessor = new TextProcessor();
        _notifications = new NotificationSystem();
        WireDelegateEvents();
        
        // Створення обов'язкових папок
        Directory.CreateDirectory("Backups");
        Directory.CreateDirectory("Reports");
        Directory.CreateDirectory("Logs");
    }

    public void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        bool running = true;
        while (running)
        {
            ShowMainMenu();
            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1": AddStudent(); break;
                    case "2": RemoveStudent(); break;
                    case "3": ShowAllStudents(); break;
                    case "4": SearchStudent(); break;
                    case "5": EditStudent(); break;
                    case "6": ShowExcellentAndFailing(); break;
                    case "7": ShowStatistics(); break;
                    case "8": _group.SaveToFile(); break;
                    case "9": LoadGroup(); break;
                    case "10": SearchByFragment(); break;
                    case "11": Console.WriteLine(_textProcessor.BuildGroupReport(_group)); break;
                    case "12": NormalizeAllNotes(); break;
                    case "13": CheckPalindromesInNotes(); break;
                    case "14": ExportCsv(); break;
                    case "15": ImportFromText(); break;
                    case "16": ShowLogs(); break;
                    case "17": RunPerformanceBenchmark(); break;
                    case "18": TextProcessingSubMenu(); break;
                    case "19": CompareTwoStudents(); break;
                    case "20": MergeTwoGroups(); break;
                    case "21": DemoVector(); break;
                    case "22": DemoGradePoint(); break;
                    case "23": FindBestStudent(); break;
                    case "24": RunOperatorTests(); break;
                    case "25": AddStudent(); break;
                    case "26": AddSpecificStudent(); break;
                    case "27": ShowAllUniversityMembers(); break;
                    case "28": CalculateTotalScholarship(); break;
                    case "29": ShowSpecificType(); break;
                    case "30": TestHierarchy(); break;
                    case "31": AddShapeToStudent(); break;
                    case "32": _group.ShowAllShapes(); break;
                    case "33": Console.WriteLine($"\n  Загальна площа всіх фігур: {_group.GetTotalAreaOfAllShapes():F2}"); break;
                    case "34": ResizeShapes(); break;
                    case "35": _group.DrawAllShapes(); break;
                    case "36": ShowPrintableShapes(); break;
                    case "37": DemoDynamicBinding(); break;
                    case "38": DemoStructures(); break;
                    case "39": PerformanceTest.Run(); break;
                    case "40": StudentToRecord(); break;
                    case "41": ShowGradeHistory(); break;
                    case "42": TestEqualsAndIEquatable(); break;
                    case "43": _group.OptimizeStorage(); break;
                    case "44": SaveGroupToJson(); break;
                    case "45": LoadGroupFromJson(); break;
                    case "46": ExportToCsv(); break;
                    case "47": SaveReportToText(); break;
                    case "48": CreateBackup(); break;
                    case "49": ViewBackups(); break;
                    case "50": ImportFromCsv(); break;
                    case "51": ClearOldBackups(); break;
                    case "52": TestExceptionHandling(); break;
                    case "53": AddStudentAddedHandler(); break;
                    case "54": ApplyPredicateFilter(); break;
                    case "55": ExecuteActionOnStudents(); break;
                    case "56": GenerateReportWithFunc(); break;
                    case "57": DemonstrateEvents(); break;
                    case "58": SortStudentsWithLambdas(); break;
                    case "59": TestCallbacks(); break;
                    case "60": ShowDelegateEventHistory(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("  ⚠ Невірний вибір!"); break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ❌ Помилка: {ex.Message}");
            }

            if (running)
            {
                Console.WriteLine("\n  Натисніть Enter щоб продовжити...");
                Console.ReadLine();
            }
        }
    }

    private void ShowMainMenu()
    {
        var sb = new StringBuilder();
        sb.Clear();
        sb.AppendLine("\n  ╔══════════════════════════════════════════════════════════╗");
        sb.AppendLine($"  ║   ГРУПА: {_group.GroupName,-10} | Студентів: {_group.GroupSize,-3} | ПРАКТИЧНА №9 ║");
        sb.AppendLine("  ╠══════════════════════════════════════════════════════════╣");
        sb.AppendLine("  ║ 1.  Додати студента                                      ║");
        sb.AppendLine("  ║ 2.  Видалити студента                                    ║");
        sb.AppendLine("  ║ 3.  Вивести всіх студентів                               ║");
        sb.AppendLine("  ║ 4.  Пошук студента (залікова)                            ║");
        sb.AppendLine("  ║ 5.  Редагування даних студента                           ║");
        sb.AppendLine("  ║ 6.  Відмінники / ті, хто має < 60 балів                  ║");
        sb.AppendLine("  ║ 7.  Статистика групи                                     ║");
        sb.AppendLine("  ║ 8.  Зберегти дані                                        ║");
        sb.AppendLine("  ║ 9.  Завантажити дані                                     ║");
        sb.AppendLine("  ║ 10. Пошук за фрагментом ПІБ                              ║");
        sb.AppendLine("  ║ 11. Згенерувати повний звіт групи (StringBuilder)        ║");
        sb.AppendLine("  ║ 12. Нормалізувати нотатки всіх студентів                 ║");
        sb.AppendLine("  ║ 13. Перевірити паліндроми в нотатках                     ║");
        sb.AppendLine("  ║ 14. Експорт групи у CSV                                  ║");
        sb.AppendLine("  ║ 15. Імпорт студентів з текстового блоку                  ║");
        sb.AppendLine("  ║ 16. Переглянути логи системи                             ║");
        sb.AppendLine("  ║ 17. Порівняти продуктивність string vs StringBuilder     ║");
        sb.AppendLine("  ║ 18. Обробка тексту (реверс, підрахунок слів тощо)        ║");
        sb.AppendLine("  ║ 19. Порівняти двох студентів (>, <, ==)                  ║");
        sb.AppendLine("  ║ 20. Об'єднати дві групи (оператор +)                     ║");
        sb.AppendLine("  ║ 21. Демонстрація класу Vector                            ║");
        sb.AppendLine("  ║ 22. Демонстрація класу GradePoint                        ║");
        sb.AppendLine("  ║ 23. Знайти найкращого студента                           ║");
        sb.AppendLine("  ║ 24. Тестування всіх перевантажених операторів            ║");
        sb.AppendLine("  ║ 25. Додати звичайного студента                           ║");
        sb.AppendLine("  ║ 26. Додати специфічного студента (Відмінник/Іноземець..) ║");
        sb.AppendLine("  ║ 27. Вивести всіх членів університету (поліморфізм)       ║");
        sb.AppendLine("  ║ 28. Розрахувати загальну стипендію                       ║");
        sb.AppendLine("  ║ 29. Показати інформацію про конкретний тип студента      ║");
        sb.AppendLine("  ║ 30. Тестування ієрархії та Vehicle                       ║");
        sb.AppendLine("  ║ 31. Додати нову фігуру студенту                          ║");
        sb.AppendLine("  ║ 32. Вивести всі фігури групи (поліморфізм)               ║");
        sb.AppendLine("  ║ 33. Розрахувати загальну площу всіх фігур                ║");
        sb.AppendLine("  ║ 34. Змінити розмір всіх фігур                            ║");
        sb.AppendLine("  ║ 35. Намалювати всі фігури (симуляція)                    ║");
        sb.AppendLine("  ║ 36. Інформація про фігури через IPrintable               ║");
        sb.AppendLine("  ║ 37. Демонстрація динамічного зв’язування (Payments)      ║");
        sb.AppendLine("  ║ 38. Робота зі структурами (Point, GradeRecord, Complex)  ║");
        sb.AppendLine("  ║ 39. Порівняти продуктивність struct vs class             ║");
        sb.AppendLine("  ║ 40. Перетворити студента у StudentRecord                 ║");
        sb.AppendLine("  ║ 41. Показати історію оцінок через структури              ║");
        sb.AppendLine("  ║ 42. Тестування Equals та IEquatable<T>                   ║");
        sb.AppendLine("  ║ 43. Оптимізація зберігання даних групи                   ║");
        sb.AppendLine("  ║ 44. Зберегти групу у JSON                                ║");
        sb.AppendLine("  ║ 45. Завантажити групу з JSON                             ║");
        sb.AppendLine("  ║ 46. Експорт у CSV                                        ║");
        sb.AppendLine("  ║ 47. Зберегти звіт у текстовий файл                       ║");
        sb.AppendLine("  ║ 48. Створити резервну копію                              ║");
        sb.AppendLine("  ║ 49. Переглянути файли в папці Backups                    ║");
        sb.AppendLine("  ║ 50. Імпорт студентів з CSV файлу                         ║");
        sb.AppendLine("  ║ 51. Очистити старі бекапи                                ║");
        sb.AppendLine("  ║ 52. Тестування обробки винятків                          ║");
        sb.AppendLine("  ║ 53. Додати обробник події додавання студента             ║");
        sb.AppendLine("  ║ 54. Фільтр через Predicate<Student>                      ║");
        sb.AppendLine("  ║ 55. Операція над студентами через Action<Student>        ║");
        sb.AppendLine("  ║ 56. Звіт через Func<StudentGroup, string>                ║");
        sb.AppendLine("  ║ 57. Демонстрація системи подій                           ║");
        sb.AppendLine("  ║ 58. Сортування студентів лямбда-виразами                 ║");
        sb.AppendLine("  ║ 59. Тестування callback-механізмів                       ║");
        sb.AppendLine("  ║ 60. Переглянути історію подій                            ║");
        sb.AppendLine("  ║ 0.  Вийти                                                ║");
        sb.AppendLine("  ╚══════════════════════════════════════════════════════════╝");
        sb.Append("  Ваш вибір: ");
        
        Console.Write(sb.ToString());
    }

    private void AddStudent()
    {
        Console.WriteLine("\n  --- ДОДАВАННЯ СТУДЕНТА ---");
        string name = ReadString("ПІБ (Прізвище Ім'я По батькові)");
        string record = ReadString("Залікова (3 цифри)");
        DateTime dob = ReadDate("Дата народження (дд.мм.рррр)");
        string email = ReadString("Email");
        DateTime enroll = ReadDate("Дата зарахування (дд.мм.рррр)");

        var s = new Student(name, dob, record, enroll) { Group = _group.GroupName, PersonalEmail = email };
        s.UpdateAverageGrade(ReadDouble("Середній бал (0-100)", 0, 100));
        _group.AddStudent(s);
        _logger.Log("INFO", $"Додано студента: {name}");
    }

    private void RemoveStudent()
    {
        string record = ReadString("Номер залікової");
        _group.RemoveStudent(record);
        _logger.Log("INFO", $"Видалено студента: {record}");
    }

    private void ShowAllStudents()
    {
        Console.WriteLine("\n  --- СПИСОК СТУДЕНТІВ ---");
        var students = _group.GetAllStudents();
        if (students.Count == 0) Console.WriteLine("  Група порожня.");
        else foreach (var s in students) Console.WriteLine($"  {s.GetFormattedInfo()}");
    }

    private void SearchStudent()
    {
        string record = ReadString("Номер залікової");
        var s = _group.FindStudent(record);
        if (s != null) s.ShowDetailedInfo();
        else Console.WriteLine("  ⚠ Студента не знайдено.");
    }

    private void EditStudent()
    {
        string record = ReadString("Номер залікової для редагування");
        var s = _group.FindStudent(record);
        if (s == null) { Console.WriteLine("  ⚠ Студента не знайдено."); return; }

        Console.WriteLine($"\n  Редагування: {s.FullName}");
        Console.WriteLine("  1. ПІБ");
        Console.WriteLine("  2. Середній бал");
        Console.WriteLine("  3. Email");
        Console.WriteLine("  4. Нотатки");
        Console.Write("  Ваш вибір: ");
        string? c = Console.ReadLine();
        if (c == "1") s.FullName = ReadString("Новий ПІБ");
        else if (c == "2") s.UpdateAverageGrade(ReadDouble("Новий бал", 0, 100));
        else if (c == "3") s.PersonalEmail = ReadString("Новий Email");
        else if (c == "4") s.Notes = ReadString("Нові нотатки");
        
        _logger.Log("INFO", $"Відредаговано дані студента: {s.RecordBookNumber}");
    }

    private void ShowExcellentAndFailing()
    {
        Console.WriteLine("\n  --- ВІДМІННИКИ (>= 90) ---");
        var excellent = _group.GetExcellentStudents();
        if (excellent.Count == 0) Console.WriteLine("  Немає відмінників.");
        else foreach (var s in excellent) Console.WriteLine($"  → {s}");
        
        Console.WriteLine("\n  --- ЗАГРОЗА ВІДРАХУВАННЯ (< 60) ---");
        var failing = _group.GetFailingStudents();
        if (failing.Count == 0) Console.WriteLine("  Таких студентів немає.");
        else foreach (var s in failing) Console.WriteLine($"  → {s}");
    }

    private void ShowStatistics()
    {
        _group.ShowGroupStats();
    }

    private void LoadGroup()
    {
        string file = ReadString("Назва файлу JSON");
        var loaded = StudentGroup.LoadFromFile(file);
        if (loaded != null) 
        { 
            _group = loaded; 
            WireDelegateEvents();
            _logger.Log("INFO", $"Групу завантажено з файлу: {file}");
            Console.WriteLine("  ✓ Дані успішно завантажено."); 
        }
    }

    private void SearchByFragment()
    {
        string fragment = ReadString("Фрагмент ПІБ");
        Console.WriteLine(_group.SearchByNameFragment(fragment));
    }

    private void NormalizeAllNotes()
    {
        foreach (var s in _group.GetAllStudents())
        {
            if (!string.IsNullOrWhiteSpace(s.Notes))
                s.Notes = _textProcessor.Normalize(s.Notes);
        }
        _logger.Log("INFO", "Нормалізація нотаток виконана.");
        Console.WriteLine("  ✓ Нотатки всіх студентів нормалізовано (видалено зайві пробіли).");
    }

    private void CheckPalindromesInNotes()
    {
        Console.WriteLine("\n  ─── ПЕРЕВІРКА ПАЛІНДРОМІВ У НОТАТКАХ ───");
        bool found = false;
        foreach (var s in _group.GetAllStudents())
        {
            if (!string.IsNullOrWhiteSpace(s.Notes) && _textProcessor.IsPalindrome(s.Notes))
            {
                Console.WriteLine($"  [!] Студент {s.FullName}: '{s.Notes}' є паліндромом!");
                found = true;
            }
        }
        if (!found) Console.WriteLine("  Паліндромів не знайдено.");
    }

    private void ExportCsv()
    {
        string csv = _group.ExportToCsv();
        string fileName = $"{_group.GroupName}_export.csv";
        File.WriteAllText(fileName, csv);
        _logger.Log("INFO", $"Групу експортовано у CSV: {fileName}");
        Console.WriteLine($"  ✓ Дані експортовано у файл: {fileName}");
    }

    private void ImportFromText()
    {
        Console.WriteLine("\n  Вставте блок тексту (ПІБ;Дата;Залікова;Бал;...)");
        Console.WriteLine("  Приклад: Іванов Іван Іванович;01.01.2000;123;95.5");
        Console.WriteLine("  Для завершення вводу введіть порожній рядок.");
        var sb = new StringBuilder();
        string? line;
        while (true)
        {
            line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line)) break;
            sb.AppendLine(line);
        }
        _group.ImportStudentsFromText(sb.ToString());
        _logger.Log("INFO", "Виконано імпорт студентів з текстового блоку.");
    }

    private void ShowLogs()
    {
        Console.WriteLine("\n  ─── КЕРУВАННЯ ЛОГАМИ ───");
        Console.WriteLine("  1. Останні 10 записів");
        Console.WriteLine("  2. Всі записи");
        Console.WriteLine("  3. Пошук за рівнем (INFO/DEBUG)");
        Console.WriteLine("  4. Зберегти лог у файл");
        Console.WriteLine("  5. Очистити лог");
        Console.Write("  Ваш вибір: ");
        string? c = Console.ReadLine();
        if (c == "1") Console.WriteLine(_logger.GetLast(10));
        else if (c == "2") Console.WriteLine(_logger.GetFullLog());
        else if (c == "3") { string lvl = ReadString("Рівень"); Console.WriteLine(_logger.GetLogsByLevel(lvl)); }
        else if (c == "4") _logger.SaveToFile("system_history.log");
        else if (c == "5") _logger.Clear();
    }

    private void RunPerformanceBenchmark()
    {
        int iter = (int)ReadDouble("Кількість ітерацій (рекомендується 50000+)", 1000, 2000000);
        Console.WriteLine("  Виконується порівняння... Зачекайте.");
        Console.WriteLine(_textProcessor.ComparePerformance(iter));
    }

    private void TextProcessingSubMenu()
    {
        Console.WriteLine("\n  ─── ОБРОБКА ТЕКСТУ ───");
        string text = ReadString("Введіть текст для аналізу");
        Console.WriteLine($"  1. Реверс:       {_textProcessor.Reverse(text)}");
        Console.WriteLine($"  2. К-сть слів:   {_textProcessor.CountWords(text)}");
        Console.WriteLine($"  3. Символів:     {_textProcessor.CountCharacters(text)} (без пробілів)");
        
        var replacements = new Dictionary<string, string> { { "а", "@" }, { "о", "0" }, { "е", "3" } };
        Console.WriteLine($"  4. Заміна (а->@, о->0, е->3): {_textProcessor.ReplaceMultiple(text, replacements)}");
        
        string[] sentences = _textProcessor.SplitIntoSentences(text);
        Console.WriteLine($"  5. Речень:       {sentences.Length}");
    }

    private void CompareTwoStudents()
    {
        Console.WriteLine("\n  --- ПОРІВНЯННЯ СТУДЕНТІВ ---");
        string r1 = ReadString("Залікова першого студента");
        string r2 = ReadString("Залікова другого студента");

        var s1 = _group[r1]; // Using indexer
        var s2 = _group[r2];

        if (s1 == null || s2 == null) { Console.WriteLine("  ⚠ Один або обоє студентів не знайдено!"); return; }

        Console.WriteLine($"\n  Результати порівняння ({s1.FullName} vs {s2.FullName}):");
        Console.WriteLine($"  s1 == s2: {s1 == s2}");
        Console.WriteLine($"  s1 != s2: {s1 != s2}");
        Console.WriteLine($"  s1 > s2 : {s1 > s2}  (бал: {s1.AverageGrade}, прогрес: {s1.CourseProgress})");
        Console.WriteLine($"  s1 < s2 : {s1 < s2}  (бал: {s2.AverageGrade}, прогрес: {s2.CourseProgress})");
        
        Console.WriteLine("\n  Демонстрація оператора + (Командний профіль):");
        var team = s1 + s2;
        Console.WriteLine($"  {team.GetFormattedInfo()}");
    }

    private void MergeTwoGroups()
    {
        Console.WriteLine("\n  --- ОБ'ЄДНАННЯ ГРУП ---");
        var otherGroup = new StudentGroup("TEST-99", "Тестова", 1);
        otherGroup.AddStudent(new Student("Тестовий Студент Один", DateTime.Now.AddYears(-20), "991", DateTime.Now) { Group = "TEST-99" });
        otherGroup.AddStudent(new Student("Тестовий Студент Два", DateTime.Now.AddYears(-19), "992", DateTime.Now) { Group = "TEST-99" });

        Console.WriteLine($"\n  Поточна група: {_group.GroupName} ({_group.GroupSize} осіб)");
        Console.WriteLine($"  Друга група: {otherGroup.GroupName} ({otherGroup.GroupSize} осіб)");

        var merged = _group + otherGroup; // Using operator +
        Console.WriteLine($"  Результат злиття: {merged.GroupName} ({merged.GroupSize} осіб)");
        
        Console.WriteLine("\n  Список студентів у новій групі:");
        foreach (var s in merged.GetAllStudents()) Console.WriteLine($"  → {s}");
    }

    private void DemoVector()
    {
        Console.WriteLine("\n  --- РОБОТА З ВЕКТОРАМИ ---");
        var v1 = new Vector(1, 2, 3);
        var v2 = new Vector(4, 5, 6);
        
        Console.WriteLine($"  Вектор 1: {v1}");
        Console.WriteLine($"  Вектор 2: {v2}");
        Console.WriteLine($"  v1 + v2: {v1 + v2}");
        Console.WriteLine($"  v1 - v2: {v1 - v2}");
        Console.WriteLine($"  v1 * 2 : {v1 * 2}");
        Console.WriteLine($"  v1 == v2: {v1 == v2}");
        Console.WriteLine($"  v2 > v1 : {v2 > v1} (по довжині)");
        
        v1++;
        Console.WriteLine($"  v1++    : {v1}");
        
        double len = (double)v2; // Explicit conversion
        Console.WriteLine($"  Довжина v2 (cast double): {len:F2}");
    }

    private void DemoGradePoint()
    {
        Console.WriteLine("\n  --- РОБОТА З GRADEPOINT ---");
        GradePoint g1 = 7.5; // Implicit from double
        GradePoint g2 = 9.0;
        
        Console.WriteLine($"  Оцінка 1: {g1}");
        Console.WriteLine($"  Оцінка 2: {g2}");
        Console.WriteLine($"  g1 + g2 : {g1 + g2} (capped at 10)");
        
        if (g2) Console.WriteLine("  g2 (9.0) є TRUE (>= 8)");
        if (!g1) Console.WriteLine("  g1 (7.5) є FALSE (< 8)");
        
        double d = g1; // Implicit to double
        Console.WriteLine($"  Значення g1 як double: {d}");
        
        g1++;
        Console.WriteLine($"  g1++    : {g1}");
    }

    private void FindBestStudent()
    {
        var best = _group.BestStudent();
        if (best != null)
        {
            Console.WriteLine("\n  --- НАЙКРАЩИЙ СТУДЕНТ ГРУПИ ---");
            best.ShowDetailedInfo();
        }
        else Console.WriteLine("  ⚠ У групі немає студентів.");
    }

    private void RunOperatorTests()
    {
        Console.WriteLine("\n  ─── КОМПЛЕКСНЕ ТЕСТУВАННЯ ОПЕРАТОРІВ ───");
        
        Console.WriteLine("\n  1. Fractions (Variant 2):");
        var f1 = new Fraction(1, 2);
        var f2 = new Fraction(1, 3);
        Console.WriteLine($"  {f1} + {f2} = {f1 + f2}");
        Console.WriteLine($"  {f1} * {f2} = {f1 * f2}");
        Console.WriteLine($"  10/20 simplified: {new Fraction(10, 20)}");
        
        Console.WriteLine("\n  2. Student Indexer:");
        if (_group.GroupSize > 0)
        {
            string firstRecord = _group.GetAllStudents()[0].RecordBookNumber;
            Console.WriteLine($"  Пошук через _group[\"{firstRecord}\"]: {_group[firstRecord]?.FullName}");
        }
        
        Console.WriteLine("\n  3. GradePoint Implicit/Explicit Demo:");
        GradePoint test = 8.5;
        double val = test;
        Console.WriteLine($"  Implicit cast double -> GP -> double: {val}");

        Console.WriteLine("\n  ✓ Тестування завершено успішно.");
    }

    private void AddSpecificStudent()
    {
        Console.WriteLine("\n  --- ДОДАВАННЯ СПЕЦИФІЧНОГО СТУДЕНТА ---");
        Console.WriteLine("  1. Відмінник");
        Console.WriteLine("  2. Іноземний студент");
        Console.WriteLine("  3. Працюючий студент (з авто)");
        Console.WriteLine("  4. Магістрант");
        string choice = ReadString("Ваш вибір");

        string name = ReadString("ПІБ (Прізвище Ім'я По батькові)");
        string record = ReadString("Залікова (3 цифри)");
        DateTime dob = ReadDate("Дата народження (дд.мм.рррр)");
        DateTime enroll = ReadDate("Дата зарахування (дд.мм.рррр)");

        Student s;
        switch (choice)
        {
            case "1":
                s = new ExcellentStudent(name, dob, record, enroll, ReadString("Тема дослідження")) { Group = _group.GroupName };
                break;
            case "2":
                s = new ForeignStudent(name, dob, record, enroll, ReadString("Країна")) { Group = _group.GroupName };
                break;
            case "3":
                var w = new WorkingStudent(name, dob, record, enroll, ReadString("Компанія")) { Group = _group.GroupName };
                string hasCar = ReadString("Є автомобіль? (т/н)");
                if (hasCar.ToLower() == "т")
                {
                    w.PersonalVehicle = new Car(ReadString("Марка авто"), (int)ReadDouble("Рік випуску", 1900, 2026), (int)ReadDouble("Кількість місць", 2, 9));
                }
                s = w;
                break;
            case "4":
                s = new GraduateStudent(name, dob, record, enroll, ReadString("Тема дисертації")) { Group = _group.GroupName };
                break;
            default:
                Console.WriteLine("  ⚠ Невірний вибір!");
                return;
        }
        
        s.PersonalEmail = "student@university.com";
        _group.AddMember(s);
        _logger.Log("INFO", $"Додано спец. студента: {name}");
    }

    private void ShowAllUniversityMembers()
    {
        Console.WriteLine("\n  --- ВСІ ЧЛЕНИ УНІВЕРСИТЕТУ ---");
        var members = _group.GetMembersByType<UniversityMember>();
        if (members.Count == 0) Console.WriteLine("  Група порожня.");
        else foreach (var m in members) Console.WriteLine($"  → {m.GetInfo()}");
    }

    private void CalculateTotalScholarship()
    {
        Console.WriteLine($"\n  Загальна сума стипендій: {_group.GetTotalScholarship()} грн.");
    }

    private void ShowSpecificType()
    {
        Console.WriteLine("\n  --- ФІЛЬТР ЗА ТИПОМ ---");
        Console.WriteLine("  1. Всі студенти (Student)");
        Console.WriteLine("  2. Відмінники (ExcellentStudent)");
        Console.WriteLine("  3. Працюючі (WorkingStudent)");
        string choice = ReadString("Ваш вибір");

        IEnumerable<UniversityMember> filtered = choice switch
        {
            "1" => _group.GetMembersByType<Student>(),
            "2" => _group.GetMembersByType<ExcellentStudent>(),
            "3" => _group.GetMembersByType<WorkingStudent>(),
            _ => new List<UniversityMember>()
        };

        foreach (var m in filtered) Console.WriteLine($"  → {m.GetInfo()}");
    }

    private void TestHierarchy()
    {
        Console.WriteLine("\n  --- ТЕСТ ІЄРАРХІЇ ТА VEHICLE ---");
        
        Vehicle v1 = new Car("Toyota", 2015, 5);
        Vehicle v2 = new Bus("Богдан", 2010, 45);
        Vehicle v3 = new Truck("MAN", 2020, 20.5);

        Console.WriteLine("  " + v1.GetVehicleInfo());
        Console.WriteLine("  " + v2.GetVehicleInfo());
        Console.WriteLine("  " + v3.GetVehicleInfo());

        UniversityMember p1 = new ExcellentStudent("Тест Відмінник Відмінникович", new DateTime(2000, 1, 1), "001", DateTime.Now, "AI") { Group = "TEST" };
        Console.WriteLine($"  Стипендія відмінника: {p1.CalculateScholarship()}");
        p1.Enroll();
    }

    private void AddShapeToStudent()
    {
        string record = ReadString("Номер залікової студента");
        var s = _group.FindStudent(record);
        if (s == null) { Console.WriteLine("  ⚠ Студента не знайдено."); return; }

        Console.WriteLine("\n  --- ДОДАВАННЯ ФІГУРИ ---");
        Console.WriteLine("  1. Коло (Circle)");
        Console.WriteLine("  2. Прямокутник (Rectangle)");
        Console.WriteLine("  3. Трикутник (Triangle)");
        Console.WriteLine("  4. Квадрат (Square)");
        string choice = ReadString("Ваш вибір");

        string color = ReadString("Колір");
        Shape shape;

        switch (choice)
        {
            case "1":
                shape = new Circle(color, ReadDouble("Радіус", 0.1, 1000));
                break;
            case "2":
                shape = new Rectangle(color, ReadDouble("Ширина", 0.1, 1000), ReadDouble("Висота", 0.1, 1000));
                break;
            case "3":
                shape = new Triangle(color, ReadDouble("Сторона A", 0.1, 1000), ReadDouble("Сторона B", 0.1, 1000), ReadDouble("Сторона C", 0.1, 1000));
                break;
            case "4":
                shape = new Square(color, ReadDouble("Сторона", 0.1, 1000));
                break;
            default:
                Console.WriteLine("  ⚠ Невірний вибір!");
                return;
        }

        s.Shapes.Add(shape);
        Console.WriteLine($"  ✓ Фігуру {shape.Name} додано студенту {s.FullName}.");
    }

    private void ResizeShapes()
    {
        double factor = ReadDouble("Коефіцієнт масштабування (напр. 1.5 або 0.5)", 0.01, 100);
        _group.ResizeAllShapes(factor);
    }

    private void ShowPrintableShapes()
    {
        Console.WriteLine("\n  ─── PRINTABLE INFO (Interface Demo) ───");
        foreach (var s in _group.GetAllStudents())
        {
            foreach (var shape in s.Shapes)
            {
                // Polymorphic call via IPrintable interface
                IPrintable printable = shape;
                Console.WriteLine($"  [{s.FullName}] -> {printable.GetPrintInfo()}");
            }
        }
    }

    private void DemoDynamicBinding()
    {
        Console.WriteLine("\n  ─── ДЕМОНСТРАЦІЯ ДИНАМІЧНОГО ЗВ'ЯЗУВАННЯ (Payments) ───");
        List<Payment> payments = new List<Payment>
        {
            new CardPayment(1500.50m, "4444555566667777"),
            new CashPayment(200.00m, "UAH"),
            new CryptoPayment(0.005m, "bc1qxy2kgdygjrsqtzq2n0yrf2493p83kkfjhx0wlh", "BTC")
        };

        foreach (var p in payments)
        {
            Console.WriteLine($"\n  Тип об'єкта: {p.GetType().Name}");
            Console.WriteLine($"  Метод GetPaymentDetails (virtual): {p.GetPaymentDetails()}");
            Console.Write("  Виклик ProcessPayment (abstract): ");
            p.ProcessPayment(); // Late binding happens here
        }
    }

    private void DemoStructures()
    {
        Console.WriteLine("\n  ─── РОБОТА ЗІ СТРУКТУРАМИ (Point, GradeRecord, Complex, Money) ───");
        Point p1 = new Point(1, 1);
        Point p2 = new Point(1, 1);
        Point p3 = new Point(2, 5);

        Console.WriteLine($"  Point 1: {p1}");
        Console.WriteLine($"  Point 2: {p2}");
        Console.WriteLine($"  Point 3: {p3}");
        Console.WriteLine($"  p1 == p2: {p1 == p2}");
        Console.WriteLine($"  p1.Equals(p2): {p1.Equals(p2)}");
        Console.WriteLine($"  p1 == p3: {p1 == p3}");

        var gr = new GradeRecord("Математика", 95, DateTime.Now);
        Console.WriteLine($"\n  GradeRecord: {gr}");
        var (subj, grade, date) = gr; // Deconstruction
        Console.WriteLine($"  Деконструкція: {subj}, {grade}, {date:dd.MM.yyyy}");

        ComplexNumber c1 = new ComplexNumber(3, 4);
        ComplexNumber c2 = new ComplexNumber(1, -2);
        Console.WriteLine($"\n  Complex 1: {c1}");
        Console.WriteLine($"  Complex 2: {c2}");

        Money m1 = new Money(100.50m, "UAH");
        Console.WriteLine($"\n  Money: {m1}");
    }

    private void StudentToRecord()
    {
        string record = ReadString("Номер залікової");
        var s = _group.FindStudent(record);
        if (s == null) { Console.WriteLine("  ⚠ Студента не знайдено."); return; }

        StudentRecord rec = s.GetRecord();
        Console.WriteLine($"\n  Студент (class): {s.FullName}, Бал: {s.AverageGrade}");
        Console.WriteLine($"  Запис (struct): {rec}");
    }

    private void ShowGradeHistory()
    {
        Console.WriteLine("\n  ─── ІСТОРІЯ ОЦІНОК (GradeRecord[]) ───");
        if (_group.GradeHistory.Count == 0)
        {
            Console.WriteLine("  Історія порожня. Додаємо тестові записи...");
            _group.AddGradeToHistory("Програмування", 98);
            _group.AddGradeToHistory("Фізика", 85);
            _group.AddGradeToHistory("БД", 90);
        }

        foreach (var gr in _group.GradeHistory)
        {
            Console.WriteLine($"  → {gr}");
        }
    }

    private void TestEqualsAndIEquatable()
    {
        Console.WriteLine("\n  ─── ТЕСТУВАННЯ Equals ТА IEquatable<T> ───");
        StudentRecord r1 = new StudentRecord("001", "Ivanov", 90);
        StudentRecord r2 = new StudentRecord("001", "Ivanov", 90);
        StudentRecord r3 = new StudentRecord("002", "Petrov", 80);

        Console.WriteLine($"  Rec 1: {r1}");
        Console.WriteLine($"  Rec 2: {r2}");
        Console.WriteLine($"  Rec 1 == Rec 2 (operator): {r1 == r2}");
        Console.WriteLine($"  Rec 1.Equals(Rec 2) (IEquatable): {r1.Equals(r2)}");
        Console.WriteLine($"  Object.Equals(Rec 1, Rec 2): {object.Equals(r1, r2)}");
        Console.WriteLine($"  Rec 1 == Rec 3: {r1 == r3}");
    }

    private void WireDelegateEvents()
    {
        _group.StudentAdded += (_, e) => _notifications.NotifyStudentAdded(e.Student);
        _group.StudentRemoved += (_, e) => _notifications.NotifyStudentRemoved(e.Student);
        _group.GradeChanged += (_, e) =>
            _notifications.Log($"Зміна оцінки: {e.Student.FullName}, {e.OldGrade} -> {e.NewGrade}");

        _notifications.StudentAdded += (_, e) =>
            Console.WriteLine($"  [Підписник 1] Подія додавання: {e.Student.FullName}");
        _notifications.StudentAdded += (_, e) =>
            Console.WriteLine($"  [Підписник 2] Перевірка середнього бала: {e.Student.AverageGrade}");
        _notifications.StudentRemoved += (_, e) =>
            Console.WriteLine($"  [Підписник] Подія видалення: {e.Student.FullName}");
        _notifications.ReportGenerated += (_, e) =>
            Console.WriteLine($"  [Підписник] Звіт '{e.ReportName}' готовий о {e.EventTime:HH:mm:ss}");
    }

    private void EnsureDemoStudents()
    {
        if (_group.GetAllStudents().Count > 0) return;

        var students = new[]
        {
            new Student("Міщук Артем Віталійович", new DateTime(2006, 3, 14), "101", new DateTime(2023, 9, 1))
            {
                Group = _group.GroupName,
                PersonalEmail = "artem.mishchuk@example.com",
                Notes = "Староста, активний"
            },
            new Student("Іваненко Марія Олегівна", new DateTime(2006, 7, 22), "102", new DateTime(2023, 9, 1))
            {
                Group = _group.GroupName,
                PersonalEmail = "maria.ivanenko@example.com",
                Notes = "Відмінниця"
            },
            new Student("Петренко Дмитро Сергійович", new DateTime(2005, 11, 5), "103", new DateTime(2023, 9, 1))
            {
                Group = _group.GroupName,
                PersonalEmail = "dmytro.petrenko@example.com",
                Notes = "Потребує консультації"
            }
        };

        double[] grades = { 88, 96, 54 };
        for (int i = 0; i < students.Length; i++)
        {
            students[i].UpdateAverageGrade(grades[i]);
            _group.AddStudent(students[i]);
        }
    }

    private void AddStudentAddedHandler()
    {
        Console.WriteLine("\n  --- ДОДАВАННЯ ОБРОБНИКА ПОДІЇ ---");
        _notifications.StudentAdded += (_, e) =>
            Console.WriteLine($"  [Новий обробник] Викладачу надіслано повідомлення про {e.Student.FullName}");
        Console.WriteLine("  ✓ Новий підписник StudentAdded додано.");
        EnsureDemoStudents();
        var demo = new Student("Тестовий Делегат Подія", new DateTime(2006, 1, 10), "160", DateTime.Today)
        {
            Group = _group.GroupName,
            PersonalEmail = "delegate.event@example.com"
        };
        demo.UpdateAverageGrade(72);
        _group.AddStudent(demo);
    }

    private void ApplyPredicateFilter()
    {
        EnsureDemoStudents();
        Console.WriteLine("\n  --- ФІЛЬТР ЧЕРЕЗ Predicate<Student> ---");
        Predicate<Student> excellent = student => student.AverageGrade >= 90;
        Predicate<Student> failing = student => student.AverageGrade < 60 && student.AverageGrade > 0;
        Predicate<Student> activeKeyword = student => student.ContainsKeyword("актив");

        PrintStudents("Відмінники", _group.FilterStudents(excellent));
        PrintStudents("Боржники", _group.FilterStudents(failing));
        PrintStudents("За ключовим словом 'актив'", _group.FilterStudents(activeKeyword));
    }

    private void ExecuteActionOnStudents()
    {
        EnsureDemoStudents();
        Console.WriteLine("\n  --- ОПЕРАЦІЯ ЧЕРЕЗ Action<Student> ---");
        Action<Student> markForConsultation = student =>
        {
            student.Notes = $"{student.Notes}; перевірено Action";
            Console.WriteLine($"  ✓ Оброблено: {student.FullName}");
        };

        _group.PerformOperationOnStudents(student => student.AverageGrade < 75, markForConsultation);
    }

    private void GenerateReportWithFunc()
    {
        EnsureDemoStudents();
        Console.WriteLine("\n  --- ЗВІТ ЧЕРЕЗ Func<StudentGroup, string> ---");
        Func<StudentGroup, string> generator = group =>
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Звіт групи {group.GroupName}");
            sb.AppendLine($"Студентів: {group.GroupSize}");
            sb.AppendLine($"Середній бал групи: {group.AverageGroupGrade}");
            sb.AppendLine($"Відмінників: {group.FilterStudents(s => s.AverageGrade >= 90).Count}");
            sb.AppendLine($"Боржників: {group.FilterStudents(s => s.AverageGrade < 60 && s.AverageGrade > 0).Count}");
            return sb.ToString();
        };

        string report = _group.GenerateReport(generator);
        _notifications.NotifyReportGenerated("Delegate report", report);
        Console.WriteLine(report);
    }

    private void DemonstrateEvents()
    {
        EnsureDemoStudents();
        Console.WriteLine("\n  --- ДЕМОНСТРАЦІЯ СИСТЕМИ ПОДІЙ ---");
        var student = _group.GetAllStudents().First();
        student.UpdateAverageGrade(Math.Min(100, student.AverageGrade + 3));

        var temp = new Student("Подієвий Тимчасовий Студент", new DateTime(2006, 12, 2), "159", DateTime.Today)
        {
            Group = _group.GroupName,
            PersonalEmail = "event.demo@example.com"
        };
        temp.UpdateAverageGrade(45);
        _group.AddStudent(temp);
        _group.RemoveStudent(temp.RecordBookNumber);
    }

    private void SortStudentsWithLambdas()
    {
        EnsureDemoStudents();
        Console.WriteLine("\n  --- СОРТУВАННЯ ЛЯМБДА-ВИРАЗАМИ ---");
        PrintStudents("За спаданням середнього бала", _group.SortStudentsBy(s => s.AverageGrade, true));
        PrintStudents("За прізвищем", _group.SortStudentsBy(s => s.FullName));
        PrintStudents("За номером залікової", _group.SortStudentsBy(s => s.RecordBookNumber));
    }

    private void TestCallbacks()
    {
        EnsureDemoStudents();
        Console.WriteLine("\n  --- CALLBACK-МЕХАНІЗМИ ---");
        StudentOperation studentOperation = student =>
            Console.WriteLine($"  Callback StudentOperation: {student.FullName} -> стипендія {student.CalculateScholarship()} грн");
        GroupOperation groupOperation = group =>
            Console.WriteLine($"  Callback GroupOperation: {group.GroupName}, середній бал {group.AverageGroupGrade}");
        Func<Student, double> progressMetric = student => (student.AverageGrade + student.CourseProgress) / 2;

        _group.ExecuteStudentOperation(studentOperation);
        _group.ExecuteGroupOperation(groupOperation);
        foreach (Student student in _group.GetAllStudents())
        {
            Console.WriteLine($"  Func<Student,double>: {student.FullName} -> {progressMetric(student):F1}");
        }
    }

    private void ShowDelegateEventHistory()
    {
        Console.WriteLine("\n  --- ІСТОРІЯ ПОДІЙ ---");
        Console.WriteLine(_group.GetEventHistoryReport());
        Console.WriteLine(_notifications.GetHistoryReport());
    }

    private void PrintStudents(string title, IEnumerable<Student> students)
    {
        Console.WriteLine($"  {title}:");
        foreach (Student student in students)
        {
            Console.WriteLine($"    - {student.FullName} | {student.RecordBookNumber} | бал {student.AverageGrade}");
        }
    }

    // Helper methods
    private string ReadString(string prompt) { Console.Write($"  {prompt}: "); return Console.ReadLine() ?? ""; }
    private double ReadDouble(string prompt, double min, double max)
    {
        while (true)
        {
            Console.Write($"  {prompt}: ");
            if (double.TryParse(Console.ReadLine(), out double val) && val >= min && val <= max) return val;
            Console.WriteLine($"  ⚠ Введіть число від {min} до {max}!");
        }
    }
    private DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write($"  {prompt}: ");
            if (DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime d)) return d;
            Console.WriteLine("  ⚠ Формат: дд.мм.рррр");
        }
    }

    private void SaveGroupToJson()
    {
        Console.WriteLine("\n  --- ЗБЕРЕЖЕННЯ ГРУПИ У JSON ---");
        string file = ReadString("Введіть шлях до файлу (напр. group.json)");
        try
        {
            _group.Save(file, StorageFormat.Json);
            Console.WriteLine($"  ✓ Групу успішно збережено у JSON: {file}");
            _logger.Log("INFO", $"Групу збережено у JSON: {file}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ❌ Помилка збереження: {ex.Message}");
            _logger.Log("ERROR", $"Помилка збереження у JSON: {ex.Message}");
        }
    }

    private void LoadGroupFromJson()
    {
        Console.WriteLine("\n  --- ЗАВАНТАЖЕННЯ ГРУПИ З JSON ---");
        string file = ReadString("Введіть шлях до файлу");
        try
        {
            var loaded = StudentGroup.Load(file, StorageFormat.Json);
            _group = loaded;
            WireDelegateEvents();
            Console.WriteLine($"  ✓ Групу успішно завантажено з JSON: {file}");
            _logger.Log("INFO", $"Групу завантажено з JSON: {file}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ❌ Помилка завантаження: {ex.Message}");
            _logger.Log("ERROR", $"Помилка завантаження з JSON: {ex.Message}");
        }
    }

    private void ExportToCsv()
    {
        Console.WriteLine("\n  --- ЕКСПОРТ У CSV ---");
        string studentsFile = ReadString("Шлях для файлу студентів (напр. students.csv)");
        string gradesFile = ReadString("Шлях для файлу оцінок (напр. grades.csv)");
        try
        {
            FileManager.ExportToCsv(_group, studentsFile);
            _group.ExportGradesToCsv(gradesFile);
            Console.WriteLine($"  ✓ Експорт успішно виконано.");
            _logger.Log("INFO", $"Виконано експорт у CSV. Студенти: {studentsFile}, Оцінки: {gradesFile}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ❌ Помилка експорту: {ex.Message}");
            _logger.Log("ERROR", $"Помилка експорту у CSV: {ex.Message}");
        }
    }

    private void SaveReportToText()
    {
        Console.WriteLine("\n  --- ЗБЕРЕЖЕННЯ ЗВІТУ У ТЕКСТОВИЙ ФАЙЛ ---");
        string file = ReadString("Шлях до файлу звіту (напр. Reports/report.txt)");
        try
        {
            string reportDir = Path.GetDirectoryName(file) ?? "";
            if (!string.IsNullOrEmpty(reportDir) && !Directory.Exists(reportDir))
                Directory.CreateDirectory(reportDir);

            string report = _group.GenerateMegaReport();
            FileManager.SaveToText(report, file);
            Console.WriteLine($"  ✓ Звіт успішно збережено у {file}");
            _logger.Log("INFO", $"Звіт збережено у файл: {file}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ❌ Помилка збереження звіту: {ex.Message}");
            _logger.Log("ERROR", $"Помилка збереження звіту: {ex.Message}");
        }
    }

    private void CreateBackup()
    {
        Console.WriteLine("\n  --- СТВОРЕННЯ РЕЗЕРВНОЇ КОПІЇ ---");
        string source = ReadString("Введіть шлях до файлу для бекапу (напр. group.json)");
        try
        {
            FileManager.CreateBackup(source);
            Console.WriteLine($"  ✓ Резервну копію успішно створено у папці Backups.");
            _logger.Log("INFO", $"Створено бекап для: {source}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ❌ Помилка створення бекапу: {ex.Message}");
            _logger.Log("ERROR", $"Помилка бекапу: {ex.Message}");
        }
    }

    private void ViewBackups()
    {
        Console.WriteLine("\n  --- ФАЙЛИ В ПАПЦІ BACKUPS ---");
        string backupDir = Path.Combine(Directory.GetCurrentDirectory(), "Backups");
        if (!Directory.Exists(backupDir))
        {
            Console.WriteLine("  Папка Backups порожня або не існує.");
            return;
        }
        try
        {
            var files = Directory.GetFiles(backupDir);
            if (files.Length == 0)
            {
                Console.WriteLine("  Папка Backups порожня.");
            }
            else
            {
                foreach (var file in files)
                {
                    var fi = new FileInfo(file);
                    Console.WriteLine($"  → {fi.Name} ({fi.Length} B) - {fi.CreationTime:dd.MM.yyyy HH:mm:ss}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ❌ Помилка перегляду директорії: {ex.Message}");
        }
    }

    private void ImportFromCsv()
    {
        Console.WriteLine("\n  --- ІМПОРТ СТУДЕНТІВ З CSV ---");
        string file = ReadString("Введіть шлях до CSV файлу");
        try
        {
            _group.ImportFromCsv(file);
            _logger.Log("INFO", $"Імпортовано студентів з CSV: {file}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ❌ Помилка імпорту: {ex.Message}");
            _logger.Log("ERROR", $"Помилка імпорту з CSV: {ex.Message}");
        }
    }

    private void ClearOldBackups()
    {
        Console.WriteLine("\n  --- ОЧИЩЕННЯ СТАРИХ БЕКАПІВ ---");
        double days = ReadDouble("Введіть вік бекапів для видалення (днів)", 0, 365);
        try
        {
            FileManager.CleanOldBackups(Directory.GetCurrentDirectory(), (int)days);
            Console.WriteLine($"  ✓ Очищення завершено.");
            _logger.Log("INFO", $"Очищено бекапи старіші за {days} днів.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  ❌ Помилка очищення: {ex.Message}");
            _logger.Log("ERROR", $"Помилка очищення бекапів: {ex.Message}");
        }
    }

    private void TestExceptionHandling()
    {
        Console.WriteLine("\n  --- ТЕСТУВАННЯ ОБРОБКИ ВИНЯТКІВ ---");
        
        Console.WriteLine("\n  1. Тестування FileNotFoundException:");
        try
        {
            FileManager.ReadFromText("non_existent_file_12345.txt");
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"  [Успішно перехоплено] {ex.GetType().Name}: {ex.Message}");
        }

        Console.WriteLine("\n  2. Тестування InvalidFileFormatException (пошкоджений JSON):");
        string corruptJsonFile = "corrupt_temp.json";
        try
        {
            File.WriteAllText(corruptJsonFile, "{ invalid json }");
            FileManager.LoadFromJson<GroupData>(corruptJsonFile);
        }
        catch (InvalidFileFormatException ex)
        {
            Console.WriteLine($"  [Успішно перехоплено] {ex.GetType().Name}: {ex.Message}");
            if (ex.InnerException != null)
                Console.WriteLine($"    Внутрішній виняток: {ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
        }
        finally
        {
            if (File.Exists(corruptJsonFile)) File.Delete(corruptJsonFile);
        }

        Console.WriteLine("\n  3. Тестування UnauthorizedAccessException:");
        try
        {
            FileManager.SaveToText("test", "C:\\Windows\\System32\\config\\systemprofile\\test.txt");
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
        {
            Console.WriteLine($"  [Успішно перехоплено] {ex.GetType().Name}: {ex.Message}");
        }
        
        Console.WriteLine("\n  ✓ Тестування обробки винятків завершено.");
    }

}
