using System;

namespace StudentGroupManagement2
{
    public readonly struct StudentRecord : IEquatable<StudentRecord>
    {
        public string RecordBookNumber { get; }
        public string FullName { get; }
        public double AverageGrade { get; }

        public StudentRecord(string recordBookNumber, string fullName, double averageGrade)
        {
            RecordBookNumber = recordBookNumber ?? string.Empty;
            FullName = fullName ?? string.Empty;
            AverageGrade = averageGrade;
        }

        public override bool Equals(object? obj)
        {
            return obj is StudentRecord other && Equals(other);
        }

        public bool Equals(StudentRecord other)
        {
            return RecordBookNumber == other.RecordBookNumber && FullName == other.FullName && AverageGrade.Equals(other.AverageGrade);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(RecordBookNumber, FullName, AverageGrade);
        }

        public static bool operator ==(StudentRecord left, StudentRecord right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(StudentRecord left, StudentRecord right)
        {
            return !(left == right);
        }

        public override string ToString()
        {
            return $"[{RecordBookNumber}] {FullName} - Avg: {AverageGrade:F2}";
        }

        public void Deconstruct(out string recordBookNumber, out string fullName, out double averageGrade)
        {
            recordBookNumber = RecordBookNumber;
            fullName = FullName;
            averageGrade = AverageGrade;
        }
    }
}
