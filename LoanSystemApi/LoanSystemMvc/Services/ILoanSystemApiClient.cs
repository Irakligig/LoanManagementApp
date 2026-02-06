using LoanSystemMvc.ViewModels;

namespace LoanSystemMvc.Services
{
    public interface ILoanSystemApiClient
    {
        Uri? BaseAddress { get; }
        Task<(bool ok, string body)> ApplyAsync(ApplyVm vm);
        Task<List<ApplicationListItemVm>> GetApplicationsAsync();
        Task<ApplicationListItemVm?> GetApplicationAsync(int id);
        Task<List<ScheduleRowVm>> GetScheduleAsync(int id);
        Task<bool> ApproveAsync(int id);
    }
}