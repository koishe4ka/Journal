using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Journal.Models;
using Journal.Services;

namespace Journal.Tests
{
    [TestClass]
    public class JournalServiceTests
    {
        private JournalService _service;

        [TestInitialize]
        public void Setup()
        {
            // Передаем null, чтобы тесты шли чисто в памяти без создания файлов на диске
            _service = new JournalService(null);
        }

        // ==================== ПОЗИТИВНЫЕ ТЕСТЫ ====================

        [TestMethod]
        public void Positive_AddStudent_ValidData_Success()
        {
            var student = _service.AddStudent("Иванов Иван", "ИС-21");

            Assert.AreEqual(1, _service.Students.Count);
            Assert.AreEqual("Иванов Иван", student.FullName);
        }

        [TestMethod]
        public void Positive_GetMonthlyStatistics_CalculatesCorrectly()
        {
            var student = _service.AddStudent("Петров Петр", "ИС-21");
            _service.AddRecord(student.Id, "Математика", new DateTime(2026, 10, 5), 2, AttendanceStatus.AbsentUnexcused);
            _service.AddRecord(student.Id, "Физика", new DateTime(2026, 10, 12), 2, AttendanceStatus.AbsentExcused);
            _service.AddRecord(student.Id, "История", new DateTime(2026, 10, 15), 2, AttendanceStatus.Present);
            _service.AddRecord(student.Id, "Математика", new DateTime(2026, 11, 1), 4, AttendanceStatus.AbsentUnexcused);

            var stats = _service.GetMonthlyStatistics(2026, 10, "ИС-21").First();

            Assert.AreEqual(4, stats.TotalMissedHours);
            Assert.AreEqual(2, stats.UnexcusedHours);
            Assert.AreEqual(2, stats.ExcusedHours);
        }

        [TestMethod]
        public void Positive_DeleteRecord_ExistingId_RemovesRecord()
        {
            var student = _service.AddStudent("Смирнов Олег", "ИС-21");
            var record = _service.AddRecord(student.Id, "Физика", DateTime.Today, 2, AttendanceStatus.AbsentUnexcused);

            _service.DeleteRecord(record.Id);

            Assert.AreEqual(0, _service.Records.Count);
        }

        // ==================== НЕГАТИВНЫЕ ТЕСТЫ ====================

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Negative_AddStudent_EmptyName_ThrowsException()
        {
            _service.AddStudent("", "ИС-21");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Negative_AddRecord_NegativeHours_ThrowsException()
        {
            var student = _service.AddStudent("Сидоров Алексей", "ИС-21");
            _service.AddRecord(student.Id, "Информатика", DateTime.Today, -2, AttendanceStatus.AbsentUnexcused);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Negative_AddRecord_UnknownStudent_ThrowsException()
        {
            _service.AddRecord(Guid.NewGuid(), "Информатика", DateTime.Today, 2, AttendanceStatus.AbsentUnexcused);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Negative_GetMonthlyStatistics_InvalidMonth_ThrowsException()
        {
            _service.GetMonthlyStatistics(2026, 13);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Negative_DeleteRecord_UnknownId_ThrowsException()
        {
            _service.DeleteRecord(Guid.NewGuid());
        }
    }
}
