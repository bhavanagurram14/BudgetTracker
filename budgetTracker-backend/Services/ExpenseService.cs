using BudgetWise.API.DTOs;
using BudgetWise.API.Models;
using BudgetWise.API.Repositories;

namespace BudgetWise.API.Services;

public class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly IBudgetRepository _budgetRepository;

    public ExpenseService(IExpenseRepository expenseRepository, IBudgetRepository budgetRepository)
    {
        _expenseRepository = expenseRepository;
        _budgetRepository = budgetRepository;
    }

    public async Task<IEnumerable<ExpenseResponseDto>> GetAllByUserAsync(int userId)
    {
        var expenses = await _expenseRepository.GetByUserIdAsync(userId);
        return expenses.Select(MapToExpenseResponseDto);
    }

    public async Task<IEnumerable<ExpenseResponseDto>> GetByMonthAsync(int userId, int month, int year)
    {
        var expenses = await _expenseRepository.GetByUserAndMonthAsync(userId, month, year);
        return expenses.Select(MapToExpenseResponseDto);
    }

    public async Task<ExpenseAnalyticsDto> GetAnalyticsAsync(int userId, int month, int year)
    {
        var budgets = await _budgetRepository.GetByUserAndMonthAsync(userId, month, year);
        var categoryBreakdown = new List<CategorySpendingDto>();

        decimal totalBudget = 0;
        decimal totalExpenses = 0;

        foreach (var budget in budgets)
        {
            var spent = await _expenseRepository.GetTotalByUserCategoryMonthAsync(
                userId, budget.CategoryId, month, year);

            var expenseCount = (await _expenseRepository.GetByUserAndMonthAsync(userId, month, year))
                .Count(e => e.CategoryId == budget.CategoryId);

            categoryBreakdown.Add(new CategorySpendingDto
            {
                CategoryId = budget.CategoryId,
                CategoryName = budget.Category.Name,
                CategoryColor = budget.Category.Color,
                Budget = budget.Amount,
                Spent = spent,
                Remaining = budget.Amount - spent,
                ExpenseCount = expenseCount
            });

            totalBudget += budget.Amount;
            totalExpenses += spent;
        }

        return new ExpenseAnalyticsDto
        {
            TotalBudget = totalBudget,
            TotalExpenses = totalExpenses,
            Remaining = totalBudget - totalExpenses,
            CategoryBreakdown = categoryBreakdown
        };
    }

    public async Task<ExpenseResponseDto?> CreateAsync(int userId, ExpenseCreateDto expenseDto)
    {
        var expense = new Expense
        {
            UserId = userId,
            CategoryId = expenseDto.CategoryId,
            Amount = expenseDto.Amount,
            Description = expenseDto.Description,
            ExpenseDate = expenseDto.ExpenseDate
        };

        await _expenseRepository.AddAsync(expense);
        await _expenseRepository.SaveChangesAsync();

        // Reload with category
        var created = await _expenseRepository.GetByIdAsync(expense.Id);
        if (created != null)
        {
            var expenses = await _expenseRepository.GetByUserIdAsync(userId);
            created = expenses.FirstOrDefault(e => e.Id == expense.Id);
        }

        return created != null ? MapToExpenseResponseDto(created) : null;
    }

    public async Task<ExpenseResponseDto?> UpdateAsync(int userId, int expenseId, ExpenseUpdateDto expenseDto)
    {
        var expense = await _expenseRepository.GetByIdAsync(expenseId);
        
        if (expense == null || expense.UserId != userId)
        {
            return null;
        }

        expense.CategoryId = expenseDto.CategoryId;
        expense.Amount = expenseDto.Amount;
        expense.Description = expenseDto.Description;
        expense.ExpenseDate = expenseDto.ExpenseDate;

        await _expenseRepository.UpdateAsync(expense);
        await _expenseRepository.SaveChangesAsync();

        // Reload with category
        var expenses = await _expenseRepository.GetByUserIdAsync(userId);
        var updated = expenses.FirstOrDefault(e => e.Id == expenseId);

        return updated != null ? MapToExpenseResponseDto(updated) : null;
    }

    public async Task<bool> DeleteAsync(int userId, int expenseId)
    {
        var expense = await _expenseRepository.GetByIdAsync(expenseId);
        
        if (expense == null || expense.UserId != userId)
        {
            return false;
        }

        await _expenseRepository.DeleteAsync(expenseId);
        return await _expenseRepository.SaveChangesAsync();
    }

    private static ExpenseResponseDto MapToExpenseResponseDto(Expense expense)
    {
        return new ExpenseResponseDto
        {
            Id = expense.Id,
            CategoryId = expense.CategoryId,
            CategoryName = expense.Category.Name,
            CategoryIcon = expense.Category.Icon,
            CategoryColor = expense.Category.Color,
            Amount = expense.Amount,
            Description = expense.Description,
            ExpenseDate = expense.ExpenseDate,
            CreatedAt = expense.CreatedAt
        };
    }
}
