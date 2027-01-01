import 'dart:async';

import 'package:flutter/foundation.dart';
import 'package:flutter/widgets.dart';
import 'package:flutter_localizations/flutter_localizations.dart';
import 'package:intl/intl.dart' as intl;

import 'app_localizations_bs.dart';
import 'app_localizations_en.dart';

// ignore_for_file: type=lint

/// Callers can lookup localized strings with an instance of AppLocalizations
/// returned by `AppLocalizations.of(context)`.
///
/// Applications need to include `AppLocalizations.delegate()` in their app's
/// `localizationDelegates` list, and the locales they support in the app's
/// `supportedLocales` list. For example:
///
/// ```dart
/// import 'l10n/app_localizations.dart';
///
/// return MaterialApp(
///   localizationsDelegates: AppLocalizations.localizationsDelegates,
///   supportedLocales: AppLocalizations.supportedLocales,
///   home: MyApplicationHome(),
/// );
/// ```
///
/// ## Update pubspec.yaml
///
/// Please make sure to update your pubspec.yaml to include the following
/// packages:
///
/// ```yaml
/// dependencies:
///   # Internationalization support.
///   flutter_localizations:
///     sdk: flutter
///   intl: any # Use the pinned version from flutter_localizations
///
///   # Rest of dependencies
/// ```
///
/// ## iOS Applications
///
/// iOS applications define key application metadata, including supported
/// locales, in an Info.plist file that is built into the application bundle.
/// To configure the locales supported by your app, you’ll need to edit this
/// file.
///
/// First, open your project’s ios/Runner.xcworkspace Xcode workspace file.
/// Then, in the Project Navigator, open the Info.plist file under the Runner
/// project’s Runner folder.
///
/// Next, select the Information Property List item, select Add Item from the
/// Editor menu, then select Localizations from the pop-up menu.
///
/// Select and expand the newly-created Localizations item then, for each
/// locale your application supports, add a new item and select the locale
/// you wish to add from the pop-up menu in the Value field. This list should
/// be consistent with the languages listed in the AppLocalizations.supportedLocales
/// property.
abstract class AppLocalizations {
  AppLocalizations(String locale)
    : localeName = intl.Intl.canonicalizedLocale(locale.toString());

  final String localeName;

  static AppLocalizations of(BuildContext context) {
    return Localizations.of<AppLocalizations>(context, AppLocalizations)!;
  }

  static const LocalizationsDelegate<AppLocalizations> delegate =
      _AppLocalizationsDelegate();

  /// A list of this localizations delegate along with the default localizations
  /// delegates.
  ///
  /// Returns a list of localizations delegates containing this delegate along with
  /// GlobalMaterialLocalizations.delegates.
  ///
  /// Additional delegates can be added by appending to this list in
  /// MaterialApp. This list does not have to be used at all if a custom list
  /// of delegates is preferred or required.
  static const List<LocalizationsDelegate<dynamic>> localizationsDelegates =
      <LocalizationsDelegate<dynamic>>[
        delegate,
        ...GlobalMaterialLocalizations.delegates,
      ];

  /// A list of this localizations delegate's supported locales.
  static const List<Locale> supportedLocales = <Locale>[
    Locale('bs'),
    Locale('en'),
  ];

  /// No description provided for @signIn.
  ///
  /// In en, this message translates to:
  /// **'Sign in'**
  String get signIn;

  /// No description provided for @signOut.
  ///
  /// In en, this message translates to:
  /// **'Sign out'**
  String get signOut;

  /// No description provided for @signOutTitle.
  ///
  /// In en, this message translates to:
  /// **'Sign out'**
  String get signOutTitle;

  /// No description provided for @signOutConfirm.
  ///
  /// In en, this message translates to:
  /// **'Are you sure you want to sign out?'**
  String get signOutConfirm;

  /// No description provided for @cancel.
  ///
  /// In en, this message translates to:
  /// **'Cancel'**
  String get cancel;

  /// No description provided for @save.
  ///
  /// In en, this message translates to:
  /// **'Save'**
  String get save;

  /// No description provided for @username.
  ///
  /// In en, this message translates to:
  /// **'Username'**
  String get username;

  /// No description provided for @password.
  ///
  /// In en, this message translates to:
  /// **'Password'**
  String get password;

  /// No description provided for @enterUsername.
  ///
  /// In en, this message translates to:
  /// **'Enter your username.'**
  String get enterUsername;

  /// No description provided for @enterPassword.
  ///
  /// In en, this message translates to:
  /// **'Enter your password.'**
  String get enterPassword;

  /// No description provided for @welcome.
  ///
  /// In en, this message translates to:
  /// **'Welcome, {name}'**
  String welcome(String name);

  /// No description provided for @language.
  ///
  /// In en, this message translates to:
  /// **'Language'**
  String get language;

  /// No description provided for @serverNotReachable.
  ///
  /// In en, this message translates to:
  /// **'The server is not reachable. Check that the API is running and that the address is correct.'**
  String get serverNotReachable;

  /// No description provided for @signInFailed.
  ///
  /// In en, this message translates to:
  /// **'Sign-in failed. Please try again.'**
  String get signInFailed;

  /// No description provided for @sessionExpired.
  ///
  /// In en, this message translates to:
  /// **'Your session has expired. Please sign in again.'**
  String get sessionExpired;

  /// No description provided for @noAccess.
  ///
  /// In en, this message translates to:
  /// **'You do not have access to this part of the application.'**
  String get noAccess;

  /// No description provided for @serverError.
  ///
  /// In en, this message translates to:
  /// **'Server error. Please try again later.'**
  String get serverError;

  /// No description provided for @requestFailed.
  ///
  /// In en, this message translates to:
  /// **'The request could not be completed. Please try again.'**
  String get requestFailed;

  /// No description provided for @validationRequired.
  ///
  /// In en, this message translates to:
  /// **'{field} is required.'**
  String validationRequired(String field);

  /// No description provided for @validationMinLength.
  ///
  /// In en, this message translates to:
  /// **'{field} must be at least {min} characters long.'**
  String validationMinLength(String field, int min);

  /// No description provided for @appTitle.
  ///
  /// In en, this message translates to:
  /// **'ChangeOil - administration'**
  String get appTitle;

  /// No description provided for @loginSubtitle.
  ///
  /// In en, this message translates to:
  /// **'Sign in for administrators and workshop employees'**
  String get loginSubtitle;

  /// No description provided for @wrongApplication.
  ///
  /// In en, this message translates to:
  /// **'This application is for administrators and workshop employees. Clients use the mobile application.'**
  String get wrongApplication;

  /// No description provided for @platformAdministration.
  ///
  /// In en, this message translates to:
  /// **'Platform administration'**
  String get platformAdministration;

  /// No description provided for @referenceData.
  ///
  /// In en, this message translates to:
  /// **'Reference data'**
  String get referenceData;

  /// No description provided for @dashboard.
  ///
  /// In en, this message translates to:
  /// **'Dashboard'**
  String get dashboard;

  /// No description provided for @delete.
  ///
  /// In en, this message translates to:
  /// **'Delete'**
  String get delete;

  /// No description provided for @edit.
  ///
  /// In en, this message translates to:
  /// **'Edit'**
  String get edit;

  /// No description provided for @actions.
  ///
  /// In en, this message translates to:
  /// **'Actions'**
  String get actions;

  /// No description provided for @search.
  ///
  /// In en, this message translates to:
  /// **'Search'**
  String get search;

  /// No description provided for @searchByName.
  ///
  /// In en, this message translates to:
  /// **'Search by name'**
  String get searchByName;

