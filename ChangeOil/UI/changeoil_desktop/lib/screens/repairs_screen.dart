import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../layouts/master_screen.dart';
import '../models/appointment.dart';
import '../models/repair.dart';
import '../models/search_result.dart';
import '../providers/appointment_provider.dart';
import '../providers/payment_provider.dart';
import '../providers/repair_provider.dart';
import '../theme/app_theme.dart';
import '../utils/api_client_exception.dart';
import '../utils/formatters.dart';
import '../utils/messages.dart';
import '../utils/server_field_errors.dart';
import '../utils/validators.dart';
import '../widgets/confirm_dialog.dart';
import '../widgets/form_dialog.dart';
import '../widgets/paged_list_view.dart';
import '../widgets/search_field.dart';
import '../widgets/status_chip.dart';
import 'repair_details_dialog.dart';
import 'reports_screen.dart';

/// The estimate of a repair, e.g. "3–4 dana", or "1 dan" when both estimates are the same.
String estimateText(AppLocalizations l10n, Repair repair) {
  final min = repair.estimatedDaysMin ?? 0;
  final max = repair.estimatedDaysMax ?? 0;
  return min == max ? l10n.estimateDays(min) : l10n.estimateRange('$min', '$max');
}

/// Opens a repair from an approved appointment (when the vehicle arrives). Returns the opened repair.
/// Used by the repairs screen and by the appointments screen.
Future<Repair?> showOpenRepairDialog(BuildContext context, {Appointment? appointment}) async {
  final repair = await showDialog<Repair>(
    context: context,
    barrierDismissible: false,
    builder: (_) => RepairFormDialog(appointment: appointment),
  );
  if (repair != null && context.mounted) {
    showSuccessMessage(context, AppLocalizations.of(context).repairOpened('${repair.id}', repair.vehicleName ?? ''));
  }
  return repair;
}

/// Everything that happens in the workshop, in three tabs: in progress, waiting for parts and finished.
class RepairsScreen extends StatefulWidget {
  const RepairsScreen({super.key});

  @override
  State<RepairsScreen> createState() => _RepairsScreenState();
}

class _RepairsScreenState extends State<RepairsScreen> with SingleTickerProviderStateMixin {
  static const _tabs = [Repair.inProgress, Repair.waitingForParts, Repair.finished];

  final _listKey = GlobalKey<PagedListViewState<Repair>>();
  final _textController = TextEditingController();
  late final TabController _tabController;
  late final RepairProvider _provider;

  String get _status => _tabs[_tabController.index];

  @override
  void initState() {
    super.initState();
    _provider = context.read<RepairProvider>();
    _tabController = TabController(length: _tabs.length, vsync: this);
    _tabController.addListener(() {
      if (_tabController.indexIsChanging) return;
      // The old rows are cleared first, then the columns of the new tab are shown.
      _search();
      setState(() {});
    });
  }

  @override
  void dispose() {
    _tabController.dispose();
    _textController.dispose();
    super.dispose();
  }

  Future<SearchResult<Repair>> _fetch(Map<String, dynamic> paging) {
    final text = _textController.text.trim();
    return _provider.get(filter: {...paging, 'status': _status, if (text.isNotEmpty) 'text': text});
  }

  void _search() => _listKey.currentState?.reload(resetPage: true);

  Future<bool> _open() async => await showOpenRepairDialog(context) != null;

  Future<bool> _edit(Repair repair) async {
    final saved = await showDialog<Repair>(
      context: context,
      barrierDismissible: false,
      builder: (_) => RepairFormDialog(repair: repair),
    );
    if (saved == null || !mounted) return false;
    showSuccessMessage(context, AppLocalizations.of(context).repairUpdated('${saved.id}'));
    return true;
  }

  /// Runs a status change and shows its message; returns true when the list must be reloaded.
  Future<bool> _changeStatus(Future<Repair> Function() change, String Function(Repair) message) async {
    try {
      final repair = await change();
      if (mounted) showSuccessMessage(context, message(repair));
      return true;
    } on ApiClientException catch (e) {
      if (mounted) showErrorMessage(context, e.message);
      return false;
    }
  }

