using BudgetWise.API.Models;

namespace BudgetWise.API.Repositories;

public interface IExpenseRepository : IRepository<Expense>
{
    Task<IEnumerable<Expense>> GetByUserIdAsync(int userId);
    Task<IEnumerable<Expense>> GetByUserAndMonthAsync(int userId, int month, int year);
    Task<decimal> GetTotalByUserCategoryMonthAsync(int userId, int categoryId, int month, int year);
}
