import 'package:json_annotation/json_annotation.dart';

part 'appointment_day.g.dart';

/// A day of the booking calendar: available when the workshop has at least one free slot that day.
@JsonSerializable()
class AppointmentDay {
  final DateTime? date;
  final bool? isAvailable;

  AppointmentDay({this.date, this.isAvailable});

  factory AppointmentDay.fromJson(Map<String, dynamic> json) => _$AppointmentDayFromJson(json);

  Map<String, dynamic> toJson() => _$AppointmentDayToJson(this);
}
