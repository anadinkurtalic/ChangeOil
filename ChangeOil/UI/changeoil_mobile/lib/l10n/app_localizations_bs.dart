// ignore: unused_import
import 'package:intl/intl.dart' as intl;
import 'app_localizations.dart';

// ignore_for_file: type=lint

/// The translations for Bosnian (`bs`).
class AppLocalizationsBs extends AppLocalizations {
  AppLocalizationsBs([String locale = 'bs']) : super(locale);

  @override
  String get signIn => 'Prijavi se';

  @override
  String get signOut => 'Odjavi se';

  @override
  String get signOutTitle => 'Odjava';

  @override
  String get signOutConfirm => 'Da li ste sigurni da se želite odjaviti?';

  @override
  String get cancel => 'Otkaži';

  @override
  String get save => 'Spremi';

  @override
  String get username => 'Korisničko ime';

  @override
  String get password => 'Lozinka';

  @override
  String get enterUsername => 'Unesite korisničko ime.';

  @override
  String get enterPassword => 'Unesite lozinku.';

  @override
  String welcome(String name) {
    return 'Dobro došli, $name';
  }

  @override
  String get language => 'Jezik';

  @override
  String get serverNotReachable =>
      'Server nije dostupan. Provjerite da je API pokrenut i da je adresa ispravna.';

  @override
  String get signInFailed => 'Prijava nije uspjela. Pokušajte ponovo.';

  @override
  String get sessionExpired => 'Vaša sesija je istekla. Prijavite se ponovo.';

  @override
  String get noAccess => 'Nemate pristup ovom dijelu aplikacije.';

  @override
  String get serverError => 'Greška na serveru. Pokušajte ponovo kasnije.';

  @override
  String get requestFailed => 'Zahtjev nije moguće izvršiti. Pokušajte ponovo.';

  @override
  String validationRequired(String field) {
    return 'Polje \'$field\' je obavezno.';
  }

  @override
  String validationMinLength(String field, int min) {
    return 'Polje \'$field\' mora imati najmanje $min znaka.';
  }

  @override
  String get appTitle => 'ChangeOil';

  @override
  String get loginSubtitle => 'Zakažite termin i pratite popravku vašeg vozila';

  @override
  String get homeBanner => 'Zakažite termin i pratite popravku vašeg vozila.';

  @override
  String get wrongApplication =>
      'Ova aplikacija je namijenjena klijentima servisa. Zaposlenici koriste desktop aplikaciju.';

  @override
  String get home => 'Početna';

  @override
  String get profile => 'Profil';

  @override
  String get editProfile => 'Uredi profil';

  @override
  String get changePassword => 'Promijeni lozinku';

  @override
  String get currentPassword => 'Trenutna lozinka';

  @override
  String get newPassword => 'Nova lozinka';

  @override
  String get confirmNewPassword => 'Potvrda nove lozinke';

  @override
  String get passwordMismatch => 'Potvrda se ne podudara s novom lozinkom.';

  @override
  String get passwordChanged => 'Lozinka je uspješno promijenjena.';

  @override
  String get profileSaved => 'Profil je uspješno spremljen.';

  @override
  String get tapPictureToChange => 'Dodirnite sliku da je promijenite';

  @override
  String get firstName => 'Ime';

  @override
  String get lastName => 'Prezime';

  @override
  String get email => 'Email';

  @override
  String get phone => 'Telefon';

  @override
  String get validationEmail =>
      'Unesite ispravnu email adresu, npr. ime@domena.ba.';

  @override
  String get validationPhone =>
      'Unesite ispravan broj telefona, npr. +387 61 123 456 ili 061/123-456.';

  @override
  String get vehicles => 'Vozila';

  @override
  String get myVehicles => 'Moja vozila';

  @override
  String get addVehicle => 'Dodaj vozilo';

  @override
  String get editVehicle => 'Uredi vozilo';

  @override
  String get noVehicles =>
      'Još nemate vozila. Dodajte prvo vozilo da biste mogli zakazati termin.';

  @override
  String get vehicleBrand => 'Marka';

  @override
  String get selectVehicleBrand => 'Odaberite marku.';

  @override
  String get vehicleModel => 'Model';

  @override
  String get vehicleModelHint => 'npr. Golf 7';

  @override
  String get licensePlate => 'Registarske tablice';

  @override
  String get validationLicensePlate =>
      'Unesite ispravne tablice (slova, brojevi, razmaci i crtice, npr. A12-B-345).';

  @override
  String get fuelType => 'Gorivo';

  @override
  String get selectFuelType => 'Odaberite gorivo.';

  @override
  String get year => 'Godište';

  @override
  String validationYear(int min, int max) {
    return 'Unesite godinu od $min do $max.';
  }

  @override
  String validationMaxLength(String field, int max) {
    return '$field može imati najviše $max znakova.';
  }

  @override
  String get addPhoto => 'Dodaj sliku';

  @override
  String get changePhoto => 'Promijeni sliku';

  @override
  String get removePhoto => 'Ukloni sliku';

  @override
  String imageTooLarge(int megabytes) {
    return 'Slika može imati najviše $megabytes MB.';
  }

  @override
  String get vehicleSaved => 'Vozilo je spremljeno.';

  @override
  String get deleteVehicle => 'Obriši vozilo';

  @override
  String deleteVehicleConfirm(String name, String plate) {
    return 'Obrisati $name ($plate)?';
  }

  @override
  String get delete => 'Obriši';

  @override
  String get vehicleDeleted => 'Vozilo je obrisano.';

  @override
  String get workshops => 'Servisi';

  @override
  String get nearbyWorkshops => 'Servisi u blizini';

  @override
  String get searchWorkshops => 'Pretraži servise...';

  @override
  String get myLocation => 'Moja lokacija';

  @override
  String get locationUnavailable =>
      'Vaša lokacija nije dostupna, pa se udaljenost ne prikazuje.';

  @override
  String get tryAgain => 'Pokušaj ponovo';

  @override
  String get noWorkshopsFound => 'Nema pronađenih servisa.';

  @override
  String get noReviewsYet => 'Još nema recenzija';

  @override
  String get pinBelow => 'ispod 3,5';

  @override
  String get pinNoReviews => 'bez recenzija';

  @override
  String workingHoursValue(String hours) {
    return 'Radno vrijeme $hours';
  }

  @override
  String get services => 'Usluge';

  @override
  String get tags => 'Oznake';

  @override
  String get bookAppointment => 'Zakaži termin';

  @override
  String get vehicle => 'Vozilo';

  @override
  String get selectVehicle => 'Odaberite vozilo';

  @override
  String get noVehiclesForBooking => 'Prvo dodajte vozilo';

  @override
  String get service => 'Usluga';

  @override
  String get selectService => 'Šta treba uraditi?';

  @override
  String get calendarLegend =>
      'Zeleni dani su slobodni, crveni su zauzeti ili neradni.';

  @override
  String get note => 'Napomena';

  @override
  String get noteHint => 'npr. auto teško pali na hladno';

  @override
  String get continueLabel => 'Nastavi';

  @override
  String get confirmBooking => 'Potvrdi termin';

  @override
  String get workshop => 'Servis';

  @override
  String get dateAndTime => 'Datum i vrijeme';

  @override
  String get bookingPendingInfo =>
      'Servis potvrđuje termin; do tada je na čekanju.';

  @override
  String get appointmentBooked => 'Termin je zakazan i čeka potvrdu servisa.';

  @override
  String get chooseAnotherTime => 'Odaberi drugo vrijeme';
}
