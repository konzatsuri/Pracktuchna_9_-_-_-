using System;

namespace StudentGroupManagement2
{
    public readonly struct GradeRecord : IEquatable<GradeRecord>
    {
        public string Subject { get; }
        public int Grade { get; }
        public DateTime Date { get; }

        public GradeRecord(string subject, int grade, DateTime date)
        {
            Subject = subject ?? string.Empty;
            Grade = grade;
            Date = date;
        }

        public override bool Equals(object? obj)
        {
            return obj is GradeRecord other && Equals(other);
        }

        public bool Equals(GradeRecord other)
        {
            return Subject == other.Subject && Grade == other.Grade && Date == other.Date;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Subject, Grade, Date);
        }

        public static bool operator ==(GradeRecord left, GradeRecord right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(GradeRecord left, GradeRecord right)
        {
            return !(left == right);
        }

        public override string ToString()
        {
            return $"{Subject}: {Grade} ({Date:yyyy-MM-dd})";
        }

        public void Deconstruct(out string subject, out int grade, out DateTime date)
        {
            subject = Subject;
            grade = Grade;
            date = Date;
        }
    }
}
