// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'replacement_vehicle.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

ReplacementVehicle _$ReplacementVehicleFromJson(Map<String, dynamic> json) =>
    ReplacementVehicle(
      id: (json['id'] as num?)?.toInt(),
      vehicleBrandId: (json['vehicleBrandId'] as num?)?.toInt(),
      vehicleBrandName: json['vehicleBrandName'] as String?,
      model: json['model'] as String?,
      licensePlate: json['licensePlate'] as String?,
      fuelTypeId: (json['fuelTypeId'] as num?)?.toInt(),
      fuelTypeName: json['fuelTypeName'] as String?,
      year: (json['year'] as num?)?.toInt(),
      imageBase64: json['imageBase64'] as String?,
      isAvailable: json['isAvailable'] as bool?,
      availableFrom: json['availableFrom'] == null
          ? null
          : DateTime.parse(json['availableFrom'] as String),
    );

Map<String, dynamic> _$ReplacementVehicleToJson(ReplacementVehicle instance) =>
    <String, dynamic>{
      'id': instance.id,
      'vehicleBrandId': instance.vehicleBrandId,
      'vehicleBrandName': instance.vehicleBrandName,
      'model': instance.model,
      'licensePlate': instance.licensePlate,
      'fuelTypeId': instance.fuelTypeId,
      'fuelTypeName': instance.fuelTypeName,
      'year': instance.year,
      'imageBase64': instance.imageBase64,
      'isAvailable': instance.isAvailable,
      'availableFrom': instance.availableFrom?.toIso8601String(),
    };
