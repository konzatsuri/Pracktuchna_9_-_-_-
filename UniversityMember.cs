using System;

namespace StudentGroupManagement2;

public abstract class UniversityMember : Person
{
    public UniversityMember(string fullName, DateTime dateOfBirth) : base(fullName, dateOfBirth)
    {
    }

    public abstract decimal CalculateScholarship();

    public virtual void Enroll()
    {
        Console.WriteLine($"{FullName} зараховано до університету.");
    }

    public override string GetInfo()
    {
        return base.GetInfo();
    }
}
