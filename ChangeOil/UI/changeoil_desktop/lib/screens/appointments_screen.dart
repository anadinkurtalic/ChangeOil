import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../layouts/master_screen.dart';
import '../models/appointment.dart';
import '../models/appointment_slot.dart';
import '../models/search_result.dart';
import '../models/service_category.dart';
import '../models/vehicle.dart';
import '../providers/appointment_provider.dart';
import '../providers/auth_provider.dart';
import '../providers/vehicle_provider.dart';
import '../providers/workshop_provider.dart';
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
import 'repairs_screen.dart';

String _statusLabel(AppLocalizations l10n, String? status) {
  switch (status) {
    case Appointment.pending:
      return l10n.statusPending;
    case Appointment.approved:
      return l10n.statusApproved;
    case Appointment.completed:
      return l10n.statusCompleted;
    default:
      return l10n.statusCancelled;
  }
}

Color _statusColor(String? status) {
  switch (status) {
    case Appointment.pending:
      return AppColors.warning;
    case Appointment.approved:
      return AppColors.primary;
    case Appointment.completed:
      return AppColors.success;
    default:
      return AppColors.textSecondary;
  }
}

/// All booked appointments of the employee's workshop: approve, cancel, reschedule and enter new ones
/// (for clients who call or come in person).
class AppointmentsScreen extends StatefulWidget {
  const AppointmentsScreen({super.key});

  @override
  State<AppointmentsScreen> createState() => _AppointmentsScreenState();
}

class _AppointmentsScreenState extends State<AppointmentsScreen> {
  final _listKey = GlobalKey<PagedListViewState<Appointment>>();
  final _textController = TextEditingController();
  late final AppointmentProvider _provider;
  String? _status;

  // Upcoming appointments by default; the employee can choose another period or all dates.
  DateTime? _dateFrom = DateUtils.dateOnly(DateTime.now());
  DateTime? _dateTo;

  @override
  void initState() {
    super.initState();
    _provider = context.read<AppointmentProvider>();
  }

  @override
  void dispose() {
    _textController.dispose();
    super.dispose();
  }

  Future<SearchResult<Appointment>> _fetch(Map<String, dynamic> paging) {
    final text = _textController.text.trim();
    return _provider.get(
      filter: {
        ...paging,
        if (text.isNotEmpty) 'text': text,
        if (_status != null) 'status': _status,
        if (_dateFrom != null) 'dateFrom': _dateFrom,
        if (_dateTo != null) 'dateTo': _dateTo,
      },
    );
  }

  void _search() => _listKey.currentState?.reload(resetPage: true);

  Future<void> _pickPeriod() async {
    final today = DateUtils.dateOnly(DateTime.now());
    final range = await showDateRangePicker(
      context: context,
      firstDate: today.subtract(const Duration(days: 365 * 2)),
      lastDate: today.add(const Duration(days: 365)),
      initialDateRange: _dateFrom != null && _dateTo != null ? DateTimeRange(start: _dateFrom!, end: _dateTo!) : null,
    );
    if (range == null) return;

    setState(() {
      _dateFrom = range.start;
      _dateTo = range.end;
    });
    _search();
  }

  void _clearPeriod() {
    setState(() {
      _dateFrom = null;
      _dateTo = null;
    });
    _search();
  }

  String _periodLabel(AppLocalizations l10n) {
    if (_dateFrom == null) return l10n.allDates;
    if (_dateTo == null) return l10n.dateFrom(Formatters.date.format(_dateFrom!));
    return '${Formatters.date.format(_dateFrom!)} – ${Formatters.date.format(_dateTo!)}';
  }

  Future<bool> _openForm([Appointment? appointment]) async {
    final saved = await showDialog<Appointment>(
      context: context,
      barrierDismissible: false,
      builder: (_) => AppointmentFormDialog(appointment: appointment),
    );
    if (saved == null || !mounted) return false;

    final l10n = AppLocalizations.of(context);
    final client = saved.clientName ?? '';
    final time = Formatters.dateTime.format(saved.startsAt!);
    showSuccessMessage(
      context,
      appointment == null ? l10n.appointmentAdded(client, time) : l10n.appointmentUpdated(client, time),
    );
    return true;
  }

