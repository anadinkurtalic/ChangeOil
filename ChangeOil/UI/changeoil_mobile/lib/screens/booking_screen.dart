import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../layouts/master_screen.dart';
import '../models/appointment_day.dart';
import '../models/appointment_slot.dart';
import '../models/vehicle.dart';
import '../models/workshop.dart';
import '../providers/appointment_provider.dart';
import '../providers/vehicle_provider.dart';
import '../theme/app_theme.dart';
import '../utils/api_client_exception.dart';
import '../utils/formatters.dart';
import '../widgets/booking_calendar.dart';
import 'booking_confirm_screen.dart';
import 'vehicle_form_screen.dart';

/// Booking at a workshop: vehicle and service, then a day in the coloured calendar, a free time slot and a note.
/// "Continue" opens the summary where the booking is confirmed.
class BookingScreen extends StatefulWidget {
  const BookingScreen({super.key, required this.workshop});

  final Workshop workshop;

  @override
  State<BookingScreen> createState() => _BookingScreenState();
}

class _BookingScreenState extends State<BookingScreen> {
  /// How many months ahead the client can book.
  static const _monthsAhead = 3;

  /// The "Other" service (same Id as in the API); the note must then describe the work.
  static const _otherServiceId = 11;

  final _note = TextEditingController();

  List<Vehicle>? _vehicles;
  int? _vehicleId;
  int? _serviceId;
  late DateTime _month;
  List<AppointmentDay>? _days;
  DateTime? _day;
  List<AppointmentSlot>? _slots;
  DateTime? _slot;
  String? _errorMessage;

  int get _workshopId => widget.workshop.id!;

  bool get _noteRequired => _serviceId == _otherServiceId;

  @override
  void initState() {
    super.initState();
    final now = DateTime.now();
    _month = DateTime(now.year, now.month);
    _loadVehicles();
  }

  @override
  void dispose() {
    _note.dispose();
    super.dispose();
  }

  Future<void> _loadVehicles() async {
    try {
      final result = await context.read<VehicleProvider>().get(filter: {'pageSize': 100});
      if (!mounted) return;
      final vehicles = result.items ?? [];
      setState(() {
        _vehicles = vehicles;
        // With a single vehicle there is nothing to choose.
        if (vehicles.length == 1) _vehicleId = vehicles.first.id;
      });
    } on ApiClientException catch (e) {
      if (mounted) setState(() => _errorMessage = e.message);
    }
  }

  Future<void> _addVehicle() async {
    final added = await Navigator.push<bool>(context, MaterialPageRoute(builder: (_) => const VehicleFormScreen()));
    if (added == true) _loadVehicles();
  }

  void _selectService(int? serviceId) {
    setState(() => _serviceId = serviceId);
    if (_days == null) _loadDays();
  }

  Future<void> _loadDays() async {
    setState(() => _days = null);
    try {
      final days = await context.read<AppointmentProvider>().availableDays(_workshopId, _month.year, _month.month);
      if (mounted) setState(() => _days = days);
    } on ApiClientException catch (e) {
      if (mounted) setState(() => _errorMessage = e.message);
    }
  }

  void _changeMonth(int months) {
    setState(() {
      _month = DateTime(_month.year, _month.month + months);
      _day = null;
      _slots = null;
      _slot = null;
    });
    _loadDays();
  }

  Future<void> _selectDay(DateTime day) async {
    setState(() {
      _day = day;
      _slots = null;
      _slot = null;
    });
    try {
      final slots = await context.read<AppointmentProvider>().availableSlots(_workshopId, day);
      if (mounted && _day == day) setState(() => _slots = slots);
    } on ApiClientException catch (e) {
      if (mounted) setState(() => _errorMessage = e.message);
    }
  }

  Future<void> _continue() async {
    final vehicle = _vehicles!.firstWhere((v) => v.id == _vehicleId);
    final service = widget.workshop.services!.firstWhere((s) => s.id == _serviceId);

    final booked = await Navigator.push<bool>(
      context,
      MaterialPageRoute(
        builder: (_) => BookingConfirmScreen(
          workshop: widget.workshop,
          vehicle: vehicle,
          service: service,
          startsAt: _slot!,
          note: _note.text.trim(),
        ),
      ),
    );

    // The slot was taken in the meantime: show the current free slots.
    if (booked == false && mounted && _day != null) {
      _loadDays();
      _selectDay(_day!);
    }
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);
    final now = DateTime.now();
    final firstMonth = DateTime(now.year, now.month);
    final canContinue = _vehicleId != null && _serviceId != null && _slot != null && (!_noteRequired || _note.text.trim().isNotEmpty);

