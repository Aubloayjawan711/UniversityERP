using System.Windows;
using System.Windows.Input;
using UniversityERP.Commands;
using UniversityERP.Data;
using UniversityERP.Models;

namespace UniversityERP.ViewModels
{
    public class AddScheduleViewModel : BaseViewModel
    {
        public string CourseName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string Day { get; set; } = string.Empty;
        public string Time { get; set; } = string.Empty;
        public string Hall { get; set; } = string.Empty;

        public ICommand SaveCommand { get; }

        public AddScheduleViewModel()
        {
            SaveCommand = new RelayCommand(_ => Save());
        }

        private void Save()
        {
            var schedule = new Schedule
            {
                CourseName = CourseName,
                DoctorName = DoctorName,
                Day = Day,
                Time = Time,
                Hall = Hall
            };

            AppData.Schedules.Add(schedule);

            MessageBox.Show("تم إضافة المحاضرة ✅");

            // إغلاق النافذة
            Application.Current.Windows
                .OfType<Window>()
                .SingleOrDefault(w => w.IsActive)?
                .Close();
        }
    }
}
