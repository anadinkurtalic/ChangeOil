import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../layouts/master_screen.dart';
import '../models/city.dart';
import '../models/country.dart';
import '../models/search_result.dart';
import '../providers/city_provider.dart';
import '../providers/country_provider.dart';
import '../utils/api_client_exception.dart';
import '../utils/messages.dart';
import '../utils/server_field_errors.dart';
import '../utils/validators.dart';
import '../widgets/form_dialog.dart';
import '../widgets/paged_list_view.dart';
import '../widgets/search_field.dart';

/// Loads all countries for dropdowns (the list of countries is short, so one request is enough).
Future<List<Country>> _loadCountries(BuildContext context) async {
  final result = await context.read<CountryProvider>().get(filter: {'pageSize': 1000});
  return result.items ?? [];
}

class CitiesScreen extends StatefulWidget {
  const CitiesScreen({super.key});

  @override
  State<CitiesScreen> createState() => _CitiesScreenState();
}

class _CitiesScreenState extends State<CitiesScreen> {
  final _listKey = GlobalKey<PagedListViewState<City>>();
  final _nameController = TextEditingController();
  late final CityProvider _provider;
  List<Country> _countries = [];
  int? _countryId;

  Locale? _locale;

  @override
  void initState() {
    super.initState();
    _provider = context.read<CityProvider>();
  }

  @override
  void didChangeDependencies() {
    super.didChangeDependencies();
    // Country names are translated by the API, so the filter is loaded again when the language changes.
    final locale = Localizations.localeOf(context);
    if (_locale != locale) {
      _locale = locale;
      _loadCountryFilter();
    }
  }

  @override
  void dispose() {
    _nameController.dispose();
    super.dispose();
  }

  Future<void> _loadCountryFilter() async {
    try {
      final countries = await _loadCountries(context);
      if (mounted) {
        setState(() => _countries = countries);
      }
    } on ApiClientException catch (e) {
      if (mounted) {
        showErrorMessage(context, e.message);
      }
    }
  }

  Future<SearchResult<City>> _fetch(Map<String, dynamic> paging) {
    final name = _nameController.text.trim();
    return _provider.get(
      filter: {
        ...paging,
        if (name.isNotEmpty) 'name': name,
        if (_countryId != null) 'countryId': _countryId,
      },
    );
  }

  void _search() => _listKey.currentState?.reload(resetPage: true);

  Future<bool> _openForm([City? city]) async {
    final saved = await showDialog<City>(
      context: context,
      barrierDismissible: false,
      builder: (_) => CityFormDialog(city: city),
    );
    if (saved == null || !mounted) return false;

    final l10n = AppLocalizations.of(context);
    showSuccessMessage(
      context,
      city == null ? l10n.cityAdded(saved.name ?? '') : l10n.cityUpdated(saved.name ?? ''),
    );
    return true;
  }

  Future<String> _delete(City city) async {
    final l10n = AppLocalizations.of(context);
    await _provider.remove(city.id!);
    return l10n.cityDeleted(city.name ?? '');
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);

    return MasterScreen(
      title: l10n.cityListTitle,
      child: PagedListView<City>(
        key: _listKey,
        fetch: _fetch,
        columns: [
          ListColumn(l10n.name, (c) => Text(c.name ?? '')),
          ListColumn(l10n.country, (c) => Text(c.countryName ?? '')),
        ],
        filters: Wrap(
          spacing: 16,
          runSpacing: 12,
          children: [
            SearchField(
              controller: _nameController,
              label: l10n.searchByName,
              onSearch: _search,
            ),
            SizedBox(
              width: 250,
              child: DropdownButtonFormField<int?>(
                initialValue: _countryId,
                isExpanded: true,
                decoration: InputDecoration(
                  labelText: l10n.country,
                  isDense: true,
                ),
                items: [
                  DropdownMenuItem<int?>(value: null, child: Text(l10n.allCountries)),
                  ..._countries.map(
                    (c) => DropdownMenuItem<int?>(value: c.id, child: Text(c.name ?? '')),
                  ),
                ],
                onChanged: (value) {
                  _countryId = value;
                  _search();
                },
              ),
            ),
          ],
        ),
        addLabel: l10n.cityAdd,
        onAdd: _openForm,
        onEdit: _openForm,
        onDelete: _delete,
        deleteConfirmMessage: (c) => l10n.cityDeleteConfirm(c.name ?? ''),
      ),
    );
  }
}

class CityFormDialog extends StatefulWidget {
  const CityFormDialog({super.key, this.city});

  /// The city to edit, or null to add a new one.
  final City? city;

  @override
  State<CityFormDialog> createState() => _CityFormDialogState();
}

class _CityFormDialogState extends State<CityFormDialog> {
  final _formKey = GlobalKey<FormState>();
  final _serverErrors = ServerFieldErrors();
  late final TextEditingController _nameController;
  List<Country>? _countries;
  int? _countryId;
  String? _generalError;

  @override
  void initState() {
    super.initState();
    _nameController = TextEditingController(text: widget.city?.name ?? '');
    _countryId = widget.city?.countryId;
    _loadCountryOptions();
  }

  @override
  void dispose() {
    _nameController.dispose();
    super.dispose();
  }

  Future<void> _loadCountryOptions() async {
    try {
      final countries = await _loadCountries(context);
      if (mounted) {
        setState(() => _countries = countries);
      }
    } on ApiClientException catch (e) {
      if (mounted) {
        setState(() {
          _countries = [];
          _generalError = e.message;
        });
      }
    }
  }

  Future<City?> _save() async {
    setState(() => _generalError = null);

    final request = {'name': _nameController.text.trim(), 'countryId': _countryId};
    final provider = context.read<CityProvider>();

    try {
      return widget.city == null
          ? await provider.insert(request)
          : await provider.update(widget.city!.id!, request);
    } on ApiClientException catch (e) {
      final message = _serverErrors.apply(e, _formKey.currentState!);
      setState(() => _generalError = message);
      return null;
    }
  }

  @override
  Widget build(BuildContext context) {
    final countries = _countries;
    final l10n = AppLocalizations.of(context);

    return FormDialog<City>(
      title: widget.city == null ? l10n.cityAdd : l10n.cityEdit,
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
                l10n.cityNameLabel,
                example: l10n.cityExample,
              ) ??
              _serverErrors.of('name'),
        ),
        const SizedBox(height: 16),
        if (countries == null)
          const Center(child: CircularProgressIndicator())
        else
          DropdownButtonFormField<int>(
            initialValue: _countryId,
            isExpanded: true,
            decoration: InputDecoration(labelText: l10n.country),
            items: countries
                .map((c) => DropdownMenuItem<int>(value: c.id, child: Text(c.name ?? '')))
                .toList(),
            onChanged: (value) {
              _countryId = value;
              _serverErrors.clear('countryId');
              // "Already exists" is about the name in the selected country.
              _serverErrors.clear('name');
            },
            validator: (value) =>
                value == null ? l10n.selectCountry : _serverErrors.of('countryId'),
          ),
      ],
    );
  }
}
