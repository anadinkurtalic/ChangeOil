import 'dart:math';

import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../layouts/master_screen.dart';
import '../models/activity.dart';
import '../models/dashboard.dart';
import '../providers/activity_provider.dart';
import '../providers/auth_provider.dart';
import '../providers/dashboard_provider.dart';
import '../providers/locale_provider.dart';
import '../theme/app_theme.dart';
import '../utils/api_client_exception.dart';
import '../utils/formatters.dart';

/// First page after login: the most important numbers of the workshop, the load per day compared with last week
/// and the latest activities.
class DashboardScreen extends StatefulWidget {
  const DashboardScreen({super.key});

  @override
  State<DashboardScreen> createState() => _DashboardScreenState();
}

class _DashboardScreenState extends State<DashboardScreen> {
  Dashboard? _dashboard;
  List<Activity>? _activities;
  String? _error;
  Locale? _locale;

  @override
  void initState() {
    super.initState();
    _load();
  }

  @override
  void didChangeDependencies() {
    super.didChangeDependencies();
    // The activities are described by the API in the selected language, so they are loaded again.
    final locale = Localizations.localeOf(context);
    if (_locale != null && _locale != locale) _load();
    _locale = locale;
  }

  Future<void> _load() async {
    setState(() => _error = null);
    try {
      final dashboard = await context.read<DashboardProvider>().load();
      if (!mounted) return;
      final activities = await context.read<ActivityProvider>().get(filter: {'pageSize': 8});
      if (!mounted) return;
      setState(() {
        _dashboard = dashboard;
        _activities = activities.items ?? [];
      });
    } on ApiClientException catch (e) {
      if (mounted) setState(() => _error = e.message);
    }
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);
    final auth = context.watch<AuthProvider>();
    final dashboard = _dashboard;

    return MasterScreen(
      title: l10n.dashboard,
      child: Padding(
        padding: const EdgeInsets.all(24),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            Row(
              children: [
                Expanded(
                  child: Text(l10n.welcome(auth.fullName), style: const TextStyle(color: AppColors.textSecondary, fontSize: 15)),
                ),
                OutlinedButton.icon(onPressed: _load, icon: const Icon(Icons.refresh), label: Text(l10n.refresh)),
              ],
            ),
            const SizedBox(height: 16),
            if (_error != null)
              Text(_error!, style: TextStyle(color: Theme.of(context).colorScheme.error))
            else if (dashboard == null)
              const Expanded(child: Center(child: CircularProgressIndicator()))
            else
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.stretch,
                  children: [
                    Row(
                      children: [
                        Expanded(
                          child: _StatCard(
                            icon: Icons.payments_outlined,
                            title: l10n.earningsThisMonth,
                            value: Formatters.money(dashboard.earnings ?? 0),
                            change: dashboard.earningsChangePercent,
                          ),
                        ),
                        const SizedBox(width: 16),
                        Expanded(
                          child: _StatCard(
                            icon: Icons.event_note_outlined,
                            title: l10n.appointmentsThisMonth,
                            value: '${dashboard.appointments ?? 0}',
                            change: dashboard.appointmentsChangePercent,
                          ),
                        ),
                        const SizedBox(width: 16),
                        Expanded(
                          child: _StatCard(
                            icon: Icons.build_outlined,
                            title: l10n.vehiclesInWorkshop,
                            value: '${dashboard.vehiclesInWorkshop ?? 0}',
                            subtitle: l10n.inWorkshopNow,
                          ),
                        ),
                        const SizedBox(width: 16),
                        Expanded(
                          child: _StatCard(
                            icon: Icons.person_add_alt,
                            title: l10n.newClientsThisMonth,
                            value: '${dashboard.newClients ?? 0}',
                            change: dashboard.newClientsChangePercent,
                          ),
                        ),
                      ],
                    ),
                    const SizedBox(height: 16),
                    Expanded(
                      child: Row(
                        crossAxisAlignment: CrossAxisAlignment.stretch,
                        children: [
                          Expanded(flex: 3, child: _WeeklyChart(days: dashboard.days ?? [])),
                          const SizedBox(width: 16),
                          Expanded(flex: 2, child: _ActivityList(activities: _activities ?? [])),
                        ],
                      ),
                    ),
                  ],
                ),
              ),
          ],
        ),
      ),
    );
  }
}

/// A number with an icon and, for monthly numbers, the change compared with the same days of the previous month.
class _StatCard extends StatelessWidget {
  const _StatCard({required this.icon, required this.title, required this.value, this.change, this.subtitle});

  final IconData icon;
  final String title;
  final String value;
  final double? change;
  final String? subtitle;

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);
    final change = this.change;

    Widget bottom;
    if (subtitle != null) {
      bottom = Text(subtitle!, style: const TextStyle(color: AppColors.textSecondary, fontSize: 12));
    } else if (change == null) {
      bottom = Text(l10n.noComparison, style: const TextStyle(color: AppColors.textSecondary, fontSize: 12));
    } else {
      final isUp = change >= 0;
      final color = isUp ? AppColors.success : AppColors.danger;
      final percent = '${isUp ? '+' : ''}${NumberFormat('0.0', LocaleProvider.current.languageCode).format(change)}%';
      bottom = Row(
        children: [
          Icon(isUp ? Icons.trending_up : Icons.trending_down, size: 16, color: color),
          const SizedBox(width: 4),
          Expanded(
            child: Text(
              l10n.changeVsLastMonth(percent),
              style: TextStyle(color: color, fontSize: 12),
              overflow: TextOverflow.ellipsis,
              maxLines: 2,
            ),
          ),
        ],
      );
    }

    return Card(
      child: Padding(
        padding: const EdgeInsets.all(18),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              children: [
                Expanded(child: Text(title, style: const TextStyle(color: AppColors.textSecondary))),
                Icon(icon, color: AppColors.primary),
              ],
            ),
            const SizedBox(height: 8),
            Text(value, style: const TextStyle(fontSize: 26, fontWeight: FontWeight.w700)),
            const SizedBox(height: 6),
            bottom,
          ],
        ),
      ),
    );
  }
}

