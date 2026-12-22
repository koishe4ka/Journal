using System;

namespace Journal.Models
{
    public class AttendanceRecord
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid StudentId { get; set; }
        public string Subject { get; set; }
        public DateTime Date { get; set; }
        public int Hours { get; set; }
        public AttendanceStatus Status { get; set; }
    }
}
