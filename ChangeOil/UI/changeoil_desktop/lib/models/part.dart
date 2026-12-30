import 'package:json_annotation/json_annotation.dart';

part 'part.g.dart';

/// A part in the price list of the workshop.
@JsonSerializable()
class Part {
  final int? id;
  final String? name;
  final String? partNumber;
  final double? price;

  Part({this.id, this.name, this.partNumber, this.price});

  factory Part.fromJson(Map<String, dynamic> json) => _$PartFromJson(json);

  Map<String, dynamic> toJson() => _$PartToJson(this);
}
