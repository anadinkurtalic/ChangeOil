import 'dart:async';

import 'package:flutter/material.dart';
import 'package:flutter_map/flutter_map.dart';
import 'package:latlong2/latlong.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../models/workshop.dart';
import '../providers/workshop_provider.dart';
import '../theme/app_theme.dart';
import '../utils/api_client_exception.dart';
import '../utils/formatters.dart';
import '../utils/location.dart';
import '../widgets/osm_tiles.dart';
import '../widgets/workshop_rating.dart';
import 'workshop_details_screen.dart';

/// Workshop search: a map with the client's position (GPS) and coloured pins of the workshops, a search field on top
/// and a sheet from the bottom with the list of workshops, nearest first, with their rating and distance.
class WorkshopsScreen extends StatefulWidget {
  const WorkshopsScreen({super.key});

  @override
  State<WorkshopsScreen> createState() => _WorkshopsScreenState();
}

class _WorkshopsScreenState extends State<WorkshopsScreen> {
  final _mapController = MapController();
  final _search = TextEditingController();
  Timer? _debounce;

  LatLng? _position;
  bool _isLocating = true;
  bool _isMapReady = false;
  List<Workshop>? _workshops;
  String? _errorMessage;

  @override
  void initState() {
    super.initState();
    _locate();
  }

  @override
  void dispose() {
    _debounce?.cancel();
    _search.dispose();
    super.dispose();
  }

  /// Finds the client's position, then loads the workshops with their distance.
  Future<void> _locate() async {
    setState(() => _isLocating = true);
    final position = await Location.current();
    if (!mounted) return;

    setState(() {
      _position = position;
      _isLocating = false;
    });
    if (position != null && _isMapReady) {
      _mapController.move(position, 13);
    }
    await _load();
  }

  Future<void> _load() async {
    final position = _position;
    try {
      final result = await context.read<WorkshopProvider>().get(
        filter: {
          'text': _search.text.trim(),
          'latitude': ?position?.latitude,
          'longitude': ?position?.longitude,
          'pageSize': 100,
        },
      );
      if (!mounted) return;
      setState(() {
        _workshops = result.items ?? [];
        _errorMessage = null;
      });
      _showOnMap();
    } on ApiClientException catch (e) {
      if (mounted) setState(() => _errorMessage = e.message);
    }
  }

  /// After a search, the map shows the workshops found; without a search and position, all of them.
  void _showOnMap() {
    final workshops = _workshops ?? [];
    if (!_isMapReady || workshops.isEmpty || (_search.text.trim().isEmpty && _position != null)) {
      return;
    }

    final points = [for (final w in workshops) LatLng(w.latitude ?? 0, w.longitude ?? 0)];
    _mapController.fitCamera(
      CameraFit.coordinates(coordinates: points, padding: const EdgeInsets.fromLTRB(48, 120, 48, 320), maxZoom: 15),
    );
  }

  void _onSearchChanged(String _) {
    setState(() {}); // shows or hides the clear button
    _debounce?.cancel();
    _debounce = Timer(const Duration(milliseconds: 400), _load);
  }

  void _openDetails(Workshop workshop) {
    Navigator.push(context, MaterialPageRoute(builder: (_) => WorkshopDetailsScreen(workshop: workshop)));
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);
    final position = _position;

