import 'dart:convert';

import 'package:file_picker/file_picker.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../layouts/master_screen.dart';
import '../models/fuel_type.dart';
import '../models/replacement_vehicle.dart';
import '../models/search_result.dart';
import '../models/vehicle_brand.dart';
import '../providers/fuel_type_provider.dart';
import '../providers/replacement_vehicle_provider.dart';
import '../providers/vehicle_brand_provider.dart';
import '../theme/app_theme.dart';
import '../utils/api_client_exception.dart';
import '../utils/formatters.dart';
import '../utils/messages.dart';
import '../utils/server_field_errors.dart';
import '../utils/validators.dart';
import '../widgets/form_dialog.dart';
import '../widgets/paged_list_view.dart';
import '../widgets/search_field.dart';
import '../widgets/status_chip.dart';
import '../widgets/vehicle_photo.dart';

/// The fleet of the workshop: photo, license plate, fuel and whether the vehicle is free or until when it is busy.
class ReplacementVehiclesScreen extends StatefulWidget {
  const ReplacementVehiclesScreen({super.key});

  @override
  State<ReplacementVehiclesScreen> createState() => _ReplacementVehiclesScreenState();
}

class _ReplacementVehiclesScreenState extends State<ReplacementVehiclesScreen> {
  final _listKey = GlobalKey<PagedListViewState<ReplacementVehicle>>();
  final _textController = TextEditingController();
  late final ReplacementVehicleProvider _provider;
  bool? _isAvailable;

  @override
  void initState() {
    super.initState();
    _provider = context.read<ReplacementVehicleProvider>();
  }

  @override
  void dispose() {
    _textController.dispose();
    super.dispose();
  }

  Future<SearchResult<ReplacementVehicle>> _fetch(Map<String, dynamic> paging) {
    final text = _textController.text.trim();
    return _provider.get(filter: {
      ...paging,
      if (text.isNotEmpty) 'text': text,
      if (_isAvailable != null) 'isAvailable': _isAvailable,
    });
  }

  void _search() => _listKey.currentState?.reload(resetPage: true);

  Future<bool> _openForm([ReplacementVehicle? vehicle]) async {
    final saved = await showDialog<ReplacementVehicle>(
      context: context,
      barrierDismissible: false,
      builder: (_) => ReplacementVehicleFormDialog(vehicle: vehicle),
    );
    if (saved == null || !mounted) return false;

    final l10n = AppLocalizations.of(context);
    showSuccessMessage(context, vehicle == null ? l10n.replacementVehicleAdded(saved.name) : l10n.replacementVehicleUpdated(saved.name));
    return true;
  }

  Future<String> _delete(ReplacementVehicle vehicle) async {
    final l10n = AppLocalizations.of(context);
    await _provider.remove(vehicle.id!);
    return l10n.replacementVehicleDeleted(vehicle.name);
  }

  static Widget _availability(AppLocalizations l10n, ReplacementVehicle v) {
    final busyUntil = v.busyUntil;
    return busyUntil == null
        ? StatusChip.success(label: l10n.available)
        : StatusChip(label: l10n.busyUntil(Formatters.date.format(busyUntil)), color: AppColors.danger);
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);

    return MasterScreen(
      title: l10n.replacementVehicleListTitle,
      child: PagedListView<ReplacementVehicle>(
        key: _listKey,
        fetch: _fetch,
        columns: [
          ListColumn(l10n.photo, (v) => Padding(padding: const EdgeInsets.symmetric(vertical: 4), child: VehiclePhoto(imageBase64: v.imageBase64))),
          ListColumn(l10n.vehicle, (v) => Text('${v.name} (${v.year})')),
          ListColumn(l10n.licensePlate, (v) => Text(v.licensePlate ?? '')),
          ListColumn(l10n.fuelType, (v) => Text(v.fuelTypeName ?? '')),
          ListColumn(l10n.status, (v) => _availability(l10n, v)),
        ],
        filters: Wrap(
          spacing: 16,
          runSpacing: 12,
          crossAxisAlignment: WrapCrossAlignment.center,
          children: [
            SearchField(controller: _textController, label: l10n.searchReplacementVehicles, onSearch: _search),
            SegmentedButton<bool?>(
              segments: [
                ButtonSegment(value: null, label: Text(l10n.allVehicles)),
                ButtonSegment(value: true, label: Text(l10n.availableVehicles)),
                ButtonSegment(value: false, label: Text(l10n.busyVehicles)),
              ],
              selected: {_isAvailable},
              onSelectionChanged: (selection) {
                setState(() => _isAvailable = selection.first);
                _search();
              },
            ),
          ],
        ),
        addLabel: l10n.replacementVehicleAdd,
        onAdd: _openForm,
        onEdit: _openForm,
        onDelete: _delete,
        deleteConfirmMessage: (v) => l10n.replacementVehicleDeleteConfirm('${v.name} (${v.licensePlate})'),
      ),
    );
  }
}

