import 'package:flutter/material.dart';
import 'package:flutter_form_builder/flutter_form_builder.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../layouts/master_screen.dart';
import '../providers/auth_provider.dart';
import '../providers/user_provider.dart';
import '../utils/api_client_exception.dart';
import '../utils/validators.dart';

class ChangePasswordScreen extends StatefulWidget {
  const ChangePasswordScreen({super.key});

  @override
  State<ChangePasswordScreen> createState() => _ChangePasswordScreenState();
}

class _ChangePasswordScreenState extends State<ChangePasswordScreen> {
  final _formKey = GlobalKey<FormBuilderState>();

  late final UserProvider _userProvider;

  bool _isSaving = false;
  String? _errorMessage;

  @override
  void initState() {
    super.initState();
    _userProvider = context.read<UserProvider>();
  }

  Future<void> _save() async {
    if (!_formKey.currentState!.saveAndValidate()) {
      return;
    }

    final values = _formKey.currentState!.value;

    setState(() {
      _isSaving = true;
      _errorMessage = null;
    });

    try {
      await _userProvider.changePassword({
        'id': AuthProvider.accessTokenDecoded?['Id'],
        'password': values['password'],
        'newPassword': values['newPassword'],
        'confirmNewPassword': values['confirmPassword'],
      });

      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(AppLocalizations.of(context).passwordChanged)),
      );
      Navigator.pop(context);
    } on ApiClientException catch (e) {
      setState(() => _errorMessage = e.message);
    } finally {
      if (mounted) {
        setState(() => _isSaving = false);
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);

    return MasterScreen(
      title: l10n.changePassword,
      child: SingleChildScrollView(
        padding: const EdgeInsets.all(24),
        child: Card(
          child: Padding(
            padding: const EdgeInsets.all(16),
            child: FormBuilder(
              key: _formKey,
              child: Column(
                children: [
                  FormBuilderTextField(
                    name: 'password',
                    obscureText: true,
                    decoration: InputDecoration(labelText: l10n.currentPassword),
                    validator: (value) =>
                        Validators.required(l10n, value, l10n.currentPassword),
                  ),
                  FormBuilderTextField(
                    name: 'newPassword',
                    obscureText: true,
                    decoration: InputDecoration(labelText: l10n.newPassword),
                    validator: (value) =>
                        Validators.password(l10n, value, l10n.newPassword),
                  ),
                  FormBuilderTextField(
                    name: 'confirmPassword',
                    obscureText: true,
                    decoration: InputDecoration(labelText: l10n.confirmNewPassword),
                    validator: (value) {
                      final missing = Validators.required(
                        l10n,
                        value,
                        l10n.confirmNewPassword,
                      );
                      if (missing != null) return missing;
                      if (value != _formKey.currentState?.fields['newPassword']?.value) {
                        return l10n.passwordMismatch;
                      }
                      return null;
                    },
                  ),
                  if (_errorMessage != null) ...[
                    const SizedBox(height: 12),
                    Text(
                      _errorMessage!,
                      style: TextStyle(
                        color: Theme.of(context).colorScheme.error,
                      ),
                    ),
                  ],
                  const SizedBox(height: 24),
                  SizedBox(
                    width: double.infinity,
                    child: FilledButton(
                      onPressed: _isSaving ? null : _save,
                      child: Text(l10n.save),
                    ),
                  ),
                ],
              ),
            ),
          ),
        ),
      ),
    );
  }
}
