using System.Globalization;
using System.Resources;

namespace ChangeOil.Services.Resources
{
    /// <summary>
    /// Messages the API returns to users (validation, business rules, success messages), in English (Messages.resx)
    /// and Bosnian (Messages.bs.resx). The language of the current request comes from the Accept-Language header
    /// (request localization in Program.cs). Each member name is the key in the .resx files.
    /// </summary>
    public static class Messages
    {
        private static readonly ResourceManager ResourceManager =
            new("ChangeOil.Services.Resources.Messages", typeof(Messages).Assembly);

        private static string Get(string key) => ResourceManager.GetString(key, CultureInfo.CurrentUICulture) ?? key;

        private static string Format(string key, params object[] args) =>
            string.Format(CultureInfo.CurrentUICulture, Get(key), args);

        /// <summary>{0} is required.</summary>
        public static string Required(object field) => Format(nameof(Required), field);

        /// <summary>{0} must be at least {1} characters long.</summary>
        public static string MinLength(object field, object length) => Format(nameof(MinLength), field, length);

        /// <summary>{0} can be at most {1} characters long.</summary>
        public static string MaxLength(object field, object length) => Format(nameof(MaxLength), field, length);

        /// <summary>{0} can only contain letters, spaces and dashes, e.g. {1}.</summary>
        public static string LettersOnly(object field, object example) => Format(nameof(LettersOnly), field, example);

        /// <summary>{0} can only contain letters, digits, spaces and dashes, e.g. {1}.</summary>
        public static string LettersAndDigits(object field, object example) => Format(nameof(LettersAndDigits), field, example);

        /// <summary>Enter a valid email address, e.g. name@domain.com.</summary>
        public static string InvalidEmail => Get(nameof(InvalidEmail));

        /// <summary>Enter a valid phone number, e.g. +387 61 123 456 or 061/123-456.</summary>
        public static string InvalidPhone => Get(nameof(InvalidPhone));

        /// <summary>Select a country.</summary>
        public static string SelectCountry => Get(nameof(SelectCountry));

        /// <summary>First name</summary>
        public static string FieldFirstName => Get(nameof(FieldFirstName));

        /// <summary>Last name</summary>
        public static string FieldLastName => Get(nameof(FieldLastName));

        /// <summary>Email</summary>
        public static string FieldEmail => Get(nameof(FieldEmail));

        /// <summary>Username</summary>
        public static string FieldUsername => Get(nameof(FieldUsername));

        /// <summary>Password</summary>
        public static string FieldPassword => Get(nameof(FieldPassword));

        /// <summary>City name</summary>
        public static string FieldCityName => Get(nameof(FieldCityName));

        /// <summary>Vehicle brand name</summary>
        public static string FieldVehicleBrandName => Get(nameof(FieldVehicleBrandName));

        /// <summary>Name (English)</summary>
        public static string FieldNameEn => Get(nameof(FieldNameEn));

        /// <summary>Name (Bosnian)</summary>
        public static string FieldNameBs => Get(nameof(FieldNameBs));

        /// <summary>The record with Id {0} was not found.</summary>
        public static string RecordNotFound(object id) => Format(nameof(RecordNotFound), id);

        /// <summary>User with Id {0} was not found.</summary>
        public static string UserNotFoundById(object id) => Format(nameof(UserNotFoundById), id);

        /// <summary>The selected country does not exist.</summary>
        public static string SelectedCountryNotFound => Get(nameof(SelectedCountryNotFound));

        /// <summary>City '{0}' already exists in the selected country.</summary>
        public static string CityAlreadyExists(object name) => Format(nameof(CityAlreadyExists), name);

        /// <summary>City '{0}' cannot be deleted because workshops are located in it.</summary>
        public static string CityInUse(object name) => Format(nameof(CityInUse), name);

        /// <summary>Country '{0}' already exists.</summary>
        public static string CountryAlreadyExists(object name) => Format(nameof(CountryAlreadyExists), name);

