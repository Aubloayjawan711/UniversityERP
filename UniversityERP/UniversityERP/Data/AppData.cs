using System.Collections.ObjectModel;
using UniversityERP.Models;

namespace UniversityERP.Data
{
    public static class AppData
    {
        public static ObservableCollection<Schedule> Schedules
            = new ObservableCollection<Schedule>();
       public static ObservableCollection<Grade> Grades { get; set; }
    = new ObservableCollection<Grade>();

    }
}
