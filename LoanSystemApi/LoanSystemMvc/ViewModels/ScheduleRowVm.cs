namespace LoanSystemMvc.ViewModels
{
    public class ScheduleRowVm
    {
        public int Id { get; set; }
        public int LoanId { get; set; }
        public DateTime DueDate { get; set; }
        public decimal AmountToPay { get; set; }
    }
}