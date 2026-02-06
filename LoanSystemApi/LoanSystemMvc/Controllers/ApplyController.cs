using LoanSystemMvc.Services;
using LoanSystemMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace LoanSystemMvc.Controllers
{
    public class ApplyController : Controller
    {
        private readonly ILoanSystemApiClient _api;

        public ApplyController(ILoanSystemApiClient api)
        {
            _api = api;
        }

        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.ApiBase = _api.BaseAddress?.ToString();
            return View(new ApplyVm { TermInMonths = 12 });
        }

        [HttpPost]
        public async Task<IActionResult> Index(ApplyVm vm)
        {
            ViewBag.ApiBase = _api.BaseAddress?.ToString();

            if (!ModelState.IsValid)
                return View(vm);


            var (ok, body) = await _api.ApplyAsync(vm);

            if (ok)
            {
                try
                {
                    // Parse the response to get loanId
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var result = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(body, options);

                    if (result != null && result.TryGetValue("loanId", out var loanIdElement))
                    {
                        var loanId = loanIdElement.GetInt32();
                        TempData["Success"] = "Application submitted successfully!";
                        return RedirectToAction("Details", "Admin", new { id = loanId });
                    }
                }
                catch
                {
                    // If parsing fails, show raw response
                    ViewBag.Error = "Application submitted but couldn't parse response: " + body;
                    return View(vm);
                }
            }

            ViewBag.Error = "Failed to submit application: " + body;
            return View(vm);
        }
    }
}