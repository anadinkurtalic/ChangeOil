// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'review.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

Review _$ReviewFromJson(Map<String, dynamic> json) => Review(
  id: (json['id'] as num?)?.toInt(),
  repairId: (json['repairId'] as num?)?.toInt(),
  clientName: json['clientName'] as String?,
  serviceName: json['serviceName'] as String?,
  rating: (json['rating'] as num?)?.toInt(),
  comment: json['comment'] as String?,
  createdAt: json['createdAt'] == null
      ? null
      : DateTime.parse(json['createdAt'] as String),
);

Map<String, dynamic> _$ReviewToJson(Review instance) => <String, dynamic>{
  'id': instance.id,
  'repairId': instance.repairId,
  'clientName': instance.clientName,
  'serviceName': instance.serviceName,
  'rating': instance.rating,
  'comment': instance.comment,
  'createdAt': instance.createdAt?.toIso8601String(),
};