/// Bars per working day: this week (blue) next to last week (grey).
class _WeeklyChart extends StatelessWidget {
  const _WeeklyChart({required this.days});

  final List<DashboardDay> days;

  static const Color _lastWeekColor = Color(0xFFC5CCDA);

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);
    final names = [l10n.mondayShort, l10n.tuesdayShort, l10n.wednesdayShort, l10n.thursdayShort, l10n.fridayShort, l10n.saturdayShort];
    final maxValue = max(1, days.fold<int>(0, (m, d) => max(m, max(d.thisWeek ?? 0, d.lastWeek ?? 0))));

    return Card(
      child: Padding(
        padding: const EdgeInsets.all(18),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              children: [
                Expanded(child: Text(l10n.weeklyChartTitle, style: const TextStyle(fontWeight: FontWeight.w700, fontSize: 16))),
                _legend(AppColors.primary, l10n.thisWeek),
                const SizedBox(width: 16),
                _legend(_lastWeekColor, l10n.lastWeek),
              ],
            ),
            const SizedBox(height: 16),
            Expanded(
              child: LayoutBuilder(
                builder: (context, constraints) {
                  // Room for the numbers above the bars and the day names below them.
                  final barArea = max(0.0, constraints.maxHeight - 44);
                  return Row(
                    crossAxisAlignment: CrossAxisAlignment.end,
                    children: [
                      for (final day in days)
                        Expanded(
                          child: Column(
                            mainAxisAlignment: MainAxisAlignment.end,
                            children: [
                              Row(
                                mainAxisAlignment: MainAxisAlignment.center,
                                crossAxisAlignment: CrossAxisAlignment.end,
                                children: [
                                  _bar(day.thisWeek ?? 0, maxValue, barArea, AppColors.primary),
                                  const SizedBox(width: 4),
                                  _bar(day.lastWeek ?? 0, maxValue, barArea, _lastWeekColor),
                                ],
                              ),
                              const SizedBox(height: 6),
                              Text(names[(day.dayOfWeek ?? 1) - 1], style: const TextStyle(color: AppColors.textSecondary)),
                            ],
                          ),
                        ),
                    ],
                  );
                },
              ),
            ),
          ],
        ),
      ),
    );
  }

  static Widget _bar(int value, int maxValue, double area, Color color) {
    return Column(
      mainAxisSize: MainAxisSize.min,
      children: [
        Text('$value', style: const TextStyle(fontSize: 11, color: AppColors.textSecondary)),
        const SizedBox(height: 2),
        Container(
          width: 18,
          height: max(2.0, area * value / maxValue),
          decoration: BoxDecoration(color: color, borderRadius: const BorderRadius.vertical(top: Radius.circular(4))),
        ),
      ],
    );
  }

  static Widget _legend(Color color, String label) {
    return Row(
      children: [
        Container(width: 12, height: 12, decoration: BoxDecoration(color: color, borderRadius: BorderRadius.circular(3))),
        const SizedBox(width: 6),
        Text(label, style: const TextStyle(fontSize: 12)),
      ],
    );
  }
}

/// The latest events of the workshop.
class _ActivityList extends StatelessWidget {
  const _ActivityList({required this.activities});

  final List<Activity> activities;

  static (IconData, Color) _iconOf(String? type) {
    switch (type) {
      case Activity.appointmentBooked:
        return (Icons.event_available_outlined, AppColors.primary);
      case Activity.appointmentCancelled:
        return (Icons.event_busy_outlined, AppColors.danger);
      case Activity.repairFinished:
        return (Icons.task_alt, AppColors.success);
      case Activity.paymentReceived:
        return (Icons.payments_outlined, AppColors.success);
      case Activity.replacementReservationCancelled:
        return (Icons.car_rental, AppColors.danger);
      default:
        return (Icons.star_outline, AppColors.warning);
    }
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);

    return Card(
      child: Padding(
        padding: const EdgeInsets.all(18),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text(l10n.recentActivities, style: const TextStyle(fontWeight: FontWeight.w700, fontSize: 16)),
            const SizedBox(height: 8),
            if (activities.isEmpty)
              Text(l10n.noActivities, style: const TextStyle(color: AppColors.textSecondary))
            else
              Expanded(
                child: ListView.separated(
                  itemCount: activities.length,
                  separatorBuilder: (_, _) => const Divider(height: 1),
                  itemBuilder: (context, index) {
                    final activity = activities[index];
                    final (icon, color) = _iconOf(activity.type);
                    return ListTile(
                      contentPadding: EdgeInsets.zero,
                      leading: CircleAvatar(
                        radius: 16,
                        backgroundColor: color.withValues(alpha: 0.12),
                        child: Icon(icon, size: 18, color: color),
                      ),
                      title: Text(activity.description ?? '', style: const TextStyle(fontSize: 13)),
                      subtitle: Text(
                        activity.createdAt == null ? '' : Formatters.dateTime.format(activity.createdAt!.toLocal()),
                        style: const TextStyle(fontSize: 12),
                      ),
                    );
                  },
                ),
              ),
          ],
        ),
      ),
    );
  }
}