  Future<bool> _approve(Appointment appointment) async {
    try {
      await _provider.approve(appointment.id!);
      if (mounted) {
        showSuccessMessage(context, AppLocalizations.of(context).appointmentApproved(appointment.clientName ?? ''));
      }
      return true;
    } on ApiClientException catch (e) {
      if (mounted) showErrorMessage(context, e.message);
      return false;
    }
  }

  Future<bool> _cancel(Appointment appointment) async {
    final l10n = AppLocalizations.of(context);
    final confirmed = await showConfirmDialog(
      context,
      title: l10n.cancelAppointment,
      message: l10n.cancelAppointmentConfirm(appointment.clientName ?? '', Formatters.dateTime.format(appointment.startsAt!)),
      confirmLabel: l10n.cancelAppointment,
      cancelLabel: l10n.back,
      isDestructive: true,
    );
    if (!confirmed) return false;

    try {
      await _provider.cancel(appointment.id!);
      if (mounted) showSuccessMessage(context, l10n.appointmentCancelled(appointment.clientName ?? ''));
      return true;
    } on ApiClientException catch (e) {
      if (mounted) showErrorMessage(context, e.message);
      return false;
    }
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);

    return MasterScreen(
      title: l10n.appointmentListTitle,
      child: PagedListView<Appointment>(
        key: _listKey,
        fetch: _fetch,
        columns: [
          ListColumn(l10n.dateAndTime, (a) => Text(Formatters.dateTime.format(a.startsAt!))),
          ListColumn(l10n.client, (a) => _twoLines(a.clientName ?? '', a.clientPhone)),
          ListColumn(l10n.vehicle, (a) => _twoLines(a.vehicleName ?? '', a.licensePlate)),
          ListColumn(l10n.service, (a) => Text(a.serviceName ?? '')),
          ListColumn(l10n.note, (a) => _note(a.note)),
          ListColumn(l10n.status, (a) => StatusChip(label: _statusLabel(l10n, a.status), color: _statusColor(a.status))),
        ],
        filters: Wrap(
          spacing: 16,
          runSpacing: 12,
          crossAxisAlignment: WrapCrossAlignment.center,
          children: [
            SearchField(controller: _textController, label: l10n.searchAppointments, onSearch: _search),
            SizedBox(
              width: 180,
              child: DropdownButtonFormField<String?>(
                initialValue: _status,
                isExpanded: true,
                decoration: InputDecoration(labelText: l10n.status, isDense: true),
                items: [
                  DropdownMenuItem<String?>(value: null, child: Text(l10n.allStatuses)),
                  for (final status in [Appointment.pending, Appointment.approved, Appointment.completed, Appointment.cancelled])
                    DropdownMenuItem<String?>(value: status, child: Text(_statusLabel(l10n, status))),
                ],
                onChanged: (value) {
                  _status = value;
                  _search();
                },
              ),
            ),
            Row(
              mainAxisSize: MainAxisSize.min,
              children: [
                OutlinedButton.icon(
                  onPressed: _pickPeriod,
                  icon: const Icon(Icons.date_range_outlined),
                  label: Text(_periodLabel(l10n)),
                ),
                if (_dateFrom != null)
                  IconButton(tooltip: l10n.clearPeriod, icon: const Icon(Icons.close), onPressed: _clearPeriod),
              ],
            ),
          ],
        ),
        addLabel: l10n.appointmentAdd,
        onAdd: _openForm,
        onEdit: _openForm,
        canEdit: (a) => a.isActive,
        rowActions: (a) => [
          if (a.status == Appointment.approved)
            RowAction(
              icon: Icons.build_circle_outlined,
              tooltip: l10n.receiveVehicle,
              color: AppColors.primary,
              onPressed: () async => await showOpenRepairDialog(context, appointment: a) != null,
            ),
          if (a.status == Appointment.pending)
            RowAction(icon: Icons.check_circle_outline, tooltip: l10n.approve, color: AppColors.success, onPressed: () => _approve(a)),
          if (a.isActive)
            RowAction(icon: Icons.event_busy_outlined, tooltip: l10n.cancelAppointment, color: AppColors.danger, onPressed: () => _cancel(a)),
        ],
      ),
    );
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

