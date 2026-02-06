using System.ComponentModel.DataAnnotations;

namespace LoanSystemMvc.ViewModels
{
    public class ApplyVm
    {
        [Required(ErrorMessage = "First name is required")]
        public string FirstName { get; set; } = "";

        [Required(ErrorMessage = "Last name is required")]
        public string LastName { get; set; } = "";

        [Required(ErrorMessage = "Personal number is required")]
        public string PersonalNumber { get; set; } = "";

        [Required(ErrorMessage = "Monthly income is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Monthly income must be greater than 0")]
        public decimal MonthlyIncome { get; set; }

        [Required(ErrorMessage = "Loan amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Term is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Term must be at least 1 month")]
        public int TermInMonths { get; set; } = 12;
    }
}