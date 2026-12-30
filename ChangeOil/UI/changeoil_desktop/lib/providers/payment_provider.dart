import 'dart:convert';

import 'package:http/http.dart' as http;

import '../models/payment.dart';
import 'base_provider.dart';

class PaymentProvider extends BaseProvider<Payment> {
  PaymentProvider() : super('Payments');

  @override
  Payment fromJson(dynamic data) {
    return Payment.fromJson(data);
  }

  /// Records that the client paid the finished repair in cash at the workshop (the API calculates the amount).
  Future<Payment> payInCash(int repairId) async {
    final response = await http.post(
      Uri.parse('${BaseProvider.baseUrl}$endpoint/Cash'),
      headers: createHeaders(),
      body: jsonEncode({'repairId': repairId}),
    );

    validateResponse(response);
    return fromJson(jsonDecode(response.body));
  }
}
