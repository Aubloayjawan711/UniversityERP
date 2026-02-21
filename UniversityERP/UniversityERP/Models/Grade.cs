namespace UniversityERP.Models
{
    public class Grade
    {
        public string? StudentName { get; set; }
        public string? CourseName { get; set; }
        public double Midterm { get; set; }
        public double Final { get; set; }
        public double Total { get; set; }
        public string? GradeLetter { get; set; }
    }
}
