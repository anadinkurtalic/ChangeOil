import 'dart:convert';

import 'package:flutter/material.dart';

import '../theme/app_theme.dart';

/// Photo of a vehicle from Base64, or a car icon when there is none.
class VehiclePhoto extends StatelessWidget {
  const VehiclePhoto({super.key, required this.imageBase64, this.width = 96, this.height = 64});

  final String? imageBase64;
  final double width;
  final double height;

  @override
  Widget build(BuildContext context) {
    final image = imageBase64;
    return ClipRRect(
      borderRadius: BorderRadius.circular(10),
      child: Container(
        width: width,
        height: height,
        color: AppColors.background,
        child: image == null || image.isEmpty
            ? Icon(Icons.directions_car_outlined, color: AppColors.textSecondary, size: height * 0.55)
            : Image.memory(base64Decode(image), fit: BoxFit.cover, gaplessPlayback: true),
      ),
    );
  }
}
