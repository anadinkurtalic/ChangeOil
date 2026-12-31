import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../l10n/app_localizations.dart';
import '../layouts/master_screen.dart';
import '../models/city.dart';
import '../models/search_result.dart';
import '../models/service_category.dart';
import '../models/tag.dart';
import '../models/workshop.dart';
import '../providers/city_provider.dart';
import '../providers/service_category_provider.dart';
import '../providers/tag_provider.dart';
import '../providers/workshop_provider.dart';
import '../theme/app_theme.dart';
import '../utils/api_client_exception.dart';
import '../utils/messages.dart';
import '../utils/server_field_errors.dart';
import '../utils/validators.dart';
import '../widgets/form_dialog.dart';
import '../widgets/paged_list_view.dart';
import '../widgets/search_field.dart';
import '../widgets/status_chip.dart';

/// Loads all cities for dropdowns (the list is short, so one request is enough).
Future<List<City>> _loadCities(BuildContext context) async {
  final result = await context.read<CityProvider>().get(filter: {'pageSize': 1000});
  return result.items ?? [];
}

/// Loads all service categories (the services a workshop can offer).
Future<List<ServiceCategory>> _loadServices(BuildContext context) async {
  final result = await context.read<ServiceCategoryProvider>().get(filter: {'pageSize': 1000});
  return result.items ?? [];
}

/// Workshops of the platform, managed by the platform administrator.
/// Workshops are not deleted, only deactivated (appointments and repairs are linked to them).
class WorkshopsScreen extends StatefulWidget {
  const WorkshopsScreen({super.key});

  @override
  State<WorkshopsScreen> createState() => _WorkshopsScreenState();
}

class _WorkshopsScreenState extends State<WorkshopsScreen> {
  final _listKey = GlobalKey<PagedListViewState<Workshop>>();
  final _nameController = TextEditingController();
  late final WorkshopProvider _provider;
  List<City> _cities = [];
  List<ServiceCategory> _services = [];
  int? _cityId;
  int? _serviceCategoryId;
  bool? _isActive;

  @override
  void initState() {
    super.initState();
    _provider = context.read<WorkshopProvider>();
    _loadFilterOptions();
  }

  @override
  void dispose() {
    _nameController.dispose();
    super.dispose();
  }

  Future<void> _loadFilterOptions() async {
    try {
      final cities = await _loadCities(context);
      if (!mounted) return;
      final services = await _loadServices(context);
      if (mounted) {
        setState(() {
          _cities = cities;
          _services = services;
        });
      }
    } on ApiClientException catch (e) {
      if (mounted) {
        showErrorMessage(context, e.message);
      }
    }
  }

  Future<SearchResult<Workshop>> _fetch(Map<String, dynamic> paging) {
    final name = _nameController.text.trim();
    return _provider.get(
      filter: {
        ...paging,
        if (name.isNotEmpty) 'name': name,
        if (_cityId != null) 'cityId': _cityId,
        if (_serviceCategoryId != null) 'serviceCategoryId': _serviceCategoryId,
        if (_isActive != null) 'isActive': _isActive,
      },
    );
  }

  void _search() => _listKey.currentState?.reload(resetPage: true);

  Future<bool> _openForm([Workshop? workshop]) async {
    final result = await showDialog<_SavedWorkshop>(
      context: context,
      barrierDismissible: false,
      builder: (_) => WorkshopFormDialog(workshop: workshop),
    );
    if (result == null || !mounted) return false;

    final l10n = AppLocalizations.of(context);
    final name = result.workshop.name ?? '';
    showSuccessMessage(
      context,
      result.employeeUsername != null
          ? l10n.workshopAdded(name, result.employeeUsername!)
          : l10n.workshopUpdated(name),
    );
    return true;
  }

