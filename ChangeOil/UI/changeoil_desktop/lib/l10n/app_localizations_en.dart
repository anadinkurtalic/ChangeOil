// ignore: unused_import
import 'package:intl/intl.dart' as intl;
import 'app_localizations.dart';

// ignore_for_file: type=lint

/// The translations for English (`en`).
class AppLocalizationsEn extends AppLocalizations {
  AppLocalizationsEn([String locale = 'en']) : super(locale);

  @override
  String get signIn => 'Sign in';

  @override
  String get signOut => 'Sign out';

  @override
  String get signOutTitle => 'Sign out';

  @override
  String get signOutConfirm => 'Are you sure you want to sign out?';

  @override
  String get cancel => 'Cancel';

  @override
  String get save => 'Save';

  @override
  String get username => 'Username';

  @override
  String get password => 'Password';

  @override
  String get enterUsername => 'Enter your username.';

  @override
  String get enterPassword => 'Enter your password.';

  @override
  String welcome(String name) {
    return 'Welcome, $name';
  }

  @override
  String get language => 'Language';

  @override
  String get serverNotReachable =>
      'The server is not reachable. Check that the API is running and that the address is correct.';

  @override
  String get signInFailed => 'Sign-in failed. Please try again.';

  @override
  String get sessionExpired =>
      'Your session has expired. Please sign in again.';

  @override
  String get noAccess =>
      'You do not have access to this part of the application.';

  @override
  String get serverError => 'Server error. Please try again later.';

  @override
  String get requestFailed =>
      'The request could not be completed. Please try again.';

  @override
  String validationRequired(String field) {
    return '$field is required.';
  }

  @override
  String validationMinLength(String field, int min) {
    return '$field must be at least $min characters long.';
  }

  @override
  String get appTitle => 'ChangeOil - administration';

  @override
  String get loginSubtitle =>
      'Sign in for administrators and workshop employees';

  @override
  String get wrongApplication =>
      'This application is for administrators and workshop employees. Clients use the mobile application.';

  @override
  String get platformAdministration => 'Platform administration';

  @override
  String get referenceData => 'Reference data';

  @override
  String get dashboard => 'Dashboard';

  @override
  String get delete => 'Delete';

  @override
  String get edit => 'Edit';

  @override
  String get actions => 'Actions';

  @override
  String get search => 'Search';

  @override
  String get searchByName => 'Search by name';

  @override
  String get name => 'Name';

  @override
  String get noRecordsFound => 'No records found.';

  @override
  String get previousPage => 'Previous page';

  @override
  String get nextPage => 'Next page';

  @override
  String pageOf(int page, int count) {
    return 'Page $page of $count';
  }

  @override
  String rangeOf(int from, int to, int total) {
    return '$from-$to of $total';
  }

  @override
  String get deleteRecordTitle => 'Delete record';

  @override
  String validationMaxLength(String field, int max) {
    return '$field can be at most $max characters long.';
  }

  @override
  String validationLettersOnly(String field, String example) {
    return '$field can only contain letters, spaces and dashes, e.g. $example.';
  }

  @override
  String validationLettersAndDigits(String field, String example) {
    return '$field can only contain letters, digits, spaces and dashes, e.g. $example.';
  }

  @override
  String get country => 'Country';

  @override
  String get allCountries => 'All countries';

  @override
  String get selectCountry => 'Select a country.';

  @override
  String get countryListTitle => 'Countries';

  @override
  String get countryAdd => 'Add country';

  @override
  String get countryEdit => 'Edit country';

  @override
  String countryAdded(String name) {
    return 'Country \'$name\' added successfully.';
  }

  @override
  String countryUpdated(String name) {
    return 'Country \'$name\' updated successfully.';
  }

  @override
  String countryDeleted(String name) {
    return 'Country \'$name\' deleted successfully.';
  }

  @override
  String countryDeleteConfirm(String name) {
    return 'Are you sure you want to delete country \'$name\'?';
  }

  @override
  String get cityListTitle => 'Cities';

  @override
  String get cityAdd => 'Add city';

  @override
  String get cityEdit => 'Edit city';

  @override
  String get cityNameLabel => 'City name';

  @override
  String get cityExample => 'Široki Brijeg';

  @override
  String cityAdded(String name) {
    return 'City \'$name\' added successfully.';
  }

  @override
  String cityUpdated(String name) {
    return 'City \'$name\' updated successfully.';
  }

  @override
  String cityDeleted(String name) {
    return 'City \'$name\' deleted successfully.';
  }

  @override
  String cityDeleteConfirm(String name) {
    return 'Are you sure you want to delete city \'$name\'?';
  }

  @override
  String get vehicleBrandListTitle => 'Vehicle brands';

  @override
  String get vehicleBrandAdd => 'Add vehicle brand';

  @override
  String get vehicleBrandEdit => 'Edit vehicle brand';

  @override
  String get vehicleBrandNameLabel => 'Vehicle brand name';

  @override
  String get vehicleBrandExample => 'Mercedes-Benz';

  @override
  String vehicleBrandAdded(String name) {
    return 'Vehicle brand \'$name\' added successfully.';
  }

  @override
  String vehicleBrandUpdated(String name) {
    return 'Vehicle brand \'$name\' updated successfully.';
  }

  @override
  String vehicleBrandDeleted(String name) {
    return 'Vehicle brand \'$name\' deleted successfully.';
  }

  @override
  String vehicleBrandDeleteConfirm(String name) {
    return 'Are you sure you want to delete vehicle brand \'$name\'?';
  }

