import 'package:json_annotation/json_annotation.dart';

part 'country.g.dart';

@JsonSerializable()
class Country {
  final int? id;

  /// Name in the selected application language, returned by the API.
  final String? name;
  final String? nameEn;
  final String? nameBs;

  Country({this.id, this.name, this.nameEn, this.nameBs});

  factory Country.fromJson(Map<String, dynamic> json) => _$CountryFromJson(json);

  Map<String, dynamic> toJson() => _$CountryToJson(this);
}
