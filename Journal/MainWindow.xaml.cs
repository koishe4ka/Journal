using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Journal.Models;
using Journal.Services;

namespace Journal
{
    public partial class MainWindow : Window
    {
        private readonly JournalService _service;

        private class RecordGridRow
        {
            public Guid Id { get; set; }
            public DateTime Date { get; set; }
            public string StudentName { get; set; }
            public string GroupName { get; set; }
            public string Subject { get; set; }
            public int Hours { get; set; }
            public string StatusText { get; set; }
        }

        public MainWindow()
        {
            InitializeComponent();
            _service = new JournalService();

            DpDate.SelectedDate = DateTime.Today;
            TxtStatMonth.Text = DateTime.Today.Month.ToString();
            TxtStatYear.Text = DateTime.Today.Year.ToString();

            RefreshUI();
        }

        private void RefreshUI()
        {
            CmbStudents.ItemsSource = null;
            CmbStudents.ItemsSource = _service.Students;
            if (_service.Students.Any()) CmbStudents.SelectedIndex = 0;

            var groups = _service.Students.Select(s => s.GroupName).Distinct().ToList();
            groups.Insert(0, "Все группы");
            CmbStatGroup.ItemsSource = groups;
            CmbStatGroup.SelectedIndex = 0;

            GridRecords.ItemsSource = _service.Records
                .OrderByDescending(r => r.Date)
                .Select(r =>
                {
                    var st = _service.Students.FirstOrDefault(s => s.Id == r.StudentId);
                    string statusText = r.Status == AttendanceStatus.Present ? "Присутствовал"
                        : r.Status == AttendanceStatus.AbsentUnexcused ? "Неуважительная"
                        : "Уважительная";

                    return new RecordGridRow
                    {
                        Id = r.Id,
                        Date = r.Date,
                        StudentName = st?.FullName ?? "Неизвестно",
                        GroupName = st?.GroupName ?? "-",
                        Subject = r.Subject,
                        Hours = r.Hours,
                        StatusText = statusText
                    };
                }).ToList();
        }

        private void BtnAddStudent_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _service.AddStudent(TxtStudentName.Text, TxtGroupName.Text);
                TxtStudentName.Clear();
                RefreshUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnAddRecord_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!(CmbStudents.SelectedItem is Student student))
                    throw new Exception("Выберите студента.");
                if (!int.TryParse(TxtHours.Text, out int hours))
                    throw new Exception("Укажите корректное число часов.");

                var date = DpDate.SelectedDate ?? DateTime.Today;
                var tag = ((ComboBoxItem)CmbStatus.SelectedItem).Tag.ToString();
                var status = (AttendanceStatus)Enum.Parse(typeof(AttendanceStatus), tag);

                _service.AddRecord(student.Id, TxtSubject.Text, date, hours, status);
                RefreshUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDeleteRecord_Click(object sender, RoutedEventArgs e)
        {
            if (GridRecords.SelectedItem is RecordGridRow row)
            {
                _service.DeleteRecord(row.Id);
                RefreshUI();
            }
        }

        private void BtnCalcStats_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(TxtStatMonth.Text, out int month) || !int.TryParse(TxtStatYear.Text, out int year))
                    throw new Exception("Месяц и год должны быть числами.");

                GridStats.ItemsSource = _service.GetMonthlyStatistics(year, month, CmbStatGroup.SelectedItem?.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
