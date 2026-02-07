using System.Security.Claims;
using BudgetWise.API.DTOs;
using BudgetWise.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BudgetWise.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BudgetsController : ControllerBase
{
    private readonly IBudgetService _budgetService;

    public BudgetsController(IBudgetService budgetService)
    {
        _budgetService = budgetService;
    }

    private int GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdClaim ?? "0");
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BudgetResponseDto>>> GetAll()
    {
        var userId = GetUserId();
        var budgets = await _budgetService.GetAllByUserAsync(userId);
        return Ok(budgets);
    }

    [HttpGet("month/{month}/year/{year}")]
    public async Task<ActionResult<IEnumerable<BudgetResponseDto>>> GetByMonth(int month, int year)
    {
        var userId = GetUserId();
        var budgets = await _budgetService.GetByMonthAsync(userId, month, year);
        return Ok(budgets);
    }

    [HttpPost]
    public async Task<ActionResult<BudgetResponseDto>> Create([FromBody] BudgetCreateDto budgetDto)
    {
        var userId = GetUserId();
        var result = await _budgetService.CreateAsync(userId, budgetDto);

        if (result == null)
        {
            return BadRequest(new { message = "Budget already exists for this category and month" });
        }

        return CreatedAtAction(nameof(GetAll), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<BudgetResponseDto>> Update(int id, [FromBody] BudgetUpdateDto budgetDto)
    {
        var userId = GetUserId();
        var result = await _budgetService.UpdateAsync(userId, id, budgetDto);

        if (result == null)
        {
            return NotFound(new { message = "Budget not found" });
        }

        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var userId = GetUserId();
        var success = await _budgetService.DeleteAsync(userId, id);

        if (!success)
        {
            return NotFound(new { message = "Budget not found" });
        }

        return NoContent();
    }
}
