using System;

namespace Journal.Models
{
    public class Student
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string FullName { get; set; }
        public string GroupName { get; set; }
    }
}
