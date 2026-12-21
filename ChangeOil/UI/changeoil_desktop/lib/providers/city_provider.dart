import '../models/city.dart';
import 'base_provider.dart';

class CityProvider extends BaseProvider<City> {
  CityProvider() : super('Cities');

  @override
  City fromJson(dynamic data) {
    return City.fromJson(data);
  }
}
