using System.Windows;
using UniversityERP.Data;
using UniversityERP.Models;

namespace UniversityERP.Views
{
    public partial class AddScheduleWindow : Window
    {
        private Schedule _schedule;
        private bool _isEdit;

        //  إضافة
        public AddScheduleWindow()
        {
            InitializeComponent();
            _schedule = new Schedule();
            _isEdit = false;
        }

        //  تعديل
        public AddScheduleWindow(Schedule schedule)
        {
            InitializeComponent();

            _schedule = schedule;
            _isEdit = true;

            // تعبئة الحقول
            CourseNameBox.Text = schedule.CourseName;
            DoctorNameBox.Text = schedule.DoctorName;
            DayBox.Text = schedule.Day;
            TimeBox.Text = schedule.Time;
            HallBox.Text = schedule.Hall;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            _schedule.CourseName = CourseNameBox.Text;
            _schedule.DoctorName = DoctorNameBox.Text;
            _schedule.Day = DayBox.Text;
            _schedule.Time = TimeBox.Text;
            _schedule.Hall = HallBox.Text;

            // لو إضافة جديدة فقط
            if (!_isEdit)
                AppData.Schedules.Add(_schedule);

            MessageBox.Show("تم الحفظ بنجاح ✅");

            Close();
        }
    }
}
