import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../layouts/master_screen.dart';
import '../models/fuel_type.dart';
import '../models/search_result.dart';
import '../providers/fuel_type_provider.dart';
import '../utils/api_client_exception.dart';
import '../utils/messages.dart';
import '../utils/server_field_errors.dart';
import '../utils/validators.dart';
import '../widgets/form_dialog.dart';
import '../widgets/paged_list_view.dart';
import '../widgets/search_field.dart';

class FuelTypesScreen extends StatefulWidget {
  const FuelTypesScreen({super.key});

  @override
  State<FuelTypesScreen> createState() => _FuelTypesScreenState();
}

class _FuelTypesScreenState extends State<FuelTypesScreen> {
  final _listKey = GlobalKey<PagedListViewState<FuelType>>();
  final _nameController = TextEditingController();
  late final FuelTypeProvider _provider;

  @override
  void initState() {
    super.initState();
    _provider = context.read<FuelTypeProvider>();
  }

  @override
  void dispose() {
    _nameController.dispose();
    super.dispose();
  }

  Future<SearchResult<FuelType>> _fetch(Map<String, dynamic> paging) {
    final name = _nameController.text.trim();
    return _provider.get(filter: {...paging, if (name.isNotEmpty) 'name': name});
  }

  void _search() => _listKey.currentState?.reload(resetPage: true);

  Future<bool> _openForm([FuelType? item]) async {
    final saved = await showDialog<FuelType>(
      context: context,
      barrierDismissible: false,
      builder: (_) => FuelTypeFormDialog(fuelType: item),
    );
    if (saved == null || !mounted) return false;

    final l10n = AppLocalizations.of(context);

    showSuccessMessage(
      context,
      item == null
          ? l10n.fuelTypeAdded(saved.name ?? '')
          : l10n.fuelTypeUpdated(saved.name ?? ''),
    );
    return true;
  }

  Future<String> _delete(FuelType item) async {
    final l10n = AppLocalizations.of(context);
    await _provider.remove(item.id!);
    return l10n.fuelTypeDeleted(item.name ?? '');
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);

    return MasterScreen(
      title: l10n.fuelTypeListTitle,
      child: PagedListView<FuelType>(
        key: _listKey,
        fetch: _fetch,
        columns: [
          ListColumn(l10n.nameEn, (c) => Text(c.nameEn ?? '')),
          ListColumn(l10n.nameBs, (c) => Text(c.nameBs ?? '')),
        ],
        filters: Row(
          children: [
            SearchField(
              controller: _nameController,
              label: l10n.searchByName,
              onSearch: _search,
            ),
          ],
        ),
        addLabel: l10n.fuelTypeAdd,
        onAdd: _openForm,
        onEdit: _openForm,
        onDelete: _delete,
        deleteConfirmMessage: (c) => l10n.fuelTypeDeleteConfirm(c.name ?? ''),
      ),
    );
  }
}

class FuelTypeFormDialog extends StatefulWidget {
  const FuelTypeFormDialog({super.key, this.fuelType});

  /// The fuel type to edit, or null to add a new one.
  final FuelType? fuelType;

  @override
  State<FuelTypeFormDialog> createState() => _FuelTypeFormDialogState();
}

class _FuelTypeFormDialogState extends State<FuelTypeFormDialog> {
  final _formKey = GlobalKey<FormState>();
  final _serverErrors = ServerFieldErrors();
  late final TextEditingController _nameEnController;
  late final TextEditingController _nameBsController;
  String? _generalError;

  @override
  void initState() {
    super.initState();
    _nameEnController = TextEditingController(text: widget.fuelType?.nameEn ?? '');
    _nameBsController = TextEditingController(text: widget.fuelType?.nameBs ?? '');
  }

  @override
  void dispose() {
    _nameEnController.dispose();
    _nameBsController.dispose();
    super.dispose();
  }

  Future<FuelType?> _save() async {
    setState(() => _generalError = null);

    final request = {
      'nameEn': _nameEnController.text.trim(),
      'nameBs': _nameBsController.text.trim(),
    };
    final provider = context.read<FuelTypeProvider>();

    try {
      return widget.fuelType == null
          ? await provider.insert(request)
          : await provider.update(widget.fuelType!.id!, request);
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

    return FormDialog<FuelType>(
      title: widget.fuelType == null ? l10n.fuelTypeAdd : l10n.fuelTypeEdit,
      formKey: _formKey,
      generalError: _generalError,
      onSave: _save,
      children: [
        TextFormField(
          controller: _nameEnController,
          autofocus: true,
          decoration: InputDecoration(labelText: l10n.nameEn),
          onChanged: (_) => _serverErrors.clear('nameEn'),
          validator: (value) =>
              Validators.name(
                l10n,
                value,
                l10n.nameEn,
                example: l10n.fuelTypeExampleEn,
              ) ??
              _serverErrors.of('nameEn'),
        ),
        const SizedBox(height: 16),
        TextFormField(
          controller: _nameBsController,
          decoration: InputDecoration(labelText: l10n.nameBs),
          onChanged: (_) => _serverErrors.clear('nameBs'),
          validator: (value) =>
              Validators.name(
                l10n,
                value,
                l10n.nameBs,
                example: l10n.fuelTypeExampleBs,
              ) ??
              _serverErrors.of('nameBs'),
        ),
      ],
    );
  }
}
