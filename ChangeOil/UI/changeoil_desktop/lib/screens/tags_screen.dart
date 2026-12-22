import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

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

    showSuccessMessage(
      context,
      item == null
          ? "Tag '${saved.name}' added successfully."
          : "Tag '${saved.name}' updated successfully.",
    );
    return true;
  }

  Future<String> _delete(Tag item) async {
    await _provider.remove(item.id!);
    return "Tag '${item.name}' deleted successfully.";
  }

  @override
  Widget build(BuildContext context) {
    return MasterScreen(
      title: 'Tags',
      child: PagedListView<Tag>(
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
        addLabel: 'Add tag',
        onAdd: _openForm,
        onEdit: _openForm,
        onDelete: _delete,
        deleteConfirmMessage: (c) => "Are you sure you want to delete tag '${c.name}'?",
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
  late final TextEditingController _nameController;
  String? _generalError;

  @override
  void initState() {
    super.initState();
    _nameController = TextEditingController(text: widget.tag?.name ?? '');
  }

  @override
  void dispose() {
    _nameController.dispose();
    super.dispose();
  }

  Future<Tag?> _save() async {
    setState(() => _generalError = null);

    final request = {'name': _nameController.text.trim()};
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
    return FormDialog<Tag>(
      title: widget.tag == null ? 'Add tag' : 'Edit tag',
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
              Validators.name(value, 'Tag name', example: 'VW Group specialist', allowDigits: true) ??
              _serverErrors.of('name'),
        ),
      ],
    );
  }
}