  /// No description provided for @name.
  ///
  /// In en, this message translates to:
  /// **'Name'**
  String get name;

  /// No description provided for @noRecordsFound.
  ///
  /// In en, this message translates to:
  /// **'No records found.'**
  String get noRecordsFound;

  /// No description provided for @previousPage.
  ///
  /// In en, this message translates to:
  /// **'Previous page'**
  String get previousPage;

  /// No description provided for @nextPage.
  ///
  /// In en, this message translates to:
  /// **'Next page'**
  String get nextPage;

  /// No description provided for @pageOf.
  ///
  /// In en, this message translates to:
  /// **'Page {page} of {count}'**
  String pageOf(int page, int count);

  /// No description provided for @rangeOf.
  ///
  /// In en, this message translates to:
  /// **'{from}-{to} of {total}'**
  String rangeOf(int from, int to, int total);

  /// No description provided for @deleteRecordTitle.
  ///
  /// In en, this message translates to:
  /// **'Delete record'**
  String get deleteRecordTitle;

  /// No description provided for @validationMaxLength.
  ///
  /// In en, this message translates to:
  /// **'{field} can be at most {max} characters long.'**
  String validationMaxLength(String field, int max);

  /// No description provided for @validationLettersOnly.
  ///
  /// In en, this message translates to:
  /// **'{field} can only contain letters, spaces and dashes, e.g. {example}.'**
  String validationLettersOnly(String field, String example);

  /// No description provided for @validationLettersAndDigits.
  ///
  /// In en, this message translates to:
  /// **'{field} can only contain letters, digits, spaces and dashes, e.g. {example}.'**
  String validationLettersAndDigits(String field, String example);

  /// No description provided for @country.
  ///
  /// In en, this message translates to:
  /// **'Country'**
  String get country;

  /// No description provided for @allCountries.
  ///
  /// In en, this message translates to:
  /// **'All countries'**
  String get allCountries;

  /// No description provided for @selectCountry.
  ///
  /// In en, this message translates to:
  /// **'Select a country.'**
  String get selectCountry;

  /// No description provided for @countryListTitle.
  ///
  /// In en, this message translates to:
  /// **'Countries'**
  String get countryListTitle;

  /// No description provided for @countryAdd.
  ///
  /// In en, this message translates to:
  /// **'Add country'**
  String get countryAdd;

  /// No description provided for @countryEdit.
  ///
  /// In en, this message translates to:
  /// **'Edit country'**
  String get countryEdit;

  /// No description provided for @countryAdded.
  ///
  /// In en, this message translates to:
  /// **'Country \'{name}\' added successfully.'**
  String countryAdded(String name);

  /// No description provided for @countryUpdated.
  ///
  /// In en, this message translates to:
  /// **'Country \'{name}\' updated successfully.'**
  String countryUpdated(String name);

  /// No description provided for @countryDeleted.
  ///
  /// In en, this message translates to:
  /// **'Country \'{name}\' deleted successfully.'**
  String countryDeleted(String name);

  /// No description provided for @countryDeleteConfirm.
  ///
  /// In en, this message translates to:
  /// **'Are you sure you want to delete country \'{name}\'?'**
  String countryDeleteConfirm(String name);

  /// No description provided for @cityListTitle.
  ///
  /// In en, this message translates to:
  /// **'Cities'**
  String get cityListTitle;

  /// No description provided for @cityAdd.
  ///
  /// In en, this message translates to:
  /// **'Add city'**
  String get cityAdd;

  /// No description provided for @cityEdit.
  ///
  /// In en, this message translates to:
  /// **'Edit city'**
  String get cityEdit;

  /// No description provided for @cityNameLabel.
  ///
  /// In en, this message translates to:
  /// **'City name'**
  String get cityNameLabel;

  /// No description provided for @cityExample.
  ///
  /// In en, this message translates to:
  /// **'Široki Brijeg'**
  String get cityExample;

  /// No description provided for @cityAdded.
  ///
  /// In en, this message translates to:
  /// **'City \'{name}\' added successfully.'**
  String cityAdded(String name);

  /// No description provided for @cityUpdated.
  ///
  /// In en, this message translates to:
  /// **'City \'{name}\' updated successfully.'**
  String cityUpdated(String name);

  /// No description provided for @cityDeleted.
  ///
  /// In en, this message translates to:
  /// **'City \'{name}\' deleted successfully.'**
  String cityDeleted(String name);

  /// No description provided for @cityDeleteConfirm.
  ///
  /// In en, this message translates to:
  /// **'Are you sure you want to delete city \'{name}\'?'**
  String cityDeleteConfirm(String name);

  /// No description provided for @vehicleBrandListTitle.
  ///
  /// In en, this message translates to:
  /// **'Vehicle brands'**
  String get vehicleBrandListTitle;

  /// No description provided for @vehicleBrandAdd.
  ///
  /// In en, this message translates to:
  /// **'Add vehicle brand'**
  String get vehicleBrandAdd;

  /// No description provided for @vehicleBrandEdit.
  ///
  /// In en, this message translates to:
  /// **'Edit vehicle brand'**
  String get vehicleBrandEdit;

  /// No description provided for @vehicleBrandNameLabel.
  ///
  /// In en, this message translates to:
  /// **'Vehicle brand name'**
  String get vehicleBrandNameLabel;

  /// No description provided for @vehicleBrandExample.
  ///
  /// In en, this message translates to:
  /// **'Mercedes-Benz'**
  String get vehicleBrandExample;

  /// No description provided for @vehicleBrandAdded.
  ///
  /// In en, this message translates to:
  /// **'Vehicle brand \'{name}\' added successfully.'**
  String vehicleBrandAdded(String name);

  /// No description provided for @vehicleBrandUpdated.
  ///
  /// In en, this message translates to:
  /// **'Vehicle brand \'{name}\' updated successfully.'**
  String vehicleBrandUpdated(String name);

  /// No description provided for @vehicleBrandDeleted.
  ///
  /// In en, this message translates to:
  /// **'Vehicle brand \'{name}\' deleted successfully.'**
  String vehicleBrandDeleted(String name);

  /// No description provided for @vehicleBrandDeleteConfirm.
  ///
  /// In en, this message translates to:
  /// **'Are you sure you want to delete vehicle brand \'{name}\'?'**
  String vehicleBrandDeleteConfirm(String name);

  /// No description provided for @fuelTypeListTitle.
  ///
  /// In en, this message translates to:
  /// **'Fuel types'**
  String get fuelTypeListTitle;

  /// No description provided for @fuelTypeAdd.
  ///
  /// In en, this message translates to:
  /// **'Add fuel type'**
  String get fuelTypeAdd;

  /// No description provided for @fuelTypeEdit.
  ///
  /// In en, this message translates to:
  /// **'Edit fuel type'**
  String get fuelTypeEdit;

  /// No description provided for @fuelTypeAdded.
  ///
  /// In en, this message translates to:
  /// **'Fuel type \'{name}\' added successfully.'**
  String fuelTypeAdded(String name);

  /// No description provided for @fuelTypeUpdated.
  ///
  /// In en, this message translates to:
  /// **'Fuel type \'{name}\' updated successfully.'**
  String fuelTypeUpdated(String name);

  /// No description provided for @fuelTypeDeleted.
  ///
  /// In en, this message translates to:
  /// **'Fuel type \'{name}\' deleted successfully.'**
  String fuelTypeDeleted(String name);

  /// No description provided for @fuelTypeDeleteConfirm.
  ///
  /// In en, this message translates to:
  /// **'Are you sure you want to delete fuel type \'{name}\'?'**
  String fuelTypeDeleteConfirm(String name);

