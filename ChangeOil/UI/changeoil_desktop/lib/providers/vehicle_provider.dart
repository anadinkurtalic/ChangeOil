import '../models/vehicle.dart';
import 'base_provider.dart';

class VehicleProvider extends BaseProvider<Vehicle> {
  VehicleProvider() : super('Vehicles');

  @override
  Vehicle fromJson(dynamic data) {
    return Vehicle.fromJson(data);
  }
}
