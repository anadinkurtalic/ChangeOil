import 'dart:io';

import 'package:file_picker/file_picker.dart';
import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../layouts/master_screen.dart';
import '../models/report.dart';
import '../providers/locale_provider.dart';
import '../providers/report_provider.dart';
import '../theme/app_theme.dart';
import '../utils/api_client_exception.dart';
import '../utils/formatters.dart';
import '../utils/messages.dart';
import 'repairs_screen.dart';

/// Business reports, opened from the repairs screen: earnings, finished work, work by service and the most used parts,
/// for a chosen period; can be saved as PDF.
class ReportsScreen extends StatefulWidget {
  const ReportsScreen({super.key});

  @override
  State<ReportsScreen> createState() => _ReportsScreenState();
}

class _ReportsScreenState extends State<ReportsScreen> {
  late DateTimeRange _period;
  Report? _report;
  String? _error;
  bool _isLoading = false;
  bool _isSaving = false;
  Locale? _locale;

  @override
  void initState() {
    super.initState();
    _period = _thisMonth();
    _load();
  }

  @override
  void didChangeDependencies() {
    super.didChangeDependencies();
    // Service names come from the API in the selected language.
    final locale = Localizations.localeOf(context);
    if (_locale != null && _locale != locale) _load();
    _locale = locale;
  }

  static DateTimeRange _thisMonth() {
    final today = DateUtils.dateOnly(DateTime.now());
    return DateTimeRange(start: DateTime(today.year, today.month), end: today);
  }

  static DateTimeRange _lastMonth() {
    final today = DateTime.now();
    final start = DateTime(today.year, today.month - 1);
    return DateTimeRange(start: start, end: DateTime(today.year, today.month).subtract(const Duration(days: 1)));
  }

  Future<void> _load() async {
    setState(() {
      _isLoading = true;
      _error = null;
    });
    try {
      final report = await context.read<ReportProvider>().load(_period.start, _period.end);
      if (mounted) setState(() => _report = report);
    } on ApiClientException catch (e) {
      if (mounted) setState(() => _error = e.message);
    } finally {
      if (mounted) setState(() => _isLoading = false);
    }
  }

  void _setPeriod(DateTimeRange period) {
    setState(() => _period = period);
    _load();
  }

  Future<void> _pickPeriod() async {
    final today = DateUtils.dateOnly(DateTime.now());
    final picked = await showDateRangePicker(
      context: context,
      firstDate: DateTime(today.year - 3),
      lastDate: today,
      initialDateRange: _period,
    );
    if (picked != null) _setPeriod(picked);
  }

