import 'dart:convert';

import 'package:file_picker/file_picker.dart';
import 'package:flutter/material.dart';
import 'package:flutter_form_builder/flutter_form_builder.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../layouts/master_screen.dart';
import '../models/fuel_type.dart';
import '../models/vehicle.dart';
import '../models/vehicle_brand.dart';
import '../providers/fuel_type_provider.dart';
import '../providers/vehicle_brand_provider.dart';
import '../providers/vehicle_provider.dart';
import '../utils/api_client_exception.dart';
import '../utils/validators.dart';
import '../widgets/vehicle_photo.dart';

/// Adds a new vehicle or edits (and deletes) an existing one. Returns true to the list when something changed.
class VehicleFormScreen extends StatefulWidget {
  const VehicleFormScreen({super.key, this.vehicle});

  /// Null when adding a new vehicle.
  final Vehicle? vehicle;

  @override
  State<VehicleFormScreen> createState() => _VehicleFormScreenState();
}

class _VehicleFormScreenState extends State<VehicleFormScreen> {
  static const _maxImageBytes = 2 * 1024 * 1024;

  final _formKey = GlobalKey<FormBuilderState>();

  List<VehicleBrand>? _brands;
  List<FuelType>? _fuelTypes;
  String? _imageBase64;
  String? _errorMessage;
  bool _isSaving = false;

  bool get _isEdit => widget.vehicle != null;

  @override
  void initState() {
    super.initState();
    _imageBase64 = widget.vehicle?.imageBase64;
    _loadLists();
  }

  Future<void> _loadLists() async {
    try {
      final brands = await context.read<VehicleBrandProvider>().get(filter: {'pageSize': 1000});
      if (!mounted) return;
      final fuelTypes = await context.read<FuelTypeProvider>().get(filter: {'pageSize': 1000});
      if (!mounted) return;
      setState(() {
        _brands = brands.items ?? [];
        _fuelTypes = fuelTypes.items ?? [];
      });
    } on ApiClientException catch (e) {
      if (mounted) setState(() => _errorMessage = e.message);
    }
  }

  Future<void> _pickImage(AppLocalizations l10n) async {
    final file = await FilePicker.pickFile(type: FileType.image);
    if (file == null) return;

    final bytes = await file.readAsBytes();
    if (bytes.length > _maxImageBytes) {
      setState(() => _errorMessage = l10n.imageTooLarge(2));
      return;
    }
    setState(() {
      _imageBase64 = base64Encode(bytes);
      _errorMessage = null;
    });
  }

