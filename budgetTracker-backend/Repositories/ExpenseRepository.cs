using BudgetWise.API.Data;
using BudgetWise.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BudgetWise.API.Repositories;

public class ExpenseRepository : Repository<Expense>, IExpenseRepository
{
    public ExpenseRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Expense>> GetByUserIdAsync(int userId)
    {
        return await _dbSet
            .Include(e => e.Category)
            .Where(e => e.UserId == userId)
            .OrderByDescending(e => e.ExpenseDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Expense>> GetByUserAndMonthAsync(int userId, int month, int year)
    {
        return await _dbSet
            .Include(e => e.Category)
            .Where(e => e.UserId == userId && 
                       e.ExpenseDate.Month == month && 
                       e.ExpenseDate.Year == year)
            .OrderByDescending(e => e.ExpenseDate)
            .ToListAsync();
    }

    public async Task<decimal> GetTotalByUserCategoryMonthAsync(int userId, int categoryId, int month, int year)
    {
        return await _dbSet
            .Where(e => e.UserId == userId && 
                       e.CategoryId == categoryId && 
                       e.ExpenseDate.Month == month && 
                       e.ExpenseDate.Year == year)
            .SumAsync(e => e.Amount);
    }
}