  Future<bool> _finish(Repair repair) async {
    final finished = await showDialog<Repair>(
      context: context,
      barrierDismissible: false,
      builder: (_) => FinishRepairDialog(repair: repair),
    );
    if (finished == null || !mounted) return false;
    showSuccessMessage(context, AppLocalizations.of(context).repairFinished('${finished.id}', Formatters.money(finished.totalPrice ?? 0)));
    return true;
  }

  Future<bool> _recordCashPayment(Repair repair) async {
    final l10n = AppLocalizations.of(context);
    final confirmed = await showConfirmDialog(
      context,
      title: l10n.recordCashPayment,
      message: l10n.recordCashPaymentConfirm(Formatters.money(repair.totalPrice ?? 0), '${repair.id}'),
      confirmLabel: l10n.recordCashPayment,
      cancelLabel: l10n.back,
    );
    if (!confirmed || !mounted) return false;

    try {
      await context.read<PaymentProvider>().payInCash(repair.id!);
      if (mounted) showSuccessMessage(context, l10n.cashPaymentRecorded('${repair.id}'));
      return true;
    } on ApiClientException catch (e) {
      if (mounted) showErrorMessage(context, e.message);
      return false;
    }
  }

  List<ListColumn<Repair>> _columns(AppLocalizations l10n) {
    final isFinished = _status == Repair.finished;
    return [
      ListColumn(l10n.repairNumber, (r) => Text('#${r.id}', style: const TextStyle(fontWeight: FontWeight.w600))),
      ListColumn(l10n.client, (r) => _twoLines(r.clientName ?? '', r.clientPhone)),
      ListColumn(l10n.vehicle, (r) => _twoLines(r.vehicleName ?? '', r.licensePlate)),
      ListColumn(
        l10n.replacementVehicle,
        (r) => r.replacementVehicleId == null
            ? const SizedBox()
            : Tooltip(
                message: '${r.replacementVehicleName} · ${r.replacementVehicleLicensePlate}',
                child: const Icon(Icons.car_rental, color: AppColors.primary),
              ),
      ),
      ListColumn(
        l10n.problemDescription,
        (r) => SizedBox(
          width: 240,
          child: Text(r.problemDescription ?? '', maxLines: 2, overflow: TextOverflow.ellipsis),
        ),
      ),
      if (!isFinished) ...[
        ListColumn(l10n.estimate, (r) => Text(estimateText(l10n, r))),
        ListColumn(l10n.started, (r) => Text(_formatTime(r.startedAt))),
      ] else ...[
        ListColumn(l10n.finishedOn, (r) => Text(_formatTime(r.finishedAt))),
        ListColumn(l10n.totalPrice, (r) => Text(Formatters.money(r.totalPrice ?? 0))),
        ListColumn(l10n.payment, (r) => _paymentChip(l10n, r)),
      ],
    ];
  }

  static String _formatTime(DateTime? time) => time == null ? '' : Formatters.dateTime.format(time);



  static Widget _paymentChip(AppLocalizations l10n, Repair repair) {
    if (repair.isPaid != true) return StatusChip(label: l10n.notPaid, color: AppColors.warning);
    return StatusChip.success(label: repair.paymentMethod == Repair.cash ? l10n.paidCash : l10n.paidPayPal);
  }

