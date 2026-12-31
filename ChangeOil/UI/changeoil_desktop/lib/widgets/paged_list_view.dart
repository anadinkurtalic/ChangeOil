import 'dart:math';

import 'package:flutter/material.dart';

import '../l10n/app_localizations.dart';
import '../models/search_result.dart';
import '../utils/api_client_exception.dart';
import '../utils/messages.dart';
import 'confirm_dialog.dart';

/// An extra button in a row of [PagedListView] (e.g. approve, cancel). [onPressed] returns true when the list
/// must be reloaded.
class RowAction {
  const RowAction({required this.icon, required this.tooltip, required this.onPressed, this.color});

  final IconData icon;
  final String tooltip;
  final Color? color;
  final Future<bool> Function() onPressed;
}

/// One column of [PagedListView]: header text and how to show the value of a record.
class ListColumn<T> {
  const ListColumn(this.label, this.cell);

  final String label;
  final Widget Function(T item) cell;
}

/// Data overview used by every administration module: search filters, an "Add" button,
/// a table with edit/delete actions and paging. Call [PagedListViewState.reload] (through a
/// GlobalKey) after the filters change.
class PagedListView<T> extends StatefulWidget {
  const PagedListView({
    super.key,
    required this.fetch,
    required this.columns,
    required this.filters,
    this.addLabel,
    this.onAdd,
    this.onEdit,
    this.onDelete,
    this.deleteConfirmMessage,
    this.canEdit,
    this.rowActions,
    this.pageSize = 10,
  });

  /// Loads one page. Receives the paging parameters and adds its own search parameters.
  final Future<SearchResult<T>> Function(Map<String, dynamic> paging) fetch;
  final List<ListColumn<T>> columns;
  final Widget filters;
  final String? addLabel;

  /// Opens the add form; returns true when a record was saved so the list is reloaded.
  final Future<bool> Function()? onAdd;

  /// Opens the edit form; returns true when the record was saved so the list is reloaded.
  final Future<bool> Function(T item)? onEdit;

  /// Deletes the record and returns the success message to show; without it there is no delete button
  /// (e.g. workshops are deactivated instead of deleted).
  final Future<String> Function(T item)? onDelete;
  final String Function(T item)? deleteConfirmMessage;

  /// Records that can no longer be changed (e.g. a cancelled appointment) have no edit button.
  final bool Function(T item)? canEdit;

  /// Extra buttons shown before the edit button of a row.
  final List<RowAction> Function(T item)? rowActions;
  final int pageSize;

  @override
  State<PagedListView<T>> createState() => PagedListViewState<T>();
}

class PagedListViewState<T> extends State<PagedListView<T>> {
  List<T> _items = [];
  int _totalCount = 0;
  int _page = 1;
  bool _isLoading = false;
  String? _errorMessage;

  int get _pageCount => max(1, (_totalCount / widget.pageSize).ceil());

  Locale? _locale;

  // Visible scrollbars: a wide table scrolls sideways (the bar is always at the bottom of the card), a long one down.
  final _horizontalScroll = ScrollController();
  final _verticalScroll = ScrollController();

  @override
  void dispose() {
    _horizontalScroll.dispose();
    _verticalScroll.dispose();
    super.dispose();
  }

  @override
  void initState() {
    super.initState();
    reload();
  }

  @override
  void didChangeDependencies() {
    super.didChangeDependencies();
    // Translated values (e.g. country names) come from the API, so they are loaded again in the new language.
    final locale = Localizations.localeOf(context);
    if (_locale != null && _locale != locale) {
      reload();
    }
    _locale = locale;
  }

  Future<void> reload({bool resetPage = false}) async {
    if (resetPage) {
      _page = 1;
    }

    setState(() {
      _isLoading = true;
      _errorMessage = null;
      // A new search (e.g. another tab with other columns) must not show the old rows in the meantime.
      if (resetPage) _items = [];
    });

    try {
      final result = await widget.fetch({
        'page': _page,
        'pageSize': widget.pageSize,
        'includeTotalCount': true,
      });
      if (!mounted) return;

      final items = result.items ?? [];
      // After deleting the last record of a page, show the previous page instead of an empty one.
      if (items.isEmpty && _page > 1) {
        _page--;
        await reload();
        return;
      }

      setState(() {
        _items = items;
        _totalCount = result.totalCount ?? items.length;
      });
    } on ApiClientException catch (e) {
      if (mounted) {
        setState(() => _errorMessage = e.message);
      }
    } finally {
      if (mounted) {
        setState(() => _isLoading = false);
      }
    }
  }

  Future<void> _add() async {
    if (await widget.onAdd!()) {
      await reload();
    }
  }

  Future<void> _runAction(RowAction action) async {
    if (await action.onPressed()) {
      await reload();
    }
  }

  Future<void> _edit(T item) async {
    if (await widget.onEdit!(item)) {
      await reload();
    }
  }

