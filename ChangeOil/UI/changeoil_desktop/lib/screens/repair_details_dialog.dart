import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../models/part.dart';
import '../models/repair.dart';
import '../models/reservation_conflict.dart';
import '../models/replacement_vehicle.dart';
import '../providers/part_provider.dart';
import '../providers/repair_provider.dart';
import '../providers/replacement_vehicle_provider.dart';
import '../theme/app_theme.dart';
import '../utils/api_client_exception.dart';
import '../utils/formatters.dart';
import '../utils/messages.dart';
import '../utils/server_field_errors.dart';
import '../widgets/confirm_dialog.dart';
import '../widgets/form_dialog.dart';
import 'repairs_screen.dart';

/// Shows a repair with its used parts and replacement vehicle; returns true when something was changed,
/// so the list of repairs is loaded again.
Future<bool> showRepairDetailsDialog(BuildContext context, Repair repair) async {
  final changed = await showDialog<bool>(
    context: context,
    barrierDismissible: false,
    builder: (_) => RepairDetailsDialog(repair: repair),
  );
  return changed ?? false;
}

class RepairDetailsDialog extends StatefulWidget {
  const RepairDetailsDialog({super.key, required this.repair});

  final Repair repair;

  @override
  State<RepairDetailsDialog> createState() => _RepairDetailsDialogState();
}

class _RepairDetailsDialogState extends State<RepairDetailsDialog> {
  static const double _contentWidth = 780;

  final _quantity = TextEditingController(text: '1');
  late final RepairProvider _provider;
  late Repair _repair;
  List<Part>? _parts;
  Part? _part;
  String? _partError;
  bool _isBusy = false;
  bool _changed = false;

  // A new key empties the part dropdown after a part was added.
  int _partFieldVersion = 0;

  bool get _isOpen => _repair.status != Repair.finished;

  @override
  void initState() {
    super.initState();
    _provider = context.read<RepairProvider>();
    _repair = widget.repair;
    if (_isOpen) _loadParts();
  }

  @override
  void dispose() {
    _quantity.dispose();
    super.dispose();
  }

  Future<void> _loadParts() async {
    try {
      final result = await context.read<PartProvider>().get(filter: {'pageSize': 1000});
      if (mounted) setState(() => _parts = result.items ?? []);
    } on ApiClientException catch (e) {
      if (mounted) {
        setState(() => _parts = []);
        showErrorMessage(context, e.message);
      }
    }
  }

  /// Runs a change of the repair and shows the repair as the API returns it.
  Future<bool> _run(Future<Repair> Function() change, String Function(Repair) message) async {
    setState(() => _isBusy = true);
    try {
      final repair = await change();
      if (!mounted) return true;
      setState(() {
        _repair = repair;
        _changed = true;
      });
      showSuccessMessage(context, message(repair));
      return true;
    } on ApiClientException catch (e) {
      if (mounted) showErrorMessage(context, e.message);
      return false;
    } finally {
      if (mounted) setState(() => _isBusy = false);
    }
  }

  Future<void> _addPart(AppLocalizations l10n) async {
    final quantity = int.tryParse(_quantity.text.trim());
    final error = _part == null
        ? l10n.selectPart
        : quantity == null || quantity < 1 || quantity > 1000
            ? l10n.validationQuantity
            : null;
    setState(() => _partError = error);
    if (error != null) return;

    final part = _part!;
    final added = await _run(
      () => _provider.addPart(_repair.id!, part.id!, quantity!),
      (r) => l10n.partAddedToRepair(part.name ?? '', '${r.id}'),
    );
    if (added && mounted) {
      setState(() {
        _part = null;
        _partFieldVersion++;
        _quantity.text = '1';
      });
    }
  }

  Future<void> _assignReplacementVehicle() async {
    final repair = await showDialog<Repair>(
      context: context,
      barrierDismissible: false,
      builder: (_) => ReplacementVehicleReservationDialog(repair: _repair),
    );
    if (repair == null || !mounted) return;

    setState(() {
      _repair = repair;
      _changed = true;
    });
    showSuccessMessage(
      context,
      AppLocalizations.of(context).replacementVehicleAssigned(
        repair.replacementVehicleName ?? '',
        Formatters.date.format(repair.replacementDateTo!),
      ),
    );
  }

