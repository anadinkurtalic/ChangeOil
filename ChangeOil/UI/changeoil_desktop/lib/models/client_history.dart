import 'package:json_annotation/json_annotation.dart';

import 'client.dart';

part 'client_history.g.dart';

/// A client's vehicles with the repairs done in the workshop.
@JsonSerializable()
class ClientHistory {
  final Client? client;
  final List<ClientVehicleHistory>? vehicles;

  ClientHistory({this.client, this.vehicles});

  factory ClientHistory.fromJson(Map<String, dynamic> json) => _$ClientHistoryFromJson(json);

  Map<String, dynamic> toJson() => _$ClientHistoryToJson(this);
}

@JsonSerializable()
class ClientVehicleHistory {
  final int? vehicleId;
  final String? vehicleName;
  final String? licensePlate;
  final int? year;
  final String? fuelTypeName;
  final List<ClientRepairHistory>? repairs;

  ClientVehicleHistory({this.vehicleId, this.vehicleName, this.licensePlate, this.year, this.fuelTypeName, this.repairs});

  factory ClientVehicleHistory.fromJson(Map<String, dynamic> json) => _$ClientVehicleHistoryFromJson(json);

  Map<String, dynamic> toJson() => _$ClientVehicleHistoryToJson(this);
}

@JsonSerializable()
class ClientRepairHistory {
  final int? repairId;
  final DateTime? startedAt;
  final DateTime? finishedAt;
  final String? serviceName;
  final String? problemDescription;
  final String? status;
  final double? totalPrice;
  final List<String>? parts;

  ClientRepairHistory({
    this.repairId,
    this.startedAt,
    this.finishedAt,
    this.serviceName,
    this.problemDescription,
    this.status,
    this.totalPrice,
    this.parts,
  });

  factory ClientRepairHistory.fromJson(Map<String, dynamic> json) => _$ClientRepairHistoryFromJson(json);

  Map<String, dynamic> toJson() => _$ClientRepairHistoryToJson(this);
}
