// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'repair_part.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

RepairPart _$RepairPartFromJson(Map<String, dynamic> json) => RepairPart(
  id: (json['id'] as num?)?.toInt(),
  partId: (json['partId'] as num?)?.toInt(),
  partName: json['partName'] as String?,
  partNumber: json['partNumber'] as String?,
  quantity: (json['quantity'] as num?)?.toInt(),
  unitPrice: (json['unitPrice'] as num?)?.toDouble(),
  totalPrice: (json['totalPrice'] as num?)?.toDouble(),
);

Map<String, dynamic> _$RepairPartToJson(RepairPart instance) =>
    <String, dynamic>{
      'id': instance.id,
      'partId': instance.partId,
      'partName': instance.partName,
      'partNumber': instance.partNumber,
      'quantity': instance.quantity,
      'unitPrice': instance.unitPrice,
      'totalPrice': instance.totalPrice,
    };
