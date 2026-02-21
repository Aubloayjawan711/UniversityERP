using System.Collections.Generic;
using System.Windows;

namespace UniversityERP.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private string _username = string.Empty;
        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged();
            }
        }

        private string _password = string.Empty;
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
            }
        }


        private readonly Dictionary<string, string> _users =
            new()
            {
                { "admin", "1234" },
                { "student", "1111" }
            };

        public void LoginFromView(string password)
        {
            Password = password;

            if (_users.TryGetValue(Username, out var storedPassword) &&
                storedPassword == Password)
            {
                MainWindow main = new MainWindow();
                main.Show();
                Application.Current.Windows[0]?.Close();
            }
            else
            {
                MessageBox.Show(
                    "اسم المستخدم أو كلمة المرور غير صحيحة",
                    "خطأ",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
