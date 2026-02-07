using System.ComponentModel.DataAnnotations;

namespace BudgetWise.API.DTOs;

public class ExpenseCreateDto
{
    [Required]
    public int CategoryId { get; set; }

    [Required]
    [Range(0.01, 1000000)]
    public decimal Amount { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTime ExpenseDate { get; set; }
}

public class ExpenseUpdateDto
{
    [Required]
    public int CategoryId { get; set; }

    [Required]
    [Range(0.01, 1000000)]
    public decimal Amount { get; set; }

    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateTime ExpenseDate { get; set; }
}

public class ExpenseResponseDto
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategoryIcon { get; set; } = string.Empty;
    public string CategoryColor { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime ExpenseDate { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ExpenseAnalyticsDto
{
    public decimal TotalExpenses { get; set; }
    public decimal TotalBudget { get; set; }
    public decimal Remaining { get; set; }
    public List<CategorySpendingDto> CategoryBreakdown { get; set; } = new();
}

public class CategorySpendingDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategoryColor { get; set; } = string.Empty;
    public decimal Budget { get; set; }
    public decimal Spent { get; set; }
    public decimal Remaining { get; set; }
    public int ExpenseCount { get; set; }
}
