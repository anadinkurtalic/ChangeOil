import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../layouts/master_screen.dart';
import '../models/client.dart';
import '../models/client_history.dart';
import '../models/repair.dart';
import '../models/search_result.dart';
import '../providers/client_provider.dart';
import '../theme/app_theme.dart';
import '../utils/api_client_exception.dart';
import '../utils/formatters.dart';
import '../widgets/paged_list_view.dart';
import '../widgets/search_field.dart';
import '../widgets/status_chip.dart';

/// Clients of the workshop: contact data and, instead of paper, the complete repair history of each vehicle.
class ClientsScreen extends StatefulWidget {
  const ClientsScreen({super.key});

  @override
  State<ClientsScreen> createState() => _ClientsScreenState();
}

class _ClientsScreenState extends State<ClientsScreen> {
  final _listKey = GlobalKey<PagedListViewState<Client>>();
  final _textController = TextEditingController();
  late final ClientProvider _provider;

  @override
  void initState() {
    super.initState();
    _provider = context.read<ClientProvider>();
  }

  @override
  void dispose() {
    _textController.dispose();
    super.dispose();
  }

  Future<SearchResult<Client>> _fetch(Map<String, dynamic> paging) {
    final text = _textController.text.trim();
    return _provider.get(filter: {...paging, if (text.isNotEmpty) 'text': text});
  }

  void _search() => _listKey.currentState?.reload(resetPage: true);

  Future<bool> _showHistory(Client client) async {
    await showDialog<void>(context: context, builder: (_) => ClientHistoryDialog(client: client));
    return false;
  }

  static String _date(DateTime? date) => date == null ? '' : Formatters.date.format(date);

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);

    return MasterScreen(
      title: l10n.clientListTitle,
      child: PagedListView<Client>(
        key: _listKey,
        fetch: _fetch,
        columns: [
          ListColumn(l10n.client, (c) => Text(c.fullName, style: const TextStyle(fontWeight: FontWeight.w600))),
          ListColumn(
            l10n.contact,
            (c) => Column(
              mainAxisAlignment: MainAxisAlignment.center,
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(c.phoneNumber ?? ''),
                Text(c.email ?? '', style: const TextStyle(color: AppColors.textSecondary, fontSize: 12)),
              ],
            ),
          ),
          ListColumn(l10n.vehicles, (c) => Text('${c.vehicleCount ?? 0}')),
          ListColumn(l10n.repairs, (c) => Text('${c.repairCount ?? 0}')),
          ListColumn(l10n.firstVisit, (c) => Text(_date(c.firstVisitAt))),
          ListColumn(l10n.lastVisit, (c) => Text(_date(c.lastVisitAt))),
          ListColumn(l10n.totalPaid, (c) => Text(Formatters.money(c.totalPaid ?? 0))),
        ],
        filters: Wrap(
          spacing: 16,
          runSpacing: 12,
          children: [SearchField(controller: _textController, label: l10n.searchClients, onSearch: _search)],
        ),
        rowActions: (c) => [
          RowAction(icon: Icons.history, tooltip: l10n.repairHistory, onPressed: () => _showHistory(c)),
        ],
      ),
    );
  }
}

/// Contact data of a client and, for every vehicle, what was done in the workshop and which parts were built in.
class ClientHistoryDialog extends StatefulWidget {
  const ClientHistoryDialog({super.key, required this.client});

  final Client client;

  @override
  State<ClientHistoryDialog> createState() => _ClientHistoryDialogState();
}

class _ClientHistoryDialogState extends State<ClientHistoryDialog> {
  ClientHistory? _history;
  String? _error;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    try {
      final history = await context.read<ClientProvider>().history(widget.client.id!);
      if (mounted) setState(() => _history = history);
    } on ApiClientException catch (e) {
      if (mounted) setState(() => _error = e.message);
    }
  }

  static Widget _statusChip(AppLocalizations l10n, String? status) {
    switch (status) {
      case Repair.inProgress:
        return StatusChip(label: l10n.tabInProgress, color: AppColors.primary);
      case Repair.waitingForParts:
        return StatusChip(label: l10n.tabWaitingForParts, color: AppColors.warning);
      default:
        return StatusChip.success(label: l10n.tabFinished);
    }
  }

  Widget _repairTile(AppLocalizations l10n, ClientRepairHistory repair) {
    final parts = repair.parts ?? [];
    return Container(
      margin: const EdgeInsets.only(bottom: 8),
      padding: const EdgeInsets.all(12),
      decoration: BoxDecoration(border: Border.all(color: AppColors.border), borderRadius: BorderRadius.circular(8)),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            children: [
              Text('#${repair.repairId}', style: const TextStyle(fontWeight: FontWeight.w700)),
              const SizedBox(width: 12),
              Text(Formatters.date.format(repair.startedAt!)),
              const SizedBox(width: 12),
              Expanded(child: Text(repair.serviceName ?? '', style: const TextStyle(fontWeight: FontWeight.w600))),
              _statusChip(l10n, repair.status),
              const SizedBox(width: 12),
              Text(Formatters.money(repair.totalPrice ?? 0)),
            ],
          ),
          const SizedBox(height: 6),
          Text(repair.problemDescription ?? ''),
          if (parts.isNotEmpty) ...[
            const SizedBox(height: 4),
            Text(l10n.partsUsed(parts.join(', ')), style: const TextStyle(color: AppColors.textSecondary)),
          ],
        ],
      ),
    );
  }

  Widget _vehicleSection(AppLocalizations l10n, ClientVehicleHistory vehicle) {
    final repairs = vehicle.repairs ?? [];
    return Padding(
      padding: const EdgeInsets.only(top: 20),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            children: [
              const Icon(Icons.directions_car_outlined, color: AppColors.primary),
              const SizedBox(width: 8),
              Text(
                '${vehicle.vehicleName} · ${vehicle.licensePlate}',
                style: const TextStyle(fontWeight: FontWeight.w700, fontSize: 16),
              ),
              const SizedBox(width: 8),
              Text('${vehicle.year} · ${vehicle.fuelTypeName}', style: const TextStyle(color: AppColors.textSecondary)),
            ],
          ),
          const SizedBox(height: 8),
          if (repairs.isEmpty)
            Text(l10n.noRepairsForVehicle, style: const TextStyle(color: AppColors.textSecondary))
          else
            ...repairs.map((r) => _repairTile(l10n, r)),
        ],
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);
    final history = _history;
    final client = widget.client;

    return AlertDialog(
      title: Text(l10n.clientHistoryTitle(client.fullName)),
      scrollable: true,
      content: SizedBox(
        width: 760,
        child: _error != null
            ? Text(_error!, style: TextStyle(color: Theme.of(context).colorScheme.error))
            : history == null
                ? const Center(child: CircularProgressIndicator())
                : Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text(
                        [client.phoneNumber, client.email].whereType<String>().join(' · '),
                        style: const TextStyle(color: AppColors.textSecondary),
                      ),
                      if ((history.vehicles ?? []).isEmpty)
                        Padding(padding: const EdgeInsets.only(top: 16), child: Text(l10n.noVehicles))
                      else
                        ...history.vehicles!.map((v) => _vehicleSection(l10n, v)),
                    ],
                  ),
      ),
      actions: [
        FilledButton(onPressed: () => Navigator.pop(context), child: Text(l10n.close)),
      ],
    );
  }
}
