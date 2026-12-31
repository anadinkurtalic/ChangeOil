// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'client_history.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

ClientHistory _$ClientHistoryFromJson(Map<String, dynamic> json) =>
    ClientHistory(
      client: json['client'] == null
          ? null
          : Client.fromJson(json['client'] as Map<String, dynamic>),
      vehicles: (json['vehicles'] as List<dynamic>?)
          ?.map((e) => ClientVehicleHistory.fromJson(e as Map<String, dynamic>))
          .toList(),
    );

Map<String, dynamic> _$ClientHistoryToJson(ClientHistory instance) =>
    <String, dynamic>{'client': instance.client, 'vehicles': instance.vehicles};

ClientVehicleHistory _$ClientVehicleHistoryFromJson(
  Map<String, dynamic> json,
) => ClientVehicleHistory(
  vehicleId: (json['vehicleId'] as num?)?.toInt(),
  vehicleName: json['vehicleName'] as String?,
  licensePlate: json['licensePlate'] as String?,
  year: (json['year'] as num?)?.toInt(),
  fuelTypeName: json['fuelTypeName'] as String?,
  repairs: (json['repairs'] as List<dynamic>?)
      ?.map((e) => ClientRepairHistory.fromJson(e as Map<String, dynamic>))
      .toList(),
);

Map<String, dynamic> _$ClientVehicleHistoryToJson(
  ClientVehicleHistory instance,
) => <String, dynamic>{
  'vehicleId': instance.vehicleId,
  'vehicleName': instance.vehicleName,
  'licensePlate': instance.licensePlate,
  'year': instance.year,
  'fuelTypeName': instance.fuelTypeName,
  'repairs': instance.repairs,
};

ClientRepairHistory _$ClientRepairHistoryFromJson(Map<String, dynamic> json) =>
    ClientRepairHistory(
      repairId: (json['repairId'] as num?)?.toInt(),
      startedAt: json['startedAt'] == null
          ? null
          : DateTime.parse(json['startedAt'] as String),
      finishedAt: json['finishedAt'] == null
          ? null
          : DateTime.parse(json['finishedAt'] as String),
      serviceName: json['serviceName'] as String?,
      problemDescription: json['problemDescription'] as String?,
      status: json['status'] as String?,
      totalPrice: (json['totalPrice'] as num?)?.toDouble(),
      parts: (json['parts'] as List<dynamic>?)?.map((e) => e as String).toList(),
    );

Map<String, dynamic> _$ClientRepairHistoryToJson(
  ClientRepairHistory instance,
) => <String, dynamic>{
  'repairId': instance.repairId,
  'startedAt': instance.startedAt?.toIso8601String(),
  'finishedAt': instance.finishedAt?.toIso8601String(),
  'serviceName': instance.serviceName,
  'problemDescription': instance.problemDescription,
  'status': instance.status,
  'totalPrice': instance.totalPrice,
  'parts': instance.parts,
};
