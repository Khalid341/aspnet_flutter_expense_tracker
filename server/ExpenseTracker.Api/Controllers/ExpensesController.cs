using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Data.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExpensesController(AppDbContext db) : ControllerBase
{
    // GET: api/expenses?categoryId=1&from=2024-01-01&to=2024-12-31
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Expense>>> GetExpenses(
        [FromQuery] int? categoryId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to)
    {
        var query = db.Expenses
            .Include(e => e.Category)
            .AsQueryable();

        if (categoryId.HasValue)
        {
            query = query.Where(e => e.CategoryId == categoryId.Value);
        }
        if (from.HasValue)
        {
            query = query.Where(e => e.Date >= from.Value);
        }
        if (to.HasValue)
        {
            query = query.Where(e => e.Date <= to.Value);
        }

        var expenses = await query
            .OrderByDescending(e => e.Date)
            .ToListAsync();
        return Ok(expenses);
    }

    // GET: api/expenses/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Expense>> GetExpense(int id)
    {
        var expense = await db.Expenses
            .Include(e => e.Category)
            .FirstOrDefaultAsync(e => e.Id == id);
        if (expense is null)
        {
            return NotFound();
        }
        return Ok(expense);
    }

    // POST: api/expenses
    [HttpPost]
    public async Task<ActionResult<Expense>> CreateExpense(Expense expense)
    {
        var categoryExists = await db.Categories.AnyAsync(c => c.Id == expense.CategoryId);
        if (!categoryExists)
        {
            return BadRequest("Category does not exist.");
        }

        db.Expenses.Add(expense);
        await db.SaveChangesAsync();

        await db.Entry(expense).Reference(e => e.Category).LoadAsync();
        return CreatedAtAction(nameof(GetExpense), new { id = expense.Id }, expense);
    }

    // PUT: api/expenses/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateExpense(int id, Expense expense)
    {
        if (id != expense.Id)
        {
            return BadRequest("Route id does not match expense id.");
        }

        var existing = await db.Expenses.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        var categoryExists = await db.Categories.AnyAsync(c => c.Id == expense.CategoryId);
        if (!categoryExists)
        {
            return BadRequest("Category does not exist.");
        }

        existing.Title = expense.Title;
        existing.Amount = expense.Amount;
        existing.Date = expense.Date;
        existing.Note = expense.Note;
        existing.CategoryId = expense.CategoryId;
        await db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/expenses/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteExpense(int id)
    {
        var expense = await db.Expenses.FindAsync(id);
        if (expense is null)
        {
            return NotFound();
        }

        db.Expenses.Remove(expense);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
