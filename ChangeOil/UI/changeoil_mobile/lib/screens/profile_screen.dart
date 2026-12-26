import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../models/user.dart';
import '../providers/auth_provider.dart';
import '../providers/user_provider.dart';
import '../utils/api_client_exception.dart';
import '../utils/utils_widgets.dart';
import '../widgets/language_selector.dart';
import 'change_password_screen.dart';
import 'login_screen.dart';
import 'profile_settings_screen.dart';

class ProfileScreen extends StatefulWidget {
  const ProfileScreen({super.key});

  @override
  State<ProfileScreen> createState() => _ProfileScreenState();
}

class _ProfileScreenState extends State<ProfileScreen> {
  late final UserProvider _userProvider;

  User? _user;
  String? _errorMessage;

  @override
  void initState() {
    super.initState();
    _userProvider = context.read<UserProvider>();
    _loadUser();
  }

  Future<void> _loadUser() async {
    try {
      final userId = int.tryParse(
        AuthProvider.accessTokenDecoded?['Id']?.toString() ?? '',
      );
      final user = await _userProvider.getById(userId ?? 0);

      if (!mounted) return;
      setState(() {
        _user = user;
        _errorMessage = null;
      });
    } on ApiClientException catch (e) {
      if (!mounted) return;
      setState(() => _errorMessage = e.message);
    }
  }

  Future<void> _logout() async {
    final l10n = AppLocalizations.of(context);
    final confirmed = await showDialog<bool>(
      context: context,
      builder: (dialogContext) => AlertDialog(
        title: Text(l10n.signOutTitle),
        content: Text(l10n.signOutConfirm),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(dialogContext, false),
            child: Text(l10n.cancel),
          ),
          TextButton(
            onPressed: () => Navigator.pop(dialogContext, true),
            child: Text(l10n.signOut),
          ),
        ],
      ),
    );

    if (confirmed != true || !mounted) return;

    context.read<AuthProvider>().logout();
    Navigator.of(context).pushAndRemoveUntil(
      MaterialPageRoute(builder: (_) => const LoginScreen()),
      (route) => false,
    );
  }

  @override
  Widget build(BuildContext context) {
    if (_errorMessage != null) {
      return Center(
        child: Padding(
          padding: const EdgeInsets.all(24),
          child: Text(
            _errorMessage!,
            textAlign: TextAlign.center,
            style: TextStyle(color: Theme.of(context).colorScheme.error),
          ),
        ),
      );
    }

    final user = _user;
    if (user == null) {
      return const Center(child: CircularProgressIndicator());
    }

    return SafeArea(
      child: SingleChildScrollView(
        child: Column(
          children: [
            const SizedBox(height: 40),
            _buildProfileInfo(user),
            const SizedBox(height: 40),
            _buildProfileMenu(user),
          ],
        ),
      ),
    );
  }

  Widget _buildProfileInfo(User user) {
    return Column(
      children: [
        CircleAvatar(
          backgroundImage: user.profileImageBase64 != null
              ? imageProviderFromBase64(user.profileImageBase64!)
              : const AssetImage('assets/images/no_profile.png'),
          radius: 70,
        ),
        const SizedBox(height: 20),
        Text(
          '${user.firstName} ${user.lastName}',
          style: const TextStyle(fontSize: 18, fontWeight: FontWeight.bold),
        ),
        Text(
          user.username ?? '',
          style: TextStyle(fontSize: 16, color: Colors.grey[600]),
        ),
      ],
    );
  }

  Widget _buildProfileMenu(User user) {
    final l10n = AppLocalizations.of(context);

    return Padding(
      padding: const EdgeInsets.symmetric(horizontal: 26),
      child: Card(
        child: Column(
          children: [
            ListTile(
              leading: const Icon(Icons.edit),
              title: Text(l10n.editProfile),
              onTap: () async {
                final result = await Navigator.push(
                  context,
                  MaterialPageRoute(
                    builder: (_) => ProfileSettingsScreen(user: user),
                  ),
                );

                if (result == 'reload') {
                  _loadUser();
                }
              },
            ),
            ListTile(
              leading: const Icon(Icons.lock_outline),
              title: Text(l10n.changePassword),
              onTap: () => Navigator.push(
                context,
                MaterialPageRoute(builder: (_) => const ChangePasswordScreen()),
              ),
            ),
            ListTile(
              leading: const Icon(Icons.language),
              title: Text(l10n.language),
              trailing: const LanguageSelector(),
            ),
            ListTile(
              leading: const Icon(Icons.logout),
              title: Text(l10n.signOut),
              onTap: _logout,
            ),
          ],
        ),
      ),
    );
  }
}
