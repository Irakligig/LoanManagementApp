namespace LoanSystemApi.Models
{
    public class Client
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string PersonalNumber { get; set; } = "";
        public decimal MonthlyIncome { get; set; }
    }
}