  static Widget _twoLines(String main, String? secondary) {
    return Column(
      mainAxisAlignment: MainAxisAlignment.center,
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Text(main),
        if (secondary != null && secondary.isNotEmpty)
          Text(secondary, style: const TextStyle(color: AppColors.textSecondary, fontSize: 12)),
      ],
    );
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);

    return MasterScreen(
      title: l10n.repairListTitle,
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          Padding(
            padding: const EdgeInsets.fromLTRB(24, 16, 24, 0),
            child: Row(
              children: [
                Expanded(
                  child: TabBar(
                    controller: _tabController,
                    isScrollable: true,
                    tabAlignment: TabAlignment.start,
                    tabs: [
                      Tab(text: l10n.tabInProgress),
                      Tab(text: l10n.tabWaitingForParts),
                      Tab(text: l10n.tabFinished),
                    ],
                  ),
                ),
                FilledButton.icon(
                  // Opened like the screens of the side menu, so the navigation history does not grow.
                  onPressed: () => Navigator.pushReplacement(
                    context,
                    PageRouteBuilder(pageBuilder: (_, _, _) => const ReportsScreen(), transitionDuration: Duration.zero),
                  ),
                  icon: const Icon(Icons.bar_chart),
                  label: Text(l10n.businessReports),
                ),
              ],
            ),
          ),
          Expanded(
            child: PagedListView<Repair>(
              key: _listKey,
              fetch: _fetch,
              columns: _columns(l10n),
              filters: Wrap(
                spacing: 16,
                runSpacing: 12,
                children: [SearchField(controller: _textController, label: l10n.searchRepairs, onSearch: _search)],
              ),
              addLabel: l10n.repairOpen,
              onAdd: _open,
              onEdit: _edit,
              canEdit: (r) => r.status != Repair.finished,
              rowActions: (r) => [
                RowAction(
                  icon: Icons.receipt_long_outlined,
                  tooltip: l10n.repairDetails,
                  onPressed: () => showRepairDetailsDialog(context, r),
                ),
                if (r.status == Repair.inProgress) ...[
                  RowAction(
                    icon: Icons.inventory_2_outlined,
                    tooltip: l10n.markWaitingForParts,
                    color: AppColors.warning,
                    onPressed: () => _changeStatus(() => _provider.waitForParts(r.id!), (x) => l10n.repairWaitingForParts('${x.id}')),
                  ),
                  RowAction(
                    icon: Icons.task_alt,
                    tooltip: l10n.finishRepair,
                    color: AppColors.success,
                    onPressed: () => _finish(r),
                  ),
                ],
                if (r.status == Repair.waitingForParts)
                  RowAction(
                    icon: Icons.play_circle_outline,
                    tooltip: l10n.resumeRepair,
                    color: AppColors.primary,
                    onPressed: () => _changeStatus(() => _provider.resume(r.id!), (x) => l10n.repairResumed('${x.id}')),
                  ),
                if (r.status == Repair.finished && r.isPaid != true)
                  RowAction(
                    icon: Icons.payments_outlined,
                    tooltip: l10n.recordCashPayment,
                    color: AppColors.success,
                    onPressed: () => _recordCashPayment(r),
                  ),
              ],
            ),
          ),
        ],
      ),
    );
  }
}

/// Opens a repair (from an approved appointment) or changes the problem description and the estimate of an open one.
class RepairFormDialog extends StatefulWidget {
  const RepairFormDialog({super.key, this.repair, this.appointment});

  /// The repair to change; empty when a new repair is opened.
  final Repair? repair;

  /// The appointment the vehicle came for; when empty, the employee chooses one of the approved appointments.
  final Appointment? appointment;

  @override
  State<RepairFormDialog> createState() => _RepairFormDialogState();
}

class _RepairFormDialogState extends State<RepairFormDialog> {
  final _formKey = GlobalKey<FormState>();
  final _serverErrors = ServerFieldErrors();
  late final TextEditingController _problem;
  late final TextEditingController _daysMin;
  late final TextEditingController _daysMax;

  List<Appointment>? _appointments;
  Appointment? _appointment;
  String? _generalError;

  bool get _isNew => widget.repair == null;

  @override
  void initState() {
    super.initState();
    final repair = widget.repair;
    _problem = TextEditingController(text: repair?.problemDescription ?? '');
    _daysMin = TextEditingController(text: repair?.estimatedDaysMin?.toString() ?? '');
    _daysMax = TextEditingController(text: repair?.estimatedDaysMax?.toString() ?? '');
    _appointment = widget.appointment;

    if (_isNew && _appointment == null) {
      _loadApprovedAppointments();
    }
  }

  @override
  void dispose() {
    _problem.dispose();
    _daysMin.dispose();
    _daysMax.dispose();
    super.dispose();
  }

