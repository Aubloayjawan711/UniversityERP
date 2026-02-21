using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using UniversityERP.Commands;
using UniversityERP.Data;
using UniversityERP.Models;
using UniversityERP.Views;

namespace UniversityERP.ViewModels
{
    public class ScheduleViewModel : BaseViewModel
    {
        private ObservableCollection<Schedule> _allSchedules
     = new ObservableCollection<Schedule>();

        private ObservableCollection<Schedule> _schedules
            = new ObservableCollection<Schedule>();

        public ObservableCollection<Schedule> Schedules
        {
            get => _schedules;
            set
            {
                _schedules = value;
                OnPropertyChanged();
            }
        }


        private string _searchText = "";
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                ApplySearch();
            }
        }

        public ICommand AddScheduleCommand { get; }
        public ICommand DeleteScheduleCommand { get; }
        public ICommand EditScheduleCommand { get; }

        public ScheduleViewModel()
        {
            // تحميل البيانات
            _allSchedules = AppData.Schedules;
            Schedules = new ObservableCollection<Schedule>(_allSchedules);

            AddScheduleCommand = new RelayCommand(_ => OpenAddWindow());
            DeleteScheduleCommand = new RelayCommand(DeleteSchedule);
            EditScheduleCommand = new RelayCommand(EditSchedule);
        }

     
        //  إضافة
   
        private void OpenAddWindow()
        {
            AddScheduleWindow window = new AddScheduleWindow();
            window.ShowDialog();

            RefreshData();
        }

 
        //  حذف
       
        private void DeleteSchedule(object? obj)
        {
            if (obj is Schedule schedule)
            {
                var result = MessageBox.Show(
                    "هل تريد حذف المحاضرة؟",
                    "تأكيد الحذف",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    AppData.Schedules.Remove(schedule);
                    RefreshData();
                }
            }
        }

     
        //  تعديل
 
        private void EditSchedule(object? obj)
        {
            if (obj is Schedule schedule)
            {
                AddScheduleWindow window =
                    new AddScheduleWindow(schedule);

                window.ShowDialog();

                RefreshData();
            }
        }

        // البحث
    
        private void ApplySearch()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                Schedules =
                    new ObservableCollection<Schedule>(_allSchedules);
            }
            else
            {
                var filtered =
                    _allSchedules.Where(s =>
                        (s.CourseName?.ToLower().Contains(SearchText.ToLower()) ?? false) ||
                        (s.DoctorName?.ToLower().Contains(SearchText.ToLower()) ?? false) ||
                        (s.Day?.ToLower().Contains(SearchText.ToLower()) ?? false));

                Schedules =
                    new ObservableCollection<Schedule>(filtered);
            }
        }

     
        //  تحديث البيانات
     
        private void RefreshData()
        {
            _allSchedules = AppData.Schedules;
            ApplySearch();
        }
    }
}
