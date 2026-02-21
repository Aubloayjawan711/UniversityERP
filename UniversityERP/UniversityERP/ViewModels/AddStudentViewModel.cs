using System;
using System.Windows;
using System.Windows.Input;
using UniversityERP.Commands;
using UniversityERP.Models;

namespace UniversityERP.ViewModels

{
    public class AddStudentViewModel : BaseViewModel
    {
        public string Name { get; set; } = "";
        public string NationalId { get; set; } = "";
        public string Department { get; set; } = "";
        public int Level { get; set; }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public static Student? NewStudent { get; private set; }


        public AddStudentViewModel()
        {
            SaveCommand = new RelayCommand(_ => Save());
            CancelCommand = new RelayCommand(_ => Cancel());
        }



        private void Save()
        {
            NewStudent = new Student
            {
                Name = Name,
                NationalId = NationalId,
                Department = Department,
                Level = Level,
                Status = "نشط"
            };


            Application.Current.Windows[^1].Close();
        }
        private void Cancel()
        {
            NewStudent = null;
        }

    }
}
