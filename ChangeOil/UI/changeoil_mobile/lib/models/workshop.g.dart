// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'workshop.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

Workshop _$WorkshopFromJson(Map<String, dynamic> json) => Workshop(
  id: (json['id'] as num?)?.toInt(),
  name: json['name'] as String?,
  description: json['description'] as String?,
  address: json['address'] as String?,
  cityName: json['cityName'] as String?,
  latitude: (json['latitude'] as num?)?.toDouble(),
  longitude: (json['longitude'] as num?)?.toDouble(),
  phoneNumber: json['phoneNumber'] as String?,
  email: json['email'] as String?,
  opensAt: json['opensAt'] as String?,
  closesAt: json['closesAt'] as String?,
  tags: (json['tags'] as List<dynamic>?)
      ?.map((e) => NamedItem.fromJson(e as Map<String, dynamic>))
      .toList(),
  services: (json['services'] as List<dynamic>?)
      ?.map((e) => NamedItem.fromJson(e as Map<String, dynamic>))
      .toList(),
  averageRating: (json['averageRating'] as num?)?.toDouble(),
  reviewCount: (json['reviewCount'] as num?)?.toInt(),
  distanceKm: (json['distanceKm'] as num?)?.toDouble(),
);

Map<String, dynamic> _$WorkshopToJson(Workshop instance) => <String, dynamic>{
  'id': instance.id,
  'name': instance.name,
  'description': instance.description,
  'address': instance.address,
  'cityName': instance.cityName,
  'latitude': instance.latitude,
  'longitude': instance.longitude,
  'phoneNumber': instance.phoneNumber,
  'email': instance.email,
  'opensAt': instance.opensAt,
  'closesAt': instance.closesAt,
  'tags': instance.tags,
  'services': instance.services,
  'averageRating': instance.averageRating,
  'reviewCount': instance.reviewCount,
  'distanceKm': instance.distanceKm,
};
