import 'dart:convert';
import 'dart:typed_data';

import 'package:http/http.dart' as http;
import 'package:intl/intl.dart';

import '../models/report.dart';
import 'base_provider.dart';

class ReportProvider extends BaseProvider<Report> {
  ReportProvider() : super('Reports');

  @override
  Report fromJson(dynamic data) {
    return Report.fromJson(data);
  }

  Future<Report> load(DateTime from, DateTime to) async {
    final response = await http.get(_url('', from, to), headers: createHeaders());

    validateResponse(response);
    return fromJson(jsonDecode(response.body));
  }

  /// The same report as a PDF document, in the selected language.
  Future<Uint8List> pdf(DateTime from, DateTime to) async {
    final response = await http.get(_url('/Pdf', from, to), headers: createHeaders());

    validateResponse(response);
    return response.bodyBytes;
  }

  /// Hands the PDF report over for sending to [email]; the API returns once it is in the queue.
  Future<void> send(DateTime from, DateTime to, String email) async {
    final day = DateFormat('yyyy-MM-dd');
    final response = await http.post(
      Uri.parse('${BaseProvider.baseUrl}$endpoint/Send'),
      headers: createHeaders(),
      body: jsonEncode({'dateFrom': day.format(from), 'dateTo': day.format(to), 'email': email}),
    );

    validateResponse(response);
  }

  Uri _url(String path, DateTime from, DateTime to) {
    final day = DateFormat('yyyy-MM-dd');
    return Uri.parse('${BaseProvider.baseUrl}$endpoint$path?dateFrom=${day.format(from)}&dateTo=${day.format(to)}');
  }
}
