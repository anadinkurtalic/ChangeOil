// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'fuel_type.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

FuelType _$FuelTypeFromJson(Map<String, dynamic> json) => FuelType(
  id: (json['id'] as num?)?.toInt(),
  name: json['name'] as String?,
  nameEn: json['nameEn'] as String?,
  nameBs: json['nameBs'] as String?,
);

Map<String, dynamic> _$FuelTypeToJson(FuelType instance) => <String, dynamic>{
  'id': instance.id,
  'name': instance.name,
  'nameEn': instance.nameEn,
  'nameBs': instance.nameBs,
};
