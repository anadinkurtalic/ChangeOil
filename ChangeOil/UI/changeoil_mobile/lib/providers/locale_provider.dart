import 'package:flutter/material.dart';
import 'package:shared_preferences/shared_preferences.dart';

import '../l10n/app_localizations.dart';

/// Keeps the selected application language (English or Bosnian) and remembers it between launches.
class LocaleProvider extends ChangeNotifier {
  static const String _storageKey = 'languageCode';
  static Locale _current = const Locale('en');

  /// The selected language; also used by code without a BuildContext (e.g. API error messages in providers).
  static Locale get current => _current;

  Locale get locale => _current;

  /// Reads the saved language before the application starts.
  static Future<void> loadSaved() async {
    final prefs = await SharedPreferences.getInstance();
    final code = prefs.getString(_storageKey);
    if (code != null && AppLocalizations.supportedLocales.any((l) => l.languageCode == code)) {
      _current = Locale(code);
    }
  }

  Future<void> setLocale(Locale locale) async {
    if (locale == _current) return;
    _current = locale;
    notifyListeners();

    final prefs = await SharedPreferences.getInstance();
    await prefs.setString(_storageKey, locale.languageCode);
  }
}

/// Translations for code that has no BuildContext, such as providers that turn API errors into messages.
AppLocalizations get currentL10n => lookupAppLocalizations(LocaleProvider.current);
