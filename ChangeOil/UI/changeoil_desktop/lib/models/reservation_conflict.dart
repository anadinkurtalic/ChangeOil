import 'package:json_annotation/json_annotation.dart';

import 'repair.dart';

part 'reservation_conflict.g.dart';

/// A reservation of another client that an extension cancels.
@JsonSerializable()
class ReservationConflict {
  final int? repairId;
  final String? clientName;
  final DateTime? dateFrom;
  final DateTime? dateTo;

  ReservationConflict({this.repairId, this.clientName, this.dateFrom, this.dateTo});

  factory ReservationConflict.fromJson(Map<String, dynamic> json) => _$ReservationConflictFromJson(json);

  Map<String, dynamic> toJson() => _$ReservationConflictToJson(this);
}

/// The extended repair and the reservations that were cancelled for it.
@JsonSerializable()
class ReplacementExtension {
  final Repair? repair;
  final List<ReservationConflict>? cancelledReservations;

  ReplacementExtension({this.repair, this.cancelledReservations});

  factory ReplacementExtension.fromJson(Map<String, dynamic> json) => _$ReplacementExtensionFromJson(json);

  Map<String, dynamic> toJson() => _$ReplacementExtensionToJson(this);
}