  Future<void> _cancelReservation(AppLocalizations l10n) async {
    final vehicle = _repair.replacementVehicleName ?? '';
    final confirmed = await showConfirmDialog(
      context,
      title: l10n.cancelReservation,
      message: l10n.cancelReservationConfirm(vehicle),
      confirmLabel: l10n.cancelReservation,
      cancelLabel: l10n.back,
      isDestructive: true,
    );
    if (!confirmed) return;

    await _run(() => _provider.cancelReplacementVehicle(_repair.id!), (_) => l10n.reservationCancelled(vehicle));
  }

  Future<void> _markReturned(AppLocalizations l10n) async {
    final vehicle = _repair.replacementVehicleName ?? '';
    final confirmed = await showConfirmDialog(
      context,
      title: l10n.markReturned,
      message: l10n.markReturnedConfirm(vehicle),
      confirmLabel: l10n.markReturned,
      cancelLabel: l10n.back,
    );
    if (!confirmed) return;

    await _run(() => _provider.returnReplacementVehicle(_repair.id!), (_) => l10n.vehicleReturned(vehicle));
  }

  /// A later return date; when the vehicle is promised to other clients in that time, their reservations give way
  /// after a confirmation.
  Future<void> _extend(AppLocalizations l10n) async {
    final from = _repair.replacementDateFrom!;
    final currentEnd = _repair.replacementDateTo!;
    final dateTo = await showDatePicker(
      context: context,
      helpText: l10n.extendReservationHelp,
      firstDate: currentEnd.add(const Duration(days: 1)),
      initialDate: currentEnd.add(const Duration(days: 1)),
      lastDate: from.add(const Duration(days: 59)),
    );
    if (dateTo == null || !mounted) return;

    setState(() => _isBusy = true);
    try {
      final conflicts = await _provider.extensionConflicts(_repair.id!, dateTo);
      if (!mounted) return;
      if (conflicts.isNotEmpty) {
        final confirmed = await showConfirmDialog(
          context,
          title: l10n.extendConflictTitle,
          message: '${l10n.extendConflictMessage}\n\n${conflicts.map(_conflictLine).join('\n')}',
          confirmLabel: l10n.extendAndCancel,
          cancelLabel: l10n.back,
          isDestructive: true,
        );
        if (!confirmed || !mounted) return;
      }

      final extension = await _provider.extendReplacementVehicle(_repair.id!, dateTo);
      if (!mounted) return;
      final repair = extension.repair!;
      setState(() {
        _repair = repair;
        _changed = true;
      });
      showSuccessMessage(
        context,
        l10n.reservationExtended(repair.replacementVehicleName ?? '', Formatters.date.format(repair.replacementDateTo!)),
      );

      final cancelled = extension.cancelledReservations ?? [];
      if (cancelled.isNotEmpty) {
        await showDialog<void>(
          context: context,
          builder: (dialogContext) => AlertDialog(
            title: Text(l10n.cancelledReservationsTitle),
            content: Text('${l10n.cancelledReservationsMessage}\n\n${cancelled.map(_conflictLine).join('\n')}'),
            actions: [FilledButton(onPressed: () => Navigator.pop(dialogContext), child: Text(l10n.close))],
          ),
        );
      }
    } on ApiClientException catch (e) {
      if (mounted) showErrorMessage(context, e.message);
    } finally {
      if (mounted) setState(() => _isBusy = false);
    }
  }

  /// E.g. "#18 · Amra Softić · 04.01.2027. – 06.01.2027.".
  static String _conflictLine(ReservationConflict c) {
    return '#${c.repairId} · ${c.clientName} · ${Formatters.date.format(c.dateFrom!)} – ${Formatters.date.format(c.dateTo!)}';
  }

  Widget _section(String title) {
    return Padding(
      padding: const EdgeInsets.only(top: 24, bottom: 8),
      child: Text(title, style: const TextStyle(fontWeight: FontWeight.w700, fontSize: 16, color: AppColors.textPrimary)),
    );
  }

