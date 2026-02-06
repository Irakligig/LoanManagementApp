using LoanSystemApi.Dtos;
using LoanSystemApi.Models;
using LoanSystemApi.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace LoanSystemApi.Controllers;

[ApiController]
[Route("")]
public class LoansController : ControllerBase
{
    private readonly ILoanRepository _repo;

    public LoansController(ILoanRepository repo)
    {
        _repo = repo;
    }

    // POST /apply
    [HttpPost("apply")]
    public async Task<IActionResult> Apply([FromBody] ApplyRequestDto req)
    {
        // input validation
        if (req.TermInMonths <= 0) return BadRequest("TermInMonths must be > 0.");
        if (req.Amount <= 0) return BadRequest("Amount must be > 0.");
        if (req.MonthlyIncome <= 0) return BadRequest("MonthlyIncome must be > 0.");
        if (string.IsNullOrWhiteSpace(req.PersonalNumber)) return BadRequest("PersonalNumber is required.");

        // 1) Insert client
        var clientId = await _repo.InsertClientAsync(new Client
        {
            FirstName = req.FirstName,
            LastName = req.LastName,
            PersonalNumber = req.PersonalNumber,
            MonthlyIncome = req.MonthlyIncome
        });

        // 2) Validate 45% rule
        var monthlyPayment = req.Amount / req.TermInMonths;
        var status = monthlyPayment > (req.MonthlyIncome * 0.45m) ? "Rejected" : "Pending";

        // 3) Insert loan application
        var loanId = await _repo.InsertLoanApplicationAsync(new LoanApplication
        {
            ClientId = clientId,
            Amount = req.Amount,
            TermInMonths = req.TermInMonths,
            Status = status,
            CreatedAt = DateTime.UtcNow
        });

        return Ok(new { loanId, status });
    }

    // GET /applications (admin list)
    [HttpGet("applications")]
    public async Task<IActionResult> GetAll()
    {
        var items = await _repo.GetApplicationsAsync();
        return Ok(items);
    }

    // GET /applications/{id}
    [HttpGet("applications/{id:int}")]
    public async Task<IActionResult> GetOne(int id)
    {
        var item = await _repo.GetApplicationByIdAsync(id);
        if (item is null) return NotFound();
        return Ok(item);
    }

    // GET /applications/{id}/schedule
    [HttpGet("applications/{id:int}/schedule")]
    public async Task<IActionResult> GetSchedule(int id)
    {
        var app = await _repo.GetApplicationByIdAsync(id);
        if (app is null) return NotFound();

        var schedule = await _repo.GetScheduleAsync(id);
        return Ok(schedule);
    }

    // POST /approve/{id}
    [HttpPost("approve/{id:int}")]
    public async Task<IActionResult> Approve(int id)
    {
        try
        {
            await _repo.ApproveAsync(id);
            return Ok(new { message = "Approved + schedule generated." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

}
