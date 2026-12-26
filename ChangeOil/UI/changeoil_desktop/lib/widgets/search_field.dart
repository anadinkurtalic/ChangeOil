import 'package:flutter/material.dart';

import '../l10n/app_localizations.dart';

/// Text search used in the filter row of data overviews. Searches on Enter or with the search button.
class SearchField extends StatelessWidget {
  const SearchField({
    super.key,
    required this.controller,
    required this.label,
    required this.onSearch,
  });

  final TextEditingController controller;
  final String label;
  final VoidCallback onSearch;

  @override
  Widget build(BuildContext context) {
    return SizedBox(
      width: 300,
      child: TextField(
        controller: controller,
        onSubmitted: (_) => onSearch(),
        decoration: InputDecoration(
          labelText: label,
          isDense: true,
          suffixIcon: IconButton(
            tooltip: AppLocalizations.of(context).search,
            icon: const Icon(Icons.search),
            onPressed: onSearch,
          ),
        ),
      ),
    );
  }
}
