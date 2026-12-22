import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../layouts/master_screen.dart';
import '../models/service_category.dart';
import '../models/search_result.dart';
import '../providers/service_category_provider.dart';
import '../utils/api_client_exception.dart';
import '../utils/messages.dart';
import '../utils/server_field_errors.dart';
import '../utils/validators.dart';
import '../widgets/form_dialog.dart';
import '../widgets/paged_list_view.dart';
import '../widgets/search_field.dart';

class ServiceCategoriesScreen extends StatefulWidget {
  const ServiceCategoriesScreen({super.key});

  @override
  State<ServiceCategoriesScreen> createState() => _ServiceCategoriesScreenState();
}

class _ServiceCategoriesScreenState extends State<ServiceCategoriesScreen> {
  final _listKey = GlobalKey<PagedListViewState<ServiceCategory>>();
  final _nameController = TextEditingController();
  late final ServiceCategoryProvider _provider;

  @override
  void initState() {
    super.initState();
    _provider = context.read<ServiceCategoryProvider>();
  }

  @override
  void dispose() {
    _nameController.dispose();
    super.dispose();
  }

  Future<SearchResult<ServiceCategory>> _fetch(Map<String, dynamic> paging) {
    final name = _nameController.text.trim();
    return _provider.get(filter: {...paging, if (name.isNotEmpty) 'name': name});
  }

  void _search() => _listKey.currentState?.reload(resetPage: true);

  Future<bool> _openForm([ServiceCategory? item]) async {
    final saved = await showDialog<ServiceCategory>(
      context: context,
      barrierDismissible: false,
      builder: (_) => ServiceCategoryFormDialog(serviceCategory: item),
    );
    if (saved == null || !mounted) return false;

    showSuccessMessage(
      context,
      item == null
          ? "Service category '${saved.name}' added successfully."
          : "Service category '${saved.name}' updated successfully.",
    );
    return true;
  }

  Future<String> _delete(ServiceCategory item) async {
    await _provider.remove(item.id!);
    return "Service category '${item.name}' deleted successfully.";
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: 'Service categories',
      child: PagedListView<ServiceCategory>(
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
        addLabel: 'Add service category',
        onAdd: _openForm,
        onEdit: _openForm,
        onDelete: _delete,
        deleteConfirmMessage: (c) => "Are you sure you want to delete service category '${c.name}'?",
      ),
    );
  }
}

class ServiceCategoryFormDialog extends StatefulWidget {
  const ServiceCategoryFormDialog({super.key, this.serviceCategory});

  /// The service category to edit, or null to add a new one.
  final ServiceCategory? serviceCategory;

  @override
  State<ServiceCategoryFormDialog> createState() => _ServiceCategoryFormDialogState();
}

class _ServiceCategoryFormDialogState extends State<ServiceCategoryFormDialog> {
  final _formKey = GlobalKey<FormState>();
  final _serverErrors = ServerFieldErrors();
  late final TextEditingController _nameController;
  String? _generalError;

  @override
  void initState() {
    super.initState();
    _nameController = TextEditingController(text: widget.serviceCategory?.name ?? '');
  }

  @override
  void dispose() {
    _nameController.dispose();
    super.dispose();
  }

  Future<ServiceCategory?> _save() async {
    setState(() => _generalError = null);

    final request = {'name': _nameController.text.trim()};
    final provider = context.read<ServiceCategoryProvider>();

    try {
      return widget.serviceCategory == null
          ? await provider.insert(request)
          : await provider.update(widget.serviceCategory!.id!, request);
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
    return FormDialog<ServiceCategory>(
      title: widget.serviceCategory == null ? 'Add service category' : 'Edit service category',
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
              Validators.name(value, 'Service category name', example: 'Air conditioning') ??
              _serverErrors.of('name'),
        ),
      ],
    );
  }
}
