import '../models/vehicle_brand.dart';
import 'base_provider.dart';

class VehicleBrandProvider extends BaseProvider<VehicleBrand> {
  VehicleBrandProvider() : super('VehicleBrands');

  @override
  VehicleBrand fromJson(dynamic data) {
    return VehicleBrand.fromJson(data);
  }
}
