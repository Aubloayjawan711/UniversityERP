using System.Windows;
using System.Windows.Input;
using UniversityERP.Commands;
using UniversityERP.Models;

namespace UniversityERP.ViewModels
{
    public class EditStudentViewModel : BaseViewModel
    {
        private readonly Window _window;

        public Student Student { get; }

        public string Name
        {
            get => Student.Name;
            set { Student.Name = value; OnPropertyChanged(); }
        }

        public string NationalId
        {
            get => Student.NationalId;
            set { Student.NationalId = value; OnPropertyChanged(); }
        }

        public string Department
        {
            get => Student.Department;
            set { Student.Department = value; OnPropertyChanged(); }
        }

        public int Level
        {
            get => Student.Level;
            set { Student.Level = value; OnPropertyChanged(); }
        }

        public string Status
        {
            get => Student.Status;
            set { Student.Status = value; OnPropertyChanged(); }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public EditStudentViewModel(Student student, Window window)
        {
            Student = student;
            _window = window;

            SaveCommand = new RelayCommand(_ => _window.Close());
            CancelCommand = new RelayCommand(_ => _window.Close());
        }
    }
}
