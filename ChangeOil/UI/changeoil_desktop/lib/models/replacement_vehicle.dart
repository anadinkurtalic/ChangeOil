import 'package:json_annotation/json_annotation.dart';

part 'replacement_vehicle.g.dart';

/// A vehicle of the workshop's fleet that is lent to clients while their car is repaired.
@JsonSerializable()
class ReplacementVehicle {
  final int? id;
  final String? vehicleBrandName;
  final String? model;
  final String? licensePlate;

  /// Free today.
  final bool? isAvailable;

  /// First day the vehicle is free again.
  final DateTime? availableFrom;

  ReplacementVehicle({this.id, this.vehicleBrandName, this.model, this.licensePlate, this.isAvailable, this.availableFrom});

  /// E.g. "Škoda Fabia".
  String get name => '${vehicleBrandName ?? ''} ${model ?? ''}'.trim();

  factory ReplacementVehicle.fromJson(Map<String, dynamic> json) => _$ReplacementVehicleFromJson(json);

  Map<String, dynamic> toJson() => _$ReplacementVehicleToJson(this);
}