        /// <summary>Country '{0}' cannot be deleted because it still has cities. Delete or move those cities first.</summary>
        public static string CountryInUse(object name) => Format(nameof(CountryInUse), name);

        /// <summary>Vehicle brand '{0}' already exists.</summary>
        public static string VehicleBrandAlreadyExists(object name) => Format(nameof(VehicleBrandAlreadyExists), name);

        /// <summary>Fuel type '{0}' already exists.</summary>
        public static string FuelTypeAlreadyExists(object name) => Format(nameof(FuelTypeAlreadyExists), name);

        /// <summary>Service category '{0}' already exists.</summary>
        public static string ServiceCategoryAlreadyExists(object name) => Format(nameof(ServiceCategoryAlreadyExists), name);

        /// <summary>Tag '{0}' already exists.</summary>
        public static string TagAlreadyExists(object name) => Format(nameof(TagAlreadyExists), name);

        /// <summary>Tag '{0}' cannot be deleted because workshops use it.</summary>
        public static string TagInUse(object name) => Format(nameof(TagInUse), name);

        /// <summary>Email address '{0}' is already in use.</summary>
        public static string EmailInUse(object email) => Format(nameof(EmailInUse), email);

        /// <summary>Username '{0}' is already taken.</summary>
        public static string UsernameTaken(object username) => Format(nameof(UsernameTaken), username);

        /// <summary>The current password is incorrect.</summary>
        public static string CurrentPasswordIncorrect => Get(nameof(CurrentPasswordIncorrect));

        /// <summary>The password confirmation does not match the new password.</summary>
        public static string PasswordConfirmationMismatch => Get(nameof(PasswordConfirmationMismatch));

        /// <summary>The new password must be at least 6 characters long.</summary>
        public static string NewPasswordTooShort => Get(nameof(NewPasswordTooShort));

        /// <summary>Password changed successfully.</summary>
        public static string PasswordChanged => Get(nameof(PasswordChanged));

        /// <summary>Wrong username or password.</summary>
        public static string WrongCredentials => Get(nameof(WrongCredentials));

        /// <summary>The user account is deactivated.</summary>
        public static string AccountDeactivated => Get(nameof(AccountDeactivated));

        /// <summary>Refresh token is required.</summary>
        public static string RefreshTokenRequired => Get(nameof(RefreshTokenRequired));

        /// <summary>Session not found. Please sign in again.</summary>
        public static string SessionNotFound => Get(nameof(SessionNotFound));

        /// <summary>Your session has expired. Please sign in again.</summary>
        public static string SessionExpired => Get(nameof(SessionExpired));

        /// <summary>User not found.</summary>
        public static string UserNotFound => Get(nameof(UserNotFound));

        /// <summary>Registration was successful. You can now sign in.</summary>
        public static string RegistrationSuccessful => Get(nameof(RegistrationSuccessful));

        /// <summary>Welcome to ChangeOil</summary>
        public static string WelcomeEmailSubject => Get(nameof(WelcomeEmailSubject));

        /// <summary>Dear {0}, your account has been created successfully. You can now book appointments at workshops and follow the repair status of your vehicle.</summary>
        public static string WelcomeEmailBody(object firstName) => Format(nameof(WelcomeEmailBody), firstName);

        /// <summary>A server error occurred. Please try again later.</summary>
        public static string ServerError => Get(nameof(ServerError));

        /// <summary>The request could not be processed.</summary>
        public static string RequestNotProcessed => Get(nameof(RequestNotProcessed));

        /// <summary>Name</summary>
        public static string FieldName => Get(nameof(FieldName));

        /// <summary>Description</summary>
        public static string FieldDescription => Get(nameof(FieldDescription));

        /// <summary>Address</summary>
        public static string FieldAddress => Get(nameof(FieldAddress));

        /// <summary>Phone</summary>
        public static string FieldPhone => Get(nameof(FieldPhone));

        /// <summary>Select a city.</summary>
        public static string SelectCity => Get(nameof(SelectCity));

        /// <summary>The selected city does not exist.</summary>
        public static string SelectedCityNotFound => Get(nameof(SelectedCityNotFound));

