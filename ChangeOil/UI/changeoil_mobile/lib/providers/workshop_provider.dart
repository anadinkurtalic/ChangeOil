import '../models/workshop.dart';
import 'base_provider.dart';

class WorkshopProvider extends BaseProvider<Workshop> {
  WorkshopProvider() : super('Workshops');

  @override
  Workshop fromJson(dynamic data) {
    return Workshop.fromJson(data);
  }
}
