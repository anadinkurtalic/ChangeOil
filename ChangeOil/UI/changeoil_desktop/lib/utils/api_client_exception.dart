import 'dart:convert';

/// An error that can be shown to the user (e.g. the message from the API for HTTP 400).
class ApiClientException implements Exception {
  ApiClientException(this.message);

  final String message;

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
