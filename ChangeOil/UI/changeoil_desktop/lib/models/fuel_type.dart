import 'package:json_annotation/json_annotation.dart';

part 'fuel_type.g.dart';

@JsonSerializable()
class FuelType {
  final int? id;

  /// Name in the selected application language, returned by the API.
  final String? name;
  final String? nameEn;
  final String? nameBs;

  FuelType({this.id, this.name, this.nameEn, this.nameBs});

  factory FuelType.fromJson(Map<String, dynamic> json) => _$FuelTypeFromJson(json);

  Map<String, dynamic> toJson() => _$FuelTypeToJson(this);
}
