using System;
using System.Collections.ObjectModel;
using UniversityERP.Models;

namespace UniversityERP.Services
{
    public static class FinanceService
    {
        public static ObservableCollection<Payment> Payments { get; set; }
            = new ObservableCollection<Payment>
            {
                new Payment
                {
                    Id = 1,
                    StudentName = "محمد أحمد",
                    Amount = 500000,
                    Status = "مدفوع",
                    PaymentDate = DateTime.Now
                }
            };
    }
}
