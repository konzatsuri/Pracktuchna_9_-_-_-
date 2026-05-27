using System;
using System.Diagnostics;

namespace StudentGroupManagement2
{
    public static class PerformanceTest
    {
        private const int Iterations = 100_000;

        public static void Run()
        {
            Console.WriteLine($"\n--- ПОРІВНЯННЯ ПРОДУКТИВНОСТІ (N = {Iterations}) ---\n");

            // Measure Struct Performance
            GC.Collect();
            GC.WaitForPendingFinalizers();
            long memoryBeforeStruct = GC.GetTotalMemory(true);
            var structWatch = Stopwatch.StartNew();
            
            StudentRecord[] structArray = new StudentRecord[Iterations];
            for (int i = 0; i < Iterations; i++)
            {
                structArray[i] = new StudentRecord($"{i % 1000:D3}", $"Student {i}", 60 + (i % 41));
            }
            structWatch.Stop();
            long memoryAfterStruct = GC.GetTotalMemory(true);
            long memoryUsedStruct = Math.Max(0, memoryAfterStruct - memoryBeforeStruct);

            // Measure Class Performance
            GC.Collect();
            GC.WaitForPendingFinalizers();
            long memoryBeforeClass = GC.GetTotalMemory(true);
            var classWatch = Stopwatch.StartNew();
            
            Student[] classArray = new Student[Iterations];
            for (int i = 0; i < Iterations; i++)
            {
                classArray[i] = new Student($"Student Name {i}", DateTime.Now.AddYears(-20), $"{i % 1000:D3}", DateTime.Now)
                {
                    Group = "TEST-1"
                };
                classArray[i].AverageGrade = 60 + (i % 41);
            }
            classWatch.Stop();
            long memoryAfterClass = GC.GetTotalMemory(true);
            long memoryUsedClass = Math.Max(0, memoryAfterClass - memoryBeforeClass);

            // Sorting Performance
            var structSortWatch = Stopwatch.StartNew();
            Array.Sort(structArray, (a, b) => a.AverageGrade.CompareTo(b.AverageGrade));
            structSortWatch.Stop();

            var classSortWatch = Stopwatch.StartNew();
            Array.Sort(classArray, (a, b) => a.AverageGrade.CompareTo(b.AverageGrade));
            classSortWatch.Stop();

            // Results Table
            Console.WriteLine("----------------------------------------------------------------------");
            Console.WriteLine("| Показник           | struct (StudentRecord) | class (Student)      |");
            Console.WriteLine("----------------------------------------------------------------------");
            Console.WriteLine($"| Час заповнення    | {structWatch.ElapsedMilliseconds,18} ms | {classWatch.ElapsedMilliseconds,16} ms |");
            Console.WriteLine($"| Час сортування    | {structSortWatch.ElapsedMilliseconds,18} ms | {classSortWatch.ElapsedMilliseconds,16} ms |");
            Console.WriteLine($"| Пам'ять (приблиз.) | {memoryUsedStruct / 1024,18} KB | {memoryUsedClass / 1024,16} KB |");
            Console.WriteLine("----------------------------------------------------------------------");
            
            Console.WriteLine("\nАналіз: Структури зазвичай споживають менше пам'яті та швидше заповнюються.");
            Console.WriteLine("Сортування структур може бути повільнішим через копіювання при перестановках,");
            Console.WriteLine("але для невеликих структур це нівелюється кеш-локальністю.");
        }
    }
}
