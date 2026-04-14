namespace SmartAttendanceTracker.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsPresent { get; set; }

        public string AttendanceStatus => IsPresent ? "Present" : "Absent";
    }
}
