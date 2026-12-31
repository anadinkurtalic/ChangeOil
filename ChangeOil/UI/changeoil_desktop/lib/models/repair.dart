import 'package:json_annotation/json_annotation.dart';

import 'repair_part.dart';

part 'repair.g.dart';

@JsonSerializable()
class Repair {
  /// Values of [status], as the API sends them (they are also the tabs of the repairs screen).
  static const String inProgress = 'InProgress';
  static const String waitingForParts = 'WaitingForParts';
  static const String finished = 'Finished';

  /// Values of [paymentMethod].
  static const String cash = 'Cash';

  /// Also the repair number shown to the client.
  final int? id;
  final int? appointmentId;
  final String? clientName;
  final String? clientPhone;
  final String? vehicleName;
  final String? licensePlate;
  final String? serviceName;
  final String? problemDescription;
  final int? estimatedDaysMin;
  final int? estimatedDaysMax;
  final String? status;
  final double? labourPrice;
  final double? partsPrice;
  final double? totalPrice;
  final DateTime? startedAt;
  final DateTime? finishedAt;
  final bool? isPaid;
  final String? paymentMethod;
  final List<RepairPart>? parts;

  /// Replacement vehicle reserved for the time of the repair (empty when there is none).
  final int? replacementVehicleId;
  final String? replacementVehicleName;
  final String? replacementVehicleLicensePlate;
  final DateTime? replacementDateFrom;
  final DateTime? replacementDateTo;

  /// The day the replacement vehicle actually came back (empty while the client still has it).
  final DateTime? replacementReturnedOn;

  Repair({
    this.id,
    this.appointmentId,
    this.clientName,
    this.clientPhone,
    this.vehicleName,
    this.licensePlate,
    this.serviceName,
    this.problemDescription,
    this.estimatedDaysMin,
    this.estimatedDaysMax,
    this.status,
    this.labourPrice,
    this.partsPrice,
    this.totalPrice,
    this.startedAt,
    this.finishedAt,
    this.isPaid,
    this.paymentMethod,
    this.parts,
    this.replacementVehicleId,
    this.replacementVehicleName,
    this.replacementVehicleLicensePlate,
    this.replacementDateFrom,
    this.replacementDateTo,
    this.replacementReturnedOn,
  });

  factory Repair.fromJson(Map<String, dynamic> json) => _$RepairFromJson(json);

  Map<String, dynamic> toJson() => _$RepairToJson(this);
}
