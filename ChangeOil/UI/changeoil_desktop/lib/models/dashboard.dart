import 'package:json_annotation/json_annotation.dart';

part 'dashboard.g.dart';

/// Numbers of the workshop for the dashboard; monthly numbers are compared with the same days of the previous month.
@JsonSerializable()
class Dashboard {
  final double? earnings;
  final double? earningsChangePercent;
  final int? appointments;
  final double? appointmentsChangePercent;
  final int? vehiclesInWorkshop;
  final int? newClients;
  final double? newClientsChangePercent;
  final List<DashboardDay>? days;

  Dashboard({
    this.earnings,
    this.earningsChangePercent,
    this.appointments,
    this.appointmentsChangePercent,
    this.vehiclesInWorkshop,
    this.newClients,
    this.newClientsChangePercent,
    this.days,
  });

  factory Dashboard.fromJson(Map<String, dynamic> json) => _$DashboardFromJson(json);

  Map<String, dynamic> toJson() => _$DashboardToJson(this);
}

/// Appointments on one working day of this week and of the previous week.
@JsonSerializable()
class DashboardDay {
  /// 1 = Monday ... 6 = Saturday.
  final int? dayOfWeek;
  final int? thisWeek;
  final int? lastWeek;

  DashboardDay({this.dayOfWeek, this.thisWeek, this.lastWeek});

  factory DashboardDay.fromJson(Map<String, dynamic> json) => _$DashboardDayFromJson(json);

  Map<String, dynamic> toJson() => _$DashboardDayToJson(this);
}