  /// No description provided for @serviceCategoryListTitle.
  ///
  /// In en, this message translates to:
  /// **'Service categories'**
  String get serviceCategoryListTitle;

  /// No description provided for @serviceCategoryAdd.
  ///
  /// In en, this message translates to:
  /// **'Add service category'**
  String get serviceCategoryAdd;

  /// No description provided for @serviceCategoryEdit.
  ///
  /// In en, this message translates to:
  /// **'Edit service category'**
  String get serviceCategoryEdit;

  /// No description provided for @serviceCategoryAdded.
  ///
  /// In en, this message translates to:
  /// **'Service category \'{name}\' added successfully.'**
  String serviceCategoryAdded(String name);

  /// No description provided for @serviceCategoryUpdated.
  ///
  /// In en, this message translates to:
  /// **'Service category \'{name}\' updated successfully.'**
  String serviceCategoryUpdated(String name);

  /// No description provided for @serviceCategoryDeleted.
  ///
  /// In en, this message translates to:
  /// **'Service category \'{name}\' deleted successfully.'**
  String serviceCategoryDeleted(String name);

  /// No description provided for @serviceCategoryDeleteConfirm.
  ///
  /// In en, this message translates to:
  /// **'Are you sure you want to delete service category \'{name}\'?'**
  String serviceCategoryDeleteConfirm(String name);

  /// No description provided for @tagListTitle.
  ///
  /// In en, this message translates to:
  /// **'Tags'**
  String get tagListTitle;

  /// No description provided for @tagAdd.
  ///
  /// In en, this message translates to:
  /// **'Add tag'**
  String get tagAdd;

  /// No description provided for @tagEdit.
  ///
  /// In en, this message translates to:
  /// **'Edit tag'**
  String get tagEdit;

  /// No description provided for @tagAdded.
  ///
  /// In en, this message translates to:
  /// **'Tag \'{name}\' added successfully.'**
  String tagAdded(String name);

  /// No description provided for @tagUpdated.
  ///
  /// In en, this message translates to:
  /// **'Tag \'{name}\' updated successfully.'**
  String tagUpdated(String name);

  /// No description provided for @tagDeleted.
  ///
  /// In en, this message translates to:
  /// **'Tag \'{name}\' deleted successfully.'**
  String tagDeleted(String name);

  /// No description provided for @tagDeleteConfirm.
  ///
  /// In en, this message translates to:
  /// **'Are you sure you want to delete tag \'{name}\'?'**
  String tagDeleteConfirm(String name);

  /// No description provided for @nameEn.
  ///
  /// In en, this message translates to:
  /// **'Name (English)'**
  String get nameEn;

  /// No description provided for @nameBs.
  ///
  /// In en, this message translates to:
  /// **'Name (Bosnian)'**
  String get nameBs;

  /// No description provided for @countryExampleEn.
  ///
  /// In en, this message translates to:
  /// **'Bosnia and Herzegovina'**
  String get countryExampleEn;

  /// No description provided for @countryExampleBs.
  ///
  /// In en, this message translates to:
  /// **'Bosna i Hercegovina'**
  String get countryExampleBs;

  /// No description provided for @fuelTypeExampleEn.
  ///
  /// In en, this message translates to:
  /// **'Plug-in hybrid'**
  String get fuelTypeExampleEn;

  /// No description provided for @fuelTypeExampleBs.
  ///
  /// In en, this message translates to:
  /// **'Plug-in hibrid'**
  String get fuelTypeExampleBs;

  /// No description provided for @serviceCategoryExampleEn.
  ///
  /// In en, this message translates to:
  /// **'Air conditioning'**
  String get serviceCategoryExampleEn;

  /// No description provided for @serviceCategoryExampleBs.
  ///
  /// In en, this message translates to:
  /// **'Klima uređaj'**
  String get serviceCategoryExampleBs;

  /// No description provided for @tagExampleEn.
  ///
  /// In en, this message translates to:
  /// **'VW Group specialist'**
  String get tagExampleEn;

  /// No description provided for @tagExampleBs.
  ///
  /// In en, this message translates to:
  /// **'Specijalist za VW grupu'**
  String get tagExampleBs;

  /// No description provided for @workshopListTitle.
  ///
  /// In en, this message translates to:
  /// **'Workshops'**
  String get workshopListTitle;

  /// No description provided for @workshopAdd.
  ///
  /// In en, this message translates to:
  /// **'Add workshop'**
  String get workshopAdd;

  /// No description provided for @workshopEdit.
  ///
  /// In en, this message translates to:
  /// **'Edit workshop'**
  String get workshopEdit;

  /// No description provided for @workshopAdded.
  ///
  /// In en, this message translates to:
  /// **'Workshop \'{name}\' added successfully. The employee can now sign in as \'{username}\'.'**
  String workshopAdded(String name, String username);

  /// No description provided for @workshopUpdated.
  ///
  /// In en, this message translates to:
  /// **'Workshop \'{name}\' updated successfully.'**
  String workshopUpdated(String name);

  /// No description provided for @city.
  ///
  /// In en, this message translates to:
  /// **'City'**
  String get city;

  /// No description provided for @allCities.
  ///
  /// In en, this message translates to:
  /// **'All cities'**
  String get allCities;

  /// No description provided for @selectCity.
  ///
  /// In en, this message translates to:
  /// **'Select a city.'**
  String get selectCity;

  /// No description provided for @status.
  ///
  /// In en, this message translates to:
  /// **'Status'**
  String get status;

  /// No description provided for @allStatuses.
  ///
  /// In en, this message translates to:
  /// **'All'**
  String get allStatuses;

  /// No description provided for @active.
  ///
  /// In en, this message translates to:
  /// **'Active'**
  String get active;

  /// No description provided for @inactive.
  ///
  /// In en, this message translates to:
  /// **'Inactive'**
  String get inactive;

  /// No description provided for @address.
  ///
  /// In en, this message translates to:
  /// **'Address'**
  String get address;

  /// No description provided for @description.
  ///
  /// In en, this message translates to:
  /// **'Description'**
  String get description;

  /// No description provided for @phone.
  ///
  /// In en, this message translates to:
  /// **'Phone'**
  String get phone;

  /// No description provided for @email.
  ///
  /// In en, this message translates to:
  /// **'Email'**
  String get email;

  /// No description provided for @tags.
  ///
  /// In en, this message translates to:
  /// **'Tags'**
  String get tags;

  /// No description provided for @latitude.
  ///
  /// In en, this message translates to:
  /// **'Latitude'**
  String get latitude;

  /// No description provided for @longitude.
  ///
  /// In en, this message translates to:
  /// **'Longitude'**
  String get longitude;

  /// No description provided for @opensAt.
  ///
  /// In en, this message translates to:
  /// **'Opens at'**
  String get opensAt;

  /// No description provided for @closesAt.
  ///
  /// In en, this message translates to:
  /// **'Closes at'**
  String get closesAt;

  /// No description provided for @workshopDetailsSection.
  ///
  /// In en, this message translates to:
  /// **'Workshop details'**
  String get workshopDetailsSection;

  /// No description provided for @locationSection.
  ///
  /// In en, this message translates to:
  /// **'Location'**
  String get locationSection;

  /// No description provided for @contactSection.
  ///
  /// In en, this message translates to:
  /// **'Contact and working hours'**
  String get contactSection;

  /// No description provided for @employeeAccountSection.
  ///
  /// In en, this message translates to:
  /// **'Employee account'**
  String get employeeAccountSection;

