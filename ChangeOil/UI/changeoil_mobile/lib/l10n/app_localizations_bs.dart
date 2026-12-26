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
}
