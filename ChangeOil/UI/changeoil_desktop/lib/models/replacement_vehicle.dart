import 'package:json_annotation/json_annotation.dart';

part 'replacement_vehicle.g.dart';

/// A vehicle of the workshop's fleet that is lent to clients while their car is repaired.
@JsonSerializable()
class ReplacementVehicle {
  final int? id;
  final int? vehicleBrandId;
  final String? vehicleBrandName;
  final String? model;
  final String? licensePlate;
  final int? fuelTypeId;
  final String? fuelTypeName;
  final int? year;
  final String? imageBase64;

  /// Free today.
  final bool? isAvailable;

  /// First day the vehicle is free again.
  final DateTime? availableFrom;

  ReplacementVehicle({
    this.id,
    this.vehicleBrandId,
    this.vehicleBrandName,
    this.model,
    this.licensePlate,
    this.fuelTypeId,
    this.fuelTypeName,
    this.year,
    this.imageBase64,
    this.isAvailable,
    this.availableFrom,
  });

  /// E.g. "Škoda Fabia".
  String get name => '${vehicleBrandName ?? ''} ${model ?? ''}'.trim();

  /// The last day of the current reservations (the day before the vehicle is free again).
  DateTime? get busyUntil => isAvailable == true || availableFrom == null ? null : availableFrom!.subtract(const Duration(days: 1));

  factory ReplacementVehicle.fromJson(Map<String, dynamic> json) => _$ReplacementVehicleFromJson(json);

  Map<String, dynamic> toJson() => _$ReplacementVehicleToJson(this);
}
