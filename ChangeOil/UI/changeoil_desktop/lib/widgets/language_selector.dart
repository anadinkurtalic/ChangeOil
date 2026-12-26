import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../providers/locale_provider.dart';
import '../theme/app_theme.dart';

/// Dropdown for switching the application language. [onDark] is used on the dark side menu.
class LanguageSelector extends StatelessWidget {
  const LanguageSelector({super.key, this.onDark = false});

  final bool onDark;

  // Every language is shown in its own name, so it can be found whatever language is active.
  static const Map<String, String> _languageNames = {'en': 'English', 'bs': 'Bosanski'};

  @override
  Widget build(BuildContext context) {
    final localeProvider = context.watch<LocaleProvider>();
    final color = onDark ? Colors.white70 : AppColors.textSecondary;

    return Tooltip(
      message: AppLocalizations.of(context).language,
      child: DropdownButtonHideUnderline(
        child: DropdownButton<String>(
          value: localeProvider.locale.languageCode,
          icon: Icon(Icons.expand_more, color: color),
          dropdownColor: onDark ? AppColors.sidebar : AppColors.surface,
          borderRadius: BorderRadius.circular(10),
          items: AppLocalizations.supportedLocales
              .map(
                (locale) => DropdownMenuItem<String>(
                  value: locale.languageCode,
                  child: Row(
                    mainAxisSize: MainAxisSize.min,
                    children: [
                      Icon(Icons.language, size: 18, color: color),
                      const SizedBox(width: 8),
                      Text(
                        _languageNames[locale.languageCode] ?? locale.languageCode,
                        style: TextStyle(color: onDark ? Colors.white : AppColors.textPrimary),
                      ),
                    ],
                  ),
                ),
              )
              .toList(),
          onChanged: (code) {
            if (code != null) {
              localeProvider.setLocale(Locale(code));
            }
          },
        ),
      ),
    );
  }
}
