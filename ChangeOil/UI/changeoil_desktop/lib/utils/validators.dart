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
    String? value,
    String fieldName, {
    String example = '',
    bool allowDigits = false,
  }) {
    final text = value?.trim() ?? '';
    if (text.isEmpty) {
      return '$fieldName is required.';
    }
    if (text.length < 2) {
      return '$fieldName must be at least 2 characters long.';
    }
    if (text.length > 100) {
      return '$fieldName can be at most 100 characters long.';
    }
    final hint = example.isEmpty ? '' : ', e.g. $example';
    if (allowDigits) {
      if (!_brandNamePattern.hasMatch(text)) {
        return '$fieldName can only contain letters, digits, spaces and dashes$hint.';
      }
    } else if (!_namePattern.hasMatch(text)) {
      return '$fieldName can only contain letters, spaces and dashes$hint.';
    }
    return null;
  }
}
