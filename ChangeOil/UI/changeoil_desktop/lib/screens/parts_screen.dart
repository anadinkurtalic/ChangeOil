import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../layouts/master_screen.dart';
import '../models/part.dart';
import '../models/search_result.dart';
import '../providers/part_provider.dart';
import '../utils/api_client_exception.dart';
import '../utils/formatters.dart';
import '../utils/messages.dart';
import '../utils/server_field_errors.dart';
import '../utils/validators.dart';
import '../widgets/form_dialog.dart';
import '../widgets/paged_list_view.dart';
import '../widgets/search_field.dart';

/// The price list of parts of the workshop; parts used on repairs are taken from here.
class PartsScreen extends StatefulWidget {
  const PartsScreen({super.key});

  @override
  State<PartsScreen> createState() => _PartsScreenState();
}

class _PartsScreenState extends State<PartsScreen> {
  final _listKey = GlobalKey<PagedListViewState<Part>>();
  final _textController = TextEditingController();
  late final PartProvider _provider;

  @override
  void initState() {
    super.initState();
    _provider = context.read<PartProvider>();
  }

  @override
  void dispose() {
    _textController.dispose();
    super.dispose();
  }

  Future<SearchResult<Part>> _fetch(Map<String, dynamic> paging) {
    final text = _textController.text.trim();
    return _provider.get(filter: {...paging, if (text.isNotEmpty) 'text': text});
  }

  void _search() => _listKey.currentState?.reload(resetPage: true);

  Future<bool> _openForm([Part? part]) async {
    final saved = await showDialog<Part>(
      context: context,
      barrierDismissible: false,
      builder: (_) => PartFormDialog(part: part),
    );
    if (saved == null || !mounted) return false;

    final l10n = AppLocalizations.of(context);
    showSuccessMessage(context, part == null ? l10n.partAdded(saved.name ?? '') : l10n.partUpdated(saved.name ?? ''));
    return true;
  }

  Future<String> _delete(Part part) async {
    final l10n = AppLocalizations.of(context);
    await _provider.remove(part.id!);
    return l10n.partDeleted(part.name ?? '');
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);

    return MasterScreen(
      title: l10n.partListTitle,
      child: PagedListView<Part>(
        key: _listKey,
        fetch: _fetch,
        columns: [
          ListColumn(l10n.name, (p) => Text(p.name ?? '')),
          ListColumn(l10n.partNumber, (p) => Text(p.partNumber ?? '')),
          ListColumn(l10n.price, (p) => Text(Formatters.money(p.price ?? 0))),
        ],
        filters: Wrap(
          spacing: 16,
          runSpacing: 12,
          children: [SearchField(controller: _textController, label: l10n.searchParts, onSearch: _search)],
        ),
        addLabel: l10n.partAdd,
        onAdd: _openForm,
        onEdit: _openForm,
        onDelete: _delete,
        deleteConfirmMessage: (p) => l10n.partDeleteConfirm(p.name ?? ''),
      ),
    );
  }
}

class PartFormDialog extends StatefulWidget {
  const PartFormDialog({super.key, this.part});

  /// The part to edit, or null to add a new one.
  final Part? part;

  @override
  State<PartFormDialog> createState() => _PartFormDialogState();
}

class _PartFormDialogState extends State<PartFormDialog> {
  final _formKey = GlobalKey<FormState>();
  final _serverErrors = ServerFieldErrors();
  late final TextEditingController _name;
  late final TextEditingController _partNumber;
  late final TextEditingController _price;
  String? _generalError;

  @override
  void initState() {
    super.initState();
    final part = widget.part;
    _name = TextEditingController(text: part?.name ?? '');
    _partNumber = TextEditingController(text: part?.partNumber ?? '');
    _price = TextEditingController(text: part?.price?.toStringAsFixed(2) ?? '');
  }

  @override
  void dispose() {
    _name.dispose();
    _partNumber.dispose();
    _price.dispose();
    super.dispose();
  }

  Future<Part?> _save() async {
    setState(() => _generalError = null);
    final partNumber = _partNumber.text.trim();
    final request = {
      'name': _name.text.trim(),
      'partNumber': partNumber.isEmpty ? null : partNumber,
      'price': Formatters.parseAmount(_price.text),
    };
    final provider = context.read<PartProvider>();

    try {
      return widget.part == null ? await provider.insert(request) : await provider.update(widget.part!.id!, request);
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

    return FormDialog<Part>(
      title: widget.part == null ? l10n.partAdd : l10n.partEdit,
      formKey: _formKey,
      generalError: _generalError,
      onSave: _save,
      children: [
        TextFormField(
          controller: _name,
          autofocus: true,
          decoration: InputDecoration(labelText: l10n.name, hintText: l10n.partNameExample),
          onChanged: (_) => _serverErrors.clear('name'),
          validator: (v) {
            final error = Validators.required(l10n, v, l10n.name, maxLength: 100);
            if (error != null) return error;
            return v!.trim().length < 2 ? l10n.validationMinLength(l10n.name, 2) : _serverErrors.of('name');
          },
        ),
        const SizedBox(height: 16),
        TextFormField(
          controller: _partNumber,
          decoration: InputDecoration(labelText: l10n.partNumber, hintText: l10n.partNumberHint),
          onChanged: (_) => _serverErrors.clear('partNumber'),
          validator: (v) => Validators.maxLength(l10n, v, l10n.partNumber, 50) ?? _serverErrors.of('partNumber'),
        ),
        const SizedBox(height: 16),
        TextFormField(
          controller: _price,
          keyboardType: const TextInputType.numberWithOptions(decimal: true),
          decoration: InputDecoration(labelText: l10n.price),
          onChanged: (_) => _serverErrors.clear('price'),
          validator: (v) => Validators.amount(v, l10n.validationPrice) ?? _serverErrors.of('price'),
        ),
      ],
    );
  }
}
