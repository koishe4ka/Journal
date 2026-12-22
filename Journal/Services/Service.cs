using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using Journal.Models;

namespace Journal.Services
{
    public class MonthlyReportItem
    {
        public string StudentName { get; set; }
        public string GroupName { get; set; }
        public int TotalMissedHours { get; set; }
        public int UnexcusedHours { get; set; }
        public int ExcusedHours { get; set; }
    }

    public class StorageContainer
    {
        public List<Student> Students { get; set; } = new List<Student>();
        public List<AttendanceRecord> Records { get; set; } = new List<AttendanceRecord>();
    }

    public class JournalService
    {
        private readonly string _storagePath;
        public List<Student> Students { get; private set; } = new List<Student>();
        public List<AttendanceRecord> Records { get; private set; } = new List<AttendanceRecord>();

        public JournalService(string storagePath = "journal_storage.xml")
        {
            _storagePath = storagePath;
            Load();
        }

        public Student AddStudent(string fullName, string groupName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("ФИО студента не может быть пустым.");
            if (string.IsNullOrWhiteSpace(groupName))
                throw new ArgumentException("Группа не может быть пустой.");

            var student = new Student { FullName = fullName.Trim(), GroupName = groupName.Trim() };
            Students.Add(student);
            Save();
            return student;
        }

        public AttendanceRecord AddRecord(Guid studentId, string subject, DateTime date, int hours, AttendanceStatus status)
        {
            if (!Students.Any(s => s.Id == studentId))
                throw new InvalidOperationException("Студент не найден в системе.");
            if (string.IsNullOrWhiteSpace(subject))
                throw new ArgumentException("Укажите название дисциплины.");
            if (hours <= 0 || hours > 12)
                throw new ArgumentOutOfRangeException(nameof(hours), "Количество часов должно быть от 1 до 12.");

            var record = new AttendanceRecord
            {
                StudentId = studentId,
                Subject = subject.Trim(),
                Date = date.Date,
                Hours = hours,
                Status = status
            };

            Records.Add(record);
            Save();
            return record;
        }

        public void DeleteRecord(Guid recordId)
        {
            var item = Records.FirstOrDefault(r => r.Id == recordId);
            if (item == null)
                throw new InvalidOperationException("Запись для удаления не найдена.");

            Records.Remove(item);
            Save();
        }

        public List<MonthlyReportItem> GetMonthlyStatistics(int year, int month, string groupFilter = null)
        {
            if (month < 1 || month > 12)
                throw new ArgumentOutOfRangeException(nameof(month), "Месяц должен быть в диапазоне 1–12.");
            if (year < 2000 || year > 2100)
                throw new ArgumentOutOfRangeException(nameof(year), "Некорректный год.");

            var targetStudents = string.IsNullOrWhiteSpace(groupFilter) || groupFilter == "Все группы"
                ? Students
                : Students.Where(s => s.GroupName.Equals(groupFilter, StringComparison.OrdinalIgnoreCase));

            return targetStudents.Select(student =>
            {
                var studentRecords = Records.Where(r =>
                    r.StudentId == student.Id &&
                    r.Date.Year == year &&
                    r.Date.Month == month).ToList();

                int unexcused = studentRecords.Where(r => r.Status == AttendanceStatus.AbsentUnexcused).Sum(r => r.Hours);
                int excused = studentRecords.Where(r => r.Status == AttendanceStatus.AbsentExcused).Sum(r => r.Hours);

                return new MonthlyReportItem
                {
                    StudentName = student.FullName,
                    GroupName = student.GroupName,
                    UnexcusedHours = unexcused,
                    ExcusedHours = excused,
                    TotalMissedHours = unexcused + excused
                };
            }).ToList();
        }

        public void Save()
        {
            if (string.IsNullOrEmpty(_storagePath)) return;
            var serializer = new XmlSerializer(typeof(StorageContainer));
            using (var writer = new StreamWriter(_storagePath))
            {
                serializer.Serialize(writer, new StorageContainer { Students = Students, Records = Records });
            }
        }

        public void Load()
        {
            if (string.IsNullOrEmpty(_storagePath) || !File.Exists(_storagePath)) return;
            var serializer = new XmlSerializer(typeof(StorageContainer));
            using (var reader = new StreamReader(_storagePath))
            {
                var data = (StorageContainer)serializer.Deserialize(reader);
                Students = data.Students ?? new List<Student>();
                Records = data.Records ?? new List<AttendanceRecord>();
            }
        }
    }
}