        /// <summary>Latitude must be between -90 and 90, e.g. 43.3438.</summary>
        public static string LatitudeRange => Get(nameof(LatitudeRange));

        /// <summary>Longitude must be between -180 and 180, e.g. 17.8078.</summary>
        public static string LongitudeRange => Get(nameof(LongitudeRange));

        /// <summary>The opening time must be earlier than the closing time.</summary>
        public static string OpeningBeforeClosing => Get(nameof(OpeningBeforeClosing));

        /// <summary>Select at least one tag.</summary>
        public static string SelectAtLeastOneTag => Get(nameof(SelectAtLeastOneTag));

        /// <summary>One of the selected tags does not exist.</summary>
        public static string SelectedTagNotFound => Get(nameof(SelectedTagNotFound));

        /// <summary>Select at least one service.</summary>
        public static string SelectAtLeastOneService => Get(nameof(SelectAtLeastOneService));

        /// <summary>One of the selected services does not exist.</summary>
        public static string SelectedServiceNotFound => Get(nameof(SelectedServiceNotFound));

        /// <summary>Service '{0}' cannot be deleted because workshops offer it.</summary>
        public static string ServiceCategoryInUse(object name) => Format(nameof(ServiceCategoryInUse), name);

        /// <summary>Workshop '{0}' already exists in the selected city.</summary>
        public static string WorkshopAlreadyExists(object name) => Format(nameof(WorkshopAlreadyExists), name);

        /// <summary>Workshops cannot be deleted because appointments and repairs are linked to them. Deactivate the workshop instead.</summary>
        public static string WorkshopCannotBeDeleted => Get(nameof(WorkshopCannotBeDeleted));

        /// <summary>Your workshop is deactivated. Contact the platform administrator.</summary>
        public static string WorkshopDeactivated => Get(nameof(WorkshopDeactivated));

        /// <summary>Model</summary>
        public static string FieldModel => Get(nameof(FieldModel));

        /// <summary>License plate</summary>
        public static string FieldLicensePlate => Get(nameof(FieldLicensePlate));

        /// <summary>Year of manufacture</summary>
        public static string FieldYear => Get(nameof(FieldYear));

        /// <summary>Select a vehicle brand.</summary>
        public static string SelectVehicleBrand => Get(nameof(SelectVehicleBrand));

        /// <summary>Select a fuel type.</summary>
        public static string SelectFuelType => Get(nameof(SelectFuelType));

        /// <summary>The selected vehicle brand does not exist.</summary>
        public static string SelectedVehicleBrandNotFound => Get(nameof(SelectedVehicleBrandNotFound));

        /// <summary>The selected fuel type does not exist.</summary>
        public static string SelectedFuelTypeNotFound => Get(nameof(SelectedFuelTypeNotFound));

        /// <summary>Enter a valid license plate using letters, digits, spaces and dashes, e.g. A12-B-345.</summary>
        public static string InvalidLicensePlate => Get(nameof(InvalidLicensePlate));

        /// <summary>Year of manufacture must be between {0} and {1}.</summary>
        public static string YearRange(object min, object max) => Format(nameof(YearRange), min, max);

        /// <summary>The image can be at most {0} MB.</summary>
        public static string ImageTooLarge(object maxMegabytes) => Format(nameof(ImageTooLarge), maxMegabytes);

        /// <summary>A vehicle with license plate '{0}' already exists.</summary>
        public static string LicensePlateAlreadyExists(object plate) => Format(nameof(LicensePlateAlreadyExists), plate);

        /// <summary>Vehicle brand '{0}' cannot be deleted because vehicles use it.</summary>
        public static string VehicleBrandInUse(object name) => Format(nameof(VehicleBrandInUse), name);

        /// <summary>Fuel type '{0}' cannot be deleted because vehicles use it.</summary>
        public static string FuelTypeInUse(object name) => Format(nameof(FuelTypeInUse), name);

        /// <summary>Note</summary>
        public static string FieldNote => Get(nameof(FieldNote));

