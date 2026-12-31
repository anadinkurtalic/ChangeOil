// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'reservation_conflict.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

ReservationConflict _$ReservationConflictFromJson(Map<String, dynamic> json) =>
    ReservationConflict(
      repairId: (json['repairId'] as num?)?.toInt(),
      clientName: json['clientName'] as String?,
      dateFrom: json['dateFrom'] == null
          ? null
          : DateTime.parse(json['dateFrom'] as String),
      dateTo: json['dateTo'] == null
          ? null
          : DateTime.parse(json['dateTo'] as String),
    );

Map<String, dynamic> _$ReservationConflictToJson(
  ReservationConflict instance,
) => <String, dynamic>{
  'repairId': instance.repairId,
  'clientName': instance.clientName,
  'dateFrom': instance.dateFrom?.toIso8601String(),
  'dateTo': instance.dateTo?.toIso8601String(),
};

ReplacementExtension _$ReplacementExtensionFromJson(
  Map<String, dynamic> json,
) => ReplacementExtension(
  repair: json['repair'] == null
      ? null
      : Repair.fromJson(json['repair'] as Map<String, dynamic>),
  cancelledReservations: (json['cancelledReservations'] as List<dynamic>?)
      ?.map((e) => ReservationConflict.fromJson(e as Map<String, dynamic>))
      .toList(),
);

Map<String, dynamic> _$ReplacementExtensionToJson(
  ReplacementExtension instance,
) => <String, dynamic>{
  'repair': instance.repair,
  'cancelledReservations': instance.cancelledReservations,
};
