using BudgetWise.API.DTOs;
using BudgetWise.API.Models;
using BudgetWise.API.Repositories;

namespace BudgetWise.API.Services;

public class BudgetService : IBudgetService
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly IExpenseRepository _expenseRepository;

    public BudgetService(IBudgetRepository budgetRepository, IExpenseRepository expenseRepository)
    {
        _budgetRepository = budgetRepository;
        _expenseRepository = expenseRepository;
    }

    public async Task<IEnumerable<BudgetResponseDto>> GetAllByUserAsync(int userId)
    {
        var budgets = await _budgetRepository.GetByUserIdAsync(userId);
        var budgetDtos = new List<BudgetResponseDto>();

        foreach (var budget in budgets)
        {
            var spent = await _expenseRepository.GetTotalByUserCategoryMonthAsync(
                userId, budget.CategoryId, budget.Month, budget.Year);

            budgetDtos.Add(MapToBudgetResponseDto(budget, spent));
        }

        return budgetDtos;
    }

    public async Task<IEnumerable<BudgetResponseDto>> GetByMonthAsync(int userId, int month, int year)
    {
        var budgets = await _budgetRepository.GetByUserAndMonthAsync(userId, month, year);
        var budgetDtos = new List<BudgetResponseDto>();

        foreach (var budget in budgets)
        {
            var spent = await _expenseRepository.GetTotalByUserCategoryMonthAsync(
                userId, budget.CategoryId, budget.Month, budget.Year);

            budgetDtos.Add(MapToBudgetResponseDto(budget, spent));
        }

        return budgetDtos;
    }

    public async Task<BudgetResponseDto?> CreateAsync(int userId, BudgetCreateDto budgetDto)
    {
        // Check if budget already exists for this category and month
        var existing = await _budgetRepository.GetByUserCategoryMonthAsync(
            userId, budgetDto.CategoryId, budgetDto.Month, budgetDto.Year);

        if (existing != null)
        {
            return null; // Budget already exists
        }

        var budget = new Budget
        {
            UserId = userId,
            CategoryId = budgetDto.CategoryId,
            Amount = budgetDto.Amount,
            Month = budgetDto.Month,
            Year = budgetDto.Year
        };

        await _budgetRepository.AddAsync(budget);
        await _budgetRepository.SaveChangesAsync();

        // Reload with category
        budget = await _budgetRepository.GetByUserCategoryMonthAsync(
            userId, budgetDto.CategoryId, budgetDto.Month, budgetDto.Year);

        var spent = await _expenseRepository.GetTotalByUserCategoryMonthAsync(
            userId, budget!.CategoryId, budget.Month, budget.Year);

        return MapToBudgetResponseDto(budget, spent);
    }

    public async Task<BudgetResponseDto?> UpdateAsync(int userId, int budgetId, BudgetUpdateDto budgetDto)
    {
        var budget = await _budgetRepository.GetByIdAsync(budgetId);
        
        if (budget == null || budget.UserId != userId)
        {
            return null;
        }

        budget.Amount = budgetDto.Amount;
        await _budgetRepository.UpdateAsync(budget);
        await _budgetRepository.SaveChangesAsync();

        // Reload with category
        budget = await _budgetRepository.GetByUserCategoryMonthAsync(
            userId, budget.CategoryId, budget.Month, budget.Year);

        var spent = await _expenseRepository.GetTotalByUserCategoryMonthAsync(
            userId, budget!.CategoryId, budget.Month, budget.Year);

        return MapToBudgetResponseDto(budget, spent);
    }

    public async Task<bool> DeleteAsync(int userId, int budgetId)
    {
        var budget = await _budgetRepository.GetByIdAsync(budgetId);
        
        if (budget == null || budget.UserId != userId)
        {
            return false;
        }

        await _budgetRepository.DeleteAsync(budgetId);
        return await _budgetRepository.SaveChangesAsync();
    }

    private static BudgetResponseDto MapToBudgetResponseDto(Budget budget, decimal spent)
    {
        return new BudgetResponseDto
        {
            Id = budget.Id,
            CategoryId = budget.CategoryId,
            CategoryName = budget.Category.Name,
            CategoryIcon = budget.Category.Icon,
            CategoryColor = budget.Category.Color,
            Amount = budget.Amount,
            Spent = spent,
            Remaining = budget.Amount - spent,
            Month = budget.Month,
            Year = budget.Year,
            CreatedAt = budget.CreatedAt
        };
    }
}
