import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';

import 'package:expense_tracker_app/main.dart';

void main() {
  testWidgets('app builds', (tester) async {
    await tester.pumpWidget(const SpendWiseApp());
    expect(find.byType(MaterialApp), findsOneWidget);
  });
}
