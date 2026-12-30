import 'package:json_annotation/json_annotation.dart';

part 'appointment.g.dart';

@JsonSerializable()
class Appointment {
  /// Values of [status], as the API sends them.
  static const String pending = 'Pending';
  static const String approved = 'Approved';
  static const String completed = 'Completed';
  static const String cancelled = 'Cancelled';

  final int? id;
  final int? workshopId;
  final String? workshopName;

  /// Empty for a client without an account.
  final int? clientId;
  final String? clientName;
  final String? clientPhone;
  final int? vehicleId;
  final String? vehicleName;
  final String? licensePlate;
  final int? serviceCategoryId;
  final String? serviceName;
  final DateTime? startsAt;
  final String? note;
  final String? status;
  final DateTime? createdAt;

  Appointment({
    this.id,
    this.workshopId,
    this.workshopName,
    this.clientId,
    this.clientName,
    this.clientPhone,
    this.vehicleId,
    this.vehicleName,
    this.licensePlate,
    this.serviceCategoryId,
    this.serviceName,
    this.startsAt,
    this.note,
    this.status,
    this.createdAt,
  });

  /// Pending and approved appointments can still be changed or cancelled.
  bool get isActive => status == pending || status == approved;

  factory Appointment.fromJson(Map<String, dynamic> json) => _$AppointmentFromJson(json);

  Map<String, dynamic> toJson() => _$AppointmentToJson(this);
}