  /// Comma-separated names (services, tags) shortened to two lines.
  static Widget _namesCell(Iterable<String?> names) {
    return SizedBox(
      width: 200,
      child: Text(
        names.whereType<String>().join(', '),
        maxLines: 2,
        overflow: TextOverflow.ellipsis,
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);

    return MasterScreen(
      title: l10n.workshopListTitle,
      child: PagedListView<Workshop>(
        key: _listKey,
        fetch: _fetch,
        columns: [
          ListColumn(l10n.name, (w) => Text(w.name ?? '')),
          ListColumn(l10n.city, (w) => Text(w.cityName ?? '')),
          ListColumn(l10n.phone, (w) => Text(w.phoneNumber ?? '')),
          ListColumn(l10n.services, (w) => _namesCell((w.services ?? []).map((s) => s.name))),
          ListColumn(l10n.tags, (w) => _namesCell((w.tags ?? []).map((t) => t.name))),
          ListColumn(
            l10n.status,
            (w) => w.isActive == true
                ? StatusChip.success(label: l10n.active)
                : StatusChip.neutral(label: l10n.inactive),
          ),
        ],
        filters: Wrap(
          spacing: 16,
          runSpacing: 12,
          children: [
            SearchField(
              controller: _nameController,
              label: l10n.searchByName,
              onSearch: _search,
            ),
            SizedBox(
              width: 220,
              child: DropdownButtonFormField<int?>(
                initialValue: _cityId,
                isExpanded: true,
                decoration: InputDecoration(labelText: l10n.city, isDense: true),
                items: [
                  DropdownMenuItem<int?>(value: null, child: Text(l10n.allCities)),
                  ..._cities.map(
                    (c) => DropdownMenuItem<int?>(value: c.id, child: Text(c.name ?? '')),
                  ),
                ],
                onChanged: (value) {
                  _cityId = value;
                  _search();
                },
              ),
            ),
            SizedBox(
              width: 220,
              child: DropdownButtonFormField<int?>(
                initialValue: _serviceCategoryId,
                isExpanded: true,
                decoration: InputDecoration(labelText: l10n.services, isDense: true),
                items: [
                  DropdownMenuItem<int?>(value: null, child: Text(l10n.allServices)),
                  ..._services.map(
                    (s) => DropdownMenuItem<int?>(value: s.id, child: Text(s.name ?? '')),
                  ),
                ],
                onChanged: (value) {
                  _serviceCategoryId = value;
                  _search();
                },
              ),
            ),
            SizedBox(
              width: 170,
              child: DropdownButtonFormField<bool?>(
                initialValue: _isActive,
                isExpanded: true,
                decoration: InputDecoration(labelText: l10n.status, isDense: true),
                items: [
                  DropdownMenuItem<bool?>(value: null, child: Text(l10n.allStatuses)),
                  DropdownMenuItem<bool?>(value: true, child: Text(l10n.active)),
                  DropdownMenuItem<bool?>(value: false, child: Text(l10n.inactive)),
                ],
                onChanged: (value) {
                  _isActive = value;
                  _search();
                },
              ),
            ),
          ],
        ),
        addLabel: l10n.workshopAdd,
        onAdd: _openForm,
        onEdit: _openForm,
      ),
    );
  }
}

/// Result of the form: the saved workshop and, for a new workshop, the username of the created employee account.
class _SavedWorkshop {
  const _SavedWorkshop(this.workshop, this.employeeUsername);

  final Workshop workshop;
  final String? employeeUsername;
}

class WorkshopFormDialog extends StatefulWidget {
  const WorkshopFormDialog({super.key, this.workshop});

  /// The workshop to edit, or null to add a new one (together with the employee account).
  final Workshop? workshop;

  @override
  State<WorkshopFormDialog> createState() => _WorkshopFormDialogState();
}

class _WorkshopFormDialogState extends State<WorkshopFormDialog> {
  final _formKey = GlobalKey<FormState>();
  final _serverErrors = ServerFieldErrors();

  late final TextEditingController _name;
  late final TextEditingController _description;
  late final TextEditingController _address;
  late final TextEditingController _latitude;
  late final TextEditingController _longitude;
  late final TextEditingController _phone;
  late final TextEditingController _email;
  late final TextEditingController _opensAtText;
  late final TextEditingController _closesAtText;
  final _employeeFirstName = TextEditingController();
  final _employeeLastName = TextEditingController();
  final _employeeUsername = TextEditingController();
  final _employeeEmail = TextEditingController();
  final _employeePassword = TextEditingController();

  List<City>? _cities;
  List<Tag>? _tags;
  List<ServiceCategory>? _services;
  int? _cityId;
  late Set<int> _tagIds;
  late Set<int> _serviceIds;
  TimeOfDay? _opensAt;
  TimeOfDay? _closesAt;
  late bool _isActive;
  String? _generalError;

  bool get _isNew => widget.workshop == null;

