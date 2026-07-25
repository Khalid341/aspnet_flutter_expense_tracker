class CategoryTotal {
  final int categoryId;
  final String categoryName;
  final String colorHex;
  final double total;
  final double percentage;

  const CategoryTotal({
    required this.categoryId,
    required this.categoryName,
    required this.colorHex,
    required this.total,
    required this.percentage,
  });

  factory CategoryTotal.fromJson(Map<String, dynamic> json) {
    return CategoryTotal(
      categoryId: json['categoryId'] as int,
      categoryName: json['categoryName'] as String,
      colorHex: json['colorHex'] as String,
      total: (json['total'] as num).toDouble(),
      percentage: (json['percentage'] as num).toDouble(),
    );
  }
}

class MonthlyTotal {
  final int year;
  final int month;
  final double total;

  const MonthlyTotal({
    required this.year,
    required this.month,
    required this.total,
  });

  factory MonthlyTotal.fromJson(Map<String, dynamic> json) {
    return MonthlyTotal(
      year: json['year'] as int,
      month: json['month'] as int,
      total: (json['total'] as num).toDouble(),
    );
  }
}

class Summary {
  final double totalAllTime;
  final double totalThisMonth;
  final int countThisMonth;
  final List<CategoryTotal> byCategory;
  final List<MonthlyTotal> monthlyTotals;

  const Summary({
    required this.totalAllTime,
    required this.totalThisMonth,
    required this.countThisMonth,
    required this.byCategory,
    required this.monthlyTotals,
  });

  factory Summary.fromJson(Map<String, dynamic> json) {
    return Summary(
      totalAllTime: (json['totalAllTime'] as num).toDouble(),
      totalThisMonth: (json['totalThisMonth'] as num).toDouble(),
      countThisMonth: json['countThisMonth'] as int,
      byCategory: (json['byCategory'] as List<dynamic>)
          .map((e) => CategoryTotal.fromJson(e as Map<String, dynamic>))
          .toList(),
      monthlyTotals: (json['monthlyTotals'] as List<dynamic>)
          .map((e) => MonthlyTotal.fromJson(e as Map<String, dynamic>))
          .toList(),
    );
  }
}