    return Stack(
      children: [
        FlutterMap(
          mapController: _mapController,
          options: MapOptions(
            initialCenter: position ?? Location.defaultCenter,
            initialZoom: position != null ? 13 : 8,
            onMapReady: () {
              _isMapReady = true;
              _showOnMap();
            },
          ),
          children: [
            ...osmLayers(),
            MarkerLayer(
              markers: [
                for (final workshop in _workshops ?? <Workshop>[])
                  Marker(
                    point: LatLng(workshop.latitude ?? 0, workshop.longitude ?? 0),
                    width: 44,
                    height: 44,
                    alignment: Alignment.topCenter,
                    child: GestureDetector(
                      onTap: () => _openDetails(workshop),
                      child: Icon(Icons.location_on, size: 44, color: workshopPinColor(workshop)),
                    ),
                  ),
                if (position != null)
                  Marker(
                    point: position,
                    width: 56,
                    height: 56,
                    child: Container(
                      decoration: BoxDecoration(shape: BoxShape.circle, color: AppColors.primary.withValues(alpha: 0.18)),
                      alignment: Alignment.center,
                      child: Container(
                        width: 18,
                        height: 18,
                        decoration: BoxDecoration(
                          shape: BoxShape.circle,
                          color: AppColors.primary,
                          border: Border.all(color: Colors.white, width: 3),
                        ),
                      ),
                    ),
                  ),
              ],
            ),
          ],
        ),
        SafeArea(
          child: Padding(
            padding: const EdgeInsets.all(12),
            child: Row(
              children: [
                Expanded(
                  child: Material(
                    elevation: 3,
                    borderRadius: BorderRadius.circular(12),
                    child: TextField(
                      controller: _search,
                      onChanged: _onSearchChanged,
                      textInputAction: TextInputAction.search,
                      decoration: InputDecoration(
                        hintText: l10n.searchWorkshops,
                        prefixIcon: const Icon(Icons.search),
                        filled: true,
                        fillColor: Colors.white,
                        suffixIcon: _search.text.isEmpty
                            ? null
                            : IconButton(
                                icon: const Icon(Icons.close),
                                onPressed: () {
                                  _search.clear();
                                  _load();
                                },
                              ),
                      ),
                    ),
                  ),
                ),
                const SizedBox(width: 8),
                Material(
                  elevation: 3,
                  shape: const CircleBorder(),
                  color: Colors.white,
                  child: IconButton(
                    tooltip: l10n.myLocation,
                    onPressed: _isLocating ? null : _locate,
                    icon: const Icon(Icons.my_location, color: AppColors.primary),
                  ),
                ),
              ],
            ),
          ),
        ),
        DraggableScrollableSheet(
          initialChildSize: 0.4,
          minChildSize: 0.14,
          maxChildSize: 0.85,
          builder: (context, scrollController) => Container(
            decoration: const BoxDecoration(
              color: Colors.white,
              borderRadius: BorderRadius.vertical(top: Radius.circular(20)),
              boxShadow: [BoxShadow(color: Colors.black26, blurRadius: 10)],
            ),
            child: ListView(
              controller: scrollController,
              padding: const EdgeInsets.fromLTRB(16, 8, 16, 16),
              children: [
                Center(
                  child: Container(
                    width: 40,
                    height: 4,
                    margin: const EdgeInsets.only(bottom: 12),
                    decoration: BoxDecoration(color: AppColors.border, borderRadius: BorderRadius.circular(2)),
                  ),
                ),
                ..._sheetContent(l10n),
              ],
            ),
          ),
        ),
      ],
    );
  }

  List<Widget> _sheetContent(AppLocalizations l10n) {
    final workshops = _workshops;

    return [
      Text(
        _position != null ? l10n.nearbyWorkshops : l10n.workshops,
        style: const TextStyle(fontSize: 18, fontWeight: FontWeight.w700),
      ),
      const SizedBox(height: 6),
      Wrap(
        spacing: 12,
        runSpacing: 4,
        children: [
          _legend(AppColors.success, '${Formatters.rating(4.5)}+'),
          _legend(AppColors.primary, '${Formatters.rating(3.5)}+'),
          _legend(AppColors.pinLow, l10n.pinBelow),
          _legend(AppColors.pinNew, l10n.pinNoReviews),
        ],
      ),
      if (!_isLocating && _position == null) ...[
        const SizedBox(height: 8),
        Row(
          children: [
            const Icon(Icons.location_off_outlined, size: 18, color: AppColors.textSecondary),
            const SizedBox(width: 6),
            Expanded(child: Text(l10n.locationUnavailable, style: const TextStyle(color: AppColors.textSecondary))),
            TextButton(onPressed: _locate, child: Text(l10n.tryAgain)),
          ],
        ),
      ],
      const SizedBox(height: 8),
      if (_errorMessage != null)
        Text(_errorMessage!, style: TextStyle(color: Theme.of(context).colorScheme.error))
      else if (workshops == null)
        const Padding(padding: EdgeInsets.all(24), child: Center(child: CircularProgressIndicator()))
      else if (workshops.isEmpty)
        Padding(
          padding: const EdgeInsets.all(24),
          child: Text(l10n.noWorkshopsFound, textAlign: TextAlign.center, style: const TextStyle(color: AppColors.textSecondary)),
        )
      else
        for (final workshop in workshops) _WorkshopTile(workshop: workshop, onTap: () => _openDetails(workshop)),
    ];
  }

  Widget _legend(Color color, String label) => Row(
    mainAxisSize: MainAxisSize.min,
    children: [
      Icon(Icons.location_on, size: 16, color: color),
      const SizedBox(width: 2),
      Text(label, style: const TextStyle(fontSize: 12, color: AppColors.textSecondary)),
    ],
  );
}

class _WorkshopTile extends StatelessWidget {
  const _WorkshopTile({required this.workshop, required this.onTap});

  final Workshop workshop;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    final distance = workshop.distanceKm;

    return InkWell(
      onTap: onTap,
      child: Container(
        padding: const EdgeInsets.symmetric(vertical: 12),
        decoration: const BoxDecoration(border: Border(bottom: BorderSide(color: AppColors.border))),
        child: Row(
          children: [
            Container(
              width: 52,
              height: 52,
              decoration: BoxDecoration(color: AppColors.background, borderRadius: BorderRadius.circular(12)),
              child: Icon(Icons.car_repair, color: workshopPinColor(workshop), size: 30),
            ),
            const SizedBox(width: 12),
            Expanded(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(workshop.name ?? '', style: const TextStyle(fontSize: 16, fontWeight: FontWeight.w600)),
                  const SizedBox(height: 2),
                  Text(
                    '${workshop.address ?? ''}, ${workshop.cityName ?? ''}',
                    maxLines: 1,
                    overflow: TextOverflow.ellipsis,
                    style: const TextStyle(color: AppColors.textSecondary, fontSize: 13),
                  ),
                  const SizedBox(height: 4),
                  WorkshopRating(workshop: workshop),
                ],
              ),
            ),
            if (distance != null) ...[
              const SizedBox(width: 8),
              Text(Formatters.distance(distance), style: const TextStyle(color: AppColors.textSecondary)),
            ],
          ],
        ),
      ),
    );
  }
}