  @override
  String get fuelTypeListTitle => 'Fuel types';

  @override
  String get fuelTypeAdd => 'Add fuel type';

  @override
  String get fuelTypeEdit => 'Edit fuel type';

  @override
  String fuelTypeAdded(String name) {
    return 'Fuel type \'$name\' added successfully.';
  }

  @override
  String fuelTypeUpdated(String name) {
    return 'Fuel type \'$name\' updated successfully.';
  }

  @override
  String fuelTypeDeleted(String name) {
    return 'Fuel type \'$name\' deleted successfully.';
  }

  @override
  String fuelTypeDeleteConfirm(String name) {
    return 'Are you sure you want to delete fuel type \'$name\'?';
  }

  @override
  String get serviceCategoryListTitle => 'Service categories';

  @override
  String get serviceCategoryAdd => 'Add service category';

  @override
  String get serviceCategoryEdit => 'Edit service category';

  @override
  String serviceCategoryAdded(String name) {
    return 'Service category \'$name\' added successfully.';
  }

  @override
  String serviceCategoryUpdated(String name) {
    return 'Service category \'$name\' updated successfully.';
  }

  @override
  String serviceCategoryDeleted(String name) {
    return 'Service category \'$name\' deleted successfully.';
  }

  @override
  String serviceCategoryDeleteConfirm(String name) {
    return 'Are you sure you want to delete service category \'$name\'?';
  }

  @override
  String get tagListTitle => 'Tags';

  @override
  String get tagAdd => 'Add tag';

  @override
  String get tagEdit => 'Edit tag';

  @override
  String tagAdded(String name) {
    return 'Tag \'$name\' added successfully.';
  }

  @override
  String tagUpdated(String name) {
    return 'Tag \'$name\' updated successfully.';
  }

  @override
  String tagDeleted(String name) {
    return 'Tag \'$name\' deleted successfully.';
  }

  @override
  String tagDeleteConfirm(String name) {
    return 'Are you sure you want to delete tag \'$name\'?';
  }

  @override
  String get nameEn => 'Name (English)';

  @override
  String get nameBs => 'Name (Bosnian)';

  @override
  String get countryExampleEn => 'Bosnia and Herzegovina';

  @override
  String get countryExampleBs => 'Bosna i Hercegovina';

  @override
  String get fuelTypeExampleEn => 'Plug-in hybrid';

  @override
  String get fuelTypeExampleBs => 'Plug-in hibrid';

  @override
  String get serviceCategoryExampleEn => 'Air conditioning';

  @override
  String get serviceCategoryExampleBs => 'Klima uređaj';

  @override
  String get tagExampleEn => 'VW Group specialist';

  @override
  String get tagExampleBs => 'Specijalist za VW grupu';

  @override
  String get workshopListTitle => 'Workshops';

  @override
  String get workshopAdd => 'Add workshop';

  @override
  String get workshopEdit => 'Edit workshop';

  @override
  String workshopAdded(String name, String username) {
    return 'Workshop \'$name\' added successfully. The employee can now sign in as \'$username\'.';
  }

  @override
  String workshopUpdated(String name) {
    return 'Workshop \'$name\' updated successfully.';
  }

  @override
  String get city => 'City';

  @override
  String get allCities => 'All cities';

  @override
  String get selectCity => 'Select a city.';

  @override
  String get status => 'Status';

  @override
  String get allStatuses => 'All';

  @override
  String get active => 'Active';

  @override
  String get inactive => 'Inactive';

  @override
  String get address => 'Address';

  @override
  String get description => 'Description';

  @override
  String get phone => 'Phone';

  @override
  String get email => 'Email';

  @override
  String get tags => 'Tags';

  @override
  String get latitude => 'Latitude';

  @override
  String get longitude => 'Longitude';

  @override
  String get opensAt => 'Opens at';

  @override
  String get closesAt => 'Closes at';

  @override
  String get workshopDetailsSection => 'Workshop details';

  @override
  String get locationSection => 'Location';

  @override
  String get contactSection => 'Contact and working hours';

  @override
  String get employeeAccountSection => 'Employee account';

  @override
  String get employeeAccountHint =>
      'The employee signs in to this application with this account and manages the workshop.';

  @override
  String get workshopActive => 'Workshop is active';

  @override
  String get workshopActiveHint =>
      'Inactive workshops are hidden in the mobile app and their employees cannot sign in.';

  @override
  String get firstName => 'First name';

  @override
  String get lastName => 'Last name';

  @override
  String get validationEmail =>
      'Enter a valid email address, e.g. name@domain.com.';

  @override
  String get validationPhone =>
      'Enter a valid phone number, e.g. +387 36 123 456 or 036/123-456.';

  @override
  String get latitudeRange =>
      'Latitude must be between -90 and 90, e.g. 43.3438.';

  @override
  String get longitudeRange =>
      'Longitude must be between -180 and 180, e.g. 17.8078.';

  @override
  String get selectTime => 'Select a time.';

  @override
  String get openingBeforeClosing =>
      'The opening time must be earlier than the closing time.';

  @override
  String get selectAtLeastOneTag => 'Select at least one tag.';

  @override
  String get services => 'Services';

  @override
  String get allServices => 'All services';

  @override
  String get selectAtLeastOneService => 'Select at least one service.';

  @override
  String get servicesHint =>
      'Clients choose one of these services when they book an appointment. The price is set on the repair when the work is done.';
}
