using BudgetWise.API.Data;
using BudgetWise.API.Models;

namespace BudgetWise.API.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(ApplicationDbContext context) : base(context)
    {
    }
}
