import 'package:flutter/material.dart';

/// Five stars, filled up to [rating] (half stars for averages such as 4.5).
class RatingStars extends StatelessWidget {
  const RatingStars({super.key, required this.rating, this.size = 18});

  final double rating;
  final double size;

  static const Color starColor = Color(0xFFF5A623);

  @override
  Widget build(BuildContext context) {
    return Row(
      mainAxisSize: MainAxisSize.min,
      children: List.generate(5, (index) {
        final value = rating - index;
        final icon = value >= 0.75
            ? Icons.star
            : value >= 0.25
                ? Icons.star_half
                : Icons.star_border;
        return Icon(icon, size: size, color: starColor);
      }),
    );
  }
}
