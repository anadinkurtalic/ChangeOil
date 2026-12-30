import 'package:json_annotation/json_annotation.dart';

part 'payment.g.dart';

@JsonSerializable()
class Payment {
  final int? id;
  final int? repairId;
  final double? amount;
  final String? method;
  final DateTime? paidAt;

  Payment({this.id, this.repairId, this.amount, this.method, this.paidAt});

  factory Payment.fromJson(Map<String, dynamic> json) => _$PaymentFromJson(json);

  Map<String, dynamic> toJson() => _$PaymentToJson(this);
}
