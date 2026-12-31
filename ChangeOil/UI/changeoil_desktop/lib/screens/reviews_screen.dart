import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../layouts/master_screen.dart';
import '../models/review.dart';
import '../models/search_result.dart';
import '../providers/auth_provider.dart';
import '../providers/locale_provider.dart';
import '../providers/review_provider.dart';
import '../providers/workshop_provider.dart';
import '../theme/app_theme.dart';
import '../utils/api_client_exception.dart';
import '../utils/formatters.dart';
import '../utils/messages.dart';
import '../widgets/paged_list_view.dart';
import '../widgets/rating_stars.dart';
import '../widgets/search_field.dart';

/// Ratings and comments that clients left in the mobile app: how satisfied they are with the work and the staff.
class ReviewsScreen extends StatefulWidget {
  const ReviewsScreen({super.key});

  @override
  State<ReviewsScreen> createState() => _ReviewsScreenState();
}

class _ReviewsScreenState extends State<ReviewsScreen> {
  final _listKey = GlobalKey<PagedListViewState<Review>>();
  final _textController = TextEditingController();
  late final ReviewProvider _provider;
  int? _rating;

  double? _average;
  int _total = 0;

  /// Number of reviews with 5, 4, 3, 2 and 1 star.
  Map<int, int> _counts = {};

  @override
  void initState() {
    super.initState();
    _provider = context.read<ReviewProvider>();
    _loadSummary();
  }

  @override
  void dispose() {
    _textController.dispose();
    super.dispose();
  }

  /// The average from the workshop and how many reviews have each number of stars.
  Future<void> _loadSummary() async {
    try {
      final workshop = await context.read<WorkshopProvider>().getById(context.read<AuthProvider>().workshopId!);
      final counts = await Future.wait([
        for (var stars = 5; stars >= 1; stars--)
          _provider.get(filter: {'rating': stars, 'pageSize': 1, 'includeTotalCount': true}),
      ]);
      if (!mounted) return;
      setState(() {
        _average = workshop.averageRating ?? 0;
        _total = workshop.reviewCount ?? 0;
        _counts = {for (var i = 0; i < 5; i++) 5 - i: counts[i].totalCount ?? 0};
      });
    } on ApiClientException catch (e) {
      if (mounted) showErrorMessage(context, e.message);
    }
  }

  Future<SearchResult<Review>> _fetch(Map<String, dynamic> paging) {
    final text = _textController.text.trim();
    return _provider.get(filter: {
      ...paging,
      if (_rating != null) 'rating': _rating,
      if (text.isNotEmpty) 'text': text,
    });
  }

  void _search() => _listKey.currentState?.reload(resetPage: true);

  Widget _summary(AppLocalizations l10n) {
    final average = _average;
    if (average == null) return const SizedBox(height: 120, child: Center(child: CircularProgressIndicator()));

    return Card(
      child: Padding(
        padding: const EdgeInsets.all(20),
        child: Row(
          children: [
            Column(
              mainAxisSize: MainAxisSize.min,
              children: [
                Text(l10n.averageRating, style: const TextStyle(color: AppColors.textSecondary)),
                Text(
                  NumberFormat('0.0', LocaleProvider.current.languageCode).format(average),
                  style: const TextStyle(fontSize: 40, fontWeight: FontWeight.w700),
                ),
                RatingStars(rating: average, size: 22),
                const SizedBox(height: 4),
                Text(l10n.reviewCount(_total), style: const TextStyle(color: AppColors.textSecondary)),
              ],
            ),
            const SizedBox(width: 40),
            Expanded(
              child: Column(
                children: [
                  for (var stars = 5; stars >= 1; stars--) _distributionRow(stars),
                ],
              ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _distributionRow(int stars) {
    final count = _counts[stars] ?? 0;
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 3),
      child: Row(
        children: [
          SizedBox(width: 28, child: Text('$stars')),
          const Icon(Icons.star, size: 16, color: RatingStars.starColor),
          const SizedBox(width: 8),
          Expanded(
            child: ClipRRect(
              borderRadius: BorderRadius.circular(4),
              child: LinearProgressIndicator(
                value: _total == 0 ? 0 : count / _total,
                minHeight: 10,
                backgroundColor: AppColors.tableHeader,
                color: RatingStars.starColor,
              ),
            ),
          ),
          const SizedBox(width: 12),
          SizedBox(width: 36, child: Text('$count', textAlign: TextAlign.right)),
        ],
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);

    return MasterScreen(
      title: l10n.reviewListTitle,
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          Padding(padding: const EdgeInsets.fromLTRB(24, 16, 24, 0), child: _summary(l10n)),
          Expanded(
            child: PagedListView<Review>(
              key: _listKey,
              fetch: _fetch,
              columns: [
                ListColumn(l10n.date, (r) => Text(r.createdAt == null ? '' : Formatters.date.format(r.createdAt!.toLocal()))),
                ListColumn(l10n.client, (r) => Text(r.clientName ?? '')),
                ListColumn(l10n.repair, (r) => Text('#${r.repairId} · ${r.serviceName ?? ''}')),
                ListColumn(l10n.rating, (r) => RatingStars(rating: (r.rating ?? 0).toDouble())),
                ListColumn(
                  l10n.comment,
                  (r) => SizedBox(
                    width: 380,
                    child: Text(
                      r.comment ?? '–',
                      maxLines: 3,
                      overflow: TextOverflow.ellipsis,
                      style: r.comment == null ? const TextStyle(color: AppColors.textSecondary) : null,
                    ),
                  ),
                ),
              ],
              filters: Wrap(
                spacing: 16,
                runSpacing: 12,
                children: [
                  SearchField(controller: _textController, label: l10n.searchReviews, onSearch: _search),
                  SizedBox(
                    width: 180,
                    child: DropdownButtonFormField<int?>(
                      initialValue: _rating,
                      isExpanded: true,
                      decoration: InputDecoration(labelText: l10n.rating, isDense: true),
                      items: [
                        DropdownMenuItem<int?>(value: null, child: Text(l10n.allRatings)),
                        for (var stars = 5; stars >= 1; stars--)
                          DropdownMenuItem<int?>(value: stars, child: RatingStars(rating: stars.toDouble(), size: 16)),
                      ],
                      onChanged: (value) {
                        _rating = value;
                        _search();
                      },
                    ),
                  ),
                ],
              ),
            ),
          ),
        ],
      ),
    );
  }
}
