using System.Windows;
using UniversityERP.Models;
using UniversityERP.Data;

namespace UniversityERP.Views
{
    public partial class AddGradeWindow : Window
    {
        private Grade? _grade;   // لتحديد هل إضافة أو تعديل

        //  Constructor للإضافة
        public AddGradeWindow()
        {
            InitializeComponent();
        }

        //  Constructor للتعديل
        public AddGradeWindow(Grade grade)
        {
            InitializeComponent();
            _grade = grade;

            // تعبئة البيانات
            StudentBox.Text = grade.StudentName;
            CourseBox.Text = grade.CourseName;
            MidtermBox.Text = grade.Midterm.ToString();
            FinalBox.Text = grade.Final.ToString();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            double mid = double.Parse(MidtermBox.Text);
            double fin = double.Parse(FinalBox.Text);
            double total = mid + fin;

            string letter =
                total >= 90 ? "A" :
                total >= 80 ? "B" :
                total >= 70 ? "C" :
                total >= 60 ? "D" : "F";

            // إذا تعديل
            if (_grade != null)
            {
                _grade.StudentName = StudentBox.Text;
                _grade.CourseName = CourseBox.Text;
                _grade.Midterm = mid;
                _grade.Final = fin;
                _grade.Total = total;
                _grade.GradeLetter = letter;
            }
            else // إضافة
            {
                AppData.Grades.Add(new Grade
                {
                    StudentName = StudentBox.Text,
                    CourseName = CourseBox.Text,
                    Midterm = mid,
                    Final = fin,
                    Total = total,
                    GradeLetter = letter
                });
            }

            Close();
        }
    }
}
