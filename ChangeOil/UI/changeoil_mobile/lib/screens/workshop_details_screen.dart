import 'package:flutter/material.dart';
import 'package:flutter_map/flutter_map.dart';
import 'package:latlong2/latlong.dart';

import '../l10n/app_localizations.dart';
import '../layouts/master_screen.dart';
import '../models/named_item.dart';
import '../models/workshop.dart';
import '../theme/app_theme.dart';
import '../utils/formatters.dart';
import '../widgets/osm_tiles.dart';
import '../widgets/workshop_rating.dart';
import 'booking_screen.dart';

/// Everything about one workshop: where it is, how to reach it, working hours, services it offers and its tags.
class WorkshopDetailsScreen extends StatelessWidget {
  const WorkshopDetailsScreen({super.key, required this.workshop});

  final Workshop workshop;

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);
    final point = LatLng(workshop.latitude ?? 0, workshop.longitude ?? 0);
    final distance = workshop.distanceKm;
    final description = workshop.description;

    return MasterScreen(
      title: workshop.name ?? '',
      child: Column(
        children: [
          Expanded(child: _details(l10n, point, distance, description)),
          Padding(
            padding: const EdgeInsets.fromLTRB(16, 8, 16, 16),
            child: SizedBox(
              width: double.infinity,
              child: FilledButton.icon(
                onPressed: () =>
                    Navigator.push(context, MaterialPageRoute(builder: (_) => BookingScreen(workshop: workshop))),
                icon: const Icon(Icons.event_available),
                label: Text(l10n.bookAppointment),
              ),
            ),
          ),
        ],
      ),
    );
  }

  Widget _details(AppLocalizations l10n, LatLng point, double? distance, String? description) {
    return ListView(
        padding: const EdgeInsets.all(16),
        children: [
          ClipRRect(
            borderRadius: BorderRadius.circular(14),
            child: SizedBox(
              height: 180,
              child: FlutterMap(
                options: MapOptions(
                  initialCenter: point,
                  initialZoom: 15,
                  interactionOptions: const InteractionOptions(flags: InteractiveFlag.none),
                ),
                children: [
                  ...osmLayers(),
                  MarkerLayer(
                    markers: [
                      Marker(
                        point: point,
                        width: 44,
                        height: 44,
                        alignment: Alignment.topCenter,
                        child: Icon(Icons.location_on, size: 44, color: workshopPinColor(workshop)),
                      ),
                    ],
                  ),
                ],
              ),
            ),
          ),
          const SizedBox(height: 16),
          Card(
            child: Padding(
              padding: const EdgeInsets.all(16),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(workshop.name ?? '', style: const TextStyle(fontSize: 20, fontWeight: FontWeight.w700)),
                  const SizedBox(height: 6),
                  WorkshopRating(workshop: workshop),
                  const SizedBox(height: 12),
                  _row(
                    Icons.location_on_outlined,
                    '${workshop.address ?? ''}, ${workshop.cityName ?? ''}'
                    '${distance != null ? ' · ${Formatters.distance(distance)}' : ''}',
                  ),
                  _row(Icons.schedule, l10n.workingHoursValue(workshop.workingHours)),
                  _row(Icons.phone_outlined, workshop.phoneNumber ?? ''),
                  _row(Icons.email_outlined, workshop.email ?? ''),
                  if (description != null && description.isNotEmpty) ...[
                    const SizedBox(height: 8),
                    Text(description),
                  ],
                ],
              ),
            ),
          ),
          const SizedBox(height: 16),
          _chips(l10n.services, workshop.services),
          const SizedBox(height: 16),
          _chips(l10n.tags, workshop.tags),
        ],
    );
  }

  Widget _row(IconData icon, String text) => Padding(
    padding: const EdgeInsets.symmetric(vertical: 4),
    child: Row(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Icon(icon, size: 20, color: AppColors.textSecondary),
        const SizedBox(width: 10),
        Expanded(child: Text(text)),
      ],
    ),
  );

  Widget _chips(String title, List<NamedItem>? items) => Column(
    crossAxisAlignment: CrossAxisAlignment.start,
    children: [
      Text(title, style: const TextStyle(fontSize: 16, fontWeight: FontWeight.w600)),
      const SizedBox(height: 8),
      Wrap(
        spacing: 8,
        runSpacing: 8,
        children: [for (final item in items ?? <NamedItem>[]) Chip(label: Text(item.name ?? ''))],
      ),
    ],
  );
}
