namespace LoanSystemApi.Dtos
{
    public class ApplicationListItemDto
    {
        // loan
        public int Id { get; set; }
        public int ClientId { get; set; }
        public decimal Amount { get; set; }
        public int TermInMonths { get; set; }
        public string Status { get; set; } = "";
        public DateTime CreatedAt { get; set; }

        // client
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string PersonalNumber { get; set; } = "";
        public decimal MonthlyIncome { get; set; }
    }
}
