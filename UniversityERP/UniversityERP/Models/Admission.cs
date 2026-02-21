using System.ComponentModel;

namespace UniversityERP.Models
{
    public class Admission : INotifyPropertyChanged
    {
        public int Id { get; set; }

        public string StudentName { get; set; } = "";
        public string NationalId { get; set; } = "";
        public string Department { get; set; } = "";

        private string status = "قيد المراجعة";
        public string Status
        {
            get => status;
            set
            {
                status = value;
                OnPropertyChanged(nameof(Status));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
