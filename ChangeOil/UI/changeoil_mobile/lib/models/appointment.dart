import 'package:json_annotation/json_annotation.dart';

part 'appointment.g.dart';

/// An appointment of the signed-in client.
@JsonSerializable()
class Appointment {
  final int? id;
  final int? workshopId;
  final String? workshopName;
  final int? vehicleId;
  final String? vehicleName;
  final String? licensePlate;
  final int? serviceCategoryId;
  final String? serviceName;
  final DateTime? startsAt;
  final String? note;

  /// Pending, Approved, Completed or Cancelled.
  final String? status;

  Appointment({
    this.id,
    this.workshopId,
    this.workshopName,
    this.vehicleId,
    this.vehicleName,
    this.licensePlate,
    this.serviceCategoryId,
    this.serviceName,
    this.startsAt,
    this.note,
    this.status,
  });

  factory Appointment.fromJson(Map<String, dynamic> json) => _$AppointmentFromJson(json);

  Map<String, dynamic> toJson() => _$AppointmentToJson(this);
}