        /// <summary>The note is required for the service "Other".</summary>
        public static string NoteRequiredForOther => Get(nameof(NoteRequiredForOther));

        /// <summary>Client name</summary>
        public static string FieldCustomerName => Get(nameof(FieldCustomerName));

        /// <summary>Client phone</summary>
        public static string FieldCustomerPhone => Get(nameof(FieldCustomerPhone));

        /// <summary>Vehicle</summary>
        public static string FieldVehicleDescription => Get(nameof(FieldVehicleDescription));

        /// <summary>Select a workshop.</summary>
        public static string SelectWorkshop => Get(nameof(SelectWorkshop));

        /// <summary>Select a service.</summary>
        public static string SelectService => Get(nameof(SelectService));

        /// <summary>Select a vehicle.</summary>
        public static string SelectVehicle => Get(nameof(SelectVehicle));

        /// <summary>The selected workshop does not exist or is not active.</summary>
        public static string SelectedWorkshopNotFound => Get(nameof(SelectedWorkshopNotFound));

        /// <summary>The selected vehicle does not exist.</summary>
        public static string SelectedVehicleNotFound => Get(nameof(SelectedVehicleNotFound));

        /// <summary>The workshop does not offer the selected service.</summary>
        public static string ServiceNotOfferedByWorkshop => Get(nameof(ServiceNotOfferedByWorkshop));

        /// <summary>Select the client's vehicle, or enter the name, phone, vehicle and license plate of a client without an account.</summary>
        public static string SelectVehicleOrCustomer => Get(nameof(SelectVehicleOrCustomer));

        /// <summary>The appointment cannot be in the past.</summary>
        public static string AppointmentInPast => Get(nameof(AppointmentInPast));

        /// <summary>Workshops do not work on Sundays.</summary>
        public static string AppointmentNonWorkingDay => Get(nameof(AppointmentNonWorkingDay));

        /// <summary>Select one of the offered times within the working hours of the workshop.</summary>
        public static string AppointmentOutsideSlots => Get(nameof(AppointmentOutsideSlots));

        /// <summary>The selected time is already booked. Choose another time.</summary>
        public static string AppointmentSlotTaken => Get(nameof(AppointmentSlotTaken));

        /// <summary>Only a pending appointment can be approved.</summary>
        public static string AppointmentCannotBeApproved => Get(nameof(AppointmentCannotBeApproved));

        /// <summary>Only a pending or approved appointment can be cancelled.</summary>
        public static string AppointmentCannotBeCancelled => Get(nameof(AppointmentCannotBeCancelled));

        /// <summary>Only a pending or approved appointment can be changed.</summary>
        public static string AppointmentCannotBeChanged => Get(nameof(AppointmentCannotBeChanged));

        /// <summary>An appointment that has already started cannot be cancelled. Contact the workshop.</summary>
        public static string StartedAppointmentCannotBeCancelled => Get(nameof(StartedAppointmentCannotBeCancelled));

        /// <summary>Appointments cannot be deleted; cancel the appointment instead.</summary>
        public static string AppointmentCannotBeDeleted => Get(nameof(AppointmentCannotBeDeleted));

        /// <summary>Enter a valid year and month.</summary>
        public static string InvalidMonth => Get(nameof(InvalidMonth));

        /// <summary>Vehicle '{0}' cannot be deleted because it has appointments.</summary>
        public static string VehicleHasAppointments(object plate) => Format(nameof(VehicleHasAppointments), plate);

        /// <summary>Problem description</summary>
        public static string FieldProblemDescription => Get(nameof(FieldProblemDescription));

        /// <summary>The estimated duration must be between 1 and 60 days.</summary>
        public static string EstimatedDaysRange => Get(nameof(EstimatedDaysRange));

        /// <summary>The shortest estimated duration cannot be longer than the longest one.</summary>
        public static string EstimatedDaysOrder => Get(nameof(EstimatedDaysOrder));

        /// <summary>The labour price must be greater than 0 and at most 100000 KM.</summary>
        public static string LabourPriceRange => Get(nameof(LabourPriceRange));

