// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'vehicle.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

Vehicle _$VehicleFromJson(Map<String, dynamic> json) => Vehicle(
  id: (json['id'] as num?)?.toInt(),
  vehicleBrandId: (json['vehicleBrandId'] as num?)?.toInt(),
  vehicleBrandName: json['vehicleBrandName'] as String?,
  model: json['model'] as String?,
  licensePlate: json['licensePlate'] as String?,
  fuelTypeId: (json['fuelTypeId'] as num?)?.toInt(),
  fuelTypeName: json['fuelTypeName'] as String?,
  year: (json['year'] as num?)?.toInt(),
  imageBase64: json['imageBase64'] as String?,
);

Map<String, dynamic> _$VehicleToJson(Vehicle instance) => <String, dynamic>{
  'id': instance.id,
  'vehicleBrandId': instance.vehicleBrandId,
  'vehicleBrandName': instance.vehicleBrandName,
  'model': instance.model,
  'licensePlate': instance.licensePlate,
  'fuelTypeId': instance.fuelTypeId,
  'fuelTypeName': instance.fuelTypeName,
  'year': instance.year,
  'imageBase64': instance.imageBase64,
};