  @override
  void initState() {
    super.initState();
    final workshop = widget.workshop;
    _name = TextEditingController(text: workshop?.name ?? '');
    _description = TextEditingController(text: workshop?.description ?? '');
    _address = TextEditingController(text: workshop?.address ?? '');
    _latitude = TextEditingController(text: workshop?.latitude?.toString() ?? '');
    _longitude = TextEditingController(text: workshop?.longitude?.toString() ?? '');
    _phone = TextEditingController(text: workshop?.phoneNumber ?? '');
    _email = TextEditingController(text: workshop?.email ?? '');
    _opensAt = _parseTime(workshop?.opensAt);
    _closesAt = _parseTime(workshop?.closesAt);
    _opensAtText = TextEditingController(text: _formatTime(_opensAt));
    _closesAtText = TextEditingController(text: _formatTime(_closesAt));
    _cityId = workshop?.cityId;
    _tagIds = {...?workshop?.tags?.map((t) => t.id).whereType<int>()};
    _serviceIds = {...?workshop?.services?.map((s) => s.id).whereType<int>()};
    _isActive = workshop?.isActive ?? true;
    _loadOptions();
  }

  @override
  void dispose() {
    for (final controller in [
      _name, _description, _address, _latitude, _longitude, _phone, _email, _opensAtText, _closesAtText,
      _employeeFirstName, _employeeLastName, _employeeUsername, _employeeEmail, _employeePassword,
    ]) {
      controller.dispose();
    }
    super.dispose();
  }

  Future<void> _loadOptions() async {
    try {
      final tagProvider = context.read<TagProvider>();
      final cities = await _loadCities(context);
      if (!mounted) return;
      final services = await _loadServices(context);
      final tags = await tagProvider.get(filter: {'pageSize': 1000});
      if (mounted) {
        setState(() {
          _cities = cities;
          _services = services;
          _tags = tags.items ?? [];
        });
      }
    } on ApiClientException catch (e) {
      if (mounted) {
        setState(() {
          _cities = [];
          _services = [];
          _tags = [];
          _generalError = e.message;
        });
      }
    }
  }

  static TimeOfDay? _parseTime(String? value) {
    final parts = (value ?? '').split(':');
    if (parts.length < 2) return null;
    final hour = int.tryParse(parts[0]);
    final minute = int.tryParse(parts[1]);
    return hour == null || minute == null ? null : TimeOfDay(hour: hour, minute: minute);
  }

  static String _formatTime(TimeOfDay? time) => time == null
      ? ''
      : '${time.hour.toString().padLeft(2, '0')}:${time.minute.toString().padLeft(2, '0')}';

  static int _minutes(TimeOfDay time) => time.hour * 60 + time.minute;

  Future<void> _pickTime({required bool opens}) async {
    final picked = await showTimePicker(
      context: context,
      initialTime: (opens ? _opensAt : _closesAt) ?? TimeOfDay(hour: opens ? 8 : 16, minute: 0),
      builder: (context, child) => MediaQuery(
        data: MediaQuery.of(context).copyWith(alwaysUse24HourFormat: true),
        child: child!,
      ),
    );
    if (picked == null) return;

    setState(() {
      if (opens) {
        _opensAt = picked;
        _opensAtText.text = _formatTime(picked);
      } else {
        _closesAt = picked;
        _closesAtText.text = _formatTime(picked);
      }
      _serverErrors.clear('closesAt');
    });
  }

  Future<_SavedWorkshop?> _save() async {
    setState(() => _generalError = null);

    final description = _description.text.trim();
    final request = <String, dynamic>{
      'name': _name.text.trim(),
      'description': description.isEmpty ? null : description,
      'address': _address.text.trim(),
      'cityId': _cityId,
      'latitude': Validators.parseCoordinate(_latitude.text),
      'longitude': Validators.parseCoordinate(_longitude.text),
      'phoneNumber': _phone.text.trim(),
      'email': _email.text.trim(),
      'opensAt': '${_formatTime(_opensAt)}:00',
      'closesAt': '${_formatTime(_closesAt)}:00',
      'tagIds': _tagIds.toList(),
      'serviceCategoryIds': _serviceIds.toList(),
      if (_isNew)
        'employee': {
          'firstName': _employeeFirstName.text.trim(),
          'lastName': _employeeLastName.text.trim(),
          'username': _employeeUsername.text.trim(),
          'email': _employeeEmail.text.trim(),
          'password': _employeePassword.text,
        }
      else
        'isActive': _isActive,
    };
    final provider = context.read<WorkshopProvider>();

    try {
      final saved = _isNew
          ? await provider.insert(request)
          : await provider.update(widget.workshop!.id!, request);
      return _SavedWorkshop(saved, _isNew ? _employeeUsername.text.trim() : null);
    } on ApiClientException catch (e) {
      final message = _serverErrors.apply(e, _formKey.currentState!);
      setState(() => _generalError = message);
      return null;
    }
  }

