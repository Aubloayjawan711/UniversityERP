using System.Collections.ObjectModel;
using System.Windows.Input;
using UniversityERP.Commands;
using UniversityERP.Models;
using UniversityERP.Views;

namespace UniversityERP.ViewModels
{
    public class AdmissionsViewModel : BaseViewModel
    {
        public ObservableCollection<Admission> Admissions { get; set; }

        private Admission? selectedAdmission;
        public Admission? SelectedAdmission
        {
            get => selectedAdmission;
            set
            {
                selectedAdmission = value;
                OnPropertyChanged();

                // تحديث حالة الأزرار
                (AcceptCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (RejectCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand AddAdmissionCommand { get; }
        public ICommand AcceptCommand { get; }
        public ICommand RejectCommand { get; }

        public AdmissionsViewModel()
        {
            Admissions = new ObservableCollection<Admission>
            {
                new Admission
                {
                    Id = 1,
                    StudentName = "محمد أحمد",
                    NationalId = "1234567890",
                    Department = "تقنية معلومات",
                    Status = "قيد المراجعة"
                }
            };

            AddAdmissionCommand = new RelayCommand(_ => AddAdmission());
            AcceptCommand = new RelayCommand(_ => Accept(), _ => SelectedAdmission != null);
            RejectCommand = new RelayCommand(_ => Reject(), _ => SelectedAdmission != null);
        }

        private void AddAdmission()
        {
            AddAdmissionWindow window = new AddAdmissionWindow();
            window.ShowDialog();

            if (AddAdmissionViewModel.NewAdmission != null)
            {
                AddAdmissionViewModel.NewAdmission.Id = Admissions.Count + 1;
                AddAdmissionViewModel.NewAdmission.Status = "قيد المراجعة";

                Admissions.Add(AddAdmissionViewModel.NewAdmission);
            }
        }

        private void Accept()
        {
            if (SelectedAdmission != null)
                SelectedAdmission.Status = "مقبول";
        }

        private void Reject()
        {
            if (SelectedAdmission != null)
                SelectedAdmission.Status = "مرفوض";
        }
    }
}
