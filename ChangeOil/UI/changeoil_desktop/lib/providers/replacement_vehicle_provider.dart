import '../models/replacement_vehicle.dart';
import 'base_provider.dart';

class ReplacementVehicleProvider extends BaseProvider<ReplacementVehicle> {
  ReplacementVehicleProvider() : super('ReplacementVehicles');

  @override
  ReplacementVehicle fromJson(dynamic data) {
    return ReplacementVehicle.fromJson(data);
  }
}
