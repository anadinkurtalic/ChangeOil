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
  String get appTitle => 'ChangeOil';

  @override
  String get loginSubtitle =>
      'Book an appointment and follow the repair of your vehicle';

  @override
  String get homeBanner =>
      'Book an appointment and follow the repair of your vehicle.';

  @override
  String get wrongApplication =>
      'This application is for workshop clients. Employees use the desktop application.';

  @override
  String get home => 'Home';

  @override
  String get profile => 'Profile';

  @override
  String get editProfile => 'Edit profile';

  @override
  String get changePassword => 'Change password';

  @override
  String get currentPassword => 'Current password';

  @override
  String get newPassword => 'New password';

  @override
  String get confirmNewPassword => 'Confirm new password';

  @override
  String get passwordMismatch =>
      'The confirmation does not match the new password.';

  @override
  String get passwordChanged => 'Password changed successfully.';

  @override
  String get profileSaved => 'Profile saved successfully.';

  @override
  String get tapPictureToChange => 'Tap the picture to change it';

  @override
  String get firstName => 'First name';

  @override
  String get lastName => 'Last name';

  @override
  String get email => 'Email';

  @override
  String get phone => 'Phone';

  @override
  String get validationEmail =>
      'Enter a valid email address, e.g. name@domain.com.';

  @override
  String get validationPhone =>
      'Enter a valid phone number, e.g. +387 61 123 456 or 061/123-456.';

  @override
  String get vehicles => 'Vehicles';

  @override
  String get myVehicles => 'My vehicles';

  @override
  String get addVehicle => 'Add vehicle';

  @override
  String get editVehicle => 'Edit vehicle';

  @override
  String get noVehicles =>
      'You have no vehicles yet. Add your first one to book an appointment.';

  @override
  String get vehicleBrand => 'Brand';

  @override
  String get selectVehicleBrand => 'Select the brand.';

  @override
  String get vehicleModel => 'Model';

  @override
  String get vehicleModelHint => 'e.g. Golf 7';

  @override
  String get licensePlate => 'License plate';

  @override
  String get validationLicensePlate =>
      'Enter a valid license plate (letters, digits, spaces and dashes, e.g. A12-B-345).';

  @override
  String get fuelType => 'Fuel';

  @override
  String get selectFuelType => 'Select the fuel.';

  @override
  String get year => 'Year';

  @override
  String validationYear(int min, int max) {
    return 'Enter a year from $min to $max.';
  }

  @override
  String validationMaxLength(String field, int max) {
    return '$field can have at most $max characters.';
  }

  @override
  String get addPhoto => 'Add photo';

  @override
  String get changePhoto => 'Change photo';

  @override
  String get removePhoto => 'Remove photo';

  @override
  String imageTooLarge(int megabytes) {
    return 'The picture can be at most $megabytes MB.';
  }

  @override
  String get vehicleSaved => 'The vehicle was saved.';

  @override
  String get deleteVehicle => 'Delete vehicle';

  @override
  String deleteVehicleConfirm(String name, String plate) {
    return 'Delete $name ($plate)?';
  }

  @override
  String get delete => 'Delete';

  @override
  String get vehicleDeleted => 'The vehicle was deleted.';

  @override
  String get workshops => 'Workshops';

  @override
  String get nearbyWorkshops => 'Workshops near you';

  @override
  String get searchWorkshops => 'Search workshops...';

  @override
  String get myLocation => 'My location';

  @override
  String get locationUnavailable =>
      'Your location is not available, so distances are not shown.';

  @override
  String get tryAgain => 'Try again';

  @override
  String get noWorkshopsFound => 'No workshops found.';

  @override
  String get noReviewsYet => 'No reviews yet';

  @override
  String get pinBelow => 'below 3.5';

  @override
  String get pinNoReviews => 'no reviews';

  @override
  String workingHoursValue(String hours) {
    return 'Open $hours';
  }

  @override
  String get services => 'Services';

  @override
  String get tags => 'Tags';

  @override
  String get bookAppointment => 'Book an appointment';

  @override
  String get vehicle => 'Vehicle';

  @override
  String get selectVehicle => 'Select your vehicle';

  @override
  String get noVehiclesForBooking => 'Add a vehicle first';

  @override
  String get service => 'Service';

  @override
  String get selectService => 'What should be done?';

  @override
  String get calendarLegend =>
      'Green days are free, red ones are booked or non-working.';

  @override
  String get note => 'Note';

  @override
  String get noteHint => 'e.g. the car is hard to start when cold';

  @override
  String get continueLabel => 'Continue';

  @override
  String get confirmBooking => 'Confirm booking';

  @override
  String get workshop => 'Workshop';

  @override
  String get dateAndTime => 'Date and time';

  @override
  String get bookingPendingInfo =>
      'The workshop confirms the appointment; until then it is pending.';

  @override
  String get appointmentBooked =>
      'The appointment was booked and is waiting for the workshop to confirm it.';

  @override
  String get chooseAnotherTime => 'Choose another time';
}
