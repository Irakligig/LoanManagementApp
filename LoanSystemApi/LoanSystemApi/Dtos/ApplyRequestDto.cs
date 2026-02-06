namespace LoanSystemApi.Dtos;

public class ApplyRequestDto
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string PersonalNumber { get; set; } = "";
    public decimal MonthlyIncome { get; set; }

    public decimal Amount { get; set; }
    public int TermInMonths { get; set; }
}
