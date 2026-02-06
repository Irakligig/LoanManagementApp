using System.Data;
using Dapper;
using LoanSystemApi.Dtos;
using LoanSystemApi.Models;
using Microsoft.Data.SqlClient;

namespace LoanSystemApi.Repositories;

public class LoanRepository : ILoanRepository
{
    private readonly string _cs;

    public LoanRepository(IConfiguration config)
    {
        var raw = config.GetConnectionString("Default");
        if (string.IsNullOrWhiteSpace(raw))
            throw new InvalidOperationException("ConnectionStrings:Default is empty at runtime.");
        _cs = new SqlConnectionStringBuilder(raw).ConnectionString;
    }

    private async Task<SqlConnection> OpenConnectionAsync()
    {
        var con = new SqlConnection(_cs);
        await con.OpenAsync();
        return con;
    }

    public async Task<int> InsertClientAsync(Client client)
    {
        const string sql = @"
INSERT INTO Clients (FirstName, LastName, PersonalNumber, MonthlyIncome)
VALUES (@FirstName, @LastName, @PersonalNumber, @MonthlyIncome);
SELECT CAST(SCOPE_IDENTITY() AS INT);
";
        using var db = await OpenConnectionAsync();
        return await db.ExecuteScalarAsync<int>(sql, client);
    }

    public async Task<int> InsertLoanApplicationAsync(LoanApplication loan)
    {
        const string sql = @"
INSERT INTO LoanApplications (ClientId, Amount, TermInMonths, Status, CreatedAt)
VALUES (@ClientId, @Amount, @TermInMonths, @Status, @CreatedAt);
SELECT CAST(SCOPE_IDENTITY() AS INT);
";
        using var db = await OpenConnectionAsync();
        return await db.ExecuteScalarAsync<int>(sql, loan);
    }

    public async Task<IEnumerable<ApplicationListItemDto>> GetApplicationsAsync()
    {
        const string sql = @"
SELECT 
    l.Id, l.ClientId, l.Amount, l.TermInMonths, l.Status, l.CreatedAt,
    c.FirstName, c.LastName, c.PersonalNumber, c.MonthlyIncome
FROM LoanApplications l
JOIN Clients c ON c.Id = l.ClientId
ORDER BY l.CreatedAt DESC;
";
        using var db = await OpenConnectionAsync();
        return await db.QueryAsync<ApplicationListItemDto>(sql);
    }

    public async Task<ApplicationListItemDto?> GetApplicationByIdAsync(int loanId)
    {
        const string sql = @"
SELECT TOP 1
    l.Id, l.ClientId, l.Amount, l.TermInMonths, l.Status, l.CreatedAt,
    c.FirstName, c.LastName, c.PersonalNumber, c.MonthlyIncome
FROM LoanApplications l
JOIN Clients c ON c.Id = l.ClientId
WHERE l.Id = @Id;
";
        using var db = await OpenConnectionAsync();
        return await db.QueryFirstOrDefaultAsync<ApplicationListItemDto>(sql, new { Id = loanId });
    }

    public async Task<IEnumerable<ScheduleRowDto>> GetScheduleAsync(int loanId)
    {
        const string sql = @"
SELECT Id, LoanId, DueDate, AmountToPay
FROM RepaymentSchedules
WHERE LoanId = @LoanId
ORDER BY DueDate;
";
        using var db = await OpenConnectionAsync();
        return await db.QueryAsync<ScheduleRowDto>(sql, new { LoanId = loanId });
    }

    public async Task ApproveAsync(int loanId)
    {
        using var db = await OpenConnectionAsync();
        using var tx = db.BeginTransaction();

        // 1) load loan row
        const string loanSql = @"SELECT TOP 1 * FROM LoanApplications WHERE Id = @Id;";
        var loan = await db.QueryFirstOrDefaultAsync<LoanApplication>(loanSql, new { Id = loanId }, tx);
        if (loan is null)
            throw new InvalidOperationException("Loan application not found.");

        // Only Pending can be approved
        if (!string.Equals(loan.Status, "Pending", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Only Pending applications can be approved.");

        // 2) update status
        const string updateSql = @"UPDATE LoanApplications SET Status='Approved' WHERE Id=@Id;";
        await db.ExecuteAsync(updateSql, new { Id = loanId }, tx);

        // 3) generate monthly schedule
        var monthlyPayment = decimal.Round(loan.Amount / loan.TermInMonths, 2, MidpointRounding.AwayFromZero);
        var start = DateTime.Today;

        const string insertSql = @"
INSERT INTO RepaymentSchedules (LoanId, DueDate, AmountToPay)
VALUES (@LoanId, @DueDate, @AmountToPay);
";

        for (int m = 1; m <= loan.TermInMonths; m++)
        {
            await db.ExecuteAsync(insertSql, new
            {
                LoanId = loan.Id,
                DueDate = start.AddMonths(m),
                AmountToPay = monthlyPayment
            }, tx);
        }

        tx.Commit();
    }
}
