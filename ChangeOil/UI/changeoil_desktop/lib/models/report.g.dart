// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'report.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

Report _$ReportFromJson(Map<String, dynamic> json) => Report(
  workshopName: json['workshopName'] as String?,
  accountantEmail: json['accountantEmail'] as String?,
  dateFrom: json['dateFrom'] == null
      ? null
      : DateTime.parse(json['dateFrom'] as String),
  dateTo: json['dateTo'] == null
      ? null
      : DateTime.parse(json['dateTo'] as String),
  earnings: (json['earnings'] as num?)?.toDouble(),
  earningsCash: (json['earningsCash'] as num?)?.toDouble(),
  earningsPayPal: (json['earningsPayPal'] as num?)?.toDouble(),
  finishedRepairs: (json['finishedRepairs'] as num?)?.toInt(),
  labourTotal: (json['labourTotal'] as num?)?.toDouble(),
  partsTotal: (json['partsTotal'] as num?)?.toDouble(),
  repairsTotal: (json['repairsTotal'] as num?)?.toDouble(),
  averageRepairPrice: (json['averageRepairPrice'] as num?)?.toDouble(),
  averageDurationDays: (json['averageDurationDays'] as num?)?.toDouble(),
  unpaidRepairs: (json['unpaidRepairs'] as num?)?.toInt(),
  unpaidAmount: (json['unpaidAmount'] as num?)?.toDouble(),
  services: (json['services'] as List<dynamic>?)
      ?.map((e) => ReportService.fromJson(e as Map<String, dynamic>))
      .toList(),
  parts: (json['parts'] as List<dynamic>?)
      ?.map((e) => ReportPart.fromJson(e as Map<String, dynamic>))
      .toList(),
);

Map<String, dynamic> _$ReportToJson(Report instance) => <String, dynamic>{
  'workshopName': instance.workshopName,
  'accountantEmail': instance.accountantEmail,
  'dateFrom': instance.dateFrom?.toIso8601String(),
  'dateTo': instance.dateTo?.toIso8601String(),
  'earnings': instance.earnings,
  'earningsCash': instance.earningsCash,
  'earningsPayPal': instance.earningsPayPal,
  'finishedRepairs': instance.finishedRepairs,
  'labourTotal': instance.labourTotal,
  'partsTotal': instance.partsTotal,
  'repairsTotal': instance.repairsTotal,
  'averageRepairPrice': instance.averageRepairPrice,
  'averageDurationDays': instance.averageDurationDays,
  'unpaidRepairs': instance.unpaidRepairs,
  'unpaidAmount': instance.unpaidAmount,
  'services': instance.services,
  'parts': instance.parts,
};

ReportService _$ReportServiceFromJson(Map<String, dynamic> json) =>
    ReportService(
      serviceName: json['serviceName'] as String?,
      repairs: (json['repairs'] as num?)?.toInt(),
      amount: (json['amount'] as num?)?.toDouble(),
    );

Map<String, dynamic> _$ReportServiceToJson(ReportService instance) =>
    <String, dynamic>{
      'serviceName': instance.serviceName,
      'repairs': instance.repairs,
      'amount': instance.amount,
    };

ReportPart _$ReportPartFromJson(Map<String, dynamic> json) => ReportPart(
  partName: json['partName'] as String?,
  quantity: (json['quantity'] as num?)?.toInt(),
  amount: (json['amount'] as num?)?.toDouble(),
);

Map<String, dynamic> _$ReportPartToJson(ReportPart instance) =>
    <String, dynamic>{
      'partName': instance.partName,
      'quantity': instance.quantity,
      'amount': instance.amount,
    };
