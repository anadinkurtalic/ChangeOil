import '../models/activity.dart';
import 'base_provider.dart';

class ActivityProvider extends BaseProvider<Activity> {
  ActivityProvider() : super('Activities');

  @override
  Activity fromJson(dynamic data) {
    return Activity.fromJson(data);
  }
}
