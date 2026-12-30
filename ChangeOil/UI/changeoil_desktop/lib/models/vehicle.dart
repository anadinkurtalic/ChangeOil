import 'package:json_annotation/json_annotation.dart';

part 'vehicle.g.dart';

/// A client's vehicle (read-only in the desktop app, e.g. for entering an appointment).
@JsonSerializable()
class Vehicle {
  final int? id;
  final int? ownerId;
  final String? ownerFirstName;
  final String? ownerLastName;
  final String? vehicleBrandName;
  final String? model;
  final String? licensePlate;

  Vehicle({
    this.id,
    this.ownerId,
    this.ownerFirstName,
    this.ownerLastName,
    this.vehicleBrandName,
    this.model,
    this.licensePlate,
  });

  String get ownerName => '${ownerFirstName ?? ''} ${ownerLastName ?? ''}'.trim();

  /// E.g. "Volkswagen Golf 7 · A12-B-345 · Amar Delić".
  String get label => '${vehicleBrandName ?? ''} ${model ?? ''} · ${licensePlate ?? ''} · $ownerName';

  factory Vehicle.fromJson(Map<String, dynamic> json) => _$VehicleFromJson(json);

  Map<String, dynamic> toJson() => _$VehicleToJson(this);
}
