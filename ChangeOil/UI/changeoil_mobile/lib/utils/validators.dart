/// Form validators. Messages are shown under the fields and state the expected format.
class Validators {
  Validators._();

  static final RegExp _email = RegExp(r'^[^@\s]+@[^@\s]+\.[^@\s]{2,}$');
  static final RegExp _phone = RegExp(r'^\+?[0-9][0-9\s\-/]{5,19}$');

  static String? required(String? value, String fieldName) {
    if (value == null || value.trim().isEmpty) {
      return '$fieldName je obavezno polje.';
    }
    return null;
  }

  static String? email(String? value) {
    final missing = required(value, 'Email');
    if (missing != null) return missing;
    if (!_email.hasMatch(value!.trim())) {
      return 'Unesite validnu email adresu, npr. ime@domena.ba.';
    }
    return null;
  }

  /// Phone is optional, but if entered it must have a valid format.
  static String? optionalPhone(String? value) {
    if (value == null || value.trim().isEmpty) return null;
    if (!_phone.hasMatch(value.trim())) {
      return 'Unesite validan broj telefona, npr. +387 61 123 456 ili 061/123-456.';
    }
    return null;
  }

  static String? password(String? value, {String fieldName = 'Lozinka'}) {
    final missing = required(value, fieldName);
    if (missing != null) return missing;
    if (value!.length < 6) {
      return '$fieldName mora imati najmanje 6 znakova.';
    }
    return null;
  }
}
