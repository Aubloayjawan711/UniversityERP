using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using UniversityERP.Commands;
using UniversityERP.Models;
using UniversityERP.Views;

namespace UniversityERP.ViewModels
{
    public class StudentsViewModel : BaseViewModel
    {
        public ObservableCollection<Student> Students { get; set; }
        private ObservableCollection<Student> _allStudents;


        private Student? _selectedStudent;
        public Student? SelectedStudent
        {
            get => _selectedStudent;
            set
            {
                _selectedStudent = value;
                OnPropertyChanged();

                // تحديث حالة الأزرار
                (DeleteStudentCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (EditStudentCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                FilterStudents();
            }
        }




        public ICommand AddStudentCommand { get; }
        public ICommand DeleteStudentCommand { get; }
        public ICommand EditStudentCommand { get; }
        public ICommand ToggleStatusCommand { get; }
        public ICommand ShowDetailsCommand { get; }



        public StudentsViewModel()
        {
            // بيانات وهمية
            ToggleStatusCommand = new RelayCommand(_ => ToggleStatus());
            ShowDetailsCommand = new RelayCommand(_ => ShowDetails());


            _allStudents = new ObservableCollection<Student>
{

    new Student { Id=1, Name="أحمد علي", NationalId="1234567890", Department="تقنية معلومات", Level=3, Status="نشط" },
    new Student { Id=2, Name="سارة محمد", NationalId="0987654321", Department="إدارة أعمال", Level=2, Status="نشط" }
};

            Students = new ObservableCollection<Student>(_allStudents);


            AddStudentCommand = new RelayCommand(_ => AddStudent());
            DeleteStudentCommand = new RelayCommand(_ => DeleteStudent(), _ => SelectedStudent != null);
            EditStudentCommand = new RelayCommand(EditStudent, _ => SelectedStudent != null);


        }

        private void AddStudent()
        {
            AddStudentWindow window = new AddStudentWindow();
            window.ShowDialog();

            if (AddStudentViewModel.NewStudent != null)
            {
                AddStudentViewModel.NewStudent.Id = Students.Count + 1;
                Students.Add(AddStudentViewModel.NewStudent);
            }
        }


        private void DeleteStudent()
        {
            if (SelectedStudent != null)
                Students.Remove(SelectedStudent);
        }
        private void EditStudent(object? obj)
        {
            if (SelectedStudent == null)
                return;

            var window = new EditStudentWindow(SelectedStudent);
            window.ShowDialog();
            MessageBox.Show("تم الضغط على تعديل");
        }
        private void FilterStudents()
        {
            Students.Clear();

            foreach (var student in _allStudents)
            {
                if (string.IsNullOrWhiteSpace(SearchText) ||
                    student.Name.Contains(SearchText))
                {
                    Students.Add(student);
                }
            }
        }
        private void ToggleStatus()
        {
            if (SelectedStudent == null) return;

            SelectedStudent.Status =
                SelectedStudent.Status == "نشط"
                ? "موقوف"
                : "نشط";

            OnPropertyChanged(nameof(Students));
        }
        private void ShowDetails()
{
    if (SelectedStudent == null)
    {
        MessageBox.Show("اختر طالب أولاً");
        return;
    }

    var window = new StudentDetailsWindow
    {
        DataContext = SelectedStudent
    };

    window.ShowDialog();
}





    }
}