  static Widget _note(String? note) {
    return SizedBox(
      width: 200,
      child: Text(note ?? '', maxLines: 2, overflow: TextOverflow.ellipsis),
    );
  }
}

/// Enters a new appointment (for a registered client's vehicle or a client without an account)
/// or changes the service, the time or the note of an existing one.
class AppointmentFormDialog extends StatefulWidget {
  const AppointmentFormDialog({super.key, this.appointment});

  final Appointment? appointment;

  @override
  State<AppointmentFormDialog> createState() => _AppointmentFormDialogState();
}

class _AppointmentFormDialogState extends State<AppointmentFormDialog> {
  final _formKey = GlobalKey<FormState>();
  final _serverErrors = ServerFieldErrors();
  final _customerName = TextEditingController();
  final _customerPhone = TextEditingController();
  final _vehicleDescription = TextEditingController();
  final _licensePlate = TextEditingController();
  late final TextEditingController _note;

  late final AppointmentProvider _appointmentProvider;
  late final int _workshopId;

  List<ServiceCategory>? _services;
  int? _serviceId;
  bool _isWalkIn = false;
  Vehicle? _vehicle;
  DateTime? _date;
  DateTime? _startsAt;
  List<AppointmentSlot>? _slots;
  bool _isLoadingSlots = false;
  String? _generalError;

  bool get _isNew => widget.appointment == null;

  @override
  void initState() {
    super.initState();
    _appointmentProvider = context.read<AppointmentProvider>();
    _workshopId = context.read<AuthProvider>().workshopId!;

    final appointment = widget.appointment;
    _note = TextEditingController(text: appointment?.note ?? '');
    _serviceId = appointment?.serviceCategoryId;
    _startsAt = appointment?.startsAt;
    _date = _startsAt == null ? null : DateUtils.dateOnly(_startsAt!);

    _loadServices();
    if (_date != null) _loadSlots();
  }

  @override
  void dispose() {
    for (final controller in [_customerName, _customerPhone, _vehicleDescription, _licensePlate, _note]) {
      controller.dispose();
    }
    super.dispose();
  }

  /// Only the services the workshop offers can be booked.
  Future<void> _loadServices() async {
    try {
      final workshop = await context.read<WorkshopProvider>().getById(_workshopId);
      if (mounted) setState(() => _services = workshop.services ?? []);
    } on ApiClientException catch (e) {
      if (mounted) {
        setState(() {
          _services = [];
          _generalError = e.message;
        });
      }
    }
  }

  Future<void> _loadSlots() async {
    setState(() {
      _isLoadingSlots = true;
      _slots = null;
    });
    try {
      final slots = await _appointmentProvider.availableSlots(_workshopId, _date!);
      if (mounted) setState(() => _slots = slots);
    } on ApiClientException catch (e) {
      if (mounted) setState(() => _generalError = e.message);
    } finally {
      if (mounted) setState(() => _isLoadingSlots = false);
    }
  }

  Future<void> _pickDate() async {
    final today = DateUtils.dateOnly(DateTime.now());
    final picked = await showDatePicker(
      context: context,
      firstDate: today,
      lastDate: today.add(const Duration(days: 180)),
      initialDate: _date != null && !_date!.isBefore(today) ? _date! : _nextWorkingDay(today),
      // Workshops do not work on Sundays.
      selectableDayPredicate: (day) => day.weekday != DateTime.sunday,
    );
    if (picked == null) return;

    setState(() {
      _date = picked;
      // The current time of the appointment stays selected only on its own day.
      if (_startsAt != null && !DateUtils.isSameDay(_startsAt, picked)) _startsAt = null;
    });
    _serverErrors.clear('startsAt');
    await _loadSlots();
  }

  static DateTime _nextWorkingDay(DateTime day) => day.weekday == DateTime.sunday ? day.add(const Duration(days: 1)) : day;

