using LoanSystemMvc.ViewModels;
using System.Text;
using System.Text.Json;

namespace LoanSystemMvc.Services
{
    public class LoanSystemApiClient : ILoanSystemApiClient
    {
        private readonly HttpClient _http;

        public LoanSystemApiClient(HttpClient http)
        {
            _http = http;
        }

        public Uri? BaseAddress => _http.BaseAddress;

        public async Task<(bool ok, string body)> ApplyAsync(ApplyVm vm)
        {
            var json = JsonSerializer.Serialize(vm);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync("apply", content);
            var body = await response.Content.ReadAsStringAsync();

            return (response.IsSuccessStatusCode, body);
        }

        public async Task<List<ApplicationListItemVm>> GetApplicationsAsync()
        {
            try
            {
                var response = await _http.GetAsync("applications");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    return JsonSerializer.Deserialize<List<ApplicationListItemVm>>(json, options) ?? new List<ApplicationListItemVm>();
                }
                return new List<ApplicationListItemVm>();
            }
            catch
            {
                return new List<ApplicationListItemVm>();
            }
        }

        public async Task<ApplicationListItemVm?> GetApplicationAsync(int id)
        {
            try
            {
                var response = await _http.GetAsync($"applications/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    return JsonSerializer.Deserialize<ApplicationListItemVm>(json, options);
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<ScheduleRowVm>> GetScheduleAsync(int id)
        {
            try
            {
                var response = await _http.GetAsync($"applications/{id}/schedule");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    return JsonSerializer.Deserialize<List<ScheduleRowVm>>(json, options) ?? new List<ScheduleRowVm>();
                }
                return new List<ScheduleRowVm>();
            }
            catch
            {
                return new List<ScheduleRowVm>();
            }
        }

        public async Task<bool> ApproveAsync(int id)
        {
            try
            {
                var response = await _http.PostAsync($"approve/{id}", null);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}