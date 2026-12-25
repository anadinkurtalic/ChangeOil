import 'package:flutter/material.dart';

import '../theme/app_theme.dart';

/// ChangeOil logo: round icon and the application name. [onDark] is used on the dark side menu.
class AppLogo extends StatelessWidget {
  const AppLogo({super.key, this.onDark = false, this.size = 32});

  final bool onDark;
  final double size;

  @override
  Widget build(BuildContext context) {
    final foreground = onDark ? Colors.white : AppColors.sidebar;

    return Row(
      mainAxisSize: MainAxisSize.min,
      children: [
        Container(
          width: size,
          height: size,
          decoration: BoxDecoration(
            color: onDark ? Colors.white : AppColors.primary,
            shape: BoxShape.circle,
          ),
          child: Icon(
            Icons.tire_repair,
            size: size * 0.6,
            color: onDark ? AppColors.sidebar : Colors.white,
          ),
        ),
        SizedBox(width: size * 0.35),
        Text(
          'ChangeOil',
          style: TextStyle(
            color: foreground,
            fontSize: size * 0.6,
            fontWeight: FontWeight.w700,
          ),
        ),
      ],
    );
  }
}
