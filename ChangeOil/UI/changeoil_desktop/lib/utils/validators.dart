import '../l10n/app_localizations.dart';

/// Client-side form validators. They mirror the API rules so most mistakes are shown before saving.
class Validators {
  Validators._();

  // Letters of any alphabet (including č, ć, š, đ, ž), spaces, dots, apostrophes and dashes.
  static final RegExp _namePattern = RegExp(r"^\p{L}[\p{L} .'-]*$", unicode: true);

  // Brand names may also contain digits and "&", e.g. Mercedes-Benz, Lynk & Co.
  static final RegExp _brandNamePattern = RegExp(r"^[\p{L}\p{N}][\p{L}\p{N} .'&-]*$", unicode: true);

  static final RegExp _emailPattern = RegExp(r'^[^@\s]+@[^@\s]+\.[^@\s]{2,}$');

  // Same rule as the API: an optional leading +, then digits, spaces, dashes and slashes (6-20 characters).
  static final RegExp _phonePattern = RegExp(r'^\+?[0-9][0-9\s\-/]{5,19}$');

  static String? required(AppLocalizations l10n, String? value, String fieldName, {int? maxLength}) {
    final text = value?.trim() ?? '';
    if (text.isEmpty) {
      return l10n.validationRequired(fieldName);
    }
    if (maxLength != null && text.length > maxLength) {
      return l10n.validationMaxLength(fieldName, maxLength);
    }
    return null;
  }

  static String? maxLength(AppLocalizations l10n, String? value, String fieldName, int maxLength) {
    if ((value?.trim().length ?? 0) > maxLength) {
      return l10n.validationMaxLength(fieldName, maxLength);
    }
    return null;
  }

  static String? email(AppLocalizations l10n, String? value, String fieldName) {
    final missing = required(l10n, value, fieldName, maxLength: 100);
    if (missing != null) return missing;
    return _emailPattern.hasMatch(value!.trim()) ? null : l10n.validationEmail;
  }

  static String? phone(AppLocalizations l10n, String? value, String fieldName) {
    final missing = required(l10n, value, fieldName);
    if (missing != null) return missing;
    return _phonePattern.hasMatch(value!.trim()) ? null : l10n.validationPhone;
  }

  // Same rule as the API: letters, digits, spaces and dashes, starting and ending with a letter or digit.
  static final RegExp _licensePlatePattern = RegExp(r'^[\p{L}\p{N}][\p{L}\p{N} \-]{2,13}[\p{L}\p{N}]$', unicode: true);

  static String? licensePlate(AppLocalizations l10n, String? value, String fieldName) {
    final missing = required(l10n, value, fieldName);
    if (missing != null) return missing;
    return _licensePlatePattern.hasMatch(value!.trim()) ? null : l10n.validationLicensePlate;
  }

  /// An amount in KM greater than 0 and at most 100000, with at most two decimals ("85", "85,50" or "85.50").
  static String? amount(String? value, String message) {
    final text = (value ?? '').trim();
    final number = double.tryParse(text.replaceAll(',', '.'));
    if (!RegExp(r'^\d+([.,]\d{1,2})?$').hasMatch(text) || number == null || number <= 0 || number > 100000) {
      return message;
    }
    return null;
  }

  static String? password(AppLocalizations l10n, String? value, String fieldName) {
    final missing = required(l10n, value, fieldName, maxLength: 100);
    if (missing != null) return missing;
    return value!.length < 6 ? l10n.validationMinLength(fieldName, 6) : null;
  }

  /// Parses a coordinate typed with a dot or a comma (43.3438 or 43,3438).
  static double? parseCoordinate(String? value) =>
      double.tryParse((value ?? '').trim().replaceAll(',', '.'));

  static String? coordinate(String? value, double limit, String rangeMessage) {
    final number = parseCoordinate(value);
    return number == null || number < -limit || number > limit ? rangeMessage : null;
  }

  /// Validates a name of reference data (country, city...): required, 2-100 characters, letters only.
  /// With [allowDigits] the brand-name rules are used (letters, digits, spaces, dashes and "&").
  static String? name(
    AppLocalizations l10n,
    String? value,
    String fieldName, {
    required String example,
    bool allowDigits = false,
  }) {
    final text = value?.trim() ?? '';
    if (text.isEmpty) {
      return l10n.validationRequired(fieldName);
    }
    if (text.length < 2) {
      return l10n.validationMinLength(fieldName, 2);
    }
    if (text.length > 100) {
      return l10n.validationMaxLength(fieldName, 100);
    }
    if (allowDigits) {
      if (!_brandNamePattern.hasMatch(text)) {
        return l10n.validationLettersAndDigits(fieldName, example);
      }
    } else if (!_namePattern.hasMatch(text)) {
      return l10n.validationLettersOnly(fieldName, example);
    }
    return null;
  }
}
