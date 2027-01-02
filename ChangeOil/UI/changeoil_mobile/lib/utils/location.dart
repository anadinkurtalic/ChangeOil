import 'package:geolocator/geolocator.dart';
import 'package:latlong2/latlong.dart';

/// The client's current position from GPS. Returns null when location is turned off, the permission
/// is refused or no position arrives in time; the app then works without distances.
class Location {
  Location._();

  /// Used for the map when the client's position is not known.
  static const LatLng defaultCenter = LatLng(43.3438, 17.8078); // Mostar

  static Future<LatLng?> current() async {
    try {
      if (!await Geolocator.isLocationServiceEnabled()) {
        return null;
      }

      var permission = await Geolocator.checkPermission();
      if (permission == LocationPermission.denied) {
        permission = await Geolocator.requestPermission();
      }
      if (permission == LocationPermission.denied || permission == LocationPermission.deniedForever) {
        return null;
      }

      final position = await Geolocator.getCurrentPosition(
        locationSettings: const LocationSettings(accuracy: LocationAccuracy.high, timeLimit: Duration(seconds: 10)),
      );
      return LatLng(position.latitude, position.longitude);
    } catch (_) {
      final last = await Geolocator.getLastKnownPosition();
      return last == null ? null : LatLng(last.latitude, last.longitude);
    }
  }
}
