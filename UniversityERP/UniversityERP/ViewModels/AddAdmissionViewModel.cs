using System.Windows;
using System.Windows.Input;
using UniversityERP.Commands;
using UniversityERP.Models;

namespace UniversityERP.ViewModels

{
    public class AddAdmissionViewModel : BaseViewModel
    {
        public static Admission? NewAdmission { get; private set; }

        public string StudentName { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;

        public ICommand SaveCommand { get; }

        public AddAdmissionViewModel()
        {
            SaveCommand = new RelayCommand(_ => Save());

        }

        private void Save()
        {
            NewAdmission = new Admission
            {
                StudentName = StudentName,
                NationalId = NationalId,
                Department = Department,
                Status = "قيد المراجعة"
            };

            Application.Current.Windows
                .OfType<Window>()
                .SingleOrDefault(w => w is Views.AddAdmissionWindow)?
                .Close();
        }
    }
}
