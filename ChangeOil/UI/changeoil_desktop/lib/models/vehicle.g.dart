// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'vehicle.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

Vehicle _$VehicleFromJson(Map<String, dynamic> json) => Vehicle(
  id: (json['id'] as num?)?.toInt(),
  ownerId: (json['ownerId'] as num?)?.toInt(),
  ownerFirstName: json['ownerFirstName'] as String?,
  ownerLastName: json['ownerLastName'] as String?,
  vehicleBrandName: json['vehicleBrandName'] as String?,
  model: json['model'] as String?,
  licensePlate: json['licensePlate'] as String?,
);

Map<String, dynamic> _$VehicleToJson(Vehicle instance) => <String, dynamic>{
  'id': instance.id,
  'ownerId': instance.ownerId,
  'ownerFirstName': instance.ownerFirstName,
  'ownerLastName': instance.ownerLastName,
  'vehicleBrandName': instance.vehicleBrandName,
  'model': instance.model,
  'licensePlate': instance.licensePlate,
};
