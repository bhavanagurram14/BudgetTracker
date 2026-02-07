using System.Security.Claims;
using BudgetWise.API.DTOs;
using BudgetWise.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BudgetWise.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExpensesController : ControllerBase
{
    private readonly IExpenseService _expenseService;

    public ExpensesController(IExpenseService expenseService)
    {
        _expenseService = expenseService;
    }

    private int GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdClaim ?? "0");
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExpenseResponseDto>>> GetAll()
    {
        var userId = GetUserId();
        var expenses = await _expenseService.GetAllByUserAsync(userId);
        return Ok(expenses);
    }

    [HttpGet("month/{month}/year/{year}")]
    public async Task<ActionResult<IEnumerable<ExpenseResponseDto>>> GetByMonth(int month, int year)
    {
        var userId = GetUserId();
        var expenses = await _expenseService.GetByMonthAsync(userId, month, year);
        return Ok(expenses);
    }

    [HttpGet("analytics/month/{month}/year/{year}")]
    public async Task<ActionResult<ExpenseAnalyticsDto>> GetAnalytics(int month, int year)
    {
        var userId = GetUserId();
        var analytics = await _expenseService.GetAnalyticsAsync(userId, month, year);
        return Ok(analytics);
    }

    [HttpPost]
    public async Task<ActionResult<ExpenseResponseDto>> Create([FromBody] ExpenseCreateDto expenseDto)
    {
        var userId = GetUserId();
        var result = await _expenseService.CreateAsync(userId, expenseDto);

        if (result == null)
        {
            return BadRequest(new { message = "Failed to create expense" });
        }

        return CreatedAtAction(nameof(GetAll), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ExpenseResponseDto>> Update(int id, [FromBody] ExpenseUpdateDto expenseDto)
    {
        var userId = GetUserId();
        var result = await _expenseService.UpdateAsync(userId, id, expenseDto);

        if (result == null)
        {
            return NotFound(new { message = "Expense not found" });
        }

        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var userId = GetUserId();
        var success = await _expenseService.DeleteAsync(userId, id);

        if (!success)
        {
            return NotFound(new { message = "Expense not found" });
        }

        return NoContent();
    }
}
