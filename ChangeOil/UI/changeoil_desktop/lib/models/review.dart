import 'package:json_annotation/json_annotation.dart';

part 'review.g.dart';

/// A client's rating (1 to 5 stars) and comment for a finished repair.
@JsonSerializable()
class Review {
  final int? id;
  final int? repairId;

  /// First name and the initial of the last name, e.g. "Amra S.".
  final String? clientName;
  final String? serviceName;
  final int? rating;
  final String? comment;
  final DateTime? createdAt;

  Review({this.id, this.repairId, this.clientName, this.serviceName, this.rating, this.comment, this.createdAt});

  factory Review.fromJson(Map<String, dynamic> json) => _$ReviewFromJson(json);

  Map<String, dynamic> toJson() => _$ReviewToJson(this);
}