  Widget _info(String label, String value) {
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 3),
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          SizedBox(width: 160, child: Text(label, style: const TextStyle(color: AppColors.textSecondary))),
          Expanded(child: Text(value)),
        ],
      ),
    );
  }

  Widget _amountRow(String label, double amount, {bool bold = false}) {
    final style = TextStyle(fontWeight: bold ? FontWeight.w700 : FontWeight.normal);
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 2),
      child: Row(
        children: [
          const Spacer(),
          SizedBox(width: 140, child: Text(label, style: style)),
          SizedBox(width: 130, child: Text(Formatters.money(amount), textAlign: TextAlign.right, style: style)),
        ],
      ),
    );
  }

  Widget _partsTable(AppLocalizations l10n) {
    final used = _repair.parts ?? [];
    if (used.isEmpty) {
      return Text(l10n.noUsedParts, style: const TextStyle(color: AppColors.textSecondary));
    }

    // Narrower spacing than the main tables, so the parts fit the dialog; a very narrow window scrolls sideways.
    final table = DataTable(
      headingRowHeight: 40,
      columnSpacing: 20,
      horizontalMargin: 12,
      columns: [
        DataColumn(label: Text(l10n.part)),
        DataColumn(label: Text(l10n.partNumber)),
        DataColumn(label: Text(l10n.quantity), numeric: true),
        DataColumn(label: Text(l10n.unitPrice), numeric: true),
        DataColumn(label: Text(l10n.totalPrice), numeric: true),
        if (_isOpen) const DataColumn(label: SizedBox()),
      ],
      rows: used
          .map(
            (p) => DataRow(cells: [
              DataCell(Text(p.partName ?? '')),
              DataCell(Text(p.partNumber ?? '')),
              DataCell(Text('${p.quantity}')),
              DataCell(Text(Formatters.money(p.unitPrice ?? 0))),
              DataCell(Text(Formatters.money(p.totalPrice ?? 0))),
              if (_isOpen)
                DataCell(
                  IconButton(
                    tooltip: l10n.removePart,
                    icon: const Icon(Icons.remove_circle_outline, color: AppColors.danger),
                    onPressed: _isBusy
                        ? null
                        : () => _run(
                              () => _provider.removePart(_repair.id!, p.id!),
                              (r) => l10n.partRemovedFromRepair(p.partName ?? '', '${r.id}'),
                            ),
                  ),
                ),
            ]),
          )
          .toList(),
    );

    return SingleChildScrollView(
      scrollDirection: Axis.horizontal,
      child: ConstrainedBox(constraints: const BoxConstraints(minWidth: _contentWidth), child: table),
    );
  }

  Widget _addPartRow(AppLocalizations l10n) {
    final parts = _parts;
    if (parts == null) return const LinearProgressIndicator();

    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Row(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Expanded(
              child: DropdownButtonFormField<Part>(
                key: ValueKey(_partFieldVersion),
                initialValue: _part,
                isExpanded: true,
                decoration: InputDecoration(labelText: l10n.part, isDense: true),
                items: parts
                    .map((p) => DropdownMenuItem<Part>(value: p, child: Text('${p.name} · ${Formatters.money(p.price ?? 0)}')))
                    .toList(),
                onChanged: (value) => setState(() {
                  _part = value;
                  _partError = null;
                }),
              ),
            ),
            const SizedBox(width: 12),
            SizedBox(
              width: 110,
              child: TextField(
                controller: _quantity,
                keyboardType: TextInputType.number,
                decoration: InputDecoration(labelText: l10n.quantity, isDense: true),
              ),
            ),
            const SizedBox(width: 12),
            FilledButton.icon(
              onPressed: _isBusy ? null : () => _addPart(l10n),
              icon: const Icon(Icons.add),
              label: Text(l10n.addPart),
            ),
          ],
        ),
        if (_partError != null)
          Padding(
            padding: const EdgeInsets.only(top: 6, left: 12),
            child: Text(_partError!, style: TextStyle(color: Theme.of(context).colorScheme.error, fontSize: 12)),
          ),
      ],
    );
  }

  Widget _replacementSection(AppLocalizations l10n) {
    if (_repair.replacementVehicleId != null) {
      final returnedOn = _repair.replacementReturnedOn;
      final hasStarted = !_repair.replacementDateFrom!.isAfter(DateUtils.dateOnly(DateTime.now()));
      return Row(
        children: [
          const Icon(Icons.car_rental, color: AppColors.primary),
          const SizedBox(width: 12),
          Expanded(
            child: Text(
              '${_repair.replacementVehicleName} · ${_repair.replacementVehicleLicensePlate} · '
              '${Formatters.date.format(_repair.replacementDateFrom!)} – ${Formatters.date.format(_repair.replacementDateTo!)}'
              '${returnedOn == null ? '' : ' · ${l10n.returnedOn(Formatters.date.format(returnedOn))}'}',
            ),
          ),
          // Before pick-up the reservation can be cancelled; once the client has the vehicle it is extended or returned.
          if (returnedOn == null && !hasStarted)
            TextButton.icon(
              onPressed: _isBusy ? null : () => _cancelReservation(l10n),
              icon: const Icon(Icons.close, color: AppColors.danger),
              label: Text(l10n.cancelReservation, style: const TextStyle(color: AppColors.danger)),
            ),
          if (returnedOn == null && hasStarted) ...[
            if (_isOpen)
              TextButton.icon(
                onPressed: _isBusy ? null : () => _extend(l10n),
                icon: const Icon(Icons.update),
                label: Text(l10n.extendReservation),
              ),
            OutlinedButton.icon(
              onPressed: _isBusy ? null : () => _markReturned(l10n),
              icon: const Icon(Icons.assignment_return_outlined, color: AppColors.success),
              label: Text(l10n.markReturned),
            ),
          ],
        ],
      );
    }

    return Row(
      children: [
        Expanded(child: Text(l10n.noReplacementVehicle, style: const TextStyle(color: AppColors.textSecondary))),
        if (_isOpen)
          OutlinedButton.icon(
            onPressed: _isBusy ? null : _assignReplacementVehicle,
            icon: const Icon(Icons.car_rental),
            label: Text(l10n.assignReplacementVehicle),
          ),
      ],
    );
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);
    final repair = _repair;
    final status = switch (repair.status) {
      Repair.inProgress => l10n.tabInProgress,
      Repair.waitingForParts => l10n.tabWaitingForParts,
      _ => l10n.tabFinished,
    };

    return AlertDialog(
      title: Text(l10n.repairDetailsTitle('${repair.id}')),
      scrollable: true,
      content: SizedBox(
        width: _contentWidth,
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            _info(l10n.vehicle, '${repair.vehicleName} (${repair.licensePlate})'),
            _info(l10n.client, [repair.clientName, repair.clientPhone].whereType<String>().join(' · ')),
            _info(l10n.service, repair.serviceName ?? ''),
            _info(l10n.problemDescription, repair.problemDescription ?? ''),
            _info(l10n.estimate, estimateText(l10n, repair)),
            _info(l10n.status, status),
            _info(l10n.started, Formatters.dateTime.format(repair.startedAt!)),
            if (repair.finishedAt != null) _info(l10n.finishedOn, Formatters.dateTime.format(repair.finishedAt!)),
            _section(l10n.usedParts),
            _partsTable(l10n),
            if (_isOpen) ...[const SizedBox(height: 12), _addPartRow(l10n)],
            const SizedBox(height: 12),
            _amountRow(l10n.partsPrice, repair.partsPrice ?? 0),
            if (!_isOpen) ...[
              _amountRow(l10n.labour, repair.labourPrice ?? 0),
              _amountRow(l10n.totalPrice, repair.totalPrice ?? 0, bold: true),
            ],
            _section(l10n.replacementVehicle),
            _replacementSection(l10n),
          ],
        ),
      ),
      actions: [
        FilledButton(
          onPressed: () => Navigator.pop(context, _changed),
          child: Text(l10n.close),
        ),
      ],
    );
  }
}

