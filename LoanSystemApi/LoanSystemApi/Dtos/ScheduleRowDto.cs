namespace LoanSystemApi.Dtos
{
    public class ScheduleRowDto
    {
        public int Id { get; set; }
        public int LoanId { get; set; }
        public DateTime DueDate { get; set; }
        public decimal AmountToPay { get; set; }
    }
}