  Future<void> _save(AppLocalizations l10n) async {
    if (!_formKey.currentState!.saveAndValidate()) {
      return;
    }

    final values = _formKey.currentState!.value;
    final request = {
      'vehicleBrandId': values['vehicleBrandId'],
      'model': (values['model'] as String).trim(),
      'licensePlate': (values['licensePlate'] as String).trim().toUpperCase(),
      'fuelTypeId': values['fuelTypeId'],
      'year': int.parse((values['year'] as String).trim()),
      'imageBase64': _imageBase64,
    };

    setState(() {
      _isSaving = true;
      _errorMessage = null;
    });

    try {
      final provider = context.read<VehicleProvider>();
      if (_isEdit) {
        await provider.update(widget.vehicle!.id!, request);
      } else {
        await provider.insert(request);
      }

      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(l10n.vehicleSaved)));
      Navigator.pop(context, true);
    } on ApiClientException catch (e) {
      if (!mounted) return;
      // Every field shows its own message; anything else (e.g. the picture) is shown above the button.
      var shownByField = false;
      for (final entry in e.fieldErrors.entries) {
        final field = _formKey.currentState!.fields[entry.key];
        if (field != null) {
          field.invalidate(entry.value);
          shownByField = true;
        }
      }
      setState(() => _errorMessage = shownByField ? null : e.message);
    } finally {
      if (mounted) setState(() => _isSaving = false);
    }
  }

  Future<void> _delete(AppLocalizations l10n) async {
    final vehicle = widget.vehicle!;
    final confirmed = await showDialog<bool>(
      context: context,
      builder: (dialogContext) => AlertDialog(
        title: Text(l10n.deleteVehicle),
        content: Text(l10n.deleteVehicleConfirm(vehicle.name, vehicle.licensePlate ?? '')),
        actions: [
          TextButton(onPressed: () => Navigator.pop(dialogContext, false), child: Text(l10n.cancel)),
          FilledButton(
            style: FilledButton.styleFrom(backgroundColor: Theme.of(context).colorScheme.error),
            onPressed: () => Navigator.pop(dialogContext, true),
            child: Text(l10n.delete),
          ),
        ],
      ),
    );
    if (confirmed != true || !mounted) return;

    try {
      await context.read<VehicleProvider>().remove(vehicle.id!);
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(l10n.vehicleDeleted)));
      Navigator.pop(context, true);
    } on ApiClientException catch (e) {
      if (mounted) setState(() => _errorMessage = e.message);
    }
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);
    final vehicle = widget.vehicle;
    final brands = _brands;
    final fuelTypes = _fuelTypes;

    return MasterScreen(
      title: _isEdit ? l10n.editVehicle : l10n.addVehicle,
      actions: [
        if (_isEdit)
          IconButton(
            tooltip: l10n.deleteVehicle,
            onPressed: _isSaving ? null : () => _delete(l10n),
            icon: const Icon(Icons.delete_outline),
          ),
      ],
      child: brands == null || fuelTypes == null
          ? Center(
              child: _errorMessage != null
                  ? Padding(padding: const EdgeInsets.all(24), child: Text(_errorMessage!))
                  : const CircularProgressIndicator(),
            )
          : SingleChildScrollView(
              padding: const EdgeInsets.all(16),
              child: Card(
                child: Padding(
                  padding: const EdgeInsets.all(16),
                  child: FormBuilder(
                    key: _formKey,
                    initialValue: {
                      'vehicleBrandId': vehicle?.vehicleBrandId,
                      'model': vehicle?.model,
                      'licensePlate': vehicle?.licensePlate,
                      'fuelTypeId': vehicle?.fuelTypeId,
                      'year': vehicle?.year?.toString(),
                    },
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.stretch,
                      children: [
                        Center(
                          child: InkWell(
                            onTap: () => _pickImage(l10n),
                            borderRadius: BorderRadius.circular(10),
                            child: VehiclePhoto(imageBase64: _imageBase64, width: 220, height: 140),
                          ),
                        ),
                        const SizedBox(height: 4),
                        Row(
                          mainAxisAlignment: MainAxisAlignment.center,
                          children: [
                            TextButton.icon(
                              onPressed: () => _pickImage(l10n),
                              icon: const Icon(Icons.photo_outlined),
                              label: Text(_imageBase64 == null ? l10n.addPhoto : l10n.changePhoto),
                            ),
                            if (_imageBase64 != null)
                              TextButton(
                                onPressed: () => setState(() => _imageBase64 = null),
                                child: Text(l10n.removePhoto),
                              ),
                          ],
                        ),
                        FormBuilderDropdown<int>(
                          name: 'vehicleBrandId',
                          decoration: InputDecoration(labelText: l10n.vehicleBrand),
                          items: [
                            for (final brand in brands)
                              DropdownMenuItem(value: brand.id, child: Text(brand.name ?? '')),
                          ],
                          validator: (value) => value == null ? l10n.selectVehicleBrand : null,
                        ),
                        const SizedBox(height: 12),
                        FormBuilderTextField(
                          name: 'model',
                          decoration: InputDecoration(labelText: l10n.vehicleModel, hintText: l10n.vehicleModelHint),
                          validator: (value) => Validators.required(l10n, value, l10n.vehicleModel, maxLength: 50),
                        ),
                        const SizedBox(height: 12),
                        FormBuilderTextField(
                          name: 'licensePlate',
                          textCapitalization: TextCapitalization.characters,
                          decoration: InputDecoration(labelText: l10n.licensePlate, hintText: 'A12-B-345'),
                          validator: (value) => Validators.licensePlate(l10n, value),
                        ),
                        const SizedBox(height: 12),
                        FormBuilderDropdown<int>(
                          name: 'fuelTypeId',
                          decoration: InputDecoration(labelText: l10n.fuelType),
                          items: [
                            for (final fuelType in fuelTypes)
                              DropdownMenuItem(value: fuelType.id, child: Text(fuelType.name ?? '')),
                          ],
                          validator: (value) => value == null ? l10n.selectFuelType : null,
                        ),
                        const SizedBox(height: 12),
                        FormBuilderTextField(
                          name: 'year',
                          keyboardType: TextInputType.number,
                          decoration: InputDecoration(labelText: l10n.year),
                          validator: (value) => Validators.year(l10n, value),
                        ),
                        if (_errorMessage != null) ...[
                          const SizedBox(height: 12),
                          Text(_errorMessage!, style: TextStyle(color: Theme.of(context).colorScheme.error)),
                        ],
                        const SizedBox(height: 24),
                        FilledButton(
                          onPressed: _isSaving ? null : () => _save(l10n),
                          child: _isSaving
                              ? const SizedBox(width: 20, height: 20, child: CircularProgressIndicator(strokeWidth: 2))
                              : Text(l10n.save),
                        ),
                      ],
                    ),
                  ),
                ),
              ),
            ),
    );
  }
}
