import 'dart:convert';

import 'package:flutter/material.dart';
import 'package:http/http.dart' as http;

import '../models/search_result.dart';
import '../utils/api_client_exception.dart';
import '../utils/app_config.dart';
import 'auth_provider.dart';
import 'locale_provider.dart';

/// Base provider for communicating with the API. Concrete providers only supply the resource name
/// (e.g. `Users`) and how to convert JSON into a model (`fromJson`).
abstract class BaseProvider<T> with ChangeNotifier {
  static String get baseUrl => AppConfig.baseUrl;

  /// Resource name in the API, e.g. `Users` -> `{baseUrl}Users`.
  final String endpoint;

  BaseProvider(this.endpoint);

  Future<SearchResult<T>> get({Map<String, dynamic>? filter}) async {
    var url = '$baseUrl$endpoint';
    if (filter != null) {
      url = '$url?${getQueryString(filter)}';
    }

    final response = await http.get(Uri.parse(url), headers: createHeaders());

    validateResponse(response);
    final data = jsonDecode(response.body);

    final result = SearchResult<T>();
    result.totalCount = data['totalCount'];
    result.items = List<T>.from(data['items'].map((e) => fromJson(e)));

    return result;
  }

  Future<T> getById(int id) async {
    final response = await http.get(
      Uri.parse('$baseUrl$endpoint/$id'),
      headers: createHeaders(),
    );

    validateResponse(response);
    return fromJson(jsonDecode(response.body));
  }

  Future<T> insert(dynamic request) async {
    final response = await http.post(
      Uri.parse('$baseUrl$endpoint'),
      headers: createHeaders(),
      body: jsonEncode(request),
    );

    validateResponse(response);
    return fromJson(jsonDecode(response.body));
  }

  Future<T> update(int id, [dynamic request]) async {
    final response = await http.put(
      Uri.parse('$baseUrl$endpoint/$id'),
      headers: createHeaders(),
      body: jsonEncode(request),
    );

    validateResponse(response);
    return fromJson(jsonDecode(response.body));
  }

  Future<void> remove(int id) async {
    final response = await http.delete(
      Uri.parse('$baseUrl$endpoint/$id'),
      headers: createHeaders(),
    );

    validateResponse(response);
  }

  /// Calls an action of a record, e.g. `PUT Appointments/5/Approve`, and returns the changed record.
  Future<T> putAction(int id, String action, [dynamic request]) async {
    final response = await http.put(
      Uri.parse('$baseUrl$endpoint/$id/$action'),
      headers: createHeaders(),
      body: request == null ? null : jsonEncode(request),
    );

    validateResponse(response);
    return fromJson(jsonDecode(response.body));
  }

  T fromJson(dynamic data) {
    throw UnimplementedError('The provider must implement fromJson.');
  }

  /// Throws [ApiClientException] with the message from the API when the response is not successful.
  void validateResponse(http.Response response) {
    if (response.statusCode < 299) {
      return;
    }

    if (response.statusCode == 401) {
      throw ApiClientException(currentL10n.sessionExpired);
    }

    if (response.statusCode == 403) {
      throw ApiClientException(currentL10n.noAccess);
    }

    final parsed = ApiErrorParser.messageFromBody(response.body);
    if (response.statusCode >= 500) {
      throw ApiClientException(
        parsed ?? currentL10n.serverError,
      );
    }

    throw ApiClientException(
      parsed ?? currentL10n.requestFailed,
      fieldErrors: ApiErrorParser.fieldErrorsFromBody(response.body),
    );
  }

  Map<String, String> createHeaders() {
    return {
      'Content-Type': 'application/json',
      'Authorization': 'Bearer ${AuthProvider.accesstoken ?? ''}',
      // The API returns translated reference data in the selected language.
      'Accept-Language': LocaleProvider.current.languageCode,
    };
  }

  String getQueryString(
    Map params, {
    String prefix = '&',
    bool inRecursion = false,
  }) {
    var query = '';
    params.forEach((key, value) {
      if (inRecursion) {
        key = key is int ? '[$key]' : '.$key';
      }
      if (value is String || value is int || value is double || value is bool) {
        var encoded = value;
        if (value is String) {
          encoded = Uri.encodeComponent(value);
        }
        query += '$prefix$key=$encoded';
      } else if (value is DateTime) {
        query += '$prefix$key=${value.toIso8601String()}';
      } else if (value is List || value is Map) {
        if (value is List) value = value.asMap();
        value.forEach((k, v) {
          query += getQueryString(
            {k: v},
            prefix: '$prefix$key',
            inRecursion: true,
          );
        });
      }
    });
    return query;
  }
}
