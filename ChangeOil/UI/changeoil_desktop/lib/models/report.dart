import 'package:json_annotation/json_annotation.dart';

part 'report.g.dart';

/// Business report of the workshop for a period; amounts are in KM.
@JsonSerializable()
class Report {
  final String? workshopName;
  final String? accountantEmail;
  final DateTime? dateFrom;
  final DateTime? dateTo;
  final double? earnings;
  final double? earningsCash;
  final double? earningsPayPal;
  final int? finishedRepairs;
  final double? labourTotal;
  final double? partsTotal;
  final double? repairsTotal;
  final double? averageRepairPrice;
  final double? averageDurationDays;
  final int? unpaidRepairs;
  final double? unpaidAmount;
  final List<ReportService>? services;
  final List<ReportPart>? parts;

  Report({
    this.workshopName,
    this.accountantEmail,
    this.dateFrom,
    this.dateTo,
    this.earnings,
    this.earningsCash,
    this.earningsPayPal,
    this.finishedRepairs,
    this.labourTotal,
    this.partsTotal,
    this.repairsTotal,
    this.averageRepairPrice,
    this.averageDurationDays,
    this.unpaidRepairs,
    this.unpaidAmount,
    this.services,
    this.parts,
  });

  factory Report.fromJson(Map<String, dynamic> json) => _$ReportFromJson(json);

  Map<String, dynamic> toJson() => _$ReportToJson(this);
}

@JsonSerializable()
class ReportService {
  final String? serviceName;
  final int? repairs;
  final double? amount;

  ReportService({this.serviceName, this.repairs, this.amount});

  factory ReportService.fromJson(Map<String, dynamic> json) => _$ReportServiceFromJson(json);

  Map<String, dynamic> toJson() => _$ReportServiceToJson(this);
}

@JsonSerializable()
class ReportPart {
  final String? partName;
  final int? quantity;
  final double? amount;

  ReportPart({this.partName, this.quantity, this.amount});

  factory ReportPart.fromJson(Map<String, dynamic> json) => _$ReportPartFromJson(json);

  Map<String, dynamic> toJson() => _$ReportPartToJson(this);
}
