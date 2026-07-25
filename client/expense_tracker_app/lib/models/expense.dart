import 'category.dart';

class Expense {
  final int id;
  final String title;
  final double amount;
  final DateTime date;
  final String? note;
  final int categoryId;
  final Category? category;

  const Expense({
    required this.id,
    required this.title,
    required this.amount,
    required this.date,
    this.note,
    required this.categoryId,
    this.category,
  });

  factory Expense.fromJson(Map<String, dynamic> json) {
    return Expense(
      id: json['id'] as int,
      title: json['title'] as String,
      amount: (json['amount'] as num).toDouble(),
      date: DateTime.parse(json['date'] as String),
      note: json['note'] as String?,
      categoryId: json['categoryId'] as int,
      category: json['category'] != null
          ? Category.fromJson(json['category'] as Map<String, dynamic>)
          : null,
    );
  }

  Map<String, dynamic> toJson() => {
        'id': id,
        'title': title,
        'amount': amount,
        'date': date.toIso8601String(),
        'note': note,
        'categoryId': categoryId,
      };
}
