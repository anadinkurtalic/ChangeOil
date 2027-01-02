import 'package:intl/intl.dart';

import '../providers/locale_provider.dart';

class Formatters {
  Formatters._();

  /// E.g. "0,6 km" in Bosnian and "0.6 km" in English.
  static String distance(double km) => '${NumberFormat('0.0', LocaleProvider.current.languageCode).format(km)} km';

  /// E.g. "4,8" / "4.8".
  static String rating(double rating) => NumberFormat('0.0', LocaleProvider.current.languageCode).format(rating);
}
