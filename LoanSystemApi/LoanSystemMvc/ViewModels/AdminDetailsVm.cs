namespace LoanSystemMvc.ViewModels
{
    public class AdminDetailsVm
    {
        public ApplicationListItemVm? Application { get; set; }
        public List<ScheduleRowVm> Schedule { get; set; } = new();
        public string? Error { get; set; }
        public string? Info { get; set; }
    }
}