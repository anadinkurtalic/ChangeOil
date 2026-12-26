import 'dart:convert';

import 'package:file_picker/file_picker.dart';
import 'package:flutter/material.dart';
import 'package:flutter_form_builder/flutter_form_builder.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../layouts/master_screen.dart';
import '../models/user.dart';
import '../providers/user_provider.dart';
import '../utils/api_client_exception.dart';
import '../utils/utils_widgets.dart';
import '../utils/validators.dart';

class ProfileSettingsScreen extends StatefulWidget {
  const ProfileSettingsScreen({super.key, required this.user});

  final User user;

  @override
  State<ProfileSettingsScreen> createState() => _ProfileSettingsScreenState();
}

class _ProfileSettingsScreenState extends State<ProfileSettingsScreen> {
  final _formKey = GlobalKey<FormBuilderState>();

  late final UserProvider _userProvider;

  String? _base64ProfileImage;
  bool _isSaving = false;
  String? _errorMessage;

  @override
  void initState() {
    super.initState();
    _userProvider = context.read<UserProvider>();
    _base64ProfileImage = widget.user.profileImageBase64;
  }

  Future<void> _pickImage() async {
    final file = await FilePicker.pickFile(type: FileType.image);
    if (file == null) return;

    final bytes = await file.readAsBytes();
    setState(() => _base64ProfileImage = base64Encode(bytes));
  }

  Future<void> _save() async {
    if (!_formKey.currentState!.saveAndValidate()) {
      return;
    }

    final request = Map<String, dynamic>.of(_formKey.currentState!.value);
    if (_base64ProfileImage != null) {
      request['profileImageBase64'] = _base64ProfileImage;
    }

    setState(() {
      _isSaving = true;
      _errorMessage = null;
    });

    try {
      await _userProvider.update(widget.user.id!, request);

      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(AppLocalizations.of(context).profileSaved)),
      );
      Navigator.pop(context, 'reload');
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
      title: l10n.editProfile,
      child: SingleChildScrollView(
        padding: const EdgeInsets.all(16),
        child: Card(
          child: Padding(
            padding: const EdgeInsets.all(16),
            child: FormBuilder(
              key: _formKey,
              initialValue: {
                'firstName': widget.user.firstName,
                'lastName': widget.user.lastName,
                'username': widget.user.username,
                'email': widget.user.email,
                'phoneNumber': widget.user.phoneNumber,
              },
              child: Column(
                children: [
                  InkWell(
                    onTap: _pickImage,
                    child: CircleAvatar(
                      backgroundImage: _base64ProfileImage != null
                          ? imageProviderFromBase64(_base64ProfileImage!)
                          : const AssetImage('assets/images/no_profile.png'),
                      radius: 70,
                    ),
                  ),
                  const SizedBox(height: 4),
                  Text(l10n.tapPictureToChange),
                  FormBuilderTextField(
                    name: 'firstName',
                    decoration: InputDecoration(labelText: l10n.firstName),
                    validator: (value) => Validators.required(l10n, value, l10n.firstName),
                  ),
                  FormBuilderTextField(
                    name: 'lastName',
                    decoration: InputDecoration(labelText: l10n.lastName),
                    validator: (value) => Validators.required(l10n, value, l10n.lastName),
                  ),
                  FormBuilderTextField(
                    name: 'username',
                    decoration: InputDecoration(labelText: l10n.username),
                    validator: (value) =>
                        Validators.required(l10n, value, l10n.username),
                  ),
                  FormBuilderTextField(
                    name: 'email',
                    keyboardType: TextInputType.emailAddress,
                    decoration: InputDecoration(labelText: l10n.email),
                    validator: (value) => Validators.email(l10n, value),
                  ),
                  FormBuilderTextField(
                    name: 'phoneNumber',
                    keyboardType: TextInputType.phone,
                    decoration: InputDecoration(labelText: l10n.phone),
                    validator: (value) => Validators.optionalPhone(l10n, value),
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
