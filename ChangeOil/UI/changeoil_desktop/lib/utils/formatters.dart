import 'package:intl/intl.dart';

import '../providers/locale_provider.dart';

/// Formats shared by the screens.
class Formatters {
  Formatters._();

  static final DateFormat dateTime = DateFormat('dd.MM.yyyy. HH:mm');
  static final DateFormat date = DateFormat('dd.MM.yyyy.');
  static final DateFormat time = DateFormat('HH:mm');

  /// E.g. "1.250,50 KM" in Bosnian and "1,250.50 KM" in English.
  static String money(num amount) {
    return '${NumberFormat('#,##0.00', LocaleProvider.current.languageCode).format(amount)} KM';
  }

  /// Reads an amount typed with a decimal comma or dot ("120,50" or "120.50").
  static double? parseAmount(String? text) {
    return double.tryParse((text ?? '').trim().replaceAll(' ', '').replaceAll(',', '.'));
  }
}
