import 'package:json_annotation/json_annotation.dart';

part 'activity.g.dart';

/// An event in the workshop (booking, cancellation, finished repair, payment, review), already described in the
/// selected language by the API.
@JsonSerializable()
class Activity {
  /// Values of [type], as the API sends them.
  static const String appointmentBooked = 'AppointmentBooked';
  static const String appointmentCancelled = 'AppointmentCancelled';
  static const String repairFinished = 'RepairFinished';
  static const String paymentReceived = 'PaymentReceived';
  static const String replacementReservationCancelled = 'ReplacementReservationCancelled';

  final int? id;
  final String? type;
  final String? description;
  final DateTime? createdAt;

  Activity({this.id, this.type, this.description, this.createdAt});

  factory Activity.fromJson(Map<String, dynamic> json) => _$ActivityFromJson(json);

  Map<String, dynamic> toJson() => _$ActivityToJson(this);
}
