// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'service_category.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

ServiceCategory _$ServiceCategoryFromJson(Map<String, dynamic> json) => ServiceCategory(
  id: (json['id'] as num?)?.toInt(),
  name: json['name'] as String?,
  nameEn: json['nameEn'] as String?,
  nameBs: json['nameBs'] as String?,
);

Map<String, dynamic> _$ServiceCategoryToJson(ServiceCategory instance) => <String, dynamic>{
  'id': instance.id,
  'name': instance.name,
  'nameEn': instance.nameEn,
  'nameBs': instance.nameBs,
};
