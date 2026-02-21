using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using UniversityERP.Data;
using UniversityERP.Models;
using System.ComponentModel;

namespace UniversityERP.Views
{
    public partial class GradesView : UserControl, INotifyPropertyChanged
    {
        private ICollectionView _gradesView;

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                _gradesView.Refresh(); // تحديث الفلترة
            }
        }

        public ICollectionView Grades => _gradesView;

        public GradesView()
        {
            InitializeComponent();

            // إنشاء View للدرجات
            _gradesView = CollectionViewSource.GetDefaultView(AppData.Grades);
            _gradesView.Filter = FilterGrades;

            DataContext = this;
        }

        // دالة الفلترة
        private bool FilterGrades(object obj)
        {
            if (obj is not Grade grade)
                return false;

            if (string.IsNullOrWhiteSpace(SearchText))
                return true;

            return grade.StudentName.Contains(SearchText) ||
                   grade.CourseName.Contains(SearchText);
        }

        private void AddGrade_Click(object sender, RoutedEventArgs e)
        {
            AddGradeWindow window = new AddGradeWindow();
            window.ShowDialog();
        }

        private void DeleteGrade_Click(object sender, RoutedEventArgs e)
        {
            if (GradesGrid.SelectedItem == null)
            {
                MessageBox.Show("اختر درجة أولاً");
                return;
            }

            var result = MessageBox.Show(
                "هل تريد حذف الدرجة؟",
                "تأكيد الحذف",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                var selected = GradesGrid.SelectedItem as Grade;

                if (selected != null)
                    AppData.Grades.Remove(selected);
            }
        }

        private void EditGrade_Click(object sender, RoutedEventArgs e)
        {
            if (GradesGrid.SelectedItem is not Grade selected)
            {
                MessageBox.Show("اختر درجة للتعديل");
                return;
            }

            AddGradeWindow window = new AddGradeWindow(selected);
            window.ShowDialog();

            GradesGrid.Items.Refresh();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
