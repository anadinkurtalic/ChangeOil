/// Application configuration. The API address is passed at startup:
/// `flutter run --dart-define=BASE_URL=http://10.0.2.2:5126/`
/// (10.0.2.2 is the address of the computer as seen from the Android emulator).
class AppConfig {
  AppConfig._();

  static const String baseUrl = String.fromEnvironment(
    'BASE_URL',
    defaultValue: 'http://10.0.2.2:5126/',
  );
}
