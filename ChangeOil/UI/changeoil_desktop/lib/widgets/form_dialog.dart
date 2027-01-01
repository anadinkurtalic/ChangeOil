import 'package:flutter/material.dart';

import '../l10n/app_localizations.dart';

/// Frame for add/edit forms: title, fields, an optional general error and Cancel/Save buttons.
/// [onSave] runs after the form is valid and returns the saved record, or null when saving failed;
/// the dialog then closes and returns the saved record to the caller.
class FormDialog<T> extends StatefulWidget {
  const FormDialog({
    super.key,
    required this.title,
    required this.formKey,
    required this.children,
    required this.onSave,
    this.generalError,
    this.width = 420,
    this.saveLabel,
  });

  final String title;
  final GlobalKey<FormState> formKey;
  final List<Widget> children;
  final Future<T?> Function() onSave;
  final String? generalError;

  /// Larger forms (e.g. workshops) use a wider dialog with fields side by side.
  final double width;

  /// Text of the confirm button when it does something else than saving, e.g. sending the report.
  final String? saveLabel;

  @override
  State<FormDialog<T>> createState() => _FormDialogState<T>();
}

class _FormDialogState<T> extends State<FormDialog<T>> {
  bool _isSaving = false;

  Future<void> _save() async {
    if (!widget.formKey.currentState!.validate()) {
      return;
    }

    setState(() => _isSaving = true);
    try {
      final saved = await widget.onSave();
      if (saved != null && mounted) {
        Navigator.pop(context, saved);
      }
    } finally {
      if (mounted) {
        setState(() => _isSaving = false);
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    return AlertDialog(
      title: Text(widget.title),
      scrollable: true,
      content: SizedBox(
        width: widget.width,
        child: Form(
          key: widget.formKey,
          child: Column(
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              ...widget.children,
              if (widget.generalError != null) ...[
                const SizedBox(height: 12),
                Text(
                  widget.generalError!,
                  style: TextStyle(color: Theme.of(context).colorScheme.error),
                ),
              ],
            ],
          ),
        ),
      ),
      actions: [
        TextButton(
          onPressed: _isSaving ? null : () => Navigator.pop(context),
          child: Text(AppLocalizations.of(context).cancel),
        ),
        FilledButton(
          onPressed: _isSaving ? null : _save,
          child: _isSaving
              ? const SizedBox(
                  height: 20,
                  width: 20,
                  child: CircularProgressIndicator(strokeWidth: 2),
                )
              : Text(widget.saveLabel ?? AppLocalizations.of(context).save),
        ),
      ],
    );
  }
}
