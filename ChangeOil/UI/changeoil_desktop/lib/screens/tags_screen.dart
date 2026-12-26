import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../layouts/master_screen.dart';
import '../models/tag.dart';
import '../models/search_result.dart';
import '../providers/tag_provider.dart';
import '../utils/api_client_exception.dart';
import '../utils/messages.dart';
import '../utils/server_field_errors.dart';
import '../utils/validators.dart';
import '../widgets/form_dialog.dart';
import '../widgets/paged_list_view.dart';
import '../widgets/search_field.dart';

class TagsScreen extends StatefulWidget {
  const TagsScreen({super.key});

  @override
  State<TagsScreen> createState() => _TagsScreenState();
}

class _TagsScreenState extends State<TagsScreen> {
  final _listKey = GlobalKey<PagedListViewState<Tag>>();
  final _nameController = TextEditingController();
  late final TagProvider _provider;

  @override
  void initState() {
    super.initState();
    _provider = context.read<TagProvider>();
  }

  @override
  void dispose() {
    _nameController.dispose();
    super.dispose();
  }

  Future<SearchResult<Tag>> _fetch(Map<String, dynamic> paging) {
    final name = _nameController.text.trim();
    return _provider.get(filter: {...paging, if (name.isNotEmpty) 'name': name});
  }

  void _search() => _listKey.currentState?.reload(resetPage: true);

  Future<bool> _openForm([Tag? item]) async {
    final saved = await showDialog<Tag>(
      context: context,
      barrierDismissible: false,
      builder: (_) => TagFormDialog(tag: item),
    );
    if (saved == null || !mounted) return false;

    final l10n = AppLocalizations.of(context);

    showSuccessMessage(
      context,
      item == null
          ? l10n.tagAdded(saved.name ?? '')
          : l10n.tagUpdated(saved.name ?? ''),
    );
    return true;
  }

  Future<String> _delete(Tag item) async {
    final l10n = AppLocalizations.of(context);
    await _provider.remove(item.id!);
    return l10n.tagDeleted(item.name ?? '');
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);

    return MasterScreen(
      title: l10n.tagListTitle,
      child: PagedListView<Tag>(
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
        addLabel: l10n.tagAdd,
        onAdd: _openForm,
        onEdit: _openForm,
        onDelete: _delete,
        deleteConfirmMessage: (c) => l10n.tagDeleteConfirm(c.name ?? ''),
      ),
    );
  }
}

class TagFormDialog extends StatefulWidget {
  const TagFormDialog({super.key, this.tag});

  /// The tag to edit, or null to add a new one.
  final Tag? tag;

  @override
  State<TagFormDialog> createState() => _TagFormDialogState();
}

class _TagFormDialogState extends State<TagFormDialog> {
  final _formKey = GlobalKey<FormState>();
  final _serverErrors = ServerFieldErrors();
  late final TextEditingController _nameEnController;
  late final TextEditingController _nameBsController;
  String? _generalError;

  @override
  void initState() {
    super.initState();
    _nameEnController = TextEditingController(text: widget.tag?.nameEn ?? '');
    _nameBsController = TextEditingController(text: widget.tag?.nameBs ?? '');
  }

  @override
  void dispose() {
    _nameEnController.dispose();
    _nameBsController.dispose();
    super.dispose();
  }

  Future<Tag?> _save() async {
    setState(() => _generalError = null);

    final request = {
      'nameEn': _nameEnController.text.trim(),
      'nameBs': _nameBsController.text.trim(),
    };
    final provider = context.read<TagProvider>();

    try {
      return widget.tag == null
          ? await provider.insert(request)
          : await provider.update(widget.tag!.id!, request);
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

    return FormDialog<Tag>(
      title: widget.tag == null ? l10n.tagAdd : l10n.tagEdit,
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
                example: l10n.tagExampleEn,
            allowDigits: true,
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
                example: l10n.tagExampleBs,
            allowDigits: true,
              ) ??
              _serverErrors.of('nameBs'),
        ),
      ],
    );
  }
}
