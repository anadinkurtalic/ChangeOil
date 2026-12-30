import '../models/repair.dart';
import 'base_provider.dart';

class RepairProvider extends BaseProvider<Repair> {
  RepairProvider() : super('Repairs');

  @override
  Repair fromJson(dynamic data) {
    return Repair.fromJson(data);
  }

  Future<Repair> waitForParts(int id) => putAction(id, 'WaitForParts');

  Future<Repair> resume(int id) => putAction(id, 'Resume');

  Future<Repair> finish(int id, double labourPrice) => putAction(id, 'Finish', {'labourPrice': labourPrice});
}