  /// No description provided for @employeeAccountHint.
  ///
  /// In en, this message translates to:
  /// **'The employee signs in to this application with this account and manages the workshop.'**
  String get employeeAccountHint;

  /// No description provided for @workshopActive.
  ///
  /// In en, this message translates to:
  /// **'Workshop is active'**
  String get workshopActive;

  /// No description provided for @workshopActiveHint.
  ///
  /// In en, this message translates to:
  /// **'Inactive workshops are hidden in the mobile app and their employees cannot sign in.'**
  String get workshopActiveHint;

  /// No description provided for @firstName.
  ///
  /// In en, this message translates to:
  /// **'First name'**
  String get firstName;

  /// No description provided for @lastName.
  ///
  /// In en, this message translates to:
  /// **'Last name'**
  String get lastName;

  /// No description provided for @validationEmail.
  ///
  /// In en, this message translates to:
  /// **'Enter a valid email address, e.g. name@domain.com.'**
  String get validationEmail;

  /// No description provided for @validationPhone.
  ///
  /// In en, this message translates to:
  /// **'Enter a valid phone number, e.g. +387 36 123 456 or 036/123-456.'**
  String get validationPhone;

  /// No description provided for @latitudeRange.
  ///
  /// In en, this message translates to:
  /// **'Latitude must be between -90 and 90, e.g. 43.3438.'**
  String get latitudeRange;

  /// No description provided for @longitudeRange.
  ///
  /// In en, this message translates to:
  /// **'Longitude must be between -180 and 180, e.g. 17.8078.'**
  String get longitudeRange;

  /// No description provided for @selectTime.
  ///
  /// In en, this message translates to:
  /// **'Select a time.'**
  String get selectTime;

  /// No description provided for @openingBeforeClosing.
  ///
  /// In en, this message translates to:
  /// **'The opening time must be earlier than the closing time.'**
  String get openingBeforeClosing;

  /// No description provided for @selectAtLeastOneTag.
  ///
  /// In en, this message translates to:
  /// **'Select at least one tag.'**
  String get selectAtLeastOneTag;

  /// No description provided for @services.
  ///
  /// In en, this message translates to:
  /// **'Services'**
  String get services;

  /// No description provided for @allServices.
  ///
  /// In en, this message translates to:
  /// **'All services'**
  String get allServices;

  /// No description provided for @selectAtLeastOneService.
  ///
  /// In en, this message translates to:
  /// **'Select at least one service.'**
  String get selectAtLeastOneService;

  /// No description provided for @servicesHint.
  ///
  /// In en, this message translates to:
  /// **'Clients choose one of these services when they book an appointment. The price is set on the repair when the work is done.'**
  String get servicesHint;

  /// No description provided for @appointmentListTitle.
  ///
  /// In en, this message translates to:
  /// **'Appointments'**
  String get appointmentListTitle;

  /// No description provided for @appointmentAdd.
  ///
  /// In en, this message translates to:
  /// **'New appointment'**
  String get appointmentAdd;

  /// No description provided for @appointmentEdit.
  ///
  /// In en, this message translates to:
  /// **'Change appointment'**
  String get appointmentEdit;

  /// No description provided for @appointmentAdded.
  ///
  /// In en, this message translates to:
  /// **'Appointment for {client} on {time} added.'**
  String appointmentAdded(String client, String time);

  /// No description provided for @appointmentUpdated.
  ///
  /// In en, this message translates to:
  /// **'Appointment for {client} changed to {time}.'**
  String appointmentUpdated(String client, String time);

  /// No description provided for @appointmentApproved.
  ///
  /// In en, this message translates to:
  /// **'Appointment for {client} approved.'**
  String appointmentApproved(String client);

  /// No description provided for @appointmentCancelled.
  ///
  /// In en, this message translates to:
  /// **'Appointment for {client} cancelled.'**
  String appointmentCancelled(String client);

  /// No description provided for @approve.
  ///
  /// In en, this message translates to:
  /// **'Approve'**
  String get approve;

  /// No description provided for @cancelAppointment.
  ///
  /// In en, this message translates to:
  /// **'Cancel appointment'**
  String get cancelAppointment;

  /// No description provided for @cancelAppointmentConfirm.
  ///
  /// In en, this message translates to:
  /// **'Cancel the appointment of {client} on {time}? The client will see that it was cancelled.'**
  String cancelAppointmentConfirm(String client, String time);

  /// No description provided for @back.
  ///
  /// In en, this message translates to:
  /// **'Back'**
  String get back;

  /// No description provided for @statusPending.
  ///
  /// In en, this message translates to:
  /// **'Pending'**
  String get statusPending;

  /// No description provided for @statusApproved.
  ///
  /// In en, this message translates to:
  /// **'Approved'**
  String get statusApproved;

  /// No description provided for @statusCompleted.
  ///
  /// In en, this message translates to:
  /// **'Completed'**
  String get statusCompleted;

  /// No description provided for @statusCancelled.
  ///
  /// In en, this message translates to:
  /// **'Cancelled'**
  String get statusCancelled;

  /// No description provided for @dateAndTime.
  ///
  /// In en, this message translates to:
  /// **'Date and time'**
  String get dateAndTime;

  /// No description provided for @client.
  ///
  /// In en, this message translates to:
  /// **'Client'**
  String get client;

  /// No description provided for @vehicle.
  ///
  /// In en, this message translates to:
  /// **'Vehicle'**
  String get vehicle;

  /// No description provided for @service.
  ///
  /// In en, this message translates to:
  /// **'Service'**
  String get service;

  /// No description provided for @searchAppointments.
  ///
  /// In en, this message translates to:
  /// **'Client, vehicle or license plate'**
  String get searchAppointments;

  /// No description provided for @allDates.
  ///
  /// In en, this message translates to:
  /// **'All dates'**
  String get allDates;

  /// No description provided for @dateFrom.
  ///
  /// In en, this message translates to:
  /// **'From {date}'**
  String dateFrom(String date);

  /// No description provided for @clearPeriod.
  ///
  /// In en, this message translates to:
  /// **'Show all dates'**
  String get clearPeriod;

  /// No description provided for @registeredClient.
  ///
  /// In en, this message translates to:
  /// **'Client with an account'**
  String get registeredClient;

  /// No description provided for @walkInClient.
  ///
  /// In en, this message translates to:
  /// **'Client without an account'**
  String get walkInClient;

  /// No description provided for @vehicleSearchHint.
  ///
  /// In en, this message translates to:
  /// **'Type the license plate, vehicle or owner'**
  String get vehicleSearchHint;

  /// No description provided for @selectVehicle.
  ///
  /// In en, this message translates to:
  /// **'Select the client\'s vehicle.'**
  String get selectVehicle;

  /// No description provided for @selectService.
  ///
  /// In en, this message translates to:
  /// **'Select a service.'**
  String get selectService;

  /// No description provided for @customerName.
  ///
  /// In en, this message translates to:
  /// **'Client\'s first and last name'**
  String get customerName;

  /// No description provided for @vehicleDescription.
  ///
  /// In en, this message translates to:
  /// **'Vehicle (make and model)'**
  String get vehicleDescription;

  /// No description provided for @vehicleDescriptionHint.
  ///
  /// In en, this message translates to:
  /// **'e.g. Opel Astra'**
  String get vehicleDescriptionHint;

  /// No description provided for @note.
  ///
  /// In en, this message translates to:
  /// **'Note'**
  String get note;

  /// No description provided for @date.
  ///
  /// In en, this message translates to:
  /// **'Date'**
  String get date;

  /// No description provided for @selectDate.
  ///
  /// In en, this message translates to:
  /// **'Select a date.'**
  String get selectDate;

