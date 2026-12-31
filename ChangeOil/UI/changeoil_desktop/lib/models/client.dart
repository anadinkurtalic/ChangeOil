import 'package:json_annotation/json_annotation.dart';

part 'client.g.dart';

/// A client of the workshop with the numbers of their visits.
@JsonSerializable()
class Client {
  final int? id;
  final String? firstName;
  final String? lastName;
  final String? email;
  final String? phoneNumber;
  final int? vehicleCount;
  final int? repairCount;
  final DateTime? firstVisitAt;
  final DateTime? lastVisitAt;
  final double? totalPaid;

  Client({
    this.id,
    this.firstName,
    this.lastName,
    this.email,
    this.phoneNumber,
    this.vehicleCount,
    this.repairCount,
    this.firstVisitAt,
    this.lastVisitAt,
    this.totalPaid,
  });

  String get fullName => '${firstName ?? ''} ${lastName ?? ''}'.trim();

  factory Client.fromJson(Map<String, dynamic> json) => _$ClientFromJson(json);

  Map<String, dynamic> toJson() => _$ClientToJson(this);
}
