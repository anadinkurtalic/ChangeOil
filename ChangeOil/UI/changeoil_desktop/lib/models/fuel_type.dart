import 'package:json_annotation/json_annotation.dart';

part 'fuel_type.g.dart';

@JsonSerializable()
class FuelType {
  final int? id;
  final String? name;

  FuelType({this.id, this.name});

  factory FuelType.fromJson(Map<String, dynamic> json) => _$FuelTypeFromJson(json);

  Map<String, dynamic> toJson() => _$FuelTypeToJson(this);
}