  Future<void> _savePdf(AppLocalizations l10n) async {
    setState(() => _isSaving = true);
    try {
      final bytes = await context.read<ReportProvider>().pdf(_period.start, _period.end);
      final day = DateFormat('yyyy-MM-dd');
      final location = await FilePicker.saveFile(
        dialogTitle: l10n.downloadPdf,
        fileName: 'ChangeOil-report-${day.format(_period.start)}-${day.format(_period.end)}.pdf',
        bytes: bytes,
      );
      if (location == null || !mounted) return;

      // The picker returns the chosen location; the file is written here so it is saved on every platform.
      final path = location.toFilePath();
      await File(path).writeAsBytes(bytes);
      if (mounted) showSuccessMessage(context, l10n.pdfSaved(path));
    } on ApiClientException catch (e) {
      if (mounted) showErrorMessage(context, e.message);
    } finally {
      if (mounted) setState(() => _isSaving = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);
    final report = _report;

    return MasterScreen(
      title: l10n.businessReports,
      child: Padding(
        padding: const EdgeInsets.all(24),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            Wrap(
              spacing: 12,
              runSpacing: 12,
              crossAxisAlignment: WrapCrossAlignment.center,
              children: [
                TextButton.icon(
                  onPressed: () => Navigator.pushReplacement(
                    context,
                    PageRouteBuilder(pageBuilder: (_, _, _) => const RepairsScreen(), transitionDuration: Duration.zero),
                  ),
                  icon: const Icon(Icons.arrow_back),
                  label: Text(l10n.backToRepairs),
                ),
                OutlinedButton.icon(
                  onPressed: _pickPeriod,
                  icon: const Icon(Icons.date_range_outlined),
                  label: Text('${Formatters.date.format(_period.start)} – ${Formatters.date.format(_period.end)}'),
                ),
                ActionChip(label: Text(l10n.thisMonth), onPressed: () => _setPeriod(_thisMonth())),
                ActionChip(label: Text(l10n.lastMonth), onPressed: () => _setPeriod(_lastMonth())),
                FilledButton.icon(
                  onPressed: report == null || _isSaving ? null : () => _savePdf(l10n),
                  icon: _isSaving
                      ? const SizedBox(width: 18, height: 18, child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white))
                      : const Icon(Icons.picture_as_pdf_outlined),
                  label: Text(l10n.downloadPdf),
                ),
              ],
            ),
            const SizedBox(height: 16),
            if (_error != null)
              Text(_error!, style: TextStyle(color: Theme.of(context).colorScheme.error))
            else if (report == null || _isLoading)
              const Expanded(child: Center(child: CircularProgressIndicator()))
            else
              Expanded(child: SingleChildScrollView(child: _content(l10n, report))),
          ],
        ),
      ),
    );
  }

  Widget _content(AppLocalizations l10n, Report report) {
    final days = NumberFormat('0.0', LocaleProvider.current.languageCode).format(report.averageDurationDays ?? 0);

    return Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      children: [
        Row(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Expanded(
              child: _card(
                l10n.earnings,
                Formatters.money(report.earnings ?? 0),
                l10n.earningsSplit(Formatters.money(report.earningsCash ?? 0), Formatters.money(report.earningsPayPal ?? 0)),
              ),
            ),
            const SizedBox(width: 16),
            Expanded(
              child: _card(l10n.finishedRepairs, '${report.finishedRepairs ?? 0}', l10n.averageDuration(l10n.daysAmount(days))),
            ),
            const SizedBox(width: 16),
            Expanded(
              child: _card(
                l10n.unpaidRepairs,
                Formatters.money(report.unpaidAmount ?? 0),
                l10n.repairCount(report.unpaidRepairs ?? 0),
              ),
            ),
          ],
        ),
        const SizedBox(height: 16),
        Card(
          child: Padding(
            padding: const EdgeInsets.all(18),
            child: Column(
              children: [
                _amountRow(l10n.labour, report.labourTotal ?? 0),
                _amountRow(l10n.partsPrice, report.partsTotal ?? 0),
                const Divider(),
                _amountRow(l10n.totalPrice, report.repairsTotal ?? 0, bold: true),
                _amountRow(l10n.averagePrice, report.averageRepairPrice ?? 0),
              ],
            ),
          ),
        ),
        const SizedBox(height: 16),
        Row(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Expanded(
              child: _tableCard(
                l10n.workByService,
                [l10n.service, l10n.repairs, l10n.amount],
                (report.services ?? []).map((s) => [s.serviceName ?? '', '${s.repairs}', Formatters.money(s.amount ?? 0)]).toList(),
                l10n,
              ),
            ),
            const SizedBox(width: 16),
            Expanded(
              child: _tableCard(
                l10n.mostUsedParts,
                [l10n.part, l10n.quantity, l10n.amount],
                (report.parts ?? []).map((p) => [p.partName ?? '', '${p.quantity}', Formatters.money(p.amount ?? 0)]).toList(),
                l10n,
              ),
            ),
          ],
        ),
      ],
    );
  }

  static Widget _card(String title, String value, String details) {
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(18),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text(title, style: const TextStyle(color: AppColors.textSecondary)),
            const SizedBox(height: 6),
            Text(value, style: const TextStyle(fontSize: 26, fontWeight: FontWeight.w700)),
            const SizedBox(height: 4),
            Text(details, style: const TextStyle(color: AppColors.textSecondary, fontSize: 12)),
          ],
        ),
      ),
    );
  }

  static Widget _amountRow(String label, double amount, {bool bold = false}) {
    final style = TextStyle(fontWeight: bold ? FontWeight.w700 : FontWeight.normal);
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 4),
      child: Row(children: [Expanded(child: Text(label, style: style)), Text(Formatters.money(amount), style: style)]),
    );
  }

  static Widget _tableCard(String title, List<String> headers, List<List<String>> rows, AppLocalizations l10n) {
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(18),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            Text(title, style: const TextStyle(fontWeight: FontWeight.w700, fontSize: 16)),
            const SizedBox(height: 8),
            if (rows.isEmpty)
              Text(l10n.noDataInPeriod, style: const TextStyle(color: AppColors.textSecondary))
            else
              DataTable(
                headingRowHeight: 40,
                columnSpacing: 20,
                horizontalMargin: 8,
                columns: [
                  DataColumn(label: Text(headers[0])),
                  DataColumn(label: Text(headers[1]), numeric: true),
                  DataColumn(label: Text(headers[2]), numeric: true),
                ],
                rows: rows.map((r) => DataRow(cells: r.map((c) => DataCell(Text(c))).toList())).toList(),
              ),
          ],
        ),
      ),
    );
  }
}
