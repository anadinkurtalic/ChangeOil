import 'package:flutter/material.dart';

import '../l10n/app_localizations.dart';
import '../screens/home_screen.dart';
import '../screens/profile_screen.dart';
import '../screens/vehicles_screen.dart';
import '../screens/workshops_screen.dart';

/// Main screen after login with bottom navigation. New screens (services, vehicles, appointments...)
/// are added as new items in `_screens` and `BottomNavigationBar`.
class ContainerScreen extends StatefulWidget {
  const ContainerScreen({super.key});

  @override
  State<ContainerScreen> createState() => _ContainerScreenState();
}

class _ContainerScreenState extends State<ContainerScreen> {
  int _selectedIndex = 0;

  static const List<Widget> _screens = [HomeScreen(), WorkshopsScreen(), VehiclesScreen(), ProfileScreen()];

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);

    return Scaffold(
      body: _screens[_selectedIndex],
      bottomNavigationBar: BottomNavigationBar(
        currentIndex: _selectedIndex,
        // With four items the bar would otherwise switch to the "shifting" style and hide the labels.
        type: BottomNavigationBarType.fixed,
        onTap: (index) => setState(() => _selectedIndex = index),
        items: [
          BottomNavigationBarItem(icon: const Icon(Icons.home_outlined), label: l10n.home),
          BottomNavigationBarItem(icon: const Icon(Icons.map_outlined), label: l10n.workshops),
          BottomNavigationBarItem(icon: const Icon(Icons.directions_car_outlined), label: l10n.vehicles),
          BottomNavigationBarItem(icon: const Icon(Icons.person_outline), label: l10n.profile),
        ],
      ),
    );
  }
}
