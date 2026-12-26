import 'package:json_annotation/json_annotation.dart';

part 'tag.g.dart';

@JsonSerializable()
class Tag {
  final int? id;

  /// Name in the selected application language, returned by the API.
  final String? name;
  final String? nameEn;
  final String? nameBs;

  Tag({this.id, this.name, this.nameEn, this.nameBs});

  factory Tag.fromJson(Map<String, dynamic> json) => _$TagFromJson(json);

  Map<String, dynamic> toJson() => _$TagToJson(this);
}
