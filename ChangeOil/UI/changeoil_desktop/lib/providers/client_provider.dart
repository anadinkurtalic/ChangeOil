import 'dart:convert';

import 'package:http/http.dart' as http;

import '../models/client.dart';
import '../models/client_history.dart';
import 'base_provider.dart';

class ClientProvider extends BaseProvider<Client> {
  ClientProvider() : super('Clients');

  @override
  Client fromJson(dynamic data) {
    return Client.fromJson(data);
  }

  Future<ClientHistory> history(int clientId) async {
    final response = await http.get(
      Uri.parse('${BaseProvider.baseUrl}$endpoint/$clientId/History'),
      headers: createHeaders(),
    );

    validateResponse(response);
    return ClientHistory.fromJson(jsonDecode(response.body));
  }
}
