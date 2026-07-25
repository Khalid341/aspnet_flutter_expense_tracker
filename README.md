# SpendWise — Expense Tracker (ASP.NET Core + Flutter)

A full-stack expense tracking application with an ASP.NET Core Web API backend (EF Core + SQLite) and a Flutter mobile/web frontend.

## Features

- Track expenses with title, amount, date, category and optional note
- 6 predefined, color-coded spending categories
- Dashboard with total this month, all-time total and expense count
- Spending-by-category breakdown with progress bars and percentages
- Filter expenses by category
- Add, edit and dismiss-to-delete expenses
- REST API with summary statistics (current month + last 6 months)
- SQLite database auto-created and seeded with sample data on first run

## Tech Stack

- **Backend:** ASP.NET Core 10 Web API, EF Core + SQLite
- **Frontend:** Flutter + http package (Material 3)

## Project Structure

```
aspnet_flutter_expense_tracker/
├── server/
│   └── ExpenseTracker.Api/
│       ├── Controllers/
│       │   ├── CategoriesController.cs
│       │   ├── ExpensesController.cs
│       │   └── SummaryController.cs
│       ├── Data/
│       │   ├── AppDbContext.cs
│       │   └── Models/
│       │       ├── Category.cs
│       │       └── Expense.cs
│       ├── Properties/
│       │   └── launchSettings.json
│       ├── Program.cs
│       └── ExpenseTracker.Api.csproj
└── client/
    └── expense_tracker_app/
        ├── lib/
        │   ├── main.dart
        │   ├── models/
        │   │   ├── category.dart
        │   │   ├── expense.dart
        │   │   └── summary.dart
        │   ├── services/
        │   │   └── api_service.dart
        │   ├── screens/
        │   │   ├── home_screen.dart
        │   │   ├── expenses_screen.dart
        │   │   └── add_expense_screen.dart
        │   └── utils/
        │       └── format_utils.dart
        ├── test/
        │   └── widget_test.dart
        └── pubspec.yaml
```

## Getting Started

### Backend

```powershell
cd server\ExpenseTracker.Api
dotnet run
```

The API runs at **http://localhost:5001**. The SQLite database (`expensetracker.db`) is auto-created and seeded with sample categories and expenses on first run.

### Flutter

```powershell
cd client\expense_tracker_app
flutter pub get
flutter run -d chrome   # or an emulator / connected device
```

> **Note:** On the Android emulator, change `baseUrl` in `lib/services/api_service.dart` from `http://localhost:5001` to `http://10.0.2.2:5001` (the emulator's alias for the host machine).

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/categories` | List all categories |
| GET | `/api/categories/{id}` | Get a single category |
| POST | `/api/categories` | Create a category |
| PUT | `/api/categories/{id}` | Update a category |
| DELETE | `/api/categories/{id}` | Delete a category (400 if it has expenses) |
| GET | `/api/expenses` | List expenses (optional `?categoryId=`, `?from=`, `?to=` filters), ordered by date desc |
| GET | `/api/expenses/{id}` | Get a single expense |
| POST | `/api/expenses` | Create an expense |
| PUT | `/api/expenses/{id}` | Update an expense |
| DELETE | `/api/expenses/{id}` | Delete an expense |
| GET | `/api/summary` | Totals (all-time, this month, count), per-category breakdown, last 6 months totals |

## Screenshots

_Screenshots coming soon._
