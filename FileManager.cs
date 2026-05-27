using System;
using System.IO;
using System.Text;
using System.Text.Json;

namespace StudentGroupManagement2;

/// <summary>
/// Клас для керування операціями з файлами (JSON, TXT, CSV та резервними копіями).
/// </summary>
public class FileManager
{
    public static void SaveToJson<T>(T data, string filePath)
    {
        try
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(filePath, json, Encoding.UTF8);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw;
        }
    }

    public static T LoadFromJson<T>(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Файл JSON не знайдено.", filePath);

        try
        {
            string json = File.ReadAllText(filePath, Encoding.UTF8);
            T? data = JsonSerializer.Deserialize<T>(json);
            if (data == null)
                throw new InvalidFileFormatException("Невірний формат файлу JSON або файл порожній.");
            return data;
        }
        catch (JsonException ex)
        {
            throw new InvalidFileFormatException("Помилка парсингу JSON файлу.", ex);
        }
    }

    public static void SaveToText(string content, string filePath)
    {
        try
        {
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.Write(content);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw;
        }
    }

    public static string ReadFromText(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Текстовий файл не знайдено.", filePath);

        try
        {
            using (var reader = new StreamReader(filePath, Encoding.UTF8))
            {
                return reader.ReadToEnd();
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw;
        }
    }

    public static void ExportToCsv(StudentGroup group, string filePath)
    {
        try
        {
            using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.WriteLine("FullName;DateOfBirth;RecordBookNumber;AverageGrade;Email;Status;EnrollmentDate;Notes;Group");
                foreach (var student in group.GetAllStudents())
                {
                    writer.WriteLine($"{student.FullName};{student.DateOfBirth:dd.MM.yyyy};{student.RecordBookNumber};{student.AverageGrade:F2};{student.PersonalEmail};{student.Status};{student.EnrollmentDate:dd.MM.yyyy};{student.Notes};{student.Group}");
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw;
        }
    }

    public static void CreateBackup(string sourcePath)
    {
        if (!File.Exists(sourcePath))
            throw new FileNotFoundException("Помилка бекапу: вихідний файл не існує.", sourcePath);

        try
        {
            string backupDir = Path.Combine(Path.GetDirectoryName(sourcePath) ?? "", "Backups");
            if (!Directory.Exists(backupDir))
            {
                Directory.CreateDirectory(backupDir);
            }

            string fileName = Path.GetFileNameWithoutExtension(sourcePath);
            string ext = Path.GetExtension(sourcePath);
            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string destPath = Path.Combine(backupDir, $"{fileName}_{timestamp}{ext}.bak");

            File.Copy(sourcePath, destPath, true);
            Console.WriteLine($"  [Backup] Створено резервну копію: {destPath}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw;
        }
    }

    public static void CleanOldBackups(string directoryPath, int daysOld)
    {
        string backupDir = Path.Combine(directoryPath, "Backups");
        if (!Directory.Exists(backupDir))
            return;

        try
        {
            var files = Directory.GetFiles(backupDir, "*.bak");
            DateTime cutoff = DateTime.Now.AddDays(-daysOld);
            foreach (var file in files)
            {
                var fi = new FileInfo(file);
                if (fi.LastWriteTime < cutoff)
                {
                    fi.Delete();
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw;
        }
    }
}
