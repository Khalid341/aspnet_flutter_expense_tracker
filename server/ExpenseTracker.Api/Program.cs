using System.Text.Json.Serialization;
using ExpenseTracker.Api.Data;
using ExpenseTracker.Api.Data.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Avoid navigation property cycles (Expense -> Category -> Expenses -> ...)
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=expensetracker.db"));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

// Create the database and seed initial data if empty.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Categories.Any())
    {
        var categories = new List<Category>
        {
            new() { Name = "Food & Dining", ColorHex = "#E57373" },
            new() { Name = "Transport", ColorHex = "#64B5F6" },
            new() { Name = "Groceries", ColorHex = "#81C784" },
            new() { Name = "Entertainment", ColorHex = "#BA68C8" },
            new() { Name = "Bills & Utilities", ColorHex = "#FFD54F" },
            new() { Name = "Health", ColorHex = "#4DB6AC" },
        };
        db.Categories.AddRange(categories);
        db.SaveChanges();

        var random = new Random(42);
        var seedExpenses = new (string Title, int CategoryIndex, decimal Min, decimal Max)[]
        {
            ("Lunch at cafe", 0, 8, 25),
            ("Dinner with friends", 0, 30, 85),
            ("Morning coffee", 0, 4, 9),
            ("Pizza night", 0, 15, 40),
            ("Uber ride", 1, 8, 30),
            ("Monthly metro pass", 1, 40, 75),
            ("Fuel for car", 1, 35, 70),
            ("Weekly groceries", 2, 60, 140),
            ("Farmers market", 2, 20, 55),
            ("Netflix", 3, 12, 20),
            ("Cinema tickets", 3, 18, 45),
            ("Concert ticket", 3, 60, 150),
            ("Electricity bill", 4, 50, 120),
            ("Internet bill", 4, 30, 65),
            ("Pharmacy", 5, 10, 60),
        };

        var expenses = new List<Expense>();
        for (var i = 0; i < seedExpenses.Length; i++)
        {
            var (title, categoryIndex, min, max) = seedExpenses[i];
            var amount = Math.Round((decimal)(random.NextDouble() * (double)(max - min)) + min, 2);
            expenses.Add(new Expense
            {
                Title = title,
                Amount = amount,
                Date = DateTime.Today.AddDays(-(i * 6 + random.Next(0, 5))), // spread over last ~90 days
                Note = null,
                CategoryId = categories[categoryIndex].Id,
            });
        }
        db.Expenses.AddRange(expenses);
        db.SaveChanges();
    }
}

app.Run();
