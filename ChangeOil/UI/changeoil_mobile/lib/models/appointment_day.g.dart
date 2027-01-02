// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'appointment_day.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

AppointmentDay _$AppointmentDayFromJson(Map<String, dynamic> json) => AppointmentDay(
  date: json['date'] == null ? null : DateTime.parse(json['date'] as String),
  isAvailable: json['isAvailable'] as bool?,
);

Map<String, dynamic> _$AppointmentDayToJson(AppointmentDay instance) => <String, dynamic>{
  'date': instance.date?.toIso8601String(),
  'isAvailable': instance.isAvailable,
};