/// Reserves a vehicle of the workshop's fleet for the time of the repair.
class ReplacementVehicleReservationDialog extends StatefulWidget {
  const ReplacementVehicleReservationDialog({super.key, required this.repair});

  final Repair repair;

  @override
  State<ReplacementVehicleReservationDialog> createState() => _ReplacementVehicleReservationDialogState();
}

class _ReplacementVehicleReservationDialogState extends State<ReplacementVehicleReservationDialog> {
  final _formKey = GlobalKey<FormState>();
  final _periodKey = GlobalKey<FormFieldState<DateTimeRange>>();
  final _serverErrors = ServerFieldErrors();
  List<ReplacementVehicle>? _fleet;
  ReplacementVehicle? _vehicle;
  late DateTimeRange _period;
  String? _generalError;

  @override
  void initState() {
    super.initState();
    // The suggested period covers the longest estimate of the repair, starting today.
    final today = DateUtils.dateOnly(DateTime.now());
    _period = DateTimeRange(start: today, end: today.add(Duration(days: widget.repair.estimatedDaysMax ?? 1)));
    _loadFleet();
  }

  Future<void> _loadFleet() async {
    try {
      final result = await context.read<ReplacementVehicleProvider>().get(filter: {'pageSize': 100});
      if (mounted) setState(() => _fleet = result.items ?? []);
    } on ApiClientException catch (e) {
      if (mounted) {
        setState(() {
          _fleet = [];
          _generalError = e.message;
        });
      }
    }
  }

