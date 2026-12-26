import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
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

    final l10n = AppLocalizations.of(context);

    showSuccessMessage(
      context,
      item == null
          ? l10n.serviceCategoryAdded(saved.name ?? '')
          : l10n.serviceCategoryUpdated(saved.name ?? ''),
    );
    return true;
  }

  Future<String> _delete(ServiceCategory item) async {
    final l10n = AppLocalizations.of(context);
    await _provider.remove(item.id!);
    return l10n.serviceCategoryDeleted(item.name ?? '');
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);

    return MasterScreen(
      title: l10n.serviceCategoryListTitle,
      child: PagedListView<ServiceCategory>(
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
        addLabel: l10n.serviceCategoryAdd,
        onAdd: _openForm,
        onEdit: _openForm,
        onDelete: _delete,
        deleteConfirmMessage: (c) => l10n.serviceCategoryDeleteConfirm(c.name ?? ''),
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
  late final TextEditingController _nameEnController;
  late final TextEditingController _nameBsController;
  String? _generalError;

  @override
  void initState() {
    super.initState();
    _nameEnController = TextEditingController(text: widget.serviceCategory?.nameEn ?? '');
    _nameBsController = TextEditingController(text: widget.serviceCategory?.nameBs ?? '');
  }

  @override
  void dispose() {
    _nameEnController.dispose();
    _nameBsController.dispose();
    super.dispose();
  }

  Future<ServiceCategory?> _save() async {
    setState(() => _generalError = null);

    final request = {
      'nameEn': _nameEnController.text.trim(),
      'nameBs': _nameBsController.text.trim(),
    };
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
    final l10n = AppLocalizations.of(context);

    return FormDialog<ServiceCategory>(
      title: widget.serviceCategory == null ? l10n.serviceCategoryAdd : l10n.serviceCategoryEdit,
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
                example: l10n.serviceCategoryExampleEn,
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
                example: l10n.serviceCategoryExampleBs,
              ) ??
              _serverErrors.of('nameBs'),
        ),
      ],
    );
  }
}
