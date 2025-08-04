import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:global_assassination_app/app.dart';

void main() {
  runApp(
    const ProviderScope(
      child: GlobalAssassinationApp(),
    ),
  );
}