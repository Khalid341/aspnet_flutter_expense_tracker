import 'dart:convert';

import 'package:http/http.dart' as http;

import '../models/category.dart';
import '../models/expense.dart';
import '../models/summary.dart';

class ApiService {
  // Android emulator: use http://10.0.2.2:5001
  static const String baseUrl = 'http://localhost:5001';

  static Future<List<Category>> getCategories() async {
    final response = await http.get(Uri.parse('$baseUrl/api/categories'));
    _ensureSuccess(response);
    final data = jsonDecode(response.body) as List<dynamic>;
    return data
        .map((e) => Category.fromJson(e as Map<String, dynamic>))
        .toList();
  }

  static Future<List<Expense>> getExpenses({int? categoryId}) async {
    final uri = Uri.parse('$baseUrl/api/expenses').replace(
      queryParameters: {
        if (categoryId != null) 'categoryId': '$categoryId',
      },
    );
    final response = await http.get(uri);
    _ensureSuccess(response);
    final data = jsonDecode(response.body) as List<dynamic>;
    return data
        .map((e) => Expense.fromJson(e as Map<String, dynamic>))
        .toList();
  }

  static Future<Summary> getSummary() async {
    final response = await http.get(Uri.parse('$baseUrl/api/summary'));
    _ensureSuccess(response);
    return Summary.fromJson(jsonDecode(response.body) as Map<String, dynamic>);
  }

  static Future<Expense> addExpense(Expense expense) async {
    final response = await http.post(
      Uri.parse('$baseUrl/api/expenses'),
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode(expense.toJson()),
    );
    _ensureSuccess(response);
    return Expense.fromJson(jsonDecode(response.body) as Map<String, dynamic>);
  }

  static Future<void> updateExpense(Expense expense) async {
    final response = await http.put(
      Uri.parse('$baseUrl/api/expenses/${expense.id}'),
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode(expense.toJson()),
    );
    _ensureSuccess(response);
  }

  static Future<void> deleteExpense(int id) async {
    final response =
        await http.delete(Uri.parse('$baseUrl/api/expenses/$id'));
    _ensureSuccess(response);
  }

  static Future<Category> addCategory(String name, String colorHex) async {
    final response = await http.post(
      Uri.parse('$baseUrl/api/categories'),
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode({'id': 0, 'name': name, 'colorHex': colorHex}),
    );
    _ensureSuccess(response);
    return Category.fromJson(
        jsonDecode(response.body) as Map<String, dynamic>);
  }

  static void _ensureSuccess(http.Response response) {
    if (response.statusCode < 200 || response.statusCode >= 300) {
      throw Exception(
          'Request failed (${response.statusCode}): ${response.body}');
    }
  }
}