        /// <summary>Select an appointment.</summary>
        public static string SelectAppointment => Get(nameof(SelectAppointment));

        /// <summary>The selected appointment does not exist.</summary>
        public static string SelectedAppointmentNotFound => Get(nameof(SelectedAppointmentNotFound));

        /// <summary>A repair can only be opened from an approved appointment.</summary>
        public static string RepairNeedsApprovedAppointment => Get(nameof(RepairNeedsApprovedAppointment));

        /// <summary>A repair has already been opened for this appointment.</summary>
        public static string AppointmentAlreadyHasRepair => Get(nameof(AppointmentAlreadyHasRepair));

        /// <summary>A finished repair cannot be changed.</summary>
        public static string RepairCannotBeChanged => Get(nameof(RepairCannotBeChanged));

        /// <summary>Only a repair in progress can wait for parts.</summary>
        public static string RepairCannotWaitForParts => Get(nameof(RepairCannotWaitForParts));

        /// <summary>Only a repair that is waiting for parts can continue.</summary>
        public static string RepairCannotResume => Get(nameof(RepairCannotResume));

        /// <summary>Only a repair in progress can be finished.</summary>
        public static string RepairCannotBeFinished => Get(nameof(RepairCannotBeFinished));

        /// <summary>Repairs cannot be deleted because they are part of the vehicle history.</summary>
        public static string RepairCannotBeDeleted => Get(nameof(RepairCannotBeDeleted));

        /// <summary>Part name</summary>
        public static string FieldPartName => Get(nameof(FieldPartName));

        /// <summary>Part number</summary>
        public static string FieldPartNumber => Get(nameof(FieldPartNumber));

        /// <summary>The price must be greater than 0 and at most 100000 KM, with at most two decimals.</summary>
        public static string PriceRange => Get(nameof(PriceRange));

        /// <summary>The quantity must be between 1 and 1000.</summary>
        public static string QuantityRange => Get(nameof(QuantityRange));

        /// <summary>Select a part.</summary>
        public static string SelectPart => Get(nameof(SelectPart));

        /// <summary>The selected part does not exist.</summary>
        public static string SelectedPartNotFound => Get(nameof(SelectedPartNotFound));

        /// <summary>Part '{0}' already exists.</summary>
        public static string PartAlreadyExists(object name) => Format(nameof(PartAlreadyExists), name);

        /// <summary>Part '{0}' cannot be deleted because it was used on repairs.</summary>
        public static string PartInUse(object name) => Format(nameof(PartInUse), name);

        /// <summary>Select a replacement vehicle.</summary>
        public static string SelectReplacementVehicle => Get(nameof(SelectReplacementVehicle));

        /// <summary>The selected replacement vehicle does not exist in the fleet of this workshop.</summary>
        public static string SelectedReplacementVehicleNotFound => Get(nameof(SelectedReplacementVehicleNotFound));

        /// <summary>The return date cannot be before the pick-up date.</summary>
        public static string ReservationDatesOrder => Get(nameof(ReservationDatesOrder));

        /// <summary>The reservation cannot start in the past.</summary>
        public static string ReservationInPast => Get(nameof(ReservationInPast));

        /// <summary>A replacement vehicle can be reserved for at most 30 days.</summary>
        public static string ReservationTooLong => Get(nameof(ReservationTooLong));

        /// <summary>The replacement vehicle is already reserved in the selected period.</summary>
        public static string ReplacementVehicleNotAvailable => Get(nameof(ReplacementVehicleNotAvailable));

        /// <summary>A replacement vehicle is already reserved for this repair.</summary>
        public static string RepairAlreadyHasReplacementVehicle => Get(nameof(RepairAlreadyHasReplacementVehicle));

        /// <summary>A replacement vehicle can only be reserved for repairs that take longer than 3 days.</summary>
        public static string ReplacementVehicleOnlyForLongRepairs => Get(nameof(ReplacementVehicleOnlyForLongRepairs));

        /// <summary>No replacement vehicle is reserved for this repair.</summary>
        public static string RepairHasNoReplacementVehicle => Get(nameof(RepairHasNoReplacementVehicle));

