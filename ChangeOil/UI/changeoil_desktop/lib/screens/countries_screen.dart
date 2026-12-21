import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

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

    showSuccessMessage(
      context,
      country == null
          ? "Country '${saved.name}' added successfully."
          : "Country '${saved.name}' updated successfully.",
    );
    return true;
  }

  Future<String> _delete(Country country) async {
    await _provider.remove(country.id!);
    return "Country '${country.name}' deleted successfully.";
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: 'Countries',
      child: PagedListView<Country>(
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
        addLabel: 'Add country',
        onAdd: _openForm,
        onEdit: _openForm,
        onDelete: _delete,
        deleteConfirmMessage: (c) => "Are you sure you want to delete country '${c.name}'?",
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
  late final TextEditingController _nameController;
  String? _generalError;

  @override
  void initState() {
    super.initState();
    _nameController = TextEditingController(text: widget.country?.name ?? '');
  }

  @override
  void dispose() {
    _nameController.dispose();
    super.dispose();
  }

  Future<Country?> _save() async {
    setState(() => _generalError = null);

    final request = {'name': _nameController.text.trim()};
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
    return FormDialog<Country>(
      title: widget.country == null ? 'Add country' : 'Edit country',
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
              Validators.name(value, 'Country name', example: 'Bosnia and Herzegovina') ??
              _serverErrors.of('name'),
        ),
      ],
    );
  }
}
