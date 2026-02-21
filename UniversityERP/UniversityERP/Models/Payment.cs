using System;

namespace UniversityERP.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public string StudentName { get; set; } = "";
        public decimal Amount { get; set; }
        public string Status { get; set; } = "مدفوع";
        public DateTime PaymentDate { get; set; }
    }
}
