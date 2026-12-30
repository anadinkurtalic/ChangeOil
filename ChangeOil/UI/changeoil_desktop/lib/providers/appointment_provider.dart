import 'dart:convert';

import 'package:http/http.dart' as http;
import 'package:intl/intl.dart';

import '../models/appointment.dart';
import '../models/appointment_slot.dart';
import 'base_provider.dart';

class AppointmentProvider extends BaseProvider<Appointment> {
  AppointmentProvider() : super('Appointments');

  @override
  Appointment fromJson(dynamic data) {
    return Appointment.fromJson(data);
  }

  Future<Appointment> approve(int id) => _changeStatus(id, 'Approve');

  Future<Appointment> cancel(int id) => _changeStatus(id, 'Cancel');

  /// One-hour slots of a day within the working hours of the workshop.
  Future<List<AppointmentSlot>> availableSlots(int workshopId, DateTime date) async {
    final day = DateFormat('yyyy-MM-dd').format(date);
    final response = await http.get(
      Uri.parse('${BaseProvider.baseUrl}$endpoint/AvailableSlots?workshopId=$workshopId&date=$day'),
      headers: createHeaders(),
    );

    validateResponse(response);
    return (jsonDecode(response.body) as List).map((e) => AppointmentSlot.fromJson(e)).toList();
  }

  Future<Appointment> _changeStatus(int id, String action) async {
    final response = await http.put(
      Uri.parse('${BaseProvider.baseUrl}$endpoint/$id/$action'),
      headers: createHeaders(),
    );

    validateResponse(response);
    return fromJson(jsonDecode(response.body));
  }
}
