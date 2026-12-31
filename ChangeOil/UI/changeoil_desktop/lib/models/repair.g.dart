// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'repair.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

Repair _$RepairFromJson(Map<String, dynamic> json) => Repair(
  id: (json['id'] as num?)?.toInt(),
  appointmentId: (json['appointmentId'] as num?)?.toInt(),
  clientName: json['clientName'] as String?,
  clientPhone: json['clientPhone'] as String?,
  vehicleName: json['vehicleName'] as String?,
  licensePlate: json['licensePlate'] as String?,
  serviceName: json['serviceName'] as String?,
  problemDescription: json['problemDescription'] as String?,
  estimatedDaysMin: (json['estimatedDaysMin'] as num?)?.toInt(),
  estimatedDaysMax: (json['estimatedDaysMax'] as num?)?.toInt(),
  status: json['status'] as String?,
  labourPrice: (json['labourPrice'] as num?)?.toDouble(),
  partsPrice: (json['partsPrice'] as num?)?.toDouble(),
  totalPrice: (json['totalPrice'] as num?)?.toDouble(),
  startedAt: json['startedAt'] == null
      ? null
      : DateTime.parse(json['startedAt'] as String),
  finishedAt: json['finishedAt'] == null
      ? null
      : DateTime.parse(json['finishedAt'] as String),
  isPaid: json['isPaid'] as bool?,
  paymentMethod: json['paymentMethod'] as String?,
  parts: (json['parts'] as List<dynamic>?)
      ?.map((e) => RepairPart.fromJson(e as Map<String, dynamic>))
      .toList(),
  replacementVehicleId: (json['replacementVehicleId'] as num?)?.toInt(),
  replacementVehicleName: json['replacementVehicleName'] as String?,
  replacementVehicleLicensePlate:
      json['replacementVehicleLicensePlate'] as String?,
  replacementDateFrom: json['replacementDateFrom'] == null
      ? null
      : DateTime.parse(json['replacementDateFrom'] as String),
  replacementDateTo: json['replacementDateTo'] == null
      ? null
      : DateTime.parse(json['replacementDateTo'] as String),
  replacementReturnedOn: json['replacementReturnedOn'] == null
      ? null
      : DateTime.parse(json['replacementReturnedOn'] as String),
);

Map<String, dynamic> _$RepairToJson(Repair instance) => <String, dynamic>{
  'id': instance.id,
  'appointmentId': instance.appointmentId,
  'clientName': instance.clientName,
  'clientPhone': instance.clientPhone,
  'vehicleName': instance.vehicleName,
  'licensePlate': instance.licensePlate,
  'serviceName': instance.serviceName,
  'problemDescription': instance.problemDescription,
  'estimatedDaysMin': instance.estimatedDaysMin,
  'estimatedDaysMax': instance.estimatedDaysMax,
  'status': instance.status,
  'labourPrice': instance.labourPrice,
  'partsPrice': instance.partsPrice,
  'totalPrice': instance.totalPrice,
  'startedAt': instance.startedAt?.toIso8601String(),
  'finishedAt': instance.finishedAt?.toIso8601String(),
  'isPaid': instance.isPaid,
  'paymentMethod': instance.paymentMethod,
  'parts': instance.parts,
  'replacementVehicleId': instance.replacementVehicleId,
  'replacementVehicleName': instance.replacementVehicleName,
  'replacementVehicleLicensePlate': instance.replacementVehicleLicensePlate,
  'replacementDateFrom': instance.replacementDateFrom?.toIso8601String(),
  'replacementDateTo': instance.replacementDateTo?.toIso8601String(),
  'replacementReturnedOn': instance.replacementReturnedOn?.toIso8601String(),
};