        /// <summary>A reservation that has already started cannot be cancelled. Contact the workshop.</summary>
        public static string StartedReservationCannotBeCancelled => Get(nameof(StartedReservationCannotBeCancelled));

        /// <summary>The replacement vehicle has already been returned.</summary>
        public static string ReservationAlreadyReturned => Get(nameof(ReservationAlreadyReturned));

        /// <summary>The client already has the vehicle; mark it as returned instead of cancelling the reservation.</summary>
        public static string ReservationStartedUseReturn => Get(nameof(ReservationStartedUseReturn));

        /// <summary>The reservation has not started yet; cancel it instead.</summary>
        public static string ReservationNotStarted => Get(nameof(ReservationNotStarted));

        /// <summary>The new return date must be later than {0}.</summary>
        public static string ExtensionMustBeLater(object date) => Format(nameof(ExtensionMustBeLater), date);

        /// <summary>A replacement vehicle can be lent for at most 60 days in total.</summary>
        public static string ReservationExtensionTooLong => Get(nameof(ReservationExtensionTooLong));

        /// <summary>Another client already has this vehicle in the selected period, so the reservation cannot be extended.</summary>
        public static string ReplacementVehicleWithAnotherClient => Get(nameof(ReplacementVehicleWithAnotherClient));

        /// <summary>The reservation of {0} for repair #{1} ({2}) was cancelled because the vehicle stays longer with another client.</summary>
        public static string ActivityReplacementReservationCancelled(object vehicle, object repairId, object client) => Format(nameof(ActivityReplacementReservationCancelled), vehicle, repairId, client);

        /// <summary>Select a period of at most one year, with the start before the end.</summary>
        public static string InvalidReportPeriod => Get(nameof(InvalidReportPeriod));

        /// <summary>Business report</summary>
        public static string ReportTitle => Get(nameof(ReportTitle));

        /// <summary>Period: {0} – {1}</summary>
        public static string ReportPeriod(object from, object to) => Format(nameof(ReportPeriod), from, to);

        /// <summary>Generated on {0}</summary>
        public static string ReportGeneratedAt(object date) => Format(nameof(ReportGeneratedAt), date);

        /// <summary>Earnings (payments received)</summary>
        public static string ReportEarnings => Get(nameof(ReportEarnings));

        /// <summary>Cash</summary>
        public static string ReportCash => Get(nameof(ReportCash));

        /// <summary>PayPal</summary>
        public static string ReportPayPal => Get(nameof(ReportPayPal));

        /// <summary>Finished repairs</summary>
        public static string ReportFinishedRepairs => Get(nameof(ReportFinishedRepairs));

        /// <summary>Labour</summary>
        public static string ReportLabour => Get(nameof(ReportLabour));

        /// <summary>Parts</summary>
        public static string ReportParts => Get(nameof(ReportParts));

        /// <summary>Total</summary>
        public static string ReportTotal => Get(nameof(ReportTotal));

        /// <summary>Average price of a repair</summary>
        public static string ReportAveragePrice => Get(nameof(ReportAveragePrice));

        /// <summary>Average duration</summary>
        public static string ReportAverageDuration => Get(nameof(ReportAverageDuration));

        /// <summary>{0} days</summary>
        public static string ReportDays(object days) => Format(nameof(ReportDays), days);

        /// <summary>Finished, not paid yet</summary>
        public static string ReportUnpaid => Get(nameof(ReportUnpaid));

        /// <summary>Work by service</summary>
        public static string ReportByService => Get(nameof(ReportByService));

        /// <summary>Service</summary>
        public static string ReportService => Get(nameof(ReportService));

        /// <summary>Repairs</summary>
        public static string ReportCount => Get(nameof(ReportCount));

        /// <summary>Amount</summary>
        public static string ReportRevenue => Get(nameof(ReportRevenue));

        /// <summary>Most used parts</summary>
        public static string ReportTopParts => Get(nameof(ReportTopParts));

