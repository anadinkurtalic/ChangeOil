import 'package:flutter/material.dart';

/// Frame for screens opened from the main navigation (title and back button).
class MasterScreen extends StatelessWidget {
  const MasterScreen({super.key, required this.child, required this.title, this.actions});

  final Widget child;
  final String title;

  /// Buttons on the right of the title bar, e.g. delete.
  final List<Widget>? actions;

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: Text(title), actions: actions),
      body: SafeArea(child: child),
    );
  }
}
