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

  @override
  String get appointmentListTitle => 'Appointments';

  @override
  String get appointmentAdd => 'New appointment';

  @override
  String get appointmentEdit => 'Change appointment';

  @override
  String appointmentAdded(String client, String time) {
    return 'Appointment for $client on $time added.';
  }

  @override
  String appointmentUpdated(String client, String time) {
    return 'Appointment for $client changed to $time.';
  }

  @override
  String appointmentApproved(String client) {
    return 'Appointment for $client approved.';
  }

  @override
  String appointmentCancelled(String client) {
    return 'Appointment for $client cancelled.';
  }

  @override
  String get approve => 'Approve';

  @override
  String get cancelAppointment => 'Cancel appointment';

  @override
  String cancelAppointmentConfirm(String client, String time) {
    return 'Cancel the appointment of $client on $time? The client will see that it was cancelled.';
  }

  @override
  String get back => 'Back';

  @override
  String get statusPending => 'Pending';

  @override
  String get statusApproved => 'Approved';

  @override
  String get statusCompleted => 'Completed';

  @override
  String get statusCancelled => 'Cancelled';

  @override
  String get dateAndTime => 'Date and time';

  @override
  String get client => 'Client';

  @override
  String get vehicle => 'Vehicle';

  @override
  String get service => 'Service';

  @override
  String get searchAppointments => 'Client, vehicle or license plate';

  @override
  String get allDates => 'All dates';

  @override
  String dateFrom(String date) {
    return 'From $date';
  }

  @override
  String get clearPeriod => 'Show all dates';

  @override
  String get registeredClient => 'Client with an account';

  @override
  String get walkInClient => 'Client without an account';

  @override
  String get vehicleSearchHint => 'Type the license plate, vehicle or owner';

  @override
  String get selectVehicle => 'Select the client\'s vehicle.';

  @override
  String get selectService => 'Select a service.';

  @override
  String get customerName => 'Client\'s first and last name';

  @override
  String get vehicleDescription => 'Vehicle (make and model)';

  @override
  String get vehicleDescriptionHint => 'e.g. Opel Astra';

  @override
  String get note => 'Note';

  @override
  String get date => 'Date';

  @override
  String get selectDate => 'Select a date.';

  @override
  String get noFreeSlots => 'There are no free times on this day.';

  @override
  String get slotsHint => 'Green times are free, red ones are booked.';

  @override
  String get licensePlate => 'License plate';

  @override
  String get licensePlateHint => 'e.g. A11-B-111';

  @override
  String get validationLicensePlate =>
      'Enter a valid license plate using letters, digits, spaces and dashes, e.g. A12-B-345.';

  @override
  String get repairListTitle => 'Repairs';

  @override
  String get tabInProgress => 'In progress';

  @override
  String get tabWaitingForParts => 'Waiting for parts';

  @override
  String get tabFinished => 'Finished';

  @override
  String get repairOpen => 'Open repair';

  @override
  String get repairEdit => 'Edit repair';

  @override
  String repairOpened(String id, String vehicle) {
    return 'Repair #$id for $vehicle opened.';
  }

  @override
  String repairUpdated(String id) {
    return 'Repair #$id updated.';
  }

  @override
  String get repairNumber => 'No.';

  @override
  String get problemDescription => 'Problem description';

  @override
  String get estimate => 'Estimate';

  @override
  String estimateRange(String min, String max) {
    return '$min–$max days';
  }

  @override
  String get started => 'Started';

  @override
  String get finishedOn => 'Finished';

  @override
  String get totalPrice => 'Total';

  @override
  String get payment => 'Payment';

  @override
  String get paidCash => 'Paid in cash';

  @override
  String get paidPayPal => 'Paid with PayPal';

  @override
  String get notPaid => 'Not paid';

  @override
  String get markWaitingForParts => 'Waiting for parts';

  @override
  String get resumeRepair => 'Parts arrived, continue';

  @override
  String get finishRepair => 'Finish repair';

  @override
  String repairFinishTitle(String id) {
    return 'Finish repair #$id';
  }

  @override
  String get repairFinishHint =>
      'The client pays the labour and the parts used. The finished repair can no longer be changed.';

  @override
  String get labourPrice => 'Labour price (KM)';

  @override
  String get partsPrice => 'Parts';

  @override
  String repairFinished(String id, String total) {
    return 'Repair #$id finished. Total: $total.';
  }

  @override
  String repairWaitingForParts(String id) {
    return 'Repair #$id is waiting for parts.';
  }

  @override
  String repairResumed(String id) {
    return 'Repair #$id continues.';
  }

  @override
  String get recordCashPayment => 'Record cash payment';

  @override
  String recordCashPaymentConfirm(String amount, String id) {
    return 'Record a cash payment of $amount for repair #$id?';
  }

  @override
  String cashPaymentRecorded(String id) {
    return 'Cash payment for repair #$id recorded.';
  }

  @override
  String get appointment => 'Appointment';

  @override
  String get selectAppointment => 'Select an appointment.';

  @override
  String get noApprovedAppointments =>
      'There are no approved appointments to open a repair from.';

  @override
  String get estimatedDaysMin => 'Shortest (days)';

  @override
  String get estimatedDaysMax => 'Longest (days)';

  @override
  String get validationEstimatedDays => 'Enter a number of days from 1 to 60.';

  @override
  String get validationEstimatedDaysOrder =>
      'Cannot be shorter than the shortest estimate.';

  @override
  String get validationLabourPrice =>
      'Enter a price greater than 0 and at most 100000 KM, e.g. 120 or 120.50.';

  @override
  String get searchRepairs => 'No., client, vehicle or license plate';

  @override
  String get receiveVehicle => 'Vehicle arrived – open repair';

  @override
  String get partListTitle => 'Parts';

  @override
  String get partAdd => 'Add part';

  @override
  String get partEdit => 'Edit part';

  @override
  String partAdded(String name) {
    return 'Part \'$name\' added.';
  }

  @override
  String partUpdated(String name) {
    return 'Part \'$name\' updated.';
  }

  @override
  String partDeleted(String name) {
    return 'Part \'$name\' deleted.';
  }

  @override
  String partDeleteConfirm(String name) {
    return 'Are you sure you want to delete part \'$name\'?';
  }

  @override
  String get partNumber => 'Part number';

  @override
  String get partNumberHint => 'Optional, e.g. 1K0615301AA';

  @override
  String get partNameExample => 'e.g. Oil filter';

  @override
  String get price => 'Price (KM)';

  @override
  String get searchParts => 'Name or part number';

  @override
  String get validationPrice =>
      'Enter a price greater than 0 and at most 100000 KM, e.g. 85 or 85.50.';

  @override
  String get repairDetails => 'Details';

  @override
  String repairDetailsTitle(String id) {
    return 'Repair #$id';
  }

  @override
  String get usedParts => 'Used parts';

  @override
  String get noUsedParts => 'No parts have been entered yet.';

  @override
  String get part => 'Part';

  @override
  String get quantity => 'Quantity';

  @override
  String get unitPrice => 'Price per piece';

  @override
  String get addPart => 'Add part';

  @override
  String get removePart => 'Remove part';

  @override
  String get selectPart => 'Select a part.';

  @override
  String get validationQuantity => 'Enter a quantity from 1 to 1000.';

  @override
  String partAddedToRepair(String part, String id) {
    return '$part added to repair #$id.';
  }

  @override
  String partRemovedFromRepair(String part, String id) {
    return '$part removed from repair #$id.';
  }

  @override
  String get labour => 'Labour';

  @override
  String get replacementVehicle => 'Replacement vehicle';

  @override
  String get noReplacementVehicle => 'No replacement vehicle is assigned.';

  @override
  String get assignReplacementVehicle => 'Assign replacement vehicle';

  @override
  String get cancelReservation => 'Cancel reservation';

  @override
  String cancelReservationConfirm(String vehicle) {
    return 'Cancel the reservation of $vehicle? The vehicle becomes free again.';
  }

  @override
  String replacementVehicleAssigned(String vehicle, String date) {
    return '$vehicle is reserved until $date.';
  }

  @override
  String reservationCancelled(String vehicle) {
    return 'The reservation of $vehicle is cancelled.';
  }

  @override
  String get freeNow => 'free';

  @override
  String freeFrom(String date) {
    return 'free from $date';
  }

  @override
  String get selectReplacementVehicle => 'Select a replacement vehicle.';

  @override
  String get period => 'Period';

  @override
  String get noReplacementVehicles =>
      'The workshop has no replacement vehicles.';

  @override
  String get close => 'Close';

  @override
  String get replacementVehicleListTitle => 'Replacement vehicles';

  @override
  String get replacementVehicleAdd => 'Add vehicle';

  @override
  String get replacementVehicleEdit => 'Edit vehicle';

  @override
  String replacementVehicleAdded(String vehicle) {
    return '$vehicle added to the fleet.';
  }

  @override
  String replacementVehicleUpdated(String vehicle) {
    return '$vehicle updated.';
  }

  @override
  String replacementVehicleDeleted(String vehicle) {
    return '$vehicle removed from the fleet.';
  }

  @override
  String replacementVehicleDeleteConfirm(String vehicle) {
    return 'Remove $vehicle from the fleet?';
  }

  @override
  String get allVehicles => 'All';

  @override
  String get availableVehicles => 'Available';

  @override
  String get busyVehicles => 'Busy';

  @override
  String get available => 'Available';

  @override
  String busyUntil(String date) {
    return 'Busy until $date';
  }

  @override
  String get photo => 'Photo';

  @override
  String get choosePhoto => 'Choose photo';

  @override
  String get removePhoto => 'Remove photo';

  @override
  String get photoTooLarge => 'The photo can be at most 2 MB.';

  @override
  String get vehicleBrand => 'Brand';

  @override
  String get selectVehicleBrand => 'Select a brand.';

  @override
  String get model => 'Model';

  @override
  String get modelExample => 'e.g. Fabia';

  @override
  String get fuelType => 'Fuel';

  @override
  String get selectFuelType => 'Select a fuel type.';

  @override
  String get year => 'Year of manufacture';

  @override
  String validationYear(String max) {
    return 'Enter a year from 1950 to $max.';
  }

  @override
  String get searchReplacementVehicles => 'Brand, model or license plate';

  @override
  String get clientListTitle => 'Clients';

  @override
  String get searchClients => 'Name, email, phone or license plate';

  @override
  String get contact => 'Contact';

  @override
  String get vehicles => 'Vehicles';

  @override
  String get repairs => 'Repairs';

  @override
  String get firstVisit => 'Client since';

  @override
  String get lastVisit => 'Last visit';

  @override
  String get totalPaid => 'Paid';

  @override
  String get repairHistory => 'Repair history';

  @override
  String clientHistoryTitle(String name) {
    return '$name – repair history';
  }

  @override
  String get noRepairsForVehicle => 'No repairs in this workshop yet.';

  @override
  String get noVehicles => 'The client has no vehicles.';

  @override
  String partsUsed(String parts) {
    return 'Parts: $parts';
  }

  @override
  String get reviewListTitle => 'Reviews';

  @override
  String get averageRating => 'Average rating';

  @override
  String get rating => 'Rating';

  @override
  String get allRatings => 'All ratings';

  @override
  String get comment => 'Comment';

  @override
  String get searchReviews => 'Client or comment';

  @override
  String get repair => 'Repair';

  @override
  String reviewCount(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count reviews',
      one: '1 review',
      zero: 'No reviews yet',
    );
    return '$_temp0';
  }

  @override
  String get earningsThisMonth => 'Earnings this month';

  @override
  String get appointmentsThisMonth => 'Appointments this month';

  @override
  String get vehiclesInWorkshop => 'Vehicles in the workshop';

  @override
  String get newClientsThisMonth => 'New clients this month';

  @override
  String changeVsLastMonth(String change) {
    return '$change vs. the same days last month';
  }

  @override
  String get noComparison => 'Nothing to compare with last month';

  @override
  String get inWorkshopNow => 'In progress or waiting for parts';

  @override
  String get weeklyChartTitle => 'Appointments per day';

  @override
  String get thisWeek => 'This week';

  @override
  String get lastWeek => 'Last week';

  @override
  String get recentActivities => 'Recent activities';

  @override
  String get noActivities => 'No activities yet.';

  @override
  String get refresh => 'Refresh';

  @override
  String get mondayShort => 'Mon';

  @override
  String get tuesdayShort => 'Tue';

  @override
  String get wednesdayShort => 'Wed';

  @override
  String get thursdayShort => 'Thu';

  @override
  String get fridayShort => 'Fri';

  @override
  String get saturdayShort => 'Sat';

  @override
  String get extendReservation => 'Extend';

  @override
  String get extendReservationHelp => 'New return date';

  @override
  String get extendConflictTitle => 'Other reservations will be cancelled';

  @override
  String get extendConflictMessage =>
      'The vehicle is promised to other clients in this period. If you extend, these reservations are cancelled:';

  @override
  String get extendAndCancel => 'Extend and cancel';

  @override
  String reservationExtended(String vehicle, String date) {
    return '$vehicle is now reserved until $date.';
  }

  @override
  String get cancelledReservationsTitle => 'Cancelled reservations';

  @override
  String get cancelledReservationsMessage =>
      'Assign these clients another replacement vehicle in the details of their repair:';

  @override
  String get markReturned => 'Vehicle returned';

  @override
  String markReturnedConfirm(String vehicle) {
    return 'Confirm that the client returned $vehicle today? The vehicle is free again from today.';
  }

  @override
  String vehicleReturned(String vehicle) {
    return '$vehicle was returned and is free again.';
  }

  @override
  String returnedOn(String date) {
    return 'returned on $date';
  }

  @override
  String estimateDays(int days) {
    String _temp0 = intl.Intl.pluralLogic(
      days,
      locale: localeName,
      other: '$days days',
      one: '1 day',
    );
    return '$_temp0';
  }

  @override
  String get businessReports => 'Business reports';

  @override
  String get backToRepairs => 'Back to repairs';

  @override
  String get downloadPdf => 'Save as PDF';

  @override
  String pdfSaved(String path) {
    return 'The report was saved to $path.';
  }

  @override
  String get earnings => 'Earnings';

  @override
  String earningsSplit(String cash, String paypal) {
    return 'Cash $cash · PayPal $paypal';
  }

  @override
  String get finishedRepairs => 'Finished repairs';

  @override
  String averageDuration(String days) {
    return 'Average duration: $days';
  }

  @override
  String get averagePrice => 'Average price of a repair';

  @override
  String get unpaidRepairs => 'Finished, not paid yet';

  @override
  String get workByService => 'Work by service';

  @override
  String get mostUsedParts => 'Most used parts';

  @override
  String get amount => 'Amount';

  @override
  String get noDataInPeriod => 'No data in this period.';

  @override
  String get thisMonth => 'This month';

  @override
  String get lastMonth => 'Last month';

  @override
  String daysAmount(String days) {
    return '$days days';
  }

  @override
  String repairCount(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count repairs',
      one: '1 repair',
      zero: 'No repairs',
    );
    return '$_temp0';
  }

  @override
  String get sendToAccountant => 'Send to accountant';

  @override
  String get send => 'Send';

  @override
  String get accountantEmail => 'Accountant\'s email';

  @override
  String get sendReportHint =>
      'The PDF report is sent by email in the background; you can keep working.';

  @override
  String reportSent(String email) {
    return 'The report is being sent to $email.';
  }

  @override
  String get previousMonth => 'Previous month';

  @override
  String get nextMonth => 'Next month';
}
