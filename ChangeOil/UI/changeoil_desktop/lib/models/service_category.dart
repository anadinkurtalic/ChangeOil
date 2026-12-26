import 'package:json_annotation/json_annotation.dart';

part 'service_category.g.dart';

@JsonSerializable()
class ServiceCategory {
  final int? id;

  /// Name in the selected application language, returned by the API.
  final String? name;
  final String? nameEn;
  final String? nameBs;

  ServiceCategory({this.id, this.name, this.nameEn, this.nameBs});

  factory ServiceCategory.fromJson(Map<String, dynamic> json) => _$ServiceCategoryFromJson(json);

  Map<String, dynamic> toJson() => _$ServiceCategoryToJson(this);
}
