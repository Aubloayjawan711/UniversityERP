using System.Windows;
using UniversityERP.Models;
using UniversityERP.ViewModels;

namespace UniversityERP.Views
{
    public partial class EditStudentWindow : Window
    {
        public EditStudentWindow(Student student)
        {
            InitializeComponent();
            DataContext = new EditStudentViewModel(student, this);
        }
    }
}