  Widget _textField(
    TextEditingController controller,
    String label,
    String errorKey,
    String? Function(String?) validate, {
    bool obscureText = false,
    int maxLines = 1,
    TextInputType? keyboardType,
  }) {
    return TextFormField(
      controller: controller,
      obscureText: obscureText,
      maxLines: maxLines,
      keyboardType: keyboardType,
      decoration: InputDecoration(labelText: label),
      onChanged: (_) => _serverErrors.clear(errorKey),
      validator: (value) => validate(value) ?? _serverErrors.of(errorKey),
    );
  }

  Widget _timeField(TextEditingController controller, String label, {required bool opens}) {
    final l10n = AppLocalizations.of(context);

    return TextFormField(
      controller: controller,
      readOnly: true,
      decoration: InputDecoration(labelText: label, suffixIcon: const Icon(Icons.schedule)),
      onTap: () => _pickTime(opens: opens),
      validator: (_) {
        final time = opens ? _opensAt : _closesAt;
        if (time == null) return l10n.selectTime;
        if (!opens && _opensAt != null && _minutes(_opensAt!) >= _minutes(time)) {
          return l10n.openingBeforeClosing;
        }
        return opens ? null : _serverErrors.of('closesAt');
      },
    );
  }

  /// Multi-select with chips (used for services and tags). [errorKey] is the request field the API reports errors for.
  Widget _chipSelector({
    required List<({int id, String name})> options,
    required Set<int> selected,
    required String errorKey,
    required String emptyMessage,
  }) {
    return FormField<Set<int>>(
      validator: (_) => selected.isEmpty ? emptyMessage : _serverErrors.of(errorKey),
      builder: (field) => Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Wrap(
            spacing: 8,
            runSpacing: 8,
            children: options
                .map(
                  (option) => FilterChip(
                    label: Text(option.name),
                    selected: selected.contains(option.id),
                    onSelected: (isSelected) {
                      setState(() {
                        isSelected ? selected.add(option.id) : selected.remove(option.id);
                      });
                      _serverErrors.clear(errorKey);
                      field.didChange(selected);
                    },
                  ),
                )
                .toList(),
          ),
          if (field.errorText != null)
            Padding(
              padding: const EdgeInsets.only(top: 6, left: 12),
              child: Text(
                field.errorText!,
                style: TextStyle(color: Theme.of(context).colorScheme.error, fontSize: 12),
              ),
            ),
        ],
      ),
    );
  }

  static Widget _pair(Widget first, Widget second) {
    return Row(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Expanded(child: first),
        const SizedBox(width: 16),
        Expanded(child: second),
      ],
    );
  }

  static Widget _section(String title) {
    return Padding(
      padding: const EdgeInsets.only(top: 20, bottom: 12),
      child: Text(
        title,
        style: const TextStyle(fontWeight: FontWeight.w700, color: AppColors.textPrimary),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context);
    final cities = _cities;
    final tags = _tags;
    final services = _services;
    const gap = SizedBox(height: 12);

    return FormDialog<_SavedWorkshop>(
      title: _isNew ? l10n.workshopAdd : l10n.workshopEdit,
      formKey: _formKey,
      generalError: _generalError,
      onSave: _save,
      width: 640,
      children: cities == null || tags == null || services == null
          ? [const Center(child: CircularProgressIndicator())]
          : [
              _section(l10n.workshopDetailsSection),
              _textField(_name, l10n.name, 'name', (v) {
                final missing = Validators.required(l10n, v, l10n.name, maxLength: 100);
                if (missing != null) return missing;
                return v!.trim().length < 2 ? l10n.validationMinLength(l10n.name, 2) : null;
              }),
              gap,
              _textField(
                _description,
                l10n.description,
                'description',
                (v) => Validators.maxLength(l10n, v, l10n.description, 1000),
                maxLines: 3,
              ),
              _section(l10n.locationSection),
              _pair(
                _textField(
                  _address,
                  l10n.address,
                  'address',
                  (v) => Validators.required(l10n, v, l10n.address, maxLength: 200),
                ),
                DropdownButtonFormField<int>(
                  initialValue: _cityId,
                  isExpanded: true,
                  decoration: InputDecoration(labelText: l10n.city),
                  items: cities
                      .map((c) => DropdownMenuItem<int>(value: c.id, child: Text(c.name ?? '')))
                      .toList(),
                  onChanged: (value) {
                    _cityId = value;
                    _serverErrors.clear('cityId');
                    // "Already exists" is about the name in the selected city.
                    _serverErrors.clear('name');
                  },
                  validator: (value) => value == null ? l10n.selectCity : _serverErrors.of('cityId'),
                ),
              ),
              gap,
              _pair(
                _textField(
                  _latitude,
                  l10n.latitude,
                  'latitude',
                  (v) => Validators.coordinate(v, 90, l10n.latitudeRange),
                  keyboardType: const TextInputType.numberWithOptions(decimal: true, signed: true),
                ),
                _textField(
                  _longitude,
                  l10n.longitude,
                  'longitude',
                  (v) => Validators.coordinate(v, 180, l10n.longitudeRange),
                  keyboardType: const TextInputType.numberWithOptions(decimal: true, signed: true),
                ),
              ),
              _section(l10n.contactSection),
              _pair(
                _textField(_phone, l10n.phone, 'phoneNumber', (v) => Validators.phone(l10n, v, l10n.phone)),
                _textField(_email, l10n.email, 'email', (v) => Validators.email(l10n, v, l10n.email)),
              ),
              gap,
              _pair(
                _timeField(_opensAtText, l10n.opensAt, opens: true),
                _timeField(_closesAtText, l10n.closesAt, opens: false),
              ),
              _section(l10n.services),
              Text(l10n.servicesHint, style: const TextStyle(color: AppColors.textSecondary)),
              gap,
              _chipSelector(
                options: [for (final s in services) (id: s.id!, name: s.name ?? '')],
                selected: _serviceIds,
                errorKey: 'serviceCategoryIds',
                emptyMessage: l10n.selectAtLeastOneService,
              ),
              _section(l10n.tags),
              _chipSelector(
                options: [for (final t in tags) (id: t.id!, name: t.name ?? '')],
                selected: _tagIds,
                errorKey: 'tagIds',
                emptyMessage: l10n.selectAtLeastOneTag,
              ),
              if (_isNew) ...[
                _section(l10n.employeeAccountSection),
                Text(l10n.employeeAccountHint, style: const TextStyle(color: AppColors.textSecondary)),
                gap,
                _pair(
                  _textField(
                    _employeeFirstName,
                    l10n.firstName,
                    'employee.firstName',
                    (v) => Validators.required(l10n, v, l10n.firstName, maxLength: 50),
                  ),
                  _textField(
                    _employeeLastName,
                    l10n.lastName,
                    'employee.lastName',
                    (v) => Validators.required(l10n, v, l10n.lastName, maxLength: 50),
                  ),
                ),
                gap,
                _pair(
                  _textField(_employeeUsername, l10n.username, 'employee.username', (v) {
                    final missing = Validators.required(l10n, v, l10n.username, maxLength: 100);
                    if (missing != null) return missing;
                    return v!.trim().length < 3 ? l10n.validationMinLength(l10n.username, 3) : null;
                  }),
                  _textField(
                    _employeeEmail,
                    l10n.email,
                    'employee.email',
                    (v) => Validators.email(l10n, v, l10n.email),
                  ),
                ),
                gap,
                _textField(
                  _employeePassword,
                  l10n.password,
                  'employee.password',
                  (v) => Validators.password(l10n, v, l10n.password),
                  obscureText: true,
                ),
              ] else ...[
                const SizedBox(height: 12),
                SwitchListTile(
                  contentPadding: EdgeInsets.zero,
                  title: Text(l10n.workshopActive),
                  subtitle: Text(l10n.workshopActiveHint),
                  value: _isActive,
                  onChanged: (value) => setState(() => _isActive = value),
                ),
              ],
            ],
    );
  }
}
