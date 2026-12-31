import 'dart:convert';

import 'package:http/http.dart' as http;

import '../models/dashboard.dart';
import 'base_provider.dart';

class DashboardProvider extends BaseProvider<Dashboard> {
  DashboardProvider() : super('Dashboard');

  @override
  Dashboard fromJson(dynamic data) {
    return Dashboard.fromJson(data);
  }

  /// The numbers of the employee's workshop.
  Future<Dashboard> load() async {
    final response = await http.get(Uri.parse('${BaseProvider.baseUrl}$endpoint'), headers: createHeaders());

    validateResponse(response);
    return fromJson(jsonDecode(response.body));
  }
}
