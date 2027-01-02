import 'package:flutter/material.dart';
import 'package:intl/intl.dart';

import '../models/appointment_day.dart';
import '../providers/locale_provider.dart';
import '../theme/app_theme.dart';
import '../utils/formatters.dart';

/// Month calendar for booking: free days in green, booked or non-working days in red, past days in grey and
/// the selected day in a blue circle. Only free days can be tapped.
class BookingCalendar extends StatelessWidget {
  const BookingCalendar({
    super.key,
    required this.month,
    required this.days,
    required this.selected,
    required this.onSelect,
    required this.onMonthChanged,
    required this.canGoBack,
    required this.canGoForward,
  });

  /// First day of the shown month.
  final DateTime month;

  /// Null while the month is loading.
  final List<AppointmentDay>? days;
  final DateTime? selected;
  final ValueChanged<DateTime> onSelect;
  final ValueChanged<int> onMonthChanged;
  final bool canGoBack;
  final bool canGoForward;

  @override
  Widget build(BuildContext context) {
    final locale = LocaleProvider.current.languageCode;
    // A known Monday, to get the short day names in the selected language.
    final monday = DateTime(2024, 1, 1);
    final weekdays = [for (var i = 0; i < 7; i++) DateFormat.E(locale).format(monday.add(Duration(days: i)))];
    final leadingBlanks = month.weekday - 1;
    final available = {for (final d in days ?? <AppointmentDay>[]) if (d.date != null) d.date!.day: d.isAvailable == true};
    final today = DateUtils.dateOnly(DateTime.now());
    final dayCount = DateUtils.getDaysInMonth(month.year, month.month);

    return Column(
      children: [
        Row(
          children: [
            IconButton(onPressed: canGoBack ? () => onMonthChanged(-1) : null, icon: const Icon(Icons.chevron_left)),
            Expanded(
              child: Text(
                Formatters.month(month),
                textAlign: TextAlign.center,
                style: const TextStyle(fontSize: 16, fontWeight: FontWeight.w600),
              ),
            ),
            IconButton(onPressed: canGoForward ? () => onMonthChanged(1) : null, icon: const Icon(Icons.chevron_right)),
          ],
        ),
        Row(
          children: [
            for (final name in weekdays)
              Expanded(
                child: Text(name, textAlign: TextAlign.center, style: const TextStyle(color: AppColors.textSecondary, fontSize: 12)),
              ),
          ],
        ),
        const SizedBox(height: 4),
        if (days == null)
          const Padding(padding: EdgeInsets.all(40), child: CircularProgressIndicator())
        else
          GridView.count(
            crossAxisCount: 7,
            shrinkWrap: true,
            physics: const NeverScrollableScrollPhysics(),
            children: [
              for (var i = 0; i < leadingBlanks; i++) const SizedBox(),
              for (var day = 1; day <= dayCount; day++)
                _dayCell(DateTime(month.year, month.month, day), available[day] == true, today),
            ],
          ),
      ],
    );
  }

  Widget _dayCell(DateTime date, bool isAvailable, DateTime today) {
    final isPast = date.isBefore(today);
    final isSelected = selected != null && DateUtils.isSameDay(selected, date);
    final color = isSelected
        ? Colors.white
        : isPast
        ? AppColors.border
        : isAvailable
        ? AppColors.success
        : AppColors.pinLow;

    return Padding(
      padding: const EdgeInsets.all(3),
      child: InkWell(
        customBorder: const CircleBorder(),
        onTap: isAvailable && !isPast ? () => onSelect(date) : null,
        child: Container(
          alignment: Alignment.center,
          decoration: isSelected ? const BoxDecoration(shape: BoxShape.circle, color: AppColors.primary) : null,
          child: Text('${date.day}', style: TextStyle(color: color, fontWeight: FontWeight.w600)),
        ),
      ),
    );
  }
}
