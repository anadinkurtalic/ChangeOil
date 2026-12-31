// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'dashboard.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

Dashboard _$DashboardFromJson(Map<String, dynamic> json) => Dashboard(
  earnings: (json['earnings'] as num?)?.toDouble(),
  earningsChangePercent: (json['earningsChangePercent'] as num?)?.toDouble(),
  appointments: (json['appointments'] as num?)?.toInt(),
  appointmentsChangePercent: (json['appointmentsChangePercent'] as num?)
      ?.toDouble(),
  vehiclesInWorkshop: (json['vehiclesInWorkshop'] as num?)?.toInt(),
  newClients: (json['newClients'] as num?)?.toInt(),
  newClientsChangePercent: (json['newClientsChangePercent'] as num?)
      ?.toDouble(),
  days: (json['days'] as List<dynamic>?)
      ?.map((e) => DashboardDay.fromJson(e as Map<String, dynamic>))
      .toList(),
);

Map<String, dynamic> _$DashboardToJson(Dashboard instance) => <String, dynamic>{
  'earnings': instance.earnings,
  'earningsChangePercent': instance.earningsChangePercent,
  'appointments': instance.appointments,
  'appointmentsChangePercent': instance.appointmentsChangePercent,
  'vehiclesInWorkshop': instance.vehiclesInWorkshop,
  'newClients': instance.newClients,
  'newClientsChangePercent': instance.newClientsChangePercent,
  'days': instance.days,
};

DashboardDay _$DashboardDayFromJson(Map<String, dynamic> json) => DashboardDay(
  dayOfWeek: (json['dayOfWeek'] as num?)?.toInt(),
  thisWeek: (json['thisWeek'] as num?)?.toInt(),
  lastWeek: (json['lastWeek'] as num?)?.toInt(),
);

Map<String, dynamic> _$DashboardDayToJson(DashboardDay instance) =>
    <String, dynamic>{
      'dayOfWeek': instance.dayOfWeek,
      'thisWeek': instance.thisWeek,
      'lastWeek': instance.lastWeek,
    };
