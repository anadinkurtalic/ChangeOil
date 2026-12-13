import 'dart:convert';

import 'package:http/http.dart' as http;

import '../models/user.dart';
import 'base_provider.dart';

class UserProvider extends BaseProvider<User> {
  UserProvider() : super('Users');

  @override
  User fromJson(dynamic data) {
    return User.fromJson(data);
  }

  /// A user changes their own password; the old password must be confirmed.
  Future<void> changePassword(Map<String, dynamic> request) async {
    final response = await http.put(
      Uri.parse('${BaseProvider.baseUrl}$endpoint/ChangePassword'),
      headers: createHeaders(),
      body: jsonEncode(request),
    );

    validateResponse(response);
  }
}
