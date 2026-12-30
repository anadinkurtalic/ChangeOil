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
};
