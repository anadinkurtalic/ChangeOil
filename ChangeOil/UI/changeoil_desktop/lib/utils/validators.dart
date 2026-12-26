import '../l10n/app_localizations.dart';

/// Client-side form validators. They mirror the API rules so most mistakes are shown before saving.
class Validators {
  Validators._();

  // Letters of any alphabet (including č, ć, š, đ, ž), spaces, dots, apostrophes and dashes.
  static final RegExp _namePattern = RegExp(r"^\p{L}[\p{L} .'-]*$", unicode: true);

  // Brand names may also contain digits and "&", e.g. Mercedes-Benz, Lynk & Co.
  static final RegExp _brandNamePattern = RegExp(r"^[\p{L}\p{N}][\p{L}\p{N} .'&-]*$", unicode: true);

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
