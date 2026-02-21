using System.Windows;
using UniversityERP.ViewModels;

namespace UniversityERP
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
