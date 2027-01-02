// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'appointment.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

Appointment _$AppointmentFromJson(Map<String, dynamic> json) => Appointment(
  id: (json['id'] as num?)?.toInt(),
  workshopId: (json['workshopId'] as num?)?.toInt(),
  workshopName: json['workshopName'] as String?,
  vehicleId: (json['vehicleId'] as num?)?.toInt(),
  vehicleName: json['vehicleName'] as String?,
  licensePlate: json['licensePlate'] as String?,
  serviceCategoryId: (json['serviceCategoryId'] as num?)?.toInt(),
  serviceName: json['serviceName'] as String?,
  startsAt: json['startsAt'] == null
      ? null
      : DateTime.parse(json['startsAt'] as String),
  note: json['note'] as String?,
  status: json['status'] as String?,
);

Map<String, dynamic> _$AppointmentToJson(Appointment instance) => <String, dynamic>{
  'id': instance.id,
  'workshopId': instance.workshopId,
  'workshopName': instance.workshopName,
  'vehicleId': instance.vehicleId,
  'vehicleName': instance.vehicleName,
  'licensePlate': instance.licensePlate,
  'serviceCategoryId': instance.serviceCategoryId,
  'serviceName': instance.serviceName,
  'startsAt': instance.startsAt?.toIso8601String(),
  'note': instance.note,
  'status': instance.status,
};
