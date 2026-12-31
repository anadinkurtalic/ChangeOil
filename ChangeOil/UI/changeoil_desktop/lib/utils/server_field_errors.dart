import 'package:flutter/widgets.dart';

import 'api_client_exception.dart';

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

  /// Keeps the field messages of [error] and validates [form], so every field shows its own message.
  /// Returns the message to show above the buttons: the error itself when no field of this form shows it
  /// (otherwise saving would seem to do nothing), or null when the fields already show it.
  String? apply(ApiClientException error, FormState form) {
    setAll(error.fieldErrors);
    final shownByField = !form.validate();
    return shownByField ? null : error.message;
  }
}
