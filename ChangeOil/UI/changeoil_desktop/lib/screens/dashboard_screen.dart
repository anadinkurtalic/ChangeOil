import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../layouts/master_screen.dart';
import '../providers/auth_provider.dart';

/// First page after login. Cards, chart and the activity list are added as part of the Dashboard module.
class DashboardScreen extends StatelessWidget {
  const DashboardScreen({super.key});

  @override
  Widget build(BuildContext context) {
    final auth = context.watch<AuthProvider>();

    return MasterScreen(
      title: 'Dashboard',
      child: Center(
        child: Text(
          'Dobrodošli, ${auth.fullName}',
          style: Theme.of(context).textTheme.headlineSmall,
        ),
      ),
    );
  }
}
