using System.Windows;

namespace UniversityERP.Views
{
    public partial class ScheduleView
    {
        public ScheduleView()
        {
            InitializeComponent();
        }

        private void AddSchedule_Click(object sender, RoutedEventArgs e)
        {
            AddScheduleWindow window = new AddScheduleWindow();
            window.ShowDialog();
        }
    }
}
