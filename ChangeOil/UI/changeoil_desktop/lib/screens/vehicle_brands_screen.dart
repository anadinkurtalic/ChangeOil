import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../layouts/master_screen.dart';
import '../models/vehicle_brand.dart';
import '../models/search_result.dart';
import '../providers/vehicle_brand_provider.dart';
import '../utils/api_client_exception.dart';
import '../utils/messages.dart';
import '../utils/server_field_errors.dart';
import '../utils/validators.dart';
import '../widgets/form_dialog.dart';
import '../widgets/paged_list_view.dart';
import '../widgets/search_field.dart';

class VehicleBrandsScreen extends StatefulWidget {
  const VehicleBrandsScreen({super.key});

  @override
  State<VehicleBrandsScreen> createState() => _VehicleBrandsScreenState();
}

class _VehicleBrandsScreenState extends State<VehicleBrandsScreen> {
  final _listKey = GlobalKey<PagedListViewState<VehicleBrand>>();
  final _nameController = TextEditingController();
  late final VehicleBrandProvider _provider;

  @override
  void initState() {
    super.initState();
    _provider = context.read<VehicleBrandProvider>();
  }

  @override
  void dispose() {
    _nameController.dispose();
    super.dispose();
  }

  Future<SearchResult<VehicleBrand>> _fetch(Map<String, dynamic> paging) {
    final name = _nameController.text.trim();
    return _provider.get(filter: {...paging, if (name.isNotEmpty) 'name': name});
  }

  void _search() => _listKey.currentState?.reload(resetPage: true);

  Future<bool> _openForm([VehicleBrand? item]) async {
    final saved = await showDialog<VehicleBrand>(
      context: context,
      barrierDismissible: false,
      builder: (_) => VehicleBrandFormDialog(vehicleBrand: item),
    );
    if (saved == null || !mounted) return false;

    final l10n = AppLocalizations.of(context);

    showSuccessMessage(
      context,
      item == null
          ? l10n.vehicleBrandAdded(saved.name ?? '')
          : l10n.vehicleBrandUpdated(saved.name ?? ''),
    );
    return true;
  }

  Future<String> _delete(VehicleBrand item) async {
    final l10n = AppLocalizations.of(context);
    await _provider.remove(item.id!);
    return l10n.vehicleBrandDeleted(item.name ?? '');
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);

    return MasterScreen(
      title: l10n.vehicleBrandListTitle,
      child: PagedListView<VehicleBrand>(
        key: _listKey,
        fetch: _fetch,
        columns: [ListColumn(l10n.name, (c) => Text(c.name ?? ''))],
        filters: Row(
          children: [
            SearchField(
              controller: _nameController,
              label: l10n.searchByName,
              onSearch: _search,
            ),
          ],
        ),
        addLabel: l10n.vehicleBrandAdd,
        onAdd: _openForm,
        onEdit: _openForm,
        onDelete: _delete,
        deleteConfirmMessage: (c) => l10n.vehicleBrandDeleteConfirm(c.name ?? ''),
      ),
    );
  }
}

class VehicleBrandFormDialog extends StatefulWidget {
  const VehicleBrandFormDialog({super.key, this.vehicleBrand});

  /// The vehicle brand to edit, or null to add a new one.
  final VehicleBrand? vehicleBrand;

  @override
  State<VehicleBrandFormDialog> createState() => _VehicleBrandFormDialogState();
}

class _VehicleBrandFormDialogState extends State<VehicleBrandFormDialog> {
  final _formKey = GlobalKey<FormState>();
  final _serverErrors = ServerFieldErrors();
  late final TextEditingController _nameController;
  String? _generalError;

  @override
  void initState() {
    super.initState();
    _nameController = TextEditingController(text: widget.vehicleBrand?.name ?? '');
  }

  @override
  void dispose() {
    _nameController.dispose();
    super.dispose();
  }

  Future<VehicleBrand?> _save() async {
    setState(() => _generalError = null);

    final request = {'name': _nameController.text.trim()};
    final provider = context.read<VehicleBrandProvider>();

    try {
      return widget.vehicleBrand == null
          ? await provider.insert(request)
          : await provider.update(widget.vehicleBrand!.id!, request);
    } on ApiClientException catch (e) {
      setState(() {
        _serverErrors.setAll(e.fieldErrors);
        _generalError = e.fieldErrors.isEmpty ? e.message : null;
      });
      _formKey.currentState!.validate();
      return null;
    }
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);

    return FormDialog<VehicleBrand>(
      title: widget.vehicleBrand == null ? l10n.vehicleBrandAdd : l10n.vehicleBrandEdit,
      formKey: _formKey,
      generalError: _generalError,
      onSave: _save,
      children: [
        TextFormField(
          controller: _nameController,
          autofocus: true,
          decoration: InputDecoration(labelText: l10n.name),
          onChanged: (_) => _serverErrors.clear('name'),
          validator: (value) =>
              Validators.name(
                l10n,
                value,
                l10n.vehicleBrandNameLabel,
                example: l10n.vehicleBrandExample,
                allowDigits: true,
              ) ??
              _serverErrors.of('name'),
        ),
      ],
    );
  }
}
