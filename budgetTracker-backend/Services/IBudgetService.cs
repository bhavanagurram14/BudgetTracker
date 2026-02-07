using BudgetWise.API.DTOs;

namespace BudgetWise.API.Services;

public interface IBudgetService
{
    Task<IEnumerable<BudgetResponseDto>> GetAllByUserAsync(int userId);
    Task<IEnumerable<BudgetResponseDto>> GetByMonthAsync(int userId, int month, int year);
    Task<BudgetResponseDto?> CreateAsync(int userId, BudgetCreateDto budgetDto);
    Task<BudgetResponseDto?> UpdateAsync(int userId, int budgetId, BudgetUpdateDto budgetDto);
    Task<bool> DeleteAsync(int userId, int budgetId);
}