  /// No description provided for @noFreeSlots.
  ///
  /// In en, this message translates to:
  /// **'There are no free times on this day.'**
  String get noFreeSlots;

  /// No description provided for @slotsHint.
  ///
  /// In en, this message translates to:
  /// **'Green times are free, red ones are booked.'**
  String get slotsHint;

  /// No description provided for @licensePlate.
  ///
  /// In en, this message translates to:
  /// **'License plate'**
  String get licensePlate;

  /// No description provided for @licensePlateHint.
  ///
  /// In en, this message translates to:
  /// **'e.g. A11-B-111'**
  String get licensePlateHint;

  /// No description provided for @validationLicensePlate.
  ///
  /// In en, this message translates to:
  /// **'Enter a valid license plate using letters, digits, spaces and dashes, e.g. A12-B-345.'**
  String get validationLicensePlate;

  /// No description provided for @repairListTitle.
  ///
  /// In en, this message translates to:
  /// **'Repairs'**
  String get repairListTitle;

  /// No description provided for @tabInProgress.
  ///
  /// In en, this message translates to:
  /// **'In progress'**
  String get tabInProgress;

  /// No description provided for @tabWaitingForParts.
  ///
  /// In en, this message translates to:
  /// **'Waiting for parts'**
  String get tabWaitingForParts;

  /// No description provided for @tabFinished.
  ///
  /// In en, this message translates to:
  /// **'Finished'**
  String get tabFinished;

  /// No description provided for @repairOpen.
  ///
  /// In en, this message translates to:
  /// **'Open repair'**
  String get repairOpen;

  /// No description provided for @repairEdit.
  ///
  /// In en, this message translates to:
  /// **'Edit repair'**
  String get repairEdit;

  /// No description provided for @repairOpened.
  ///
  /// In en, this message translates to:
  /// **'Repair #{id} for {vehicle} opened.'**
  String repairOpened(String id, String vehicle);

  /// No description provided for @repairUpdated.
  ///
  /// In en, this message translates to:
  /// **'Repair #{id} updated.'**
  String repairUpdated(String id);

  /// No description provided for @repairNumber.
  ///
  /// In en, this message translates to:
  /// **'No.'**
  String get repairNumber;

  /// No description provided for @problemDescription.
  ///
  /// In en, this message translates to:
  /// **'Problem description'**
  String get problemDescription;

  /// No description provided for @estimate.
  ///
  /// In en, this message translates to:
  /// **'Estimate'**
  String get estimate;

  /// No description provided for @estimateRange.
  ///
  /// In en, this message translates to:
  /// **'{min}–{max} days'**
  String estimateRange(String min, String max);

  /// No description provided for @started.
  ///
  /// In en, this message translates to:
  /// **'Started'**
  String get started;

  /// No description provided for @finishedOn.
  ///
  /// In en, this message translates to:
  /// **'Finished'**
  String get finishedOn;

  /// No description provided for @totalPrice.
  ///
  /// In en, this message translates to:
  /// **'Total'**
  String get totalPrice;

  /// No description provided for @payment.
  ///
  /// In en, this message translates to:
  /// **'Payment'**
  String get payment;

  /// No description provided for @paidCash.
  ///
  /// In en, this message translates to:
  /// **'Paid in cash'**
  String get paidCash;

  /// No description provided for @paidPayPal.
  ///
  /// In en, this message translates to:
  /// **'Paid with PayPal'**
  String get paidPayPal;

  /// No description provided for @notPaid.
  ///
  /// In en, this message translates to:
  /// **'Not paid'**
  String get notPaid;

  /// No description provided for @markWaitingForParts.
  ///
  /// In en, this message translates to:
  /// **'Waiting for parts'**
  String get markWaitingForParts;

  /// No description provided for @resumeRepair.
  ///
  /// In en, this message translates to:
  /// **'Parts arrived, continue'**
  String get resumeRepair;

  /// No description provided for @finishRepair.
  ///
  /// In en, this message translates to:
  /// **'Finish repair'**
  String get finishRepair;

  /// No description provided for @repairFinishTitle.
  ///
  /// In en, this message translates to:
  /// **'Finish repair #{id}'**
  String repairFinishTitle(String id);

  /// No description provided for @repairFinishHint.
  ///
  /// In en, this message translates to:
  /// **'The client pays the labour and the parts used. The finished repair can no longer be changed.'**
  String get repairFinishHint;

  /// No description provided for @labourPrice.
  ///
  /// In en, this message translates to:
  /// **'Labour price (KM)'**
  String get labourPrice;

  /// No description provided for @partsPrice.
  ///
  /// In en, this message translates to:
  /// **'Parts'**
  String get partsPrice;

  /// No description provided for @repairFinished.
  ///
  /// In en, this message translates to:
  /// **'Repair #{id} finished. Total: {total}.'**
  String repairFinished(String id, String total);

  /// No description provided for @repairWaitingForParts.
  ///
  /// In en, this message translates to:
  /// **'Repair #{id} is waiting for parts.'**
  String repairWaitingForParts(String id);

  /// No description provided for @repairResumed.
  ///
  /// In en, this message translates to:
  /// **'Repair #{id} continues.'**
  String repairResumed(String id);

  /// No description provided for @recordCashPayment.
  ///
  /// In en, this message translates to:
  /// **'Record cash payment'**
  String get recordCashPayment;

  /// No description provided for @recordCashPaymentConfirm.
  ///
  /// In en, this message translates to:
  /// **'Record a cash payment of {amount} for repair #{id}?'**
  String recordCashPaymentConfirm(String amount, String id);

  /// No description provided for @cashPaymentRecorded.
  ///
  /// In en, this message translates to:
  /// **'Cash payment for repair #{id} recorded.'**
  String cashPaymentRecorded(String id);

  /// No description provided for @appointment.
  ///
  /// In en, this message translates to:
  /// **'Appointment'**
  String get appointment;

  /// No description provided for @selectAppointment.
  ///
  /// In en, this message translates to:
  /// **'Select an appointment.'**
  String get selectAppointment;

  /// No description provided for @noApprovedAppointments.
  ///
  /// In en, this message translates to:
  /// **'There are no approved appointments to open a repair from.'**
  String get noApprovedAppointments;

  /// No description provided for @estimatedDaysMin.
  ///
  /// In en, this message translates to:
  /// **'Shortest (days)'**
  String get estimatedDaysMin;

  /// No description provided for @estimatedDaysMax.
  ///
  /// In en, this message translates to:
  /// **'Longest (days)'**
  String get estimatedDaysMax;

  /// No description provided for @validationEstimatedDays.
  ///
  /// In en, this message translates to:
  /// **'Enter a number of days from 1 to 60.'**
  String get validationEstimatedDays;

  /// No description provided for @validationEstimatedDaysOrder.
  ///
  /// In en, this message translates to:
  /// **'Cannot be shorter than the shortest estimate.'**
  String get validationEstimatedDaysOrder;

  /// No description provided for @validationLabourPrice.
  ///
  /// In en, this message translates to:
  /// **'Enter a price greater than 0 and at most 100000 KM, e.g. 120 or 120.50.'**
  String get validationLabourPrice;

  /// No description provided for @searchRepairs.
  ///
  /// In en, this message translates to:
  /// **'No., client, vehicle or license plate'**
  String get searchRepairs;

  /// No description provided for @receiveVehicle.
  ///
  /// In en, this message translates to:
  /// **'Vehicle arrived – open repair'**
  String get receiveVehicle;

  /// No description provided for @partListTitle.
  ///
  /// In en, this message translates to:
  /// **'Parts'**
  String get partListTitle;

