// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'appointment_slot.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

AppointmentSlot _$AppointmentSlotFromJson(Map<String, dynamic> json) =>
    AppointmentSlot(
      startsAt: json['startsAt'] == null
          ? null
          : DateTime.parse(json['startsAt'] as String),
      isAvailable: json['isAvailable'] as bool?,
    );

Map<String, dynamic> _$AppointmentSlotToJson(AppointmentSlot instance) =>
    <String, dynamic>{
      'startsAt': instance.startsAt?.toIso8601String(),
      'isAvailable': instance.isAvailable,
    };