  /// A slot can be chosen when it is free, or when it is the current time of the appointment being changed.
  bool _canChoose(AppointmentSlot slot) {
    return (slot.isAvailable ?? false) ||
        (!_isNew && widget.appointment!.isActive && slot.startsAt == widget.appointment!.startsAt);
  }

  Future<Appointment?> _save() async {
    setState(() => _generalError = null);
    final note = _note.text.trim();

    try {
      if (_isNew) {
        return await _appointmentProvider.insert({
          'serviceCategoryId': _serviceId,
          'startsAt': _startsAt!.toIso8601String(),
          'note': note.isEmpty ? null : note,
          if (_isWalkIn) ...{
            'walkInCustomerName': _customerName.text.trim(),
            'walkInCustomerPhone': _customerPhone.text.trim(),
            'walkInVehicleDescription': _vehicleDescription.text.trim(),
            'walkInLicensePlate': _licensePlate.text.trim(),
          } else
            'vehicleId': _vehicle!.id,
        });
      }

      return await _appointmentProvider.update(widget.appointment!.id!, {
        'serviceCategoryId': _serviceId,
        'startsAt': _startsAt!.toIso8601String(),
        'note': note.isEmpty ? null : note,
      });
    } on ApiClientException catch (e) {
      setState(() {
        _serverErrors.setAll(e.fieldErrors);
        _generalError = e.fieldErrors.isEmpty ? e.message : null;
      });
      _formKey.currentState!.validate();
      return null;
    }
  }

  Widget _textField(TextEditingController controller, String label, String errorKey, String? Function(String?) validate,
      {String? hint, int maxLines = 1}) {
    return TextFormField(
      controller: controller,
      maxLines: maxLines,
      decoration: InputDecoration(labelText: label, hintText: hint),
      onChanged: (_) => _serverErrors.clear(errorKey),
      validator: (value) => validate(value) ?? _serverErrors.of(errorKey),
    );
  }