    return MasterScreen(
      title: l10n.bookAppointment,
      child: Column(
        children: [
          Expanded(
            child: ListView(
              padding: const EdgeInsets.all(16),
              children: [
                Text(widget.workshop.name ?? '', style: const TextStyle(fontSize: 18, fontWeight: FontWeight.w700)),
                const SizedBox(height: 16),
                _vehicleField(l10n),
                const SizedBox(height: 12),
                DropdownButtonFormField<int>(
                  initialValue: _serviceId,
                  decoration: InputDecoration(labelText: l10n.service),
                  hint: Text(l10n.selectService),
                  items: [
                    for (final service in widget.workshop.services ?? [])
                      DropdownMenuItem(value: service.id, child: Text(service.name ?? '')),
                  ],
                  onChanged: _selectService,
                ),
                if (_serviceId != null) ...[
                  const SizedBox(height: 12),
                  TextField(
                    controller: _note,
                    maxLength: 500,
                    maxLines: 3,
                    onChanged: (_) => setState(() {}), // "Continue" depends on the note for "Other"
                    decoration: InputDecoration(
                      labelText: _noteRequired ? l10n.noteRequired : l10n.note,
                      hintText: l10n.noteHint,
                      helperText: _noteRequired ? l10n.noteRequiredForOther : null,
                      helperMaxLines: 2,
                    ),
                  ),
                  const SizedBox(height: 4),
                  Card(
                    child: Padding(
                      padding: const EdgeInsets.all(8),
                      child: BookingCalendar(
                        month: _month,
                        days: _days,
                        selected: _day,
                        onSelect: _selectDay,
                        onMonthChanged: _changeMonth,
                        canGoBack: _month.isAfter(firstMonth),
                        canGoForward: _month.isBefore(DateTime(firstMonth.year, firstMonth.month + _monthsAhead)),
                      ),
                    ),
                  ),
                  const SizedBox(height: 8),
                  Text(l10n.calendarLegend, style: const TextStyle(color: AppColors.textSecondary, fontSize: 12)),
                ],
                if (_day != null) ...[
                  const SizedBox(height: 16),
                  Text(Formatters.longDate(_day!), style: const TextStyle(fontWeight: FontWeight.w600)),
                  const SizedBox(height: 8),
                  _slotChips(l10n),
                ],
                if (_errorMessage != null) ...[
                  const SizedBox(height: 12),
                  Text(_errorMessage!, style: TextStyle(color: Theme.of(context).colorScheme.error)),
                ],
              ],
            ),
          ),
          Padding(
            padding: const EdgeInsets.fromLTRB(16, 0, 16, 16),
            child: SizedBox(
              width: double.infinity,
              child: FilledButton(onPressed: canContinue ? _continue : null, child: Text(l10n.continueLabel)),
            ),
          ),
        ],
      ),
    );
  }

  Widget _vehicleField(AppLocalizations l10n) {
    final vehicles = _vehicles;
    if (vehicles == null) {
      return const Center(child: CircularProgressIndicator());
    }
    if (vehicles.isEmpty) {
      return Card(
        child: ListTile(
          leading: const Icon(Icons.directions_car_outlined),
          title: Text(l10n.noVehiclesForBooking),
          trailing: TextButton(onPressed: _addVehicle, child: Text(l10n.addVehicle)),
        ),
      );
    }

    return DropdownButtonFormField<int>(
      initialValue: _vehicleId,
      decoration: InputDecoration(labelText: l10n.vehicle),
      hint: Text(l10n.selectVehicle),
      items: [
        for (final vehicle in vehicles)
          DropdownMenuItem(value: vehicle.id, child: Text('${vehicle.name} · ${vehicle.licensePlate ?? ''}')),
      ],
      onChanged: (value) => setState(() => _vehicleId = value),
    );
  }

  Widget _slotChips(AppLocalizations l10n) {
    final slots = _slots;
    if (slots == null) {
      return const Center(child: CircularProgressIndicator());
    }

    return Wrap(
      spacing: 8,
      runSpacing: 8,
      children: [
        for (final slot in slots)
          _SlotChip(
            label: Formatters.time(slot.startsAt!),
            isAvailable: slot.isAvailable == true,
            isSelected: _slot == slot.startsAt,
            onTap: () => setState(() => _slot = slot.startsAt),
          ),
      ],
    );
  }
}

/// A time slot: green frame when free, red and disabled when booked, filled blue when selected.
class _SlotChip extends StatelessWidget {
  const _SlotChip({required this.label, required this.isAvailable, required this.isSelected, required this.onTap});

  final String label;
  final bool isAvailable;
  final bool isSelected;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    final color = isSelected
        ? AppColors.primary
        : isAvailable
        ? AppColors.success
        : AppColors.pinLow;

    return InkWell(
      onTap: isAvailable ? onTap : null,
      borderRadius: BorderRadius.circular(10),
      child: Container(
        width: 76,
        padding: const EdgeInsets.symmetric(vertical: 10),
        alignment: Alignment.center,
        decoration: BoxDecoration(
          color: isSelected ? AppColors.primary : color.withValues(alpha: 0.08),
          border: Border.all(color: color, width: 1.5),
          borderRadius: BorderRadius.circular(10),
        ),
        child: Text(
          label,
          style: TextStyle(
            color: isSelected ? Colors.white : color,
            fontWeight: FontWeight.w600,
            decoration: isAvailable ? null : TextDecoration.lineThrough,
          ),
        ),
      ),
    );
  }
}
