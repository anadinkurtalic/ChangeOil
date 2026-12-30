import 'package:json_annotation/json_annotation.dart';

part 'appointment_slot.g.dart';

/// A one-hour slot of a day: free (green) or booked (red).
@JsonSerializable()
class AppointmentSlot {
  final DateTime? startsAt;
  final bool? isAvailable;

  AppointmentSlot({this.startsAt, this.isAvailable});

  factory AppointmentSlot.fromJson(Map<String, dynamic> json) => _$AppointmentSlotFromJson(json);

  Map<String, dynamic> toJson() => _$AppointmentSlotToJson(this);
}
