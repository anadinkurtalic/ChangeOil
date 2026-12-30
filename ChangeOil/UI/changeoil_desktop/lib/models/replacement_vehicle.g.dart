// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'replacement_vehicle.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

ReplacementVehicle _$ReplacementVehicleFromJson(Map<String, dynamic> json) =>
    ReplacementVehicle(
      id: (json['id'] as num?)?.toInt(),
      vehicleBrandName: json['vehicleBrandName'] as String?,
      model: json['model'] as String?,
      licensePlate: json['licensePlate'] as String?,
      isAvailable: json['isAvailable'] as bool?,
      availableFrom: json['availableFrom'] == null
          ? null
          : DateTime.parse(json['availableFrom'] as String),
    );

Map<String, dynamic> _$ReplacementVehicleToJson(ReplacementVehicle instance) =>
    <String, dynamic>{
      'id': instance.id,
      'vehicleBrandName': instance.vehicleBrandName,
      'model': instance.model,
      'licensePlate': instance.licensePlate,
      'isAvailable': instance.isAvailable,
      'availableFrom': instance.availableFrom?.toIso8601String(),
    };
