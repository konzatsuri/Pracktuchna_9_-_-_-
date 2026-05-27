using System;

namespace StudentGroupManagement2;

public abstract class Person
{
    private string _fullName = "";
    protected DateTime _dateOfBirth;
    private string _personalEmail = "";

    public string FullName
    {
        get => _fullName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("ПІБ не може бути порожнім!");
            
            string cleaned = value.Trim();
            string[] parts = cleaned.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            
            if (parts.Length < 3)
                throw new ArgumentException("ПІБ має містити щонайменше три слова: Прізвище, Ім'я, По батькові!");
                
            _fullName = cleaned;
        }
    }

    public DateTime DateOfBirth
    {
        get => _dateOfBirth;
        set => _dateOfBirth = value;
    }

    public string PersonalEmail
    {
        get => _personalEmail;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Email не може бути порожнім!");
            if (!value.Contains('@') || !value.Contains('.'))
                throw new ArgumentException("Невірний формат email! Приклад: student@gmail.com");
            _personalEmail = value.ToLower();
        }
    }

    public string Notes { get; set; } = "";

    public int Age
    {
        get
        {
            int age = DateTime.Today.Year - _dateOfBirth.Year;
            if (_dateOfBirth.Date > DateTime.Today.AddYears(-age)) age--;
            return age;
        }
    }

    public Person(string fullName, DateTime dateOfBirth)
    {
        FullName = fullName;
        _dateOfBirth = dateOfBirth;
    }

    public virtual string GetInfo()
    {
        return $"{FullName} (Вік: {Age}) | Email: {PersonalEmail}";
    }
}
