using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using UniversityERP.Commands;
using UniversityERP.Data;
using UniversityERP.Models;
using UniversityERP.ViewModels;

public class GradesViewModel : BaseViewModel
{
    // القائمة الأصلية
    private ObservableCollection<Grade> _allGrades;

    // المعروضة في الجدول
    private ObservableCollection<Grade> _grades = new();
    
    public ObservableCollection<Grade> Grades
    {
        get => _grades;
        set
        {
            _grades = value;
            OnPropertyChanged();
        }
    }

    // نص البحث

    private string _searchText = string.Empty;

    public string SearchText
    {
        get => _searchText;
        set
        {
            _searchText = value;
            OnPropertyChanged();
            Search(); 
        }
    }

    public GradesViewModel()
    {
        _allGrades = AppData.Grades;
        Grades = new ObservableCollection<Grade>(_allGrades);
    }


    // دالة البحث
    private void Search()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            Grades = new ObservableCollection<Grade>(_allGrades);
        }
        else
        {
            var filtered = _allGrades
     .Where(g =>
         (g.StudentName ?? string.Empty)
             .ToLower()
             .Contains((SearchText ?? string.Empty).ToLower()) ||

         (g.CourseName ?? string.Empty)
             .ToLower()
             .Contains((SearchText ?? string.Empty).ToLower()))
     .ToList();

        }
    }
}
