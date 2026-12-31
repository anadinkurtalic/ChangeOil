import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../providers/auth_provider.dart';
import '../screens/cities_screen.dart';
import '../screens/clients_screen.dart';
import '../screens/appointments_screen.dart';
import '../screens/countries_screen.dart';
import '../screens/dashboard_screen.dart';
import '../screens/fuel_types_screen.dart';
import '../screens/login_screen.dart';
import '../screens/parts_screen.dart';
import '../screens/repairs_screen.dart';
import '../screens/replacement_vehicles_screen.dart';
import '../screens/reviews_screen.dart';
import '../screens/service_categories_screen.dart';
import '../screens/tags_screen.dart';
import '../screens/vehicle_brands_screen.dart';
import '../screens/workshops_screen.dart';
import '../theme/app_theme.dart';
import '../widgets/app_logo.dart';
import '../widgets/confirm_dialog.dart';
import '../widgets/language_selector.dart';

/// Common frame of all administration screens: fixed side menu (as in the mockups), page title and logout.
/// The menu depends on the role: the platform administrator manages reference data,
/// a workshop employee manages the modules of their own workshop.
class MasterScreen extends StatelessWidget {
  const MasterScreen({super.key, required this.title, required this.child});

  /// First screen after login for the signed-in role.
  static Widget homeScreen(AuthProvider auth) {
    return auth.isAdmin ? const WorkshopsScreen() : const DashboardScreen();
  }

  /// Screen title; also used to highlight the selected menu item.
  final String title;
  final Widget child;

  Future<void> _confirmLogout(BuildContext context) async {
    final l10n = AppLocalizations.of(context);
    final confirmed = await showConfirmDialog(
      context,
      title: l10n.signOutTitle,
      message: l10n.signOutConfirm,
      confirmLabel: l10n.signOut,
    );
    if (!confirmed || !context.mounted) return;

    context.read<AuthProvider>().logout();
    Navigator.pushAndRemoveUntil(
      context,
      MaterialPageRoute(builder: (_) => const LoginScreen()),
      (route) => false,
    );
  }

