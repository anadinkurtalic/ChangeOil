import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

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

  @override
  void initState() {
    super.initState();
    _provider = context.read<CityProvider>();
    _loadCountryFilter();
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

    showSuccessMessage(
      context,
      city == null
          ? "City '${saved.name}' added successfully."
          : "City '${saved.name}' updated successfully.",
    );
    return true;
  }

  Future<String> _delete(City city) async {
    await _provider.remove(city.id!);
    return "City '${city.name}' deleted successfully.";
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: 'Cities',
      child: PagedListView<City>(
        key: _listKey,
        fetch: _fetch,
        columns: [
          ListColumn('Name', (c) => Text(c.name ?? '')),
          ListColumn('Country', (c) => Text(c.countryName ?? '')),
        ],
        filters: Row(
          children: [
            SearchField(
              controller: _nameController,
              label: 'Search by name',
              onSearch: _search,
            ),
            const SizedBox(width: 16),
            SizedBox(
              width: 250,
              child: DropdownButtonFormField<int?>(
                initialValue: _countryId,
                isExpanded: true,
                decoration: const InputDecoration(
                  labelText: 'Country',
                  isDense: true,
                  border: OutlineInputBorder(),
                ),
                items: [
                  const DropdownMenuItem<int?>(value: null, child: Text('All countries')),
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
        addLabel: 'Add city',
        onAdd: _openForm,
        onEdit: _openForm,
        onDelete: _delete,
        deleteConfirmMessage: (c) => "Are you sure you want to delete city '${c.name}'?",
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
    final countries = _countries;

    return FormDialog<City>(
      title: widget.city == null ? 'Add city' : 'Edit city',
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
              Validators.name(value, 'City name', example: 'Široki Brijeg') ??
              _serverErrors.of('name'),
        ),
        const SizedBox(height: 16),
        if (countries == null)
          const Center(child: CircularProgressIndicator())
        else
          DropdownButtonFormField<int>(
            initialValue: _countryId,
            isExpanded: true,
            decoration: const InputDecoration(
              labelText: 'Country',
              border: OutlineInputBorder(),
            ),
            items: countries
                .map((c) => DropdownMenuItem<int>(value: c.id, child: Text(c.name ?? '')))
                .toList(),
            onChanged: (value) {
              _countryId = value;
              _serverErrors.clear('countryId');
            },
            validator: (value) =>
                value == null ? 'Select a country.' : _serverErrors.of('countryId'),
          ),
      ],
    );
  }
}
