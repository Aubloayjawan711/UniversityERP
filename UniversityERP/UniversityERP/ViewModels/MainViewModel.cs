using System.Windows;
using System.Windows.Input;
using UniversityERP.Commands;
using UniversityERP.Views;

namespace UniversityERP.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private object? _currentView;

        public object CurrentView
        {
            get => _currentView!;
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        public ICommand ShowDashboardCommand { get; }
        public ICommand ShowStudentsCommand { get; }
        public ICommand ShowAdmissionsCommand { get; }
        public ICommand ShowFinanceCommand { get; }
        public ICommand ShowReportsCommand { get; }
        public ICommand ShowScheduleCommand { get; }
        public ICommand ShowGradesCommand { get; }
        public ICommand ShowSettingsCommand { get; }
        public ICommand LogoutCommand { get; }

        public MainViewModel()
        {
            CurrentView = new DashboardView();

            ShowDashboardCommand = new RelayCommand(_ => CurrentView = new DashboardView());
            ShowStudentsCommand = new RelayCommand(_ => CurrentView = new StudentsView());
            ShowAdmissionsCommand = new RelayCommand(_ => CurrentView = new AdmissionsView());
            ShowFinanceCommand = new RelayCommand(_ => CurrentView = new FinanceView());
            ShowReportsCommand = new RelayCommand(_ => CurrentView = new ReportsView());
            ShowScheduleCommand = new RelayCommand(_ => CurrentView = new ScheduleView());
            ShowGradesCommand = new RelayCommand(_ => CurrentView = new GradesView());
            ShowSettingsCommand = new RelayCommand(_ => CurrentView = new SettingsView());

            LogoutCommand = new RelayCommand(_ => Logout());
        }

        private void Logout()
        {
            LoginWindow login = new LoginWindow();

            // نخلي نافذة تسجيل الدخول هي الرئيسية
            Application.Current.MainWindow = login;

            login.Show();

            // نغلق النافذة الحالية (النظام)
            foreach (Window window in Application.Current.Windows)
            {
                if (window is MainWindow)
                {
                    window.Close();
                    break;
                }
            }
        }

    }
}
