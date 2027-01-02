import 'package:json_annotation/json_annotation.dart';

part 'named_item.g.dart';

/// A service or tag of a workshop; the name is in the selected application language.
@JsonSerializable()
class NamedItem {
  final int? id;
  final String? name;

  NamedItem({this.id, this.name});

  factory NamedItem.fromJson(Map<String, dynamic> json) => _$NamedItemFromJson(json);

  Map<String, dynamic> toJson() => _$NamedItemToJson(this);
}