  /// All approved appointments, oldest first: any of them can be opened, in any order and on any day
  /// (a vehicle can come earlier or later than booked).
  Future<void> _loadApprovedAppointments() async {
    try {
      final result = await context.read<AppointmentProvider>().get(filter: {
        'status': Appointment.approved,
        'pageSize': 100,
      });
      if (mounted) setState(() => _appointments = result.items ?? []);
    } on ApiClientException catch (e) {
      if (mounted) {
        setState(() {
          _appointments = [];
          _generalError = e.message;
        });
      }
    }
  }

  static String _appointmentLabel(Appointment a) {
    return [
      Formatters.dateTime.format(a.startsAt!),
      a.clientName,
      '${a.vehicleName} (${a.licensePlate})',
      a.serviceName,
    ].whereType<String>().join(' · ');
  }

  Future<Repair?> _save() async {
    setState(() => _generalError = null);
    final request = {
      'problemDescription': _problem.text.trim(),
      'estimatedDaysMin': int.parse(_daysMin.text.trim()),
      'estimatedDaysMax': int.parse(_daysMax.text.trim()),
    };
    final provider = context.read<RepairProvider>();

    try {
      return _isNew
          ? await provider.insert({...request, 'appointmentId': _appointment!.id})
          : await provider.update(widget.repair!.id!, request);
    } on ApiClientException catch (e) {
      final message = _serverErrors.apply(e, _formKey.currentState!);
      setState(() => _generalError = message);
      return null;
    }
  }

  String? _validateDays(AppLocalizations l10n, String? value, String errorKey) {
    final days = int.tryParse((value ?? '').trim());
    if (days == null || days < 1 || days > 60) return l10n.validationEstimatedDays;
    return _serverErrors.of(errorKey);
  }

  Widget _appointmentSection(AppLocalizations l10n) {
    if (!_isNew) {
      final repair = widget.repair!;
      return ListTile(
        contentPadding: EdgeInsets.zero,
        leading: const Icon(Icons.directions_car_outlined),
        title: Text('#${repair.id} · ${repair.vehicleName} (${repair.licensePlate})'),
        subtitle: Text([repair.clientName, repair.serviceName].whereType<String>().join(' · ')),
      );
    }

    if (widget.appointment != null) {
      final appointment = widget.appointment!;
      return ListTile(
        contentPadding: EdgeInsets.zero,
        leading: const Icon(Icons.event_available_outlined),
        title: Text(_appointmentLabel(appointment)),
        subtitle: appointment.note == null ? null : Text(appointment.note!),
      );
    }

    final appointments = _appointments!;
    if (appointments.isEmpty) {
      return Text(l10n.noApprovedAppointments, style: const TextStyle(color: AppColors.textSecondary));
    }
    return DropdownButtonFormField<Appointment>(
      isExpanded: true,
      decoration: InputDecoration(labelText: l10n.appointment),
      items: appointments
          .map((a) => DropdownMenuItem<Appointment>(value: a, child: Text(_appointmentLabel(a), overflow: TextOverflow.ellipsis)))
          .toList(),
      onChanged: (value) {
        setState(() => _appointment = value);
        _serverErrors.clear('appointmentId');
      },
      validator: (value) => value == null ? l10n.selectAppointment : _serverErrors.of('appointmentId'),
    );
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);
    const gap = SizedBox(height: 16);

