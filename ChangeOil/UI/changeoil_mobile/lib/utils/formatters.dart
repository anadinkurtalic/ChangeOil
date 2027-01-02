import 'package:intl/intl.dart';

import '../providers/locale_provider.dart';

class Formatters {
  Formatters._();

  static String get _locale => LocaleProvider.current.languageCode;

  /// E.g. "ponedjeljak, 5. januar 2027." / "Monday, 5 January 2027".
  static String longDate(DateTime date) =>
      _locale == 'bs' ? DateFormat("EEEE, d. MMMM y.", 'bs').format(date) : DateFormat('EEEE, d MMMM y', 'en').format(date);

  /// E.g. "08:00".
  static String time(DateTime date) => DateFormat('HH:mm').format(date);

  /// E.g. "Januar 2027".
  static String month(DateTime date) {
    final text = DateFormat('LLLL y', _locale).format(date);
    return text[0].toUpperCase() + text.substring(1);
  }

  /// E.g. "0,6 km" in Bosnian and "0.6 km" in English.
  static String distance(double km) => '${NumberFormat('0.0', LocaleProvider.current.languageCode).format(km)} km';

  /// E.g. "4,8" / "4.8".
  static String rating(double rating) => NumberFormat('0.0', LocaleProvider.current.languageCode).format(rating);
}
