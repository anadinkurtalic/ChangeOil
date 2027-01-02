import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../layouts/master_screen.dart';
import '../models/named_item.dart';
import '../models/vehicle.dart';
import '../models/workshop.dart';
import '../providers/appointment_provider.dart';
import '../theme/app_theme.dart';
import '../utils/api_client_exception.dart';
import '../utils/formatters.dart';

/// Summary of the booking before it is sent. After booking the client returns to the main screen;
/// returns false to the booking screen when the booking failed (e.g. the slot was taken in the meantime).
class BookingConfirmScreen extends StatefulWidget {
  const BookingConfirmScreen({
    super.key,
    required this.workshop,
    required this.vehicle,
    required this.service,
    required this.startsAt,
    required this.note,
  });

  final Workshop workshop;
  final Vehicle vehicle;
  final NamedItem service;
  final DateTime startsAt;
  final String note;

  @override
  State<BookingConfirmScreen> createState() => _BookingConfirmScreenState();
}

class _BookingConfirmScreenState extends State<BookingConfirmScreen> {
  bool _isSaving = false;
  String? _errorMessage;

  Future<void> _book(AppLocalizations l10n) async {
    setState(() {
      _isSaving = true;
      _errorMessage = null;
    });

    try {
      await context.read<AppointmentProvider>().insert({
        'workshopId': widget.workshop.id,
        'serviceCategoryId': widget.service.id,
        'vehicleId': widget.vehicle.id,
        'startsAt': widget.startsAt.toIso8601String(),
        'note': widget.note.isEmpty ? null : widget.note,
      });

      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(l10n.appointmentBooked)));
      Navigator.popUntil(context, (route) => route.isFirst);
    } on ApiClientException catch (e) {
      if (mounted) setState(() => _errorMessage = e.message);
    } finally {
      if (mounted) setState(() => _isSaving = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);

    // No going back while the booking is being sent.
    return PopScope(
      canPop: !_isSaving,
      child: MasterScreen(
        title: l10n.confirmBooking,
        child: ListView(
          padding: const EdgeInsets.all(16),
          children: [
            Card(
              child: Padding(
                padding: const EdgeInsets.all(16),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    _row(Icons.car_repair, l10n.workshop, widget.workshop.name ?? ''),
                    _row(Icons.build_outlined, l10n.service, widget.service.name ?? ''),
                    _row(Icons.directions_car_outlined, l10n.vehicle, '${widget.vehicle.name} · ${widget.vehicle.licensePlate ?? ''}'),
                    _row(
                      Icons.event_outlined,
                      l10n.dateAndTime,
                      '${Formatters.longDate(widget.startsAt)}, ${Formatters.time(widget.startsAt)}',
                    ),
                    if (widget.note.isNotEmpty) _row(Icons.notes, l10n.note, widget.note),
                  ],
                ),
              ),
            ),
            const SizedBox(height: 12),
            Row(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                const Icon(Icons.info_outline, size: 18, color: AppColors.textSecondary),
                const SizedBox(width: 8),
                Expanded(child: Text(l10n.bookingPendingInfo, style: const TextStyle(color: AppColors.textSecondary))),
              ],
            ),
            if (_errorMessage != null) ...[
              const SizedBox(height: 16),
              Text(_errorMessage!, style: TextStyle(color: Theme.of(context).colorScheme.error)),
              const SizedBox(height: 8),
              OutlinedButton(onPressed: () => Navigator.pop(context, false), child: Text(l10n.chooseAnotherTime)),
            ],
            const SizedBox(height: 24),
            FilledButton(
              onPressed: _isSaving || _errorMessage != null ? null : () => _book(l10n),
              child: _isSaving
                  ? const SizedBox(width: 20, height: 20, child: CircularProgressIndicator(strokeWidth: 2))
                  : Text(l10n.confirmBooking),
            ),
          ],
        ),
      ),
    );
  }

  Widget _row(IconData icon, String label, String value) => Padding(
    padding: const EdgeInsets.symmetric(vertical: 6),
    child: Row(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Icon(icon, size: 20, color: AppColors.textSecondary),
        const SizedBox(width: 10),
        Expanded(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text(label, style: const TextStyle(color: AppColors.textSecondary, fontSize: 12)),
              Text(value, style: const TextStyle(fontWeight: FontWeight.w500)),
            ],
          ),
        ),
      ],
    ),
  );
}
