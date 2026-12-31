import 'package:json_annotation/json_annotation.dart';

import 'service_category.dart';
import 'tag.dart';

part 'workshop.g.dart';

@JsonSerializable()
class Workshop {
  final int? id;
  final String? name;
  final String? description;
  final String? address;
  final int? cityId;
  final String? cityName;
  final double? latitude;
  final double? longitude;
  final String? phoneNumber;
  final String? email;

  /// Working hours as returned by the API, e.g. "08:00:00".
  final String? opensAt;
  final String? closesAt;
  final bool? isActive;
  final List<Tag>? tags;
  final List<ServiceCategory>? services;

  /// Average number of stars (0 when there are no reviews) and the number of reviews.
  final double? averageRating;
  final int? reviewCount;

  Workshop({
    this.id,
    this.name,
    this.description,
    this.address,
    this.cityId,
    this.cityName,
    this.latitude,
    this.longitude,
    this.phoneNumber,
    this.email,
    this.opensAt,
    this.closesAt,
    this.isActive,
    this.tags,
    this.services,
    this.averageRating,
    this.reviewCount,
  });

  factory Workshop.fromJson(Map<String, dynamic> json) => _$WorkshopFromJson(json);

  Map<String, dynamic> toJson() => _$WorkshopToJson(this);
}
