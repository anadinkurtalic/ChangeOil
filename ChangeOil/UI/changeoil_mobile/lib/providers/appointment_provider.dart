import 'dart:convert';

import 'package:http/http.dart' as http;
import 'package:intl/intl.dart';

import '../models/appointment.dart';
import '../models/appointment_day.dart';
import '../models/appointment_slot.dart';
import 'base_provider.dart';

class AppointmentProvider extends BaseProvider<Appointment> {
  AppointmentProvider() : super('Appointments');

  @override
  Appointment fromJson(dynamic data) {
    return Appointment.fromJson(data);
  }

  /// Every day of the month with whether the workshop still has a free slot.
  Future<List<AppointmentDay>> availableDays(int workshopId, int year, int month) async {
    final response = await http.get(
      Uri.parse('${BaseProvider.baseUrl}$endpoint/AvailableDays?workshopId=$workshopId&year=$year&month=$month'),
      headers: createHeaders(),
    );

    validateResponse(response);
    return (jsonDecode(response.body) as List).map((e) => AppointmentDay.fromJson(e)).toList();
  }

  /// The one-hour slots of the day, free or not.
  Future<List<AppointmentSlot>> availableSlots(int workshopId, DateTime date) async {
    final day = DateFormat('yyyy-MM-dd').format(date);
    final response = await http.get(
      Uri.parse('${BaseProvider.baseUrl}$endpoint/AvailableSlots?workshopId=$workshopId&date=$day'),
      headers: createHeaders(),
    );

    validateResponse(response);
    return (jsonDecode(response.body) as List).map((e) => AppointmentSlot.fromJson(e)).toList();
  }
}
