import '../l10n/app_localizations.dart';

/// Form validators. Messages are shown under the fields and state the expected format.
class Validators {
  Validators._();

  static final RegExp _email = RegExp(r'^[^@\s]+@[^@\s]+\.[^@\s]{2,}$');
  static final RegExp _phone = RegExp(r'^\+?[0-9][0-9\s\-/]{5,19}$');

  static String? required(AppLocalizations l10n, String? value, String fieldName) {
    if (value == null || value.trim().isEmpty) {
      return l10n.validationRequired(fieldName);
    }
    return null;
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
