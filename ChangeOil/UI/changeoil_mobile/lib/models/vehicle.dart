import 'package:json_annotation/json_annotation.dart';

part 'vehicle.g.dart';

/// A vehicle of the signed-in client.
@JsonSerializable()
class Vehicle {
  final int? id;
  final int? vehicleBrandId;
  final String? vehicleBrandName;
  final String? model;
  final String? licensePlate;
  final int? fuelTypeId;

  /// Fuel type name in the selected application language.
  final String? fuelTypeName;
  final int? year;
  final String? imageBase64;

  Vehicle({
    this.id,
    this.vehicleBrandId,
    this.vehicleBrandName,
    this.model,
    this.licensePlate,
    this.fuelTypeId,
    this.fuelTypeName,
    this.year,
    this.imageBase64,
  });

  /// E.g. "Volkswagen Golf 7".
  String get name => '${vehicleBrandName ?? ''} ${model ?? ''}'.trim();

  factory Vehicle.fromJson(Map<String, dynamic> json) => _$VehicleFromJson(json);

  Map<String, dynamic> toJson() => _$VehicleToJson(this);
}
