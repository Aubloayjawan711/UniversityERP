using System.Windows;
using UniversityERP.ViewModels;

namespace UniversityERP.Views
{

    public partial class LoginWindow : Window
    {
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            var vm = DataContext as LoginViewModel;
            if (vm != null)
            {
                vm.LoginFromView(PasswordBox.Password);
            }
        }

        public LoginWindow()
        {
            InitializeComponent();
        }

    }
}
