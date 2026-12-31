import 'dart:convert';

import 'package:http/http.dart' as http;
import 'package:intl/intl.dart';

import '../models/repair.dart';
import '../models/reservation_conflict.dart';
import 'base_provider.dart';

class RepairProvider extends BaseProvider<Repair> {
  RepairProvider() : super('Repairs');

  @override
  Repair fromJson(dynamic data) {
    return Repair.fromJson(data);
  }

  Future<Repair> waitForParts(int id) => putAction(id, 'WaitForParts');

  Future<Repair> resume(int id) => putAction(id, 'Resume');

  Future<Repair> finish(int id, double labourPrice) => putAction(id, 'Finish', {'labourPrice': labourPrice});

  /// Adds a part from the price list (adding the same part again increases its quantity).
  Future<Repair> addPart(int id, int partId, int quantity) =>
      _send(http.post, '$id/Parts', {'partId': partId, 'quantity': quantity});

  Future<Repair> removePart(int id, int repairPartId) => _send(http.delete, '$id/Parts/$repairPartId');

  Future<Repair> reserveReplacementVehicle(int id, int replacementVehicleId, DateTime from, DateTime to) {
    final day = DateFormat('yyyy-MM-dd');
    return _send(http.post, '$id/ReplacementVehicle', {
      'replacementVehicleId': replacementVehicleId,
      'dateFrom': day.format(from),
      'dateTo': day.format(to),
    });
  }

  Future<Repair> cancelReplacementVehicle(int id) => _send(http.delete, '$id/ReplacementVehicle');

  /// Reservations of other clients that extending until [dateTo] would cancel.
  Future<List<ReservationConflict>> extensionConflicts(int id, DateTime dateTo) async {
    final day = DateFormat('yyyy-MM-dd').format(dateTo);
    final response = await http.get(
      Uri.parse('${BaseProvider.baseUrl}$endpoint/$id/ReplacementVehicle/Conflicts?dateTo=$day'),
      headers: createHeaders(),
    );

    validateResponse(response);
    return (jsonDecode(response.body) as List).map((e) => ReservationConflict.fromJson(e)).toList();
  }

  Future<ReplacementExtension> extendReplacementVehicle(int id, DateTime dateTo) async {
    final response = await http.put(
      Uri.parse('${BaseProvider.baseUrl}$endpoint/$id/ReplacementVehicle/Extend'),
      headers: createHeaders(),
      body: jsonEncode({'dateTo': DateFormat('yyyy-MM-dd').format(dateTo)}),
    );

    validateResponse(response);
    return ReplacementExtension.fromJson(jsonDecode(response.body));
  }

  /// The client brought the replacement vehicle back today.
  Future<Repair> returnReplacementVehicle(int id) => _send(http.put, '$id/ReplacementVehicle/Return');

  Future<Repair> _send(
    Future<http.Response> Function(Uri url, {Map<String, String>? headers, Object? body}) method,
    String path, [
    dynamic request,
  ]) async {
    final response = await method(
      Uri.parse('${BaseProvider.baseUrl}$endpoint/$path'),
      headers: createHeaders(),
      body: request == null ? null : jsonEncode(request),
    );

    validateResponse(response);
    return fromJson(jsonDecode(response.body));
  }
}
