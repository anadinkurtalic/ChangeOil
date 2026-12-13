import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../providers/auth_provider.dart';

/// Client home page. City, banner, menu and recommended services are added as part of the Home screen.
class HomeScreen extends StatelessWidget {
  const HomeScreen({super.key});

  @override
  Widget build(BuildContext context) {
    final auth = context.watch<AuthProvider>();

    return SafeArea(
      child: Center(
        child: Text(
          'Dobrodošli, ${auth.fullName}',
          style: Theme.of(context).textTheme.headlineSmall,
        ),
      ),
    );
  }
}
