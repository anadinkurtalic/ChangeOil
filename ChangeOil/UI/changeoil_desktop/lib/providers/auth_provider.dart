import 'dart:convert';

import 'package:flutter/material.dart';
import 'package:http/http.dart' as http;
import 'package:jwt_decoder/jwt_decoder.dart';

import '../utils/api_client_exception.dart';
import '../utils/app_config.dart';

class AuthProvider extends ChangeNotifier {
  /// Platform administrator: manages reference data and workshops.
  static const String adminRole = 'Admin';

  /// Workshop employee: manages the appointments, repairs and fleet of one workshop.
  static const String workshopRole = 'Workshop';

  static String? _accesstoken;
  static Map<String, dynamic>? _accessTokenDecoded;
  String? _refreshtoken;
  bool _isAuthenticated = false;

  static String? get accesstoken => _accesstoken;
  static Map<String, dynamic>? get accessTokenDecoded => _accessTokenDecoded;
  String? get refreshtoken => _refreshtoken;
  bool get isAuthenticated => _isAuthenticated;

  /// First and last name of the logged-in user, taken from the JWT.
  String get fullName {
    final claims = _accessTokenDecoded;
    return '${claims?['FirstName'] ?? ''} ${claims?['LastName'] ?? ''}'.trim();
  }

  String get role => (_accessTokenDecoded?['Role'] ?? '').toString();

  bool get isAdmin => role == adminRole;

  /// Name of the workshop the employee works in, taken from the JWT.
  String get workshopName => (_accessTokenDecoded?['WorkshopName'] ?? '').toString();

  Future<void> login(String username, String password) async {
    final uri = Uri.parse('${AppConfig.baseUrl}Access/Login');

    http.Response response;
    try {
      response = await http.post(
        uri,
        headers: {'Content-Type': 'application/json'},
        body: jsonEncode({'username': username, 'password': password}),
      );
    } catch (_) {
      throw ApiClientException(
        'The server is not reachable. Check that the API is running and that the address is correct.',
      );
    }

    if (response.statusCode >= 300) {
      throw ApiClientException(
        ApiErrorParser.messageFromBody(response.body) ??
            'Sign-in failed. Please try again.',
      );
    }

    final data = jsonDecode(response.body);
    final decoded = JwtDecoder.decode(data['accesstoken']);

    if (decoded['Role'] != adminRole && decoded['Role'] != workshopRole) {
      throw ApiClientException(
        'This application is for administrators and workshop employees. Clients use the mobile application.',
      );
    }

    _accesstoken = data['accesstoken'];
    _refreshtoken = data['refreshtoken'];
    _accessTokenDecoded = decoded;
    _isAuthenticated = true;
    notifyListeners();
  }

  void logout() {
    _isAuthenticated = false;
    _accesstoken = null;
    _refreshtoken = null;
    _accessTokenDecoded = null;
    notifyListeners();
  }
}
