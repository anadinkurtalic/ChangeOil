/// Application configuration. The API address is passed at startup:
/// `flutter run --dart-define=BASE_URL=http://localhost:5126/`
class AppConfig {
  AppConfig._();

  static const String baseUrl = String.fromEnvironment(
    'BASE_URL',
    defaultValue: 'http://localhost:5126/',
  );
}
