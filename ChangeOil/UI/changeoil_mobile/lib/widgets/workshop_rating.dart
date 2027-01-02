import 'package:flutter/material.dart';

import '../l10n/app_localizations.dart';
import '../models/workshop.dart';
import '../theme/app_theme.dart';
import '../utils/formatters.dart';

/// "★ 4.8 (20)", or "No reviews yet".
class WorkshopRating extends StatelessWidget {
  const WorkshopRating({super.key, required this.workshop});

  final Workshop workshop;

  @override
  Widget build(BuildContext context) {
    final count = workshop.reviewCount ?? 0;
    if (count == 0) {
      return Text(AppLocalizations.of(context).noReviewsYet, style: const TextStyle(color: AppColors.textSecondary));
    }

    return Row(
      mainAxisSize: MainAxisSize.min,
      children: [
        const Icon(Icons.star_rounded, color: AppColors.star, size: 20),
        const SizedBox(width: 2),
        Text(
          Formatters.rating(workshop.averageRating ?? 0),
          style: const TextStyle(color: AppColors.starText, fontWeight: FontWeight.w600),
        ),
        const SizedBox(width: 4),
        Text('($count)', style: const TextStyle(color: AppColors.textSecondary)),
      ],
    );
  }
}

/// Colour of the workshop's pin on the map: green for highly rated, blue for well rated, orange for the rest.
Color workshopPinColor(Workshop workshop) {
  if ((workshop.reviewCount ?? 0) == 0) return AppColors.pinNew;
  final rating = workshop.averageRating ?? 0;
  if (rating >= 4.5) return AppColors.success;
  if (rating >= 3.5) return AppColors.primary;
  return AppColors.pinLow;
}
