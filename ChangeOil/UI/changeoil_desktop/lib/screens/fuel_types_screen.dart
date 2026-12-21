import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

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

    showSuccessMessage(
      context,
      item == null
          ? "Fuel type '${saved.name}' added successfully."
          : "Fuel type '${saved.name}' updated successfully.",
    );
    return true;
  }

  Future<String> _delete(FuelType item) async {
    await _provider.remove(item.id!);
    return "Fuel type '${item.name}' deleted successfully.";
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: 'Fuel types',
      child: PagedListView<FuelType>(
        key: _listKey,
        fetch: _fetch,
        columns: [ListColumn('Name', (c) => Text(c.name ?? ''))],
        filters: Row(
          children: [
            SearchField(
              controller: _nameController,
              label: 'Search by name',
              onSearch: _search,
            ),
          ],
        ),
        addLabel: 'Add fuel type',
        onAdd: _openForm,
        onEdit: _openForm,
        onDelete: _delete,
        deleteConfirmMessage: (c) => "Are you sure you want to delete fuel type '${c.name}'?",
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
  late final TextEditingController _nameController;
  String? _generalError;

  @override
  void initState() {
    super.initState();
    _nameController = TextEditingController(text: widget.fuelType?.name ?? '');
  }

  @override
  void dispose() {
    _nameController.dispose();
    super.dispose();
  }

  Future<FuelType?> _save() async {
    setState(() => _generalError = null);

    final request = {'name': _nameController.text.trim()};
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
    return FormDialog<FuelType>(
      title: widget.fuelType == null ? 'Add fuel type' : 'Edit fuel type',
      formKey: _formKey,
      generalError: _generalError,
      onSave: _save,
      children: [
        TextFormField(
          controller: _nameController,
          autofocus: true,
          decoration: const InputDecoration(
            labelText: 'Name',
            border: OutlineInputBorder(),
          ),
          onChanged: (_) => _serverErrors.clear('name'),
          validator: (value) =>
              Validators.name(value, 'Fuel type name', example: 'Plug-in hybrid') ??
              _serverErrors.of('name'),
        ),
      ],
    );
  }
}