    return FormDialog<Repair>(
      title: _isNew ? l10n.repairOpen : l10n.repairEdit,
      formKey: _formKey,
      generalError: _generalError,
      onSave: _save,
      width: 600,
      children: _isNew && widget.appointment == null && _appointments == null
          ? [const Center(child: CircularProgressIndicator())]
          : [
              _appointmentSection(l10n),
              gap,
              TextFormField(
                controller: _problem,
                maxLines: 3,
                decoration: InputDecoration(labelText: l10n.problemDescription),
                onChanged: (_) => _serverErrors.clear('problemDescription'),
                validator: (v) =>
                    Validators.required(l10n, v, l10n.problemDescription, maxLength: 1000) ?? _serverErrors.of('problemDescription'),
              ),
              gap,
              Row(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Expanded(
                    child: TextFormField(
                      controller: _daysMin,
                      keyboardType: TextInputType.number,
                      decoration: InputDecoration(labelText: l10n.estimatedDaysMin),
                      onChanged: (_) => _serverErrors.clear('estimatedDaysMin'),
                      validator: (v) => _validateDays(l10n, v, 'estimatedDaysMin'),
                    ),
                  ),
                  const SizedBox(width: 16),
                  Expanded(
                    child: TextFormField(
                      controller: _daysMax,
                      keyboardType: TextInputType.number,
                      decoration: InputDecoration(labelText: l10n.estimatedDaysMax),
                      onChanged: (_) => _serverErrors.clear('estimatedDaysMax'),
                      validator: (v) {
                        final error = _validateDays(l10n, v, 'estimatedDaysMax');
                        if (error != null) return error;
                        final min = int.tryParse(_daysMin.text.trim());
                        return min != null && int.parse(v!.trim()) < min ? l10n.validationEstimatedDaysOrder : null;
                      },
                    ),
                  ),
                ],
              ),
            ],
    );
  }
}

/// Finishes a repair: the employee enters the labour price; the parts used are added to it.
class FinishRepairDialog extends StatefulWidget {
  const FinishRepairDialog({super.key, required this.repair});

  final Repair repair;

  @override
  State<FinishRepairDialog> createState() => _FinishRepairDialogState();
}

class _FinishRepairDialogState extends State<FinishRepairDialog> {
  final _formKey = GlobalKey<FormState>();
  final _serverErrors = ServerFieldErrors();
  final _labourPrice = TextEditingController();
  String? _generalError;

  double get _partsPrice => widget.repair.partsPrice ?? 0;

  @override
  void dispose() {
    _labourPrice.dispose();
    super.dispose();
  }

  Future<Repair?> _save() async {
    setState(() => _generalError = null);
    try {
      return await context.read<RepairProvider>().finish(widget.repair.id!, Formatters.parseAmount(_labourPrice.text)!);
    } on ApiClientException catch (e) {
      final message = _serverErrors.apply(e, _formKey.currentState!);
      setState(() => _generalError = message);
      return null;
    }
  }

  String? _validatePrice(AppLocalizations l10n, String? value) {
    return Validators.amount(value, l10n.validationLabourPrice) ?? _serverErrors.of('labourPrice');
  }

  Widget _amountRow(String label, double amount, {bool bold = false}) {
    final style = TextStyle(fontWeight: bold ? FontWeight.w700 : FontWeight.normal, fontSize: bold ? 16 : 14);
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 4),
      child: Row(
        children: [
          Expanded(child: Text(label, style: style)),
          Text(Formatters.money(amount), style: style),
        ],
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);
    final repair = widget.repair;
    final labour = Formatters.parseAmount(_labourPrice.text) ?? 0;

    return FormDialog<Repair>(
      title: l10n.repairFinishTitle('${repair.id}'),
      formKey: _formKey,
      generalError: _generalError,
      onSave: _save,
      width: 480,
      children: [
        Text('${repair.vehicleName} (${repair.licensePlate}) · ${repair.clientName}'),
        const SizedBox(height: 4),
        Text(l10n.repairFinishHint, style: const TextStyle(color: AppColors.textSecondary)),
        const SizedBox(height: 16),
        TextFormField(
          controller: _labourPrice,
          autofocus: true,
          keyboardType: const TextInputType.numberWithOptions(decimal: true),
          decoration: InputDecoration(labelText: l10n.labourPrice),
          onChanged: (_) {
            _serverErrors.clear('labourPrice');
            setState(() {});
          },
          validator: (v) => _validatePrice(l10n, v),
        ),
        const SizedBox(height: 16),
        _amountRow(l10n.labourPrice, labour),
        _amountRow(l10n.partsPrice, _partsPrice),
        const Divider(),
        _amountRow(l10n.totalPrice, labour + _partsPrice, bold: true),
      ],
    );
  }
}
