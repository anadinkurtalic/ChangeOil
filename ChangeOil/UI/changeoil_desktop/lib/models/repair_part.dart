import 'package:json_annotation/json_annotation.dart';

part 'repair_part.g.dart';

/// A part used on a repair, with the price it was used at.
@JsonSerializable()
class RepairPart {
  final int? id;
  final int? partId;
  final String? partName;
  final String? partNumber;
  final int? quantity;
  final double? unitPrice;
  final double? totalPrice;

  RepairPart({this.id, this.partId, this.partName, this.partNumber, this.quantity, this.unitPrice, this.totalPrice});

  factory RepairPart.fromJson(Map<String, dynamic> json) => _$RepairPartFromJson(json);

  Map<String, dynamic> toJson() => _$RepairPartToJson(this);
}
