// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'part.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

Part _$PartFromJson(Map<String, dynamic> json) => Part(
  id: (json['id'] as num?)?.toInt(),
  name: json['name'] as String?,
  partNumber: json['partNumber'] as String?,
  price: (json['price'] as num?)?.toDouble(),
);

Map<String, dynamic> _$PartToJson(Part instance) => <String, dynamic>{
  'id': instance.id,
  'name': instance.name,
  'partNumber': instance.partNumber,
  'price': instance.price,
};