  Future<void> _delete(T item) async {
    final confirmed = await showConfirmDialog(
      context,
      title: AppLocalizations.of(context).deleteRecordTitle,
      message: widget.deleteConfirmMessage!(item),
      confirmLabel: AppLocalizations.of(context).delete,
      isDestructive: true,
    );
    if (!confirmed || !mounted) return;

    try {
      final message = await widget.onDelete!(item);
      if (!mounted) return;
      showSuccessMessage(context, message);
      await reload();
    } on ApiClientException catch (e) {
      if (mounted) {
        showErrorMessage(context, e.message);
      }
    }
  }

  void _goToPage(int page) {
    _page = page;
    reload();
  }

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.all(24),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          Row(
            children: [
              Expanded(child: widget.filters),
              if (widget.onAdd != null) ...[
                const SizedBox(width: 16),
                FilledButton.icon(
                  onPressed: _add,
                  icon: const Icon(Icons.add),
                  label: Text(widget.addLabel ?? ''),
                ),
              ],
            ],
          ),
          const SizedBox(height: 16),
          if (_errorMessage != null)
            Padding(
              padding: const EdgeInsets.only(bottom: 8),
              child: Text(
                _errorMessage!,
                style: TextStyle(color: Theme.of(context).colorScheme.error),
              ),
            ),
          Expanded(child: _buildTable()),
          _buildPagination(),
        ],
      ),
    );
  }

  Widget _buildTable() {
    final l10n = AppLocalizations.of(context);

    if (_isLoading && _items.isEmpty) {
      return const Center(child: CircularProgressIndicator());
    }
    if (_items.isEmpty) {
      return Center(child: Text(AppLocalizations.of(context).noRecordsFound));
    }

    // The table fills the card; on a narrow window it scrolls sideways instead of overflowing.
    // The default scrollbars are replaced by our own, so the horizontal one stays visible at the bottom of the card.
    return Card(
      clipBehavior: Clip.antiAlias,
      child: ScrollConfiguration(
        behavior: ScrollConfiguration.of(context).copyWith(scrollbars: false),
        child: LayoutBuilder(
          builder: (context, constraints) => Scrollbar(
            controller: _horizontalScroll,
            thumbVisibility: true,
            child: SingleChildScrollView(
              controller: _horizontalScroll,
              scrollDirection: Axis.horizontal,
              child: SizedBox(
                height: constraints.maxHeight,
                child: Scrollbar(
                  controller: _verticalScroll,
                  thumbVisibility: true,
                  child: SingleChildScrollView(
                    controller: _verticalScroll,
                    child: ConstrainedBox(
                      constraints: BoxConstraints(minWidth: constraints.maxWidth),
                      child: _buildDataTable(l10n),
                    ),
                  ),
                ),
              ),
            ),
          ),
        ),
      ),
    );
  }

  Widget _buildDataTable(AppLocalizations l10n) {
    return DataTable(
      columns: [
        ...widget.columns.map((c) => DataColumn(label: Text(c.label))),
        DataColumn(label: Text(l10n.actions)),
      ],
      rows: _items
          .map(
            (item) => DataRow(
              cells: [
                ...widget.columns.map((c) => DataCell(c.cell(item))),
                DataCell(
                  Row(
                    mainAxisSize: MainAxisSize.min,
                    children: [
                      ...?widget.rowActions?.call(item).map(
                        (action) => IconButton(
                          tooltip: action.tooltip,
                          icon: Icon(action.icon, color: action.color),
                          onPressed: () => _runAction(action),
                        ),
                      ),
                      if (widget.onEdit != null && (widget.canEdit?.call(item) ?? true))
                        IconButton(
                          tooltip: l10n.edit,
                          icon: const Icon(Icons.edit_outlined),
                          onPressed: () => _edit(item),
                        ),
                      if (widget.onDelete != null)
                        IconButton(
                          tooltip: l10n.delete,
                          icon: Icon(
                            Icons.delete_outline,
                            color: Theme.of(context).colorScheme.error,
                          ),
                          onPressed: () => _delete(item),
                        ),
                    ],
                  ),
                ),
              ],
            ),
          )
          .toList(),
    );
  }

  Widget _buildPagination() {
    final from = _totalCount == 0 ? 0 : (_page - 1) * widget.pageSize + 1;
    final to = min(_page * widget.pageSize, _totalCount);
    final l10n = AppLocalizations.of(context);

    return Padding(
      padding: const EdgeInsets.only(top: 8),
      child: Row(
        mainAxisAlignment: MainAxisAlignment.end,
        children: [
          Text(l10n.rangeOf(from, to, _totalCount)),
          const SizedBox(width: 16),
          IconButton(
            tooltip: l10n.previousPage,
            icon: const Icon(Icons.chevron_left),
            onPressed: _page > 1 && !_isLoading ? () => _goToPage(_page - 1) : null,
          ),
          Text(l10n.pageOf(_page, _pageCount)),
          IconButton(
            tooltip: l10n.nextPage,
            icon: const Icon(Icons.chevron_right),
            onPressed: _page < _pageCount && !_isLoading ? () => _goToPage(_page + 1) : null,
          ),
        ],
      ),
    );
  }
}
