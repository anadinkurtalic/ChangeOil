import 'package:json_annotation/json_annotation.dart';

import 'named_item.dart';

part 'workshop.g.dart';

/// A car repair shop as the client sees it: location, contact, working hours, services and rating.
@JsonSerializable()
class Workshop {
  final int? id;
  final String? name;
  final String? description;
  final String? address;
  final String? cityName;
  final double? latitude;
  final double? longitude;
  final String? phoneNumber;
  final String? email;

  /// E.g. "08:00:00".
  final String? opensAt;
  final String? closesAt;
  final List<NamedItem>? tags;
  final List<NamedItem>? services;
  final double? averageRating;
  final int? reviewCount;

  /// Distance from the client in km; null when the client's position is not known.
  final double? distanceKm;

  Workshop({
    this.id,
    this.name,
    this.description,
    this.address,
    this.cityName,
    this.latitude,
    this.longitude,
    this.phoneNumber,
    this.email,
    this.opensAt,
    this.closesAt,
    this.tags,
    this.services,
    this.averageRating,
    this.reviewCount,
    this.distanceKm,
  });

  /// E.g. "08:00 – 17:00".
  String get workingHours => '${_hour(opensAt)} – ${_hour(closesAt)}';

  static String _hour(String? time) => time == null || time.length < 5 ? '' : time.substring(0, 5);

  factory Workshop.fromJson(Map<String, dynamic> json) => _$WorkshopFromJson(json);

  Map<String, dynamic> toJson() => _$WorkshopToJson(this);
}