  /// No description provided for @partAdd.
  ///
  /// In en, this message translates to:
  /// **'Add part'**
  String get partAdd;

  /// No description provided for @partEdit.
  ///
  /// In en, this message translates to:
  /// **'Edit part'**
  String get partEdit;

  /// No description provided for @partAdded.
  ///
  /// In en, this message translates to:
  /// **'Part \'{name}\' added.'**
  String partAdded(String name);

  /// No description provided for @partUpdated.
  ///
  /// In en, this message translates to:
  /// **'Part \'{name}\' updated.'**
  String partUpdated(String name);

  /// No description provided for @partDeleted.
  ///
  /// In en, this message translates to:
  /// **'Part \'{name}\' deleted.'**
  String partDeleted(String name);

  /// No description provided for @partDeleteConfirm.
  ///
  /// In en, this message translates to:
  /// **'Are you sure you want to delete part \'{name}\'?'**
  String partDeleteConfirm(String name);

  /// No description provided for @partNumber.
  ///
  /// In en, this message translates to:
  /// **'Part number'**
  String get partNumber;

  /// No description provided for @partNumberHint.
  ///
  /// In en, this message translates to:
  /// **'Optional, e.g. 1K0615301AA'**
  String get partNumberHint;

  /// No description provided for @partNameExample.
  ///
  /// In en, this message translates to:
  /// **'e.g. Oil filter'**
  String get partNameExample;

  /// No description provided for @price.
  ///
  /// In en, this message translates to:
  /// **'Price (KM)'**
  String get price;

  /// No description provided for @searchParts.
  ///
  /// In en, this message translates to:
  /// **'Name or part number'**
  String get searchParts;

  /// No description provided for @validationPrice.
  ///
  /// In en, this message translates to:
  /// **'Enter a price greater than 0 and at most 100000 KM, e.g. 85 or 85.50.'**
  String get validationPrice;

  /// No description provided for @repairDetails.
  ///
  /// In en, this message translates to:
  /// **'Details'**
  String get repairDetails;

  /// No description provided for @repairDetailsTitle.
  ///
  /// In en, this message translates to:
  /// **'Repair #{id}'**
  String repairDetailsTitle(String id);

  /// No description provided for @usedParts.
  ///
  /// In en, this message translates to:
  /// **'Used parts'**
  String get usedParts;

  /// No description provided for @noUsedParts.
  ///
  /// In en, this message translates to:
  /// **'No parts have been entered yet.'**
  String get noUsedParts;

  /// No description provided for @part.
  ///
  /// In en, this message translates to:
  /// **'Part'**
  String get part;

  /// No description provided for @quantity.
  ///
  /// In en, this message translates to:
  /// **'Quantity'**
  String get quantity;

  /// No description provided for @unitPrice.
  ///
  /// In en, this message translates to:
  /// **'Price per piece'**
  String get unitPrice;

  /// No description provided for @addPart.
  ///
  /// In en, this message translates to:
  /// **'Add part'**
  String get addPart;

  /// No description provided for @removePart.
  ///
  /// In en, this message translates to:
  /// **'Remove part'**
  String get removePart;

  /// No description provided for @selectPart.
  ///
  /// In en, this message translates to:
  /// **'Select a part.'**
  String get selectPart;

  /// No description provided for @validationQuantity.
  ///
  /// In en, this message translates to:
  /// **'Enter a quantity from 1 to 1000.'**
  String get validationQuantity;

  /// No description provided for @partAddedToRepair.
  ///
  /// In en, this message translates to:
  /// **'{part} added to repair #{id}.'**
  String partAddedToRepair(String part, String id);

  /// No description provided for @partRemovedFromRepair.
  ///
  /// In en, this message translates to:
  /// **'{part} removed from repair #{id}.'**
  String partRemovedFromRepair(String part, String id);

  /// No description provided for @labour.
  ///
  /// In en, this message translates to:
  /// **'Labour'**
  String get labour;

  /// No description provided for @replacementVehicle.
  ///
  /// In en, this message translates to:
  /// **'Replacement vehicle'**
  String get replacementVehicle;

  /// No description provided for @noReplacementVehicle.
  ///
  /// In en, this message translates to:
  /// **'No replacement vehicle is assigned.'**
  String get noReplacementVehicle;

  /// No description provided for @assignReplacementVehicle.
  ///
  /// In en, this message translates to:
  /// **'Assign replacement vehicle'**
  String get assignReplacementVehicle;

  /// No description provided for @cancelReservation.
  ///
  /// In en, this message translates to:
  /// **'Cancel reservation'**
  String get cancelReservation;

  /// No description provided for @cancelReservationConfirm.
  ///
  /// In en, this message translates to:
  /// **'Cancel the reservation of {vehicle}? The vehicle becomes free again.'**
  String cancelReservationConfirm(String vehicle);

  /// No description provided for @replacementVehicleAssigned.
  ///
  /// In en, this message translates to:
  /// **'{vehicle} is reserved until {date}.'**
  String replacementVehicleAssigned(String vehicle, String date);

  /// No description provided for @reservationCancelled.
  ///
  /// In en, this message translates to:
  /// **'The reservation of {vehicle} is cancelled.'**
  String reservationCancelled(String vehicle);

  /// No description provided for @freeNow.
  ///
  /// In en, this message translates to:
  /// **'free'**
  String get freeNow;

  /// No description provided for @freeFrom.
  ///
  /// In en, this message translates to:
  /// **'free from {date}'**
  String freeFrom(String date);

  /// No description provided for @selectReplacementVehicle.
  ///
  /// In en, this message translates to:
  /// **'Select a replacement vehicle.'**
  String get selectReplacementVehicle;

  /// No description provided for @period.
  ///
  /// In en, this message translates to:
  /// **'Period'**
  String get period;

  /// No description provided for @noReplacementVehicles.
  ///
  /// In en, this message translates to:
  /// **'The workshop has no replacement vehicles.'**
  String get noReplacementVehicles;

  /// No description provided for @close.
  ///
  /// In en, this message translates to:
  /// **'Close'**
  String get close;

  /// No description provided for @replacementVehicleListTitle.
  ///
  /// In en, this message translates to:
  /// **'Replacement vehicles'**
  String get replacementVehicleListTitle;

  /// No description provided for @replacementVehicleAdd.
  ///
  /// In en, this message translates to:
  /// **'Add vehicle'**
  String get replacementVehicleAdd;

  /// No description provided for @replacementVehicleEdit.
  ///
  /// In en, this message translates to:
  /// **'Edit vehicle'**
  String get replacementVehicleEdit;

  /// No description provided for @replacementVehicleAdded.
  ///
  /// In en, this message translates to:
  /// **'{vehicle} added to the fleet.'**
  String replacementVehicleAdded(String vehicle);

  /// No description provided for @replacementVehicleUpdated.
  ///
  /// In en, this message translates to:
  /// **'{vehicle} updated.'**
  String replacementVehicleUpdated(String vehicle);

  /// No description provided for @replacementVehicleDeleted.
  ///
  /// In en, this message translates to:
  /// **'{vehicle} removed from the fleet.'**
  String replacementVehicleDeleted(String vehicle);

  /// No description provided for @replacementVehicleDeleteConfirm.
  ///
  /// In en, this message translates to:
  /// **'Remove {vehicle} from the fleet?'**
  String replacementVehicleDeleteConfirm(String vehicle);

  /// No description provided for @allVehicles.
  ///
  /// In en, this message translates to:
  /// **'All'**
  String get allVehicles;

  /// No description provided for @availableVehicles.
  ///
  /// In en, this message translates to:
  /// **'Available'**
  String get availableVehicles;

