import '../models/part.dart';
import 'base_provider.dart';

class PartProvider extends BaseProvider<Part> {
  PartProvider() : super('Parts');

  @override
  Part fromJson(dynamic data) {
    return Part.fromJson(data);
  }
}
