import 'dart:convert';

/// An error that can be shown to the user (e.g. the message from the API for HTTP 400).
class ApiClientException implements Exception {
  ApiClientException(this.message, {this.fieldErrors = const {}});

  final String message;

  /// Validation messages per form field returned by the API, e.g. `{'name': 'Country name is required.'}`.
  /// Keys use the same lowerCamelCase names as the JSON request fields.
  final Map<String, String> fieldErrors;

  @override
  String toString() => message;
}

/// Reads the JSON error returned by ChangeOil.WebAPI (`ExceptionFilter`).
class ApiErrorParser {
  ApiErrorParser._();

  /// `message` is used first, then `errors.clientError`, then the other error lists.
  static String? messageFromBody(String body) {
    final trimmed = body.trim();
    if (trimmed.isEmpty) {
      return null;
    }
    try {
      final decoded = jsonDecode(trimmed);
      if (decoded is! Map) {
        return null;
      }
      final map = Map<String, dynamic>.from(decoded);

      final root = map['message'];
      if (root is String) {
        final m = root.trim();
        if (m.isNotEmpty) {
          return m;
        }
      }

      final errors = map['errors'];
      if (errors is Map) {
        final errMap = Map<String, dynamic>.from(errors);
        final parts = <String>[];

        parts.addAll(_messagesFromValue(errMap['clientError']));
        for (final key in errMap.keys) {
          if (key != 'clientError') {
            parts.addAll(_messagesFromValue(errMap[key]));
          }
        }

        final unique = parts.toSet().toList();
        if (unique.isNotEmpty) {
          return unique.join('\n');
        }
      }

      return null;
    } catch (_) {
      return null;
    }
  }

  /// Returns the first validation message of every request field, without `clientError` and `serverError`.
  static Map<String, String> fieldErrorsFromBody(String body) {
    try {
      final decoded = jsonDecode(body);
      if (decoded is! Map || decoded['errors'] is! Map) {
        return {};
      }

      final result = <String, String>{};
      final errors = Map<String, dynamic>.from(decoded['errors']);
      for (final entry in errors.entries) {
        if (entry.key == 'clientError' || entry.key == 'serverError' || entry.key.isEmpty) {
          continue;
        }
        final messages = _messagesFromValue(entry.value);
        if (messages.isNotEmpty) {
          result[_toLowerCamelCase(entry.key)] = messages.first;
        }
      }
      return result;
    } catch (_) {
      return {};
    }
  }

  /// `Employee.Username` (nested request field) becomes `employee.username`.
  static String _toLowerCamelCase(String key) => key
      .split('.')
      .map((part) => part.isEmpty ? part : part[0].toLowerCase() + part.substring(1))
      .join('.');

  static List<String> _messagesFromValue(dynamic v) {
    if (v is List) {
      return v.map((e) => e.toString().trim()).where((s) => s.isNotEmpty).toList();
    }
    if (v is String) {
      final s = v.trim();
      return s.isEmpty ? [] : [s];
    }
    return [];
  }
}
