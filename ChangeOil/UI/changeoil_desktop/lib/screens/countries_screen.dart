import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../layouts/master_screen.dart';
import '../models/country.dart';
import '../models/search_result.dart';
import '../providers/country_provider.dart';
import '../utils/api_client_exception.dart';
import '../utils/messages.dart';
import '../utils/server_field_errors.dart';
import '../utils/validators.dart';
import '../widgets/form_dialog.dart';
import '../widgets/paged_list_view.dart';
import '../widgets/search_field.dart';

class CountriesScreen extends StatefulWidget {
  const CountriesScreen({super.key});

  @override
  State<CountriesScreen> createState() => _CountriesScreenState();
}

class _CountriesScreenState extends State<CountriesScreen> {
  final _listKey = GlobalKey<PagedListViewState<Country>>();
  final _nameController = TextEditingController();
  late final CountryProvider _provider;

  @override
  void initState() {
    super.initState();
    _provider = context.read<CountryProvider>();
  }

  @override
  void dispose() {
    _nameController.dispose();
    super.dispose();
  }

  Future<SearchResult<Country>> _fetch(Map<String, dynamic> paging) {
    final name = _nameController.text.trim();
    return _provider.get(filter: {...paging, if (name.isNotEmpty) 'name': name});
  }

  void _search() => _listKey.currentState?.reload(resetPage: true);

  Future<bool> _openForm([Country? country]) async {
    final saved = await showDialog<Country>(
      context: context,
      barrierDismissible: false,
      builder: (_) => CountryFormDialog(country: country),
    );
    if (saved == null || !mounted) return false;

    final l10n = AppLocalizations.of(context);

    showSuccessMessage(
      context,
      country == null
          ? l10n.countryAdded(saved.name ?? '')
          : l10n.countryUpdated(saved.name ?? ''),
    );
    return true;
  }

  Future<String> _delete(Country country) async {
    final l10n = AppLocalizations.of(context);
    await _provider.remove(country.id!);
    return l10n.countryDeleted(country.name ?? '');
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);

    return MasterScreen(
      title: l10n.countryListTitle,
      child: PagedListView<Country>(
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
        addLabel: l10n.countryAdd,
        onAdd: _openForm,
        onEdit: _openForm,
        onDelete: _delete,
        deleteConfirmMessage: (c) => l10n.countryDeleteConfirm(c.name ?? ''),
      ),
    );
  }
}

class CountryFormDialog extends StatefulWidget {
  const CountryFormDialog({super.key, this.country});

  /// The country to edit, or null to add a new one.
  final Country? country;

  @override
  State<CountryFormDialog> createState() => _CountryFormDialogState();
}

class _CountryFormDialogState extends State<CountryFormDialog> {
  final _formKey = GlobalKey<FormState>();
  final _serverErrors = ServerFieldErrors();
  late final TextEditingController _nameEnController;
  late final TextEditingController _nameBsController;
  String? _generalError;

  @override
  void initState() {
    super.initState();
    _nameEnController = TextEditingController(text: widget.country?.nameEn ?? '');
    _nameBsController = TextEditingController(text: widget.country?.nameBs ?? '');
  }

  @override
  void dispose() {
    _nameEnController.dispose();
    _nameBsController.dispose();
    super.dispose();
  }

  Future<Country?> _save() async {
    setState(() => _generalError = null);

    final request = {
      'nameEn': _nameEnController.text.trim(),
      'nameBs': _nameBsController.text.trim(),
    };
    final provider = context.read<CountryProvider>();

    try {
      return widget.country == null
          ? await provider.insert(request)
          : await provider.update(widget.country!.id!, request);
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

    return FormDialog<Country>(
      title: widget.country == null ? l10n.countryAdd : l10n.countryEdit,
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
                example: l10n.countryExampleEn,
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
                example: l10n.countryExampleBs,
              ) ??
              _serverErrors.of('nameBs'),
        ),
      ],
    );
  }
}
