using System.Windows;
using UniversityERP.ViewModels;

namespace UniversityERP.Views
{
    public partial class AddStudentWindow : Window
    {
        public AddStudentWindow()
        {
            InitializeComponent();

         
            DataContext = new AddStudentViewModel();
        }
    }
}
