using BudgetWise.API.Models;

namespace BudgetWise.API.Repositories;

public interface IBudgetRepository : IRepository<Budget>
{
    Task<IEnumerable<Budget>> GetByUserIdAsync(int userId);
    Task<IEnumerable<Budget>> GetByUserAndMonthAsync(int userId, int month, int year);
    Task<Budget?> GetByUserCategoryMonthAsync(int userId, int categoryId, int month, int year);
}
