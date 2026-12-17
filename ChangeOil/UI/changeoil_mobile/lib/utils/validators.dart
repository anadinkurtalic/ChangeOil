/// Form validators. Messages are shown under the fields and state the expected format.
class Validators {
  Validators._();

  static final RegExp _email = RegExp(r'^[^@\s]+@[^@\s]+\.[^@\s]{2,}$');
  static final RegExp _phone = RegExp(r'^\+?[0-9][0-9\s\-/]{5,19}$');

  static String? required(String? value, String fieldName) {
    if (value == null || value.trim().isEmpty) {
      return '$fieldName is required.';
    }
    return null;
  }

  static String? email(String? value) {
    final missing = required(value, 'Email');
    if (missing != null) return missing;
    if (!_email.hasMatch(value!.trim())) {
      return 'Enter a valid email address, e.g. name@domain.com.';
    }
    return null;
  }

  /// Phone is optional, but if entered it must have a valid format.
  static String? optionalPhone(String? value) {
    if (value == null || value.trim().isEmpty) return null;
    if (!_phone.hasMatch(value.trim())) {
      return 'Enter a valid phone number, e.g. +387 61 123 456 or 061/123-456.';
    }
    return null;
  }

  static String? password(String? value, {String fieldName = 'Password'}) {
    final missing = required(value, fieldName);
    if (missing != null) return missing;
    if (value!.length < 6) {
      return '$fieldName must be at least 6 characters long.';
    }
    return null;
  }
}