  @override
  Widget build(BuildContext context) {
    final auth = context.watch<AuthProvider>();

    return Scaffold(
      body: Row(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          _buildSidebar(context, auth),
          Expanded(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.stretch,
              children: [
                Padding(
                  padding: const EdgeInsets.fromLTRB(24, 24, 24, 0),
                  child: Text(
                    title,
                    style: const TextStyle(
                      fontSize: 26,
                      fontWeight: FontWeight.w700,
                      color: AppColors.textPrimary,
                    ),
                  ),
                ),
                Expanded(child: child),
              ],
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildSidebar(BuildContext context, AuthProvider auth) {
    final l10n = AppLocalizations.of(context);

    return Container(
      width: 250,
      color: AppColors.sidebar,
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          Padding(
            padding: const EdgeInsets.fromLTRB(20, 28, 20, 4),
            child: const AppLogo(onDark: true),
          ),
          Padding(
            padding: const EdgeInsets.fromLTRB(20, 0, 20, 20),
            child: Text(
              auth.isAdmin ? l10n.platformAdministration : auth.workshopName,
              style: const TextStyle(color: Colors.white60, fontSize: 13),
            ),
          ),
          Expanded(
            child: ListView(
              padding: const EdgeInsets.symmetric(horizontal: 12),
              children: [
                if (auth.isAdmin) ...[
                  _menuItem(context, Icons.store_outlined, l10n.workshopListTitle, () => const WorkshopsScreen()),
                  const SizedBox(height: 12),
                  _sectionTitle(l10n.referenceData),
                  _menuItem(context, Icons.public, l10n.countryListTitle, () => const CountriesScreen()),
                  _menuItem(context, Icons.location_city, l10n.cityListTitle, () => const CitiesScreen()),
                  _menuItem(context, Icons.directions_car_outlined, l10n.vehicleBrandListTitle, () => const VehicleBrandsScreen()),
                  _menuItem(context, Icons.local_gas_station_outlined, l10n.fuelTypeListTitle, () => const FuelTypesScreen()),
                  _menuItem(context, Icons.build_outlined, l10n.serviceCategoryListTitle, () => const ServiceCategoriesScreen()),
                  _menuItem(context, Icons.sell_outlined, l10n.tagListTitle, () => const TagsScreen()),
                ] else ...[
                  _menuItem(context, Icons.dashboard_outlined, l10n.dashboard, () => const DashboardScreen()),
                  _menuItem(context, Icons.event_note_outlined, l10n.appointmentListTitle, () => const AppointmentsScreen()),
                  _menuItem(context, Icons.build_outlined, l10n.repairListTitle, () => const RepairsScreen()),
                  _menuItem(context, Icons.inventory_2_outlined, l10n.partListTitle, () => const PartsScreen()),
                  _menuItem(context, Icons.car_rental, l10n.replacementVehicleListTitle, () => const ReplacementVehiclesScreen()),
                  _menuItem(context, Icons.people_outline, l10n.clientListTitle, () => const ClientsScreen()),
                  _menuItem(context, Icons.star_outline, l10n.reviewListTitle, () => const ReviewsScreen()),
                ],
              ],
            ),
          ),
          const Padding(
            padding: EdgeInsets.symmetric(horizontal: 16, vertical: 8),
            child: LanguageSelector(onDark: true),
          ),
          const Divider(color: Colors.white24, height: 1),
          Padding(
            padding: const EdgeInsets.fromLTRB(16, 12, 8, 16),
            child: Row(
              children: [
                CircleAvatar(
                  radius: 18,
                  backgroundColor: AppColors.sidebarSelected,
                  child: Text(
                    _initials(auth.fullName),
                    style: const TextStyle(color: Colors.white, fontSize: 13),
                  ),
                ),
                const SizedBox(width: 10),
                Expanded(
                  child: Text(
                    auth.fullName,
                    overflow: TextOverflow.ellipsis,
                    style: const TextStyle(color: Colors.white),
                  ),
                ),
                IconButton(
                  tooltip: l10n.signOut,
                  icon: const Icon(Icons.logout, color: Colors.white70),
                  onPressed: () => _confirmLogout(context),
                ),
              ],
            ),
          ),
        ],
      ),
    );
  }

  Widget _sectionTitle(String text) {
    return Padding(
      padding: const EdgeInsets.fromLTRB(12, 8, 12, 8),
      child: Text(
        text.toUpperCase(),
        style: const TextStyle(
          color: Colors.white54,
          fontSize: 11,
          fontWeight: FontWeight.w600,
          letterSpacing: 0.8,
        ),
      ),
    );
  }

  Widget _menuItem(BuildContext context, IconData icon, String label, Widget Function() screen) {
    final isSelected = label == title;

    return Padding(
      padding: const EdgeInsets.only(bottom: 4),
      child: Material(
        color: isSelected ? AppColors.sidebarSelected : Colors.transparent,
        borderRadius: BorderRadius.circular(10),
        child: InkWell(
          borderRadius: BorderRadius.circular(10),
          onTap: isSelected
              ? null
              : () => Navigator.pushReplacement(
                    context,
                    PageRouteBuilder(
                      pageBuilder: (_, _, _) => screen(),
                      transitionDuration: Duration.zero,
                    ),
                  ),
          child: Padding(
            padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 11),
            child: Row(
              children: [
                Icon(icon, size: 20, color: isSelected ? Colors.white : Colors.white70),
                const SizedBox(width: 12),
                Text(
                  label,
                  style: TextStyle(
                    color: isSelected ? Colors.white : Colors.white70,
                    fontWeight: isSelected ? FontWeight.w600 : FontWeight.normal,
                  ),
                ),
              ],
            ),
          ),
        ),
      ),
    );
  }

  static String _initials(String fullName) {
    final parts = fullName.split(' ').where((p) => p.isNotEmpty).toList();
    return parts.take(2).map((p) => p[0].toUpperCase()).join();
  }
}
