// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'client.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

Client _$ClientFromJson(Map<String, dynamic> json) => Client(
  id: (json['id'] as num?)?.toInt(),
  firstName: json['firstName'] as String?,
  lastName: json['lastName'] as String?,
  email: json['email'] as String?,
  phoneNumber: json['phoneNumber'] as String?,
  vehicleCount: (json['vehicleCount'] as num?)?.toInt(),
  repairCount: (json['repairCount'] as num?)?.toInt(),
  firstVisitAt: json['firstVisitAt'] == null
      ? null
      : DateTime.parse(json['firstVisitAt'] as String),
  lastVisitAt: json['lastVisitAt'] == null
      ? null
      : DateTime.parse(json['lastVisitAt'] as String),
  totalPaid: (json['totalPaid'] as num?)?.toDouble(),
);

Map<String, dynamic> _$ClientToJson(Client instance) => <String, dynamic>{
  'id': instance.id,
  'firstName': instance.firstName,
  'lastName': instance.lastName,
  'email': instance.email,
  'phoneNumber': instance.phoneNumber,
  'vehicleCount': instance.vehicleCount,
  'repairCount': instance.repairCount,
  'firstVisitAt': instance.firstVisitAt?.toIso8601String(),
  'lastVisitAt': instance.lastVisitAt?.toIso8601String(),
  'totalPaid': instance.totalPaid,
};
