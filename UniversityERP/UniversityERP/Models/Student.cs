namespace UniversityERP.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string NationalId { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public int Level { get; set; }
        public string Status { get; set; } = "نشط";
    }
}
