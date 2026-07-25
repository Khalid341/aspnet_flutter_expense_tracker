using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Api.Data.Models;

public class Category
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(7)]
    public string ColorHex { get; set; } = "#000000";

    public List<Expense> Expenses { get; set; } = new();
}