  Future<void> _pickPeriod() async {
    final today = DateUtils.dateOnly(DateTime.now());
    final picked = await showDateRangePicker(
      context: context,
      firstDate: today,
      lastDate: today.add(const Duration(days: 365)),
      initialDateRange: _period,
    );
    if (picked == null) return;
    setState(() => _period = picked);
    _clearAvailabilityErrors();
  }

  /// "Already reserved in the selected period" belongs to the vehicle and the period together,
  /// so it disappears when either of them changes and the form can be saved again.
  void _clearAvailabilityErrors() {
    _serverErrors.clear('replacementVehicleId');
    _serverErrors.clear('dateFrom');
    _serverErrors.clear('dateTo');
    setState(() => _generalError = null);
    _periodKey.currentState?.validate();
  }

  String _vehicleLabel(AppLocalizations l10n, ReplacementVehicle v) {
    final availability = v.isAvailable == true ? l10n.freeNow : l10n.freeFrom(Formatters.date.format(v.availableFrom!));
    return '${v.name} · ${v.licensePlate} · $availability';
  }

  Future<Repair?> _save() async {
    setState(() => _generalError = null);
    try {
      return await context.read<RepairProvider>().reserveReplacementVehicle(widget.repair.id!, _vehicle!.id!, _period.start, _period.end);
    } on ApiClientException catch (e) {
      final message = _serverErrors.apply(e, _formKey.currentState!);
      setState(() => _generalError = message);
      return null;
    }
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);
    final fleet = _fleet;

    return FormDialog<Repair>(
      title: l10n.assignReplacementVehicle,
      formKey: _formKey,
      generalError: _generalError,
      onSave: _save,
      width: 520,
      children: fleet == null
          ? [const Center(child: CircularProgressIndicator())]
          : fleet.isEmpty
              ? [Text(l10n.noReplacementVehicles)]
              : [
                  DropdownButtonFormField<ReplacementVehicle>(
                    isExpanded: true,
                    decoration: InputDecoration(labelText: l10n.replacementVehicle),
                    items: fleet
                        .map((v) => DropdownMenuItem<ReplacementVehicle>(value: v, child: Text(_vehicleLabel(l10n, v))))
                        .toList(),
                    onChanged: (value) {
                      _vehicle = value;
                      _clearAvailabilityErrors();
                    },
                    validator: (value) => value == null ? l10n.selectReplacementVehicle : _serverErrors.of('replacementVehicleId'),
                  ),
                  const SizedBox(height: 16),
                  FormField<DateTimeRange>(
                    key: _periodKey,
                    validator: (_) => _serverErrors.of('dateFrom') ?? _serverErrors.of('dateTo'),
                    builder: (field) => Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Text(l10n.period, style: const TextStyle(color: AppColors.textSecondary)),
                        const SizedBox(height: 6),
                        OutlinedButton.icon(
                          onPressed: _pickPeriod,
                          icon: const Icon(Icons.date_range_outlined),
                          label: Text('${Formatters.date.format(_period.start)} – ${Formatters.date.format(_period.end)}'),
                        ),
                        if (field.errorText != null)
                          Padding(
                            padding: const EdgeInsets.only(top: 6, left: 12),
                            child: Text(field.errorText!, style: TextStyle(color: Theme.of(context).colorScheme.error, fontSize: 12)),
                          ),
                      ],
                    ),
                  ),
                ],
    );
  }
}
