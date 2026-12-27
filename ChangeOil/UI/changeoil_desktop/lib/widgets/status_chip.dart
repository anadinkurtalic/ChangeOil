import 'package:flutter/material.dart';

import '../theme/app_theme.dart';

/// Coloured status label used in tables, as in the mockups (e.g. "Active", later "In progress", "Waiting for parts").
class StatusChip extends StatelessWidget {
  const StatusChip({super.key, required this.label, required this.color});

  final String label;
  final Color color;

  /// Green chip for a positive state.
  const StatusChip.success({super.key, required this.label}) : color = AppColors.success;

  /// Grey chip for an inactive state.
  const StatusChip.neutral({super.key, required this.label}) : color = AppColors.textSecondary;

  @override
  Widget build(BuildContext context) {
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
      decoration: BoxDecoration(
        color: color.withValues(alpha: 0.12),
        borderRadius: BorderRadius.circular(20),
      ),
      child: Text(
        label,
        style: TextStyle(color: color, fontWeight: FontWeight.w600, fontSize: 12),
      ),
    );
  }
}
