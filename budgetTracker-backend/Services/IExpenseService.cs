using BudgetWise.API.DTOs;

namespace BudgetWise.API.Services;

public interface IExpenseService
{
    Task<IEnumerable<ExpenseResponseDto>> GetAllByUserAsync(int userId);
    Task<IEnumerable<ExpenseResponseDto>> GetByMonthAsync(int userId, int month, int year);
    Task<ExpenseAnalyticsDto> GetAnalyticsAsync(int userId, int month, int year);
    Task<ExpenseResponseDto?> CreateAsync(int userId, ExpenseCreateDto expenseDto);
    Task<ExpenseResponseDto?> UpdateAsync(int userId, int expenseId, ExpenseUpdateDto expenseDto);
    Task<bool> DeleteAsync(int userId, int expenseId);
}
