/// Keeps the validation messages the API returned for each form field until the user edits that field.
/// Form validators add `serverErrors.of('field')` after their own checks.
class ServerFieldErrors {
  final Map<String, String> _errors = {};

  String? of(String field) => _errors[field];

  void setAll(Map<String, String> errors) {
    _errors
      ..clear()
      ..addAll(errors);
  }

  void clear(String field) => _errors.remove(field);
}