  /// No description provided for @busyVehicles.
  ///
  /// In en, this message translates to:
  /// **'Busy'**
  String get busyVehicles;

  /// No description provided for @available.
  ///
  /// In en, this message translates to:
  /// **'Available'**
  String get available;

  /// No description provided for @busyUntil.
  ///
  /// In en, this message translates to:
  /// **'Busy until {date}'**
  String busyUntil(String date);

  /// No description provided for @photo.
  ///
  /// In en, this message translates to:
  /// **'Photo'**
  String get photo;

  /// No description provided for @choosePhoto.
  ///
  /// In en, this message translates to:
  /// **'Choose photo'**
  String get choosePhoto;

  /// No description provided for @removePhoto.
  ///
  /// In en, this message translates to:
  /// **'Remove photo'**
  String get removePhoto;

  /// No description provided for @photoTooLarge.
  ///
  /// In en, this message translates to:
  /// **'The photo can be at most 2 MB.'**
  String get photoTooLarge;

  /// No description provided for @vehicleBrand.
  ///
  /// In en, this message translates to:
  /// **'Brand'**
  String get vehicleBrand;

  /// No description provided for @selectVehicleBrand.
  ///
  /// In en, this message translates to:
  /// **'Select a brand.'**
  String get selectVehicleBrand;

  /// No description provided for @model.
  ///
  /// In en, this message translates to:
  /// **'Model'**
  String get model;

  /// No description provided for @modelExample.
  ///
  /// In en, this message translates to:
  /// **'e.g. Fabia'**
  String get modelExample;

  /// No description provided for @fuelType.
  ///
  /// In en, this message translates to:
  /// **'Fuel'**
  String get fuelType;

  /// No description provided for @selectFuelType.
  ///
  /// In en, this message translates to:
  /// **'Select a fuel type.'**
  String get selectFuelType;

  /// No description provided for @year.
  ///
  /// In en, this message translates to:
  /// **'Year of manufacture'**
  String get year;

  /// No description provided for @validationYear.
  ///
  /// In en, this message translates to:
  /// **'Enter a year from 1950 to {max}.'**
  String validationYear(String max);

  /// No description provided for @searchReplacementVehicles.
  ///
  /// In en, this message translates to:
  /// **'Brand, model or license plate'**
  String get searchReplacementVehicles;

  /// No description provided for @clientListTitle.
  ///
  /// In en, this message translates to:
  /// **'Clients'**
  String get clientListTitle;

  /// No description provided for @searchClients.
  ///
  /// In en, this message translates to:
  /// **'Name, email, phone or license plate'**
  String get searchClients;

  /// No description provided for @contact.
  ///
  /// In en, this message translates to:
  /// **'Contact'**
  String get contact;

  /// No description provided for @vehicles.
  ///
  /// In en, this message translates to:
  /// **'Vehicles'**
  String get vehicles;

  /// No description provided for @repairs.
  ///
  /// In en, this message translates to:
  /// **'Repairs'**
  String get repairs;

  /// No description provided for @firstVisit.
  ///
  /// In en, this message translates to:
  /// **'Client since'**
  String get firstVisit;

  /// No description provided for @lastVisit.
  ///
  /// In en, this message translates to:
  /// **'Last visit'**
  String get lastVisit;

  /// No description provided for @totalPaid.
  ///
  /// In en, this message translates to:
  /// **'Paid'**
  String get totalPaid;

  /// No description provided for @repairHistory.
  ///
  /// In en, this message translates to:
  /// **'Repair history'**
  String get repairHistory;

  /// No description provided for @clientHistoryTitle.
  ///
  /// In en, this message translates to:
  /// **'{name} – repair history'**
  String clientHistoryTitle(String name);

  /// No description provided for @noRepairsForVehicle.
  ///
  /// In en, this message translates to:
  /// **'No repairs in this workshop yet.'**
  String get noRepairsForVehicle;

  /// No description provided for @noVehicles.
  ///
  /// In en, this message translates to:
  /// **'The client has no vehicles.'**
  String get noVehicles;

  /// No description provided for @partsUsed.
  ///
  /// In en, this message translates to:
  /// **'Parts: {parts}'**
  String partsUsed(String parts);

  /// No description provided for @reviewListTitle.
  ///
  /// In en, this message translates to:
  /// **'Reviews'**
  String get reviewListTitle;

  /// No description provided for @averageRating.
  ///
  /// In en, this message translates to:
  /// **'Average rating'**
  String get averageRating;

  /// No description provided for @rating.
  ///
  /// In en, this message translates to:
  /// **'Rating'**
  String get rating;

  /// No description provided for @allRatings.
  ///
  /// In en, this message translates to:
  /// **'All ratings'**
  String get allRatings;

  /// No description provided for @comment.
  ///
  /// In en, this message translates to:
  /// **'Comment'**
  String get comment;

  /// No description provided for @searchReviews.
  ///
  /// In en, this message translates to:
  /// **'Client or comment'**
  String get searchReviews;

  /// No description provided for @repair.
  ///
  /// In en, this message translates to:
  /// **'Repair'**
  String get repair;

  /// No description provided for @reviewCount.
  ///
  /// In en, this message translates to:
  /// **'{count, plural, =0{No reviews yet} =1{1 review} other{{count} reviews}}'**
  String reviewCount(int count);

  /// No description provided for @earningsThisMonth.
  ///
  /// In en, this message translates to:
  /// **'Earnings this month'**
  String get earningsThisMonth;

  /// No description provided for @appointmentsThisMonth.
  ///
  /// In en, this message translates to:
  /// **'Appointments this month'**
  String get appointmentsThisMonth;

  /// No description provided for @vehiclesInWorkshop.
  ///
  /// In en, this message translates to:
  /// **'Vehicles in the workshop'**
  String get vehiclesInWorkshop;

  /// No description provided for @newClientsThisMonth.
  ///
  /// In en, this message translates to:
  /// **'New clients this month'**
  String get newClientsThisMonth;

  /// No description provided for @changeVsLastMonth.
  ///
  /// In en, this message translates to:
  /// **'{change} vs. the same days last month'**
  String changeVsLastMonth(String change);

  /// No description provided for @noComparison.
  ///
  /// In en, this message translates to:
  /// **'Nothing to compare with last month'**
  String get noComparison;

  /// No description provided for @inWorkshopNow.
  ///
  /// In en, this message translates to:
  /// **'In progress or waiting for parts'**
  String get inWorkshopNow;

  /// No description provided for @weeklyChartTitle.
  ///
  /// In en, this message translates to:
  /// **'Appointments per day'**
  String get weeklyChartTitle;

  /// No description provided for @thisWeek.
  ///
  /// In en, this message translates to:
  /// **'This week'**
  String get thisWeek;

  /// No description provided for @lastWeek.
  ///
  /// In en, this message translates to:
  /// **'Last week'**
  String get lastWeek;

  /// No description provided for @recentActivities.
  ///
  /// In en, this message translates to:
  /// **'Recent activities'**
  String get recentActivities;

  /// No description provided for @noActivities.
  ///
  /// In en, this message translates to:
  /// **'No activities yet.'**
  String get noActivities;

  /// No description provided for @refresh.
  ///
  /// In en, this message translates to:
  /// **'Refresh'**
  String get refresh;

  /// No description provided for @mondayShort.
  ///
  /// In en, this message translates to:
  /// **'Mon'**
  String get mondayShort;

  /// No description provided for @tuesdayShort.
  ///
  /// In en, this message translates to:
  /// **'Tue'**
  String get tuesdayShort;

