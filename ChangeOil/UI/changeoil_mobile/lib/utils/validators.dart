import '../l10n/app_localizations.dart';

/// Form validators. Messages are shown under the fields and state the expected format.
class Validators {
  Validators._();

  static final RegExp _email = RegExp(r'^[^@\s]+@[^@\s]+\.[^@\s]{2,}$');
  static final RegExp _phone = RegExp(r'^\+?[0-9][0-9\s\-/]{5,19}$');

  // Same rule as the API: letters (including Č, Ć, Š, Đ, Ž), digits, spaces and dashes, 4 to 15 characters.
  static final RegExp _licensePlate = RegExp(r'^[\p{L}\p{N}][\p{L}\p{N} \-]{2,13}[\p{L}\p{N}]$', unicode: true);

  static String? required(AppLocalizations l10n, String? value, String fieldName, {int? maxLength}) {
    if (value == null || value.trim().isEmpty) {
      return l10n.validationRequired(fieldName);
    }
    if (maxLength != null && value.trim().length > maxLength) {
      return l10n.validationMaxLength(fieldName, maxLength);
    }
    return null;
  }

  static String? licensePlate(AppLocalizations l10n, String? value) {
    final missing = required(l10n, value, l10n.licensePlate);
    if (missing != null) return missing;
    return _licensePlate.hasMatch(value!.trim()) ? null : l10n.validationLicensePlate;
  }

  /// Year of manufacture from 1950 to next year (new models are sold a year ahead).
  static String? year(AppLocalizations l10n, String? value) {
    const minYear = 1950;
    final maxYear = DateTime.now().year + 1;
    final year = int.tryParse(value?.trim() ?? '');
    return year == null || year < minYear || year > maxYear ? l10n.validationYear(minYear, maxYear) : null;
  }

  static String? email(AppLocalizations l10n, String? value) {
    final missing = required(l10n, value, l10n.email);
    if (missing != null) return missing;
    if (!_email.hasMatch(value!.trim())) {
      return l10n.validationEmail;
    }
    return null;
  }

  /// Phone is optional, but if entered it must have a valid format.
  static String? optionalPhone(AppLocalizations l10n, String? value) {
    if (value == null || value.trim().isEmpty) return null;
    if (!_phone.hasMatch(value.trim())) {
      return l10n.validationPhone;
    }
    return null;
  }

  static String? password(AppLocalizations l10n, String? value, String fieldName) {
    final missing = required(l10n, value, fieldName);
    if (missing != null) return missing;
    if (value!.length < 6) {
      return l10n.validationMinLength(fieldName, 6);
    }
    return null;
  }
}
