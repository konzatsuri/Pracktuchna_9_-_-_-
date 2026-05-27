using System;

namespace StudentGroupManagement2;

public class ExcellentStudent : Student
{
    public string ResearchTopic { get; set; }

    public ExcellentStudent(string fullName, DateTime dateOfBirth, string recordBookNumber, DateTime enrollmentDate, string researchTopic)
        : base(fullName, dateOfBirth, recordBookNumber, enrollmentDate)
    {
        ResearchTopic = researchTopic;
        AverageGrade = 95; // Default for excellent
    }

    public override decimal CalculateScholarship()
    {
        return base.CalculateScholarship() + 1000m; // Bonus scholarship
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()} | Відмінник (Тема: {ResearchTopic})";
    }
}

public class ForeignStudent : Student
{
    public string CountryOfOrigin { get; set; }

    public ForeignStudent(string fullName, DateTime dateOfBirth, string recordBookNumber, DateTime enrollmentDate, string countryOfOrigin)
        : base(fullName, dateOfBirth, recordBookNumber, enrollmentDate)
    {
        CountryOfOrigin = countryOfOrigin;
    }

    public override decimal CalculateScholarship()
    {
        return 0m; // Often foreign students have different scholarship rules
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()} | Іноземець (Країна: {CountryOfOrigin})";
    }
}

public class WorkingStudent : Student
{
    public string CompanyName { get; set; }
    public Vehicle? PersonalVehicle { get; set; } // Integration with Vehicle variant

    public WorkingStudent(string fullName, DateTime dateOfBirth, string recordBookNumber, DateTime enrollmentDate, string companyName)
        : base(fullName, dateOfBirth, recordBookNumber, enrollmentDate)
    {
        CompanyName = companyName;
    }

    public override decimal CalculateScholarship()
    {
        return base.CalculateScholarship() / 2; // Reduced scholarship if working
    }

    public override string GetInfo()
    {
        string vehicleInfo = PersonalVehicle != null ? $" | Авто: {PersonalVehicle.GetVehicleInfo()}" : "";
        return $"{base.GetInfo()} | Працює в: {CompanyName}{vehicleInfo}";
    }
}

public sealed class GraduateStudent : Student
{
    public string ThesisTopic { get; set; }

    public GraduateStudent(string fullName, DateTime dateOfBirth, string recordBookNumber, DateTime enrollmentDate, string thesisTopic)
        : base(fullName, dateOfBirth, recordBookNumber, enrollmentDate)
    {
        ThesisTopic = thesisTopic;
    }

    public override decimal CalculateScholarship()
    {
        return 3000m; // Fixed high scholarship for graduate students
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()} | Магістрант (Дисертація: {ThesisTopic})";
    }
}