        /// <summary>Part</summary>
        public static string ReportPart => Get(nameof(ReportPart));

        /// <summary>Quantity</summary>
        public static string ReportQuantity => Get(nameof(ReportQuantity));

        /// <summary>No data in this period.</summary>
        public static string ReportNoData => Get(nameof(ReportNoData));

        /// <summary>Business report – {0} – {1} – {2}</summary>
        public static string ReportEmailSubject(object workshop, object from, object to) => Format(nameof(ReportEmailSubject), workshop, from, to);

        /// <summary>Text of the email the business report is sent with.</summary>
        public static string ReportEmailBody(object workshop, object from, object to) => Format(nameof(ReportEmailBody), workshop, from, to);

        /// <summary>RabbitMQ is not reachable, so the report could not be handed over for sending.</summary>
        public static string ReportSendFailed => Get(nameof(ReportSendFailed));

        /// <summary>Replacement vehicle '{0}' cannot be deleted because it has reservations.</summary>
        public static string ReplacementVehicleHasReservations(object plate) => Format(nameof(ReplacementVehicleHasReservations), plate);

        /// <summary>Comment</summary>
        public static string FieldComment => Get(nameof(FieldComment));

        /// <summary>The rating must be between 1 and 5 stars.</summary>
        public static string RatingRange => Get(nameof(RatingRange));

        /// <summary>Select a repair.</summary>
        public static string SelectRepair => Get(nameof(SelectRepair));

        /// <summary>The selected repair does not exist.</summary>
        public static string SelectedRepairNotFound => Get(nameof(SelectedRepairNotFound));

        /// <summary>A repair can be reviewed only after it is finished.</summary>
        public static string ReviewOnlyForFinishedRepair => Get(nameof(ReviewOnlyForFinishedRepair));

        /// <summary>You have already reviewed this repair; you can change your review instead.</summary>
        public static string RepairAlreadyReviewed => Get(nameof(RepairAlreadyReviewed));

        /// <summary>Only a finished repair can be paid.</summary>
        public static string RepairNotFinishedForPayment => Get(nameof(RepairNotFinishedForPayment));

        /// <summary>This repair has already been paid.</summary>
        public static string RepairAlreadyPaid => Get(nameof(RepairAlreadyPaid));

        /// <summary>The PayPal order is missing.</summary>
        public static string PayPalOrderRequired => Get(nameof(PayPalOrderRequired));

        /// <summary>PayPal payments are not available at the moment. You can pay in cash at the workshop.</summary>
        public static string PayPalNotConfigured => Get(nameof(PayPalNotConfigured));

        /// <summary>The PayPal payment was not completed. Please try again.</summary>
        public static string PayPalPaymentFailed => Get(nameof(PayPalPaymentFailed));

        /// <summary>cash</summary>
        public static string PaymentMethodCash => Get(nameof(PaymentMethodCash));

        /// <summary>PayPal</summary>
        public static string PaymentMethodPayPal => Get(nameof(PaymentMethodPayPal));

        /// <summary>{0} booked an appointment for {1} on {2}.</summary>
        public static string ActivityAppointmentBooked(object client, object vehicle, object time) => Format(nameof(ActivityAppointmentBooked), client, vehicle, time);

        /// <summary>{0} cancelled the appointment on {1}.</summary>
        public static string ActivityAppointmentCancelled(object client, object time) => Format(nameof(ActivityAppointmentCancelled), client, time);

        /// <summary>Repair #{0} ({1}) is finished.</summary>
        public static string ActivityRepairFinished(object repairId, object vehicle) => Format(nameof(ActivityRepairFinished), repairId, vehicle);

        /// <summary>Payment of {0} KM ({1}) received for repair #{2}.</summary>
        public static string ActivityPaymentReceived(object amount, object method, object repairId) => Format(nameof(ActivityPaymentReceived), amount, method, repairId);

        /// <summary>{0} left a review with {1} stars.</summary>
        public static string ActivityReviewAdded(object client, object rating) => Format(nameof(ActivityReviewAdded), client, rating);
    }
}