class ReplacementVehicleFormDialog extends StatefulWidget {
  const ReplacementVehicleFormDialog({super.key, this.vehicle});

  /// The vehicle to edit, or null to add a new one.
  final ReplacementVehicle? vehicle;

  @override
  State<ReplacementVehicleFormDialog> createState() => _ReplacementVehicleFormDialogState();
}

class _ReplacementVehicleFormDialogState extends State<ReplacementVehicleFormDialog> {
  /// Same limit as the API.
  static const int _maxPhotoBytes = 2 * 1024 * 1024;

  final _formKey = GlobalKey<FormState>();
  final _serverErrors = ServerFieldErrors();
  late final TextEditingController _model;
  late final TextEditingController _licensePlate;
  late final TextEditingController _year;

  List<VehicleBrand>? _brands;
  List<FuelType>? _fuelTypes;
  int? _brandId;
  int? _fuelTypeId;
  String? _imageBase64;
  String? _photoError;
  String? _generalError;

  @override
  void initState() {
    super.initState();
    final vehicle = widget.vehicle;
    _model = TextEditingController(text: vehicle?.model ?? '');
    _licensePlate = TextEditingController(text: vehicle?.licensePlate ?? '');
    _year = TextEditingController(text: vehicle?.year?.toString() ?? '');
    _brandId = vehicle?.vehicleBrandId;
    _fuelTypeId = vehicle?.fuelTypeId;
    _imageBase64 = vehicle?.imageBase64;
    _loadOptions();
  }

  @override
  void dispose() {
    _model.dispose();
    _licensePlate.dispose();
    _year.dispose();
    super.dispose();
  }

  Future<void> _loadOptions() async {
    try {
      final fuelTypeProvider = context.read<FuelTypeProvider>();
      final brands = await context.read<VehicleBrandProvider>().get(filter: {'pageSize': 1000});
      final fuelTypes = await fuelTypeProvider.get(filter: {'pageSize': 1000});
      if (mounted) {
        setState(() {
          _brands = brands.items ?? [];
          _fuelTypes = fuelTypes.items ?? [];
        });
      }
    } on ApiClientException catch (e) {
      if (mounted) {
        setState(() {
          _brands = [];
          _fuelTypes = [];
          _generalError = e.message;
        });
      }
    }
  }

  Future<void> _pickPhoto(AppLocalizations l10n) async {
    final file = await FilePicker.pickFile(type: FileType.image);
    if (file == null) return;

    final bytes = await file.readAsBytes();
    setState(() {
      _photoError = bytes.length > _maxPhotoBytes ? l10n.photoTooLarge : null;
      if (_photoError == null) _imageBase64 = base64Encode(bytes);
    });
  }

  Future<ReplacementVehicle?> _save() async {
    setState(() => _generalError = null);
    final request = {
      'vehicleBrandId': _brandId,
      'model': _model.text.trim(),
      'licensePlate': _licensePlate.text.trim(),
      'fuelTypeId': _fuelTypeId,
      'year': int.parse(_year.text.trim()),
      'imageBase64': _imageBase64,
    };
    final provider = context.read<ReplacementVehicleProvider>();

    try {
      return widget.vehicle == null ? await provider.insert(request) : await provider.update(widget.vehicle!.id!, request);
    } on ApiClientException catch (e) {
      final message = _serverErrors.apply(e, _formKey.currentState!);
      setState(() {
        // The photo has no form field, so its message is shown next to the photo instead of above the buttons.
        _photoError = _serverErrors.of('imageBase64');
        _generalError = _photoError != null && message == e.message ? null : message;
      });
      return null;
    }
  }

