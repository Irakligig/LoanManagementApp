using LoanSystemMvc.Services;
using LoanSystemMvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LoanSystemMvc.Controllers
{
    public class AdminController : Controller
    {
        private readonly ILoanSystemApiClient _api;

        public AdminController(ILoanSystemApiClient api)
        {
            _api = api;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var applications = await _api.GetApplicationsAsync();
            ViewBag.ApiBase = _api.BaseAddress?.ToString();
            return View(applications);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var vm = new AdminDetailsVm
            {
                Application = await _api.GetApplicationAsync(id),
                Schedule = await _api.GetScheduleAsync(id),
                Info = TempData["Success"] as string ?? TempData["Info"] as string,
                Error = TempData["Error"] as string
            };

            if (vm.Application == null)
            {
                TempData["Error"] = "Application not found";
                return RedirectToAction("Index");
            }

            ViewBag.ApiBase = _api.BaseAddress?.ToString();
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var success = await _api.ApproveAsync(id);

            if (success)
            {
                TempData["Info"] = "Loan approved and repayment schedule generated";
            }
            else
            {
                TempData["Error"] = "Failed to approve loan";
            }

            return RedirectToAction("Details", new { id });
        }
    }
}