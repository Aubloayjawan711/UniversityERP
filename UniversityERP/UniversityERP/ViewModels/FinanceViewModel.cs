using System.Collections.ObjectModel;
using System.Linq;
using UniversityERP.Models;
using UniversityERP.Services;

namespace UniversityERP.ViewModels
{
    public class FinanceViewModel : BaseViewModel
    {
        public ObservableCollection<Payment> Payments =>
            FinanceService.Payments;

        public decimal TotalFees => 3000000;

        public decimal PaidFees =>
            Payments.Sum(p => p.Amount);

        public decimal RemainingFees =>
            TotalFees - PaidFees;
    }
}
