using BudgetWise.API.Data;
using BudgetWise.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BudgetWise.API.Repositories;

public class BudgetRepository : Repository<Budget>, IBudgetRepository
{
    public BudgetRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Budget>> GetByUserIdAsync(int userId)
    {
        return await _dbSet
            .Include(b => b.Category)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.Year)
            .ThenByDescending(b => b.Month)
            .ToListAsync();
    }

    public async Task<IEnumerable<Budget>> GetByUserAndMonthAsync(int userId, int month, int year)
    {
        return await _dbSet
            .Include(b => b.Category)
            .Where(b => b.UserId == userId && b.Month == month && b.Year == year)
            .ToListAsync();
    }

    public async Task<Budget?> GetByUserCategoryMonthAsync(int userId, int categoryId, int month, int year)
    {
        return await _dbSet
            .Include(b => b.Category)
            .FirstOrDefaultAsync(b => 
                b.UserId == userId && 
                b.CategoryId == categoryId && 
                b.Month == month && 
                b.Year == year);
    }
}