  Widget _clientSection(AppLocalizations l10n) {
    if (!_isNew) {
      final appointment = widget.appointment!;
      return ListTile(
        contentPadding: EdgeInsets.zero,
        leading: const Icon(Icons.person_outline),
        title: Text(appointment.clientName ?? ''),
        subtitle: Text([appointment.vehicleName, appointment.licensePlate].whereType<String>().join(' · ')),
      );
    }

    return Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      children: [
        SegmentedButton<bool>(
          segments: [
            ButtonSegment(value: false, label: Text(l10n.registeredClient), icon: const Icon(Icons.person_outline)),
            ButtonSegment(value: true, label: Text(l10n.walkInClient), icon: const Icon(Icons.phone_outlined)),
          ],
          selected: {_isWalkIn},
          onSelectionChanged: (selection) => setState(() => _isWalkIn = selection.first),
        ),
        const SizedBox(height: 16),
        if (_isWalkIn) ...[
          _textField(_customerName, l10n.customerName, 'walkInCustomerName',
              (v) => Validators.required(l10n, v, l10n.customerName, maxLength: 100)),
          const SizedBox(height: 12),
          _textField(_customerPhone, l10n.phone, 'walkInCustomerPhone', (v) => Validators.phone(l10n, v, l10n.phone)),
          const SizedBox(height: 12),
          Row(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Expanded(
                child: _textField(_vehicleDescription, l10n.vehicleDescription, 'walkInVehicleDescription',
                    (v) => Validators.required(l10n, v, l10n.vehicleDescription, maxLength: 100),
                    hint: l10n.vehicleDescriptionHint),
              ),
              const SizedBox(width: 16),
              Expanded(
                child: _textField(_licensePlate, l10n.licensePlate, 'walkInLicensePlate',
                    (v) => Validators.licensePlate(l10n, v, l10n.licensePlate),
                    hint: l10n.licensePlateHint),
              ),
            ],
          ),
        ] else
          FormField<Vehicle>(
            validator: (_) => _vehicle == null ? l10n.selectVehicle : _serverErrors.of('vehicleId'),
            builder: (field) => Autocomplete<Vehicle>(
              displayStringForOption: (vehicle) => vehicle.label,
              optionsBuilder: (value) async {
                final text = value.text.trim();
                if (text.length < 2) return const [];
                final result = await context.read<VehicleProvider>().get(filter: {'text': text, 'pageSize': 10});
                return result.items ?? [];
              },
              onSelected: (vehicle) {
                setState(() => _vehicle = vehicle);
                _serverErrors.clear('vehicleId');
                field.didChange(vehicle);
              },
              fieldViewBuilder: (context, controller, focusNode, onSubmitted) => TextField(
                controller: controller,
                focusNode: focusNode,
                decoration: InputDecoration(
                  labelText: l10n.vehicle,
                  hintText: l10n.vehicleSearchHint,
                  prefixIcon: const Icon(Icons.search),
                  errorText: field.errorText,
                ),
                // Typing again means a different vehicle is being searched for.
                onChanged: (_) {
                  if (_vehicle != null) setState(() => _vehicle = null);
                },
              ),
            ),
          ),
      ],
    );
  }

  Widget _slotSection(AppLocalizations l10n) {
    return FormField<DateTime>(
      validator: (_) {
        if (_date == null) return l10n.selectDate;
        if (_startsAt == null) return l10n.selectTime;
        return _serverErrors.of('startsAt');
      },
      builder: (field) {
        final slots = _slots;
        return Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            OutlinedButton.icon(
              onPressed: _pickDate,
              icon: const Icon(Icons.calendar_today_outlined),
              label: Text(_date == null ? l10n.date : Formatters.date.format(_date!)),
            ),
            const SizedBox(height: 12),
            if (_isLoadingSlots)
              const LinearProgressIndicator()
            else if (slots != null) ...[
              if (slots.where(_canChoose).isEmpty)
                Text(l10n.noFreeSlots, style: const TextStyle(color: AppColors.textSecondary))
              else
                Text(l10n.slotsHint, style: const TextStyle(color: AppColors.textSecondary, fontSize: 12)),
              const SizedBox(height: 8),
              Wrap(
                spacing: 8,
                runSpacing: 8,
                children: slots.map((slot) {
                  final canChoose = _canChoose(slot);
                  final color = canChoose ? AppColors.success : AppColors.danger;
                  return ChoiceChip(
                    label: Text(Formatters.time.format(slot.startsAt!)),
                    selected: slot.startsAt == _startsAt,
                    side: BorderSide(color: color),
                    labelStyle: TextStyle(color: slot.startsAt == _startsAt ? Colors.white : color),
                    selectedColor: AppColors.success,
                    onSelected: canChoose
                        ? (_) {
                            setState(() => _startsAt = slot.startsAt);
                            _serverErrors.clear('startsAt');
                            field.didChange(slot.startsAt);
                          }
                        : null,
                  );
                }).toList(),
              ),
            ],
            if (field.errorText != null)
              Padding(
                padding: const EdgeInsets.only(top: 6, left: 12),
                child: Text(field.errorText!, style: TextStyle(color: Theme.of(context).colorScheme.error, fontSize: 12)),
              ),
          ],
        );
      },
    );
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);
    final services = _services;
    const gap = SizedBox(height: 16);

    return FormDialog<Appointment>(
      title: _isNew ? l10n.appointmentAdd : l10n.appointmentEdit,
      formKey: _formKey,
      generalError: _generalError,
      onSave: _save,
      width: 560,
      children: services == null
          ? [const Center(child: CircularProgressIndicator())]
          : [
              _clientSection(l10n),
              gap,
              DropdownButtonFormField<int>(
                initialValue: services.any((s) => s.id == _serviceId) ? _serviceId : null,
                isExpanded: true,
                decoration: InputDecoration(labelText: l10n.service),
                items: services.map((s) => DropdownMenuItem<int>(value: s.id, child: Text(s.name ?? ''))).toList(),
                onChanged: (value) {
                  _serviceId = value;
                  _serverErrors.clear('serviceCategoryId');
                },
                validator: (value) => value == null ? l10n.selectService : _serverErrors.of('serviceCategoryId'),
              ),
              gap,
              _slotSection(l10n),
              gap,
              _textField(_note, l10n.note, 'note', (v) => Validators.maxLength(l10n, v, l10n.note, 500), maxLines: 3),
            ],
    );
  }
}
