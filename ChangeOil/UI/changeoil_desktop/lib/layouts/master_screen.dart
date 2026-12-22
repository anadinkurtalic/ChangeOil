import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../providers/auth_provider.dart';
import '../screens/cities_screen.dart';
import '../screens/countries_screen.dart';
import '../screens/dashboard_screen.dart';
import '../screens/fuel_types_screen.dart';
import '../screens/login_screen.dart';
import '../screens/service_categories_screen.dart';
import '../screens/tags_screen.dart';
import '../screens/vehicle_brands_screen.dart';
import '../widgets/confirm_dialog.dart';

/// Common frame of all administration screens: title, side menu and logout.
/// New modules (appointments, repairs, vehicles...) are added as menu items in the drawer.
class MasterScreen extends StatelessWidget {
  const MasterScreen({super.key, required this.title, required this.child});

  /// Screen title; also used to highlight the selected menu item.
  final String title;
  final Widget child;

  Future<void> _confirmLogout(BuildContext context) async {
    final confirmed = await showConfirmDialog(
      context,
      title: 'Sign out',
      message: 'Are you sure you want to sign out?',
      confirmLabel: 'Sign out',
    );
    if (!confirmed || !context.mounted) return;

    context.read<AuthProvider>().logout();
    Navigator.pushAndRemoveUntil(
      context,
      MaterialPageRoute(builder: (_) => const LoginScreen()),
      (route) => false,
    );
  }

  Widget _menuItem(BuildContext context, IconData icon, String label, Widget Function() screen) {
    final isSelected = label == title;

    return ListTile(
      leading: Icon(icon),
      title: Text(label),
      selected: isSelected,
      onTap: () {
        Navigator.pop(context);
        if (isSelected) return;
        Navigator.pushReplacement(
          context,
          MaterialPageRoute(builder: (_) => screen()),
        );
      },
    );
  }

  @override
  Widget build(BuildContext context) {
    final auth = context.watch<AuthProvider>();

    return Scaffold(
      appBar: AppBar(title: Text(title), centerTitle: true),
      drawer: Drawer(
        child: ListView(
          padding: EdgeInsets.zero,
          children: [
            DrawerHeader(
              decoration: BoxDecoration(
                color: Theme.of(context).colorScheme.primary,
              ),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                mainAxisAlignment: MainAxisAlignment.end,
                children: [
                  const Text(
                    'ChangeOil',
                    style: TextStyle(color: Colors.white, fontSize: 24),
                  ),
                  Text(
                    auth.fullName,
                    style: const TextStyle(color: Colors.white70),
                  ),
                ],
              ),
            ),
            _menuItem(context, Icons.dashboard_outlined, 'Dashboard', () => const DashboardScreen()),
            const Divider(),
            const Padding(
              padding: EdgeInsets.fromLTRB(16, 8, 16, 4),
              child: Text('Reference data', style: TextStyle(fontWeight: FontWeight.bold)),
            ),
            _menuItem(context, Icons.public, 'Countries', () => const CountriesScreen()),
            _menuItem(context, Icons.location_city, 'Cities', () => const CitiesScreen()),
            _menuItem(context, Icons.directions_car_outlined, 'Vehicle brands', () => const VehicleBrandsScreen()),
            _menuItem(context, Icons.local_gas_station_outlined, 'Fuel types', () => const FuelTypesScreen()),
            _menuItem(context, Icons.build_outlined, 'Service categories', () => const ServiceCategoriesScreen()),
            _menuItem(context, Icons.sell_outlined, 'Tags', () => const TagsScreen()),
            const Divider(),
            ListTile(
              leading: const Icon(Icons.logout),
              title: const Text('Sign out'),
              onTap: () => _confirmLogout(context),
            ),
          ],
        ),
      ),
      body: child,
    );
  }
}