  Widget _photoSection(AppLocalizations l10n) {
    return Row(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        VehiclePhoto(imageBase64: _imageBase64, width: 160, height: 110),
        const SizedBox(width: 16),
        Expanded(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              OutlinedButton.icon(
                onPressed: () => _pickPhoto(l10n),
                icon: const Icon(Icons.photo_outlined),
                label: Text(l10n.choosePhoto),
              ),
              if (_imageBase64 != null)
                TextButton.icon(
                  onPressed: () => setState(() => _imageBase64 = null),
                  icon: const Icon(Icons.close, color: AppColors.danger),
                  label: Text(l10n.removePhoto, style: const TextStyle(color: AppColors.danger)),
                ),
              if (_photoError != null)
                Padding(
                  padding: const EdgeInsets.only(top: 6),
                  child: Text(_photoError!, style: TextStyle(color: Theme.of(context).colorScheme.error, fontSize: 12)),
                ),
            ],
          ),
        ),
      ],
    );
  }

  static Widget _pair(Widget first, Widget second) {
    return Row(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [Expanded(child: first), const SizedBox(width: 16), Expanded(child: second)],
    );
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);
    final brands = _brands;
    final fuelTypes = _fuelTypes;
    final maxYear = DateTime.now().year + 1;
    const gap = SizedBox(height: 16);

    return FormDialog<ReplacementVehicle>(
      title: widget.vehicle == null ? l10n.replacementVehicleAdd : l10n.replacementVehicleEdit,
      formKey: _formKey,
      generalError: _generalError,
      onSave: _save,
      width: 560,
      children: brands == null || fuelTypes == null
          ? [const Center(child: CircularProgressIndicator())]
          : [
              _photoSection(l10n),
              gap,
              _pair(
                DropdownButtonFormField<int>(
                  initialValue: brands.any((b) => b.id == _brandId) ? _brandId : null,
                  isExpanded: true,
                  decoration: InputDecoration(labelText: l10n.vehicleBrand),
                  items: brands.map((b) => DropdownMenuItem<int>(value: b.id, child: Text(b.name ?? ''))).toList(),
                  onChanged: (value) {
                    _brandId = value;
                    _serverErrors.clear('vehicleBrandId');
                  },
                  validator: (value) => value == null ? l10n.selectVehicleBrand : _serverErrors.of('vehicleBrandId'),
                ),
                TextFormField(
                  controller: _model,
                  decoration: InputDecoration(labelText: l10n.model, hintText: l10n.modelExample),
                  onChanged: (_) => _serverErrors.clear('model'),
                  validator: (v) => Validators.required(l10n, v, l10n.model, maxLength: 50) ?? _serverErrors.of('model'),
                ),
              ),
              gap,
              _pair(
                TextFormField(
                  controller: _licensePlate,
                  decoration: InputDecoration(labelText: l10n.licensePlate, hintText: l10n.licensePlateHint),
                  onChanged: (_) => _serverErrors.clear('licensePlate'),
                  validator: (v) => Validators.licensePlate(l10n, v, l10n.licensePlate) ?? _serverErrors.of('licensePlate'),
                ),
                DropdownButtonFormField<int>(
                  initialValue: fuelTypes.any((f) => f.id == _fuelTypeId) ? _fuelTypeId : null,
                  isExpanded: true,
                  decoration: InputDecoration(labelText: l10n.fuelType),
                  items: fuelTypes.map((f) => DropdownMenuItem<int>(value: f.id, child: Text(f.name ?? ''))).toList(),
                  onChanged: (value) {
                    _fuelTypeId = value;
                    _serverErrors.clear('fuelTypeId');
                  },
                  validator: (value) => value == null ? l10n.selectFuelType : _serverErrors.of('fuelTypeId'),
                ),
              ),
              gap,
              SizedBox(
                width: 260,
                child: TextFormField(
                  controller: _year,
                  keyboardType: TextInputType.number,
                  decoration: InputDecoration(labelText: l10n.year),
                  onChanged: (_) => _serverErrors.clear('year'),
                  validator: (v) {
                    final year = int.tryParse((v ?? '').trim());
                    if (year == null || year < 1950 || year > maxYear) return l10n.validationYear('$maxYear');
                    return _serverErrors.of('year');
                  },
                ),
              ),
            ],
    );
  }
}
