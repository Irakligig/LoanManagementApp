using LoanSystemApi.Dtos;
using LoanSystemApi.Models;

namespace LoanSystemApi.Repositories
{
    public interface ILoanRepository
    {
        Task<int> InsertClientAsync(Client client);
        Task<int> InsertLoanApplicationAsync(LoanApplication loan);

        Task<IEnumerable<ApplicationListItemDto>> GetApplicationsAsync();
        Task<ApplicationListItemDto?> GetApplicationByIdAsync(int loanId);

        Task<IEnumerable<ScheduleRowDto>> GetScheduleAsync(int loanId);

        Task ApproveAsync(int loanId);
    }
}