  /// No description provided for @wednesdayShort.
  ///
  /// In en, this message translates to:
  /// **'Wed'**
  String get wednesdayShort;

  /// No description provided for @thursdayShort.
  ///
  /// In en, this message translates to:
  /// **'Thu'**
  String get thursdayShort;

  /// No description provided for @fridayShort.
  ///
  /// In en, this message translates to:
  /// **'Fri'**
  String get fridayShort;

  /// No description provided for @saturdayShort.
  ///
  /// In en, this message translates to:
  /// **'Sat'**
  String get saturdayShort;

  /// No description provided for @extendReservation.
  ///
  /// In en, this message translates to:
  /// **'Extend'**
  String get extendReservation;

  /// No description provided for @extendReservationHelp.
  ///
  /// In en, this message translates to:
  /// **'New return date'**
  String get extendReservationHelp;

  /// No description provided for @extendConflictTitle.
  ///
  /// In en, this message translates to:
  /// **'Other reservations will be cancelled'**
  String get extendConflictTitle;

  /// No description provided for @extendConflictMessage.
  ///
  /// In en, this message translates to:
  /// **'The vehicle is promised to other clients in this period. If you extend, these reservations are cancelled:'**
  String get extendConflictMessage;

  /// No description provided for @extendAndCancel.
  ///
  /// In en, this message translates to:
  /// **'Extend and cancel'**
  String get extendAndCancel;

  /// No description provided for @reservationExtended.
  ///
  /// In en, this message translates to:
  /// **'{vehicle} is now reserved until {date}.'**
  String reservationExtended(String vehicle, String date);

  /// No description provided for @cancelledReservationsTitle.
  ///
  /// In en, this message translates to:
  /// **'Cancelled reservations'**
  String get cancelledReservationsTitle;

  /// No description provided for @cancelledReservationsMessage.
  ///
  /// In en, this message translates to:
  /// **'Assign these clients another replacement vehicle in the details of their repair:'**
  String get cancelledReservationsMessage;

  /// No description provided for @markReturned.
  ///
  /// In en, this message translates to:
  /// **'Vehicle returned'**
  String get markReturned;

  /// No description provided for @markReturnedConfirm.
  ///
  /// In en, this message translates to:
  /// **'Confirm that the client returned {vehicle} today? The vehicle is free again from today.'**
  String markReturnedConfirm(String vehicle);

  /// No description provided for @vehicleReturned.
  ///
  /// In en, this message translates to:
  /// **'{vehicle} was returned and is free again.'**
  String vehicleReturned(String vehicle);

  /// No description provided for @returnedOn.
  ///
  /// In en, this message translates to:
  /// **'returned on {date}'**
  String returnedOn(String date);

  /// No description provided for @estimateDays.
  ///
  /// In en, this message translates to:
  /// **'{days, plural, =1{1 day} other{{days} days}}'**
  String estimateDays(int days);

  /// No description provided for @businessReports.
  ///
  /// In en, this message translates to:
  /// **'Business reports'**
  String get businessReports;

  /// No description provided for @backToRepairs.
  ///
  /// In en, this message translates to:
  /// **'Back to repairs'**
  String get backToRepairs;

  /// No description provided for @downloadPdf.
  ///
  /// In en, this message translates to:
  /// **'Save as PDF'**
  String get downloadPdf;

  /// No description provided for @pdfSaved.
  ///
  /// In en, this message translates to:
  /// **'The report was saved to {path}.'**
  String pdfSaved(String path);

  /// No description provided for @earnings.
  ///
  /// In en, this message translates to:
  /// **'Earnings'**
  String get earnings;

  /// No description provided for @earningsSplit.
  ///
  /// In en, this message translates to:
  /// **'Cash {cash} · PayPal {paypal}'**
  String earningsSplit(String cash, String paypal);

  /// No description provided for @finishedRepairs.
  ///
  /// In en, this message translates to:
  /// **'Finished repairs'**
  String get finishedRepairs;

  /// No description provided for @averageDuration.
  ///
  /// In en, this message translates to:
  /// **'Average duration: {days}'**
  String averageDuration(String days);

  /// No description provided for @averagePrice.
  ///
  /// In en, this message translates to:
  /// **'Average price of a repair'**
  String get averagePrice;

  /// No description provided for @unpaidRepairs.
  ///
  /// In en, this message translates to:
  /// **'Finished, not paid yet'**
  String get unpaidRepairs;

  /// No description provided for @workByService.
  ///
  /// In en, this message translates to:
  /// **'Work by service'**
  String get workByService;

  /// No description provided for @mostUsedParts.
  ///
  /// In en, this message translates to:
  /// **'Most used parts'**
  String get mostUsedParts;

  /// No description provided for @amount.
  ///
  /// In en, this message translates to:
  /// **'Amount'**
  String get amount;

  /// No description provided for @noDataInPeriod.
  ///
  /// In en, this message translates to:
  /// **'No data in this period.'**
  String get noDataInPeriod;

  /// No description provided for @thisMonth.
  ///
  /// In en, this message translates to:
  /// **'This month'**
  String get thisMonth;

  /// No description provided for @lastMonth.
  ///
  /// In en, this message translates to:
  /// **'Last month'**
  String get lastMonth;

  /// No description provided for @daysAmount.
  ///
  /// In en, this message translates to:
  /// **'{days} days'**
  String daysAmount(String days);

  /// No description provided for @repairCount.
  ///
  /// In en, this message translates to:
  /// **'{count, plural, =0{No repairs} =1{1 repair} other{{count} repairs}}'**
  String repairCount(int count);

  /// No description provided for @sendToAccountant.
  ///
  /// In en, this message translates to:
  /// **'Send to accountant'**
  String get sendToAccountant;

  /// No description provided for @send.
  ///
  /// In en, this message translates to:
  /// **'Send'**
  String get send;

  /// No description provided for @accountantEmail.
  ///
  /// In en, this message translates to:
  /// **'Accountant\'s email'**
  String get accountantEmail;

  /// No description provided for @sendReportHint.
  ///
  /// In en, this message translates to:
  /// **'The PDF report is sent by email in the background; you can keep working.'**
  String get sendReportHint;

  /// No description provided for @reportSent.
  ///
  /// In en, this message translates to:
  /// **'The report is being sent to {email}.'**
  String reportSent(String email);

  /// No description provided for @previousMonth.
  ///
  /// In en, this message translates to:
  /// **'Previous month'**
  String get previousMonth;

  /// No description provided for @nextMonth.
  ///
  /// In en, this message translates to:
  /// **'Next month'**
  String get nextMonth;
}

class _AppLocalizationsDelegate
    extends LocalizationsDelegate<AppLocalizations> {
  const _AppLocalizationsDelegate();

  @override
  Future<AppLocalizations> load(Locale locale) {
    return SynchronousFuture<AppLocalizations>(lookupAppLocalizations(locale));
  }

  @override
  bool isSupported(Locale locale) =>
      <String>['bs', 'en'].contains(locale.languageCode);

  @override
  bool shouldReload(_AppLocalizationsDelegate old) => false;
}

AppLocalizations lookupAppLocalizations(Locale locale) {
  // Lookup logic when only language code is specified.
  switch (locale.languageCode) {
    case 'bs':
      return AppLocalizationsBs();
    case 'en':
      return AppLocalizationsEn();
  }

  throw FlutterError(
    'AppLocalizations.delegate failed to load unsupported locale "$locale". This is likely '
    'an issue with the localizations generation tool. Please file an issue '
    'on GitHub with a reproducible sample app and the gen-l10n configuration '
    'that was used.',
  );
}
