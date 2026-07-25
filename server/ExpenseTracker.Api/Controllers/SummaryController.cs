using ExpenseTracker.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SummaryController(AppDbContext db) : ControllerBase
{
    // GET: api/summary
    [HttpGet]
    public async Task<IActionResult> GetSummary()
    {
        var today = DateTime.Today;
        var monthStart = new DateTime(today.Year, today.Month, 1);
        var monthEnd = monthStart.AddMonths(1);

        var expenses = await db.Expenses
            .Include(e => e.Category)
            .ToListAsync();

        var totalAllTime = expenses.Sum(e => e.Amount);

        var thisMonth = expenses
            .Where(e => e.Date >= monthStart && e.Date < monthEnd)
            .ToList();
        var totalThisMonth = thisMonth.Sum(e => e.Amount);
        var countThisMonth = thisMonth.Count;

        var byCategory = thisMonth
            .GroupBy(e => new { e.CategoryId, Name = e.Category?.Name ?? "Unknown", Color = e.Category?.ColorHex ?? "#000000" })
            .Select(g => new
            {
                categoryId = g.Key.CategoryId,
                categoryName = g.Key.Name,
                colorHex = g.Key.Color,
                total = g.Sum(e => e.Amount),
                percentage = totalThisMonth > 0
                    ? Math.Round(g.Sum(e => e.Amount) / totalThisMonth * 100, 1)
                    : 0m,
            })
            .OrderByDescending(c => c.total)
            .ToList();

        var sixMonthsAgo = monthStart.AddMonths(-5);
        var monthlyTotals = expenses
            .Where(e => e.Date >= sixMonthsAgo && e.Date < monthEnd)
            .GroupBy(e => new { e.Date.Year, e.Date.Month })
            .Select(g => new
            {
                year = g.Key.Year,
                month = g.Key.Month,
                total = g.Sum(e => e.Amount),
            })
            .OrderBy(m => m.year).ThenBy(m => m.month)
            .ToList();

        return Ok(new
        {
            totalAllTime,
            totalThisMonth,
            countThisMonth,
            byCategory,
            monthlyTotals,
        });
    }
}
