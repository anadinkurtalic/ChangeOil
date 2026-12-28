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
  String get appTitle => 'ChangeOil - administracija';

  @override
  String get loginSubtitle => 'Prijava za administratore i zaposlenike servisa';

  @override
  String get wrongApplication =>
      'Ova aplikacija je namijenjena administratorima i zaposlenicima servisa. Klijenti koriste mobilnu aplikaciju.';

  @override
  String get platformAdministration => 'Administracija platforme';

  @override
  String get referenceData => 'Šifarnici';

  @override
  String get dashboard => 'Dashboard';

  @override
  String get delete => 'Obriši';

  @override
  String get edit => 'Uredi';

  @override
  String get actions => 'Akcije';

  @override
  String get search => 'Pretraži';

  @override
  String get searchByName => 'Pretraži po nazivu';

  @override
  String get name => 'Naziv';

  @override
  String get noRecordsFound => 'Nema pronađenih zapisa.';

  @override
  String get previousPage => 'Prethodna stranica';

  @override
  String get nextPage => 'Sljedeća stranica';

  @override
  String pageOf(int page, int count) {
    return 'Stranica $page od $count';
  }

  @override
  String rangeOf(int from, int to, int total) {
    return '$from-$to od $total';
  }

  @override
  String get deleteRecordTitle => 'Brisanje zapisa';

  @override
  String validationMaxLength(String field, int max) {
    return 'Polje \'$field\' može imati najviše $max znakova.';
  }

  @override
  String validationLettersOnly(String field, String example) {
    return 'Polje \'$field\' smije sadržavati samo slova, razmake i crtice, npr. $example.';
  }

  @override
  String validationLettersAndDigits(String field, String example) {
    return 'Polje \'$field\' smije sadržavati samo slova, cifre, razmake i crtice, npr. $example.';
  }

  @override
  String get country => 'Država';

  @override
  String get allCountries => 'Sve države';

  @override
  String get selectCountry => 'Odaberite državu.';

  @override
  String get countryListTitle => 'Države';

  @override
  String get countryAdd => 'Dodaj državu';

  @override
  String get countryEdit => 'Uredi državu';

  @override
  String countryAdded(String name) {
    return 'Država \'$name\' je uspješno dodana.';
  }

  @override
  String countryUpdated(String name) {
    return 'Država \'$name\' je uspješno izmijenjena.';
  }

  @override
  String countryDeleted(String name) {
    return 'Država \'$name\' je uspješno obrisana.';
  }

  @override
  String countryDeleteConfirm(String name) {
    return 'Da li ste sigurni da želite obrisati državu \'$name\'?';
  }

  @override
  String get cityListTitle => 'Gradovi';

  @override
  String get cityAdd => 'Dodaj grad';

  @override
  String get cityEdit => 'Uredi grad';

  @override
  String get cityNameLabel => 'Naziv grada';

  @override
  String get cityExample => 'Široki Brijeg';

  @override
  String cityAdded(String name) {
    return 'Grad \'$name\' je uspješno dodan.';
  }

  @override
  String cityUpdated(String name) {
    return 'Grad \'$name\' je uspješno izmijenjen.';
  }

  @override
  String cityDeleted(String name) {
    return 'Grad \'$name\' je uspješno obrisan.';
  }

  @override
  String cityDeleteConfirm(String name) {
    return 'Da li ste sigurni da želite obrisati grad \'$name\'?';
  }

  @override
  String get vehicleBrandListTitle => 'Marke vozila';

  @override
  String get vehicleBrandAdd => 'Dodaj marku vozila';

  @override
  String get vehicleBrandEdit => 'Uredi marku vozila';

  @override
  String get vehicleBrandNameLabel => 'Naziv marke';

  @override
  String get vehicleBrandExample => 'Mercedes-Benz';

  @override
  String vehicleBrandAdded(String name) {
    return 'Marka vozila \'$name\' je uspješno dodana.';
  }

  @override
  String vehicleBrandUpdated(String name) {
    return 'Marka vozila \'$name\' je uspješno izmijenjena.';
  }

  @override
  String vehicleBrandDeleted(String name) {
    return 'Marka vozila \'$name\' je uspješno obrisana.';
  }

  @override
  String vehicleBrandDeleteConfirm(String name) {
    return 'Da li ste sigurni da želite obrisati marku vozila \'$name\'?';
  }

  @override
  String get fuelTypeListTitle => 'Vrste goriva';

  @override
  String get fuelTypeAdd => 'Dodaj vrstu goriva';

  @override
  String get fuelTypeEdit => 'Uredi vrstu goriva';

  @override
  String fuelTypeAdded(String name) {
    return 'Vrsta goriva \'$name\' je uspješno dodana.';
  }

  @override
  String fuelTypeUpdated(String name) {
    return 'Vrsta goriva \'$name\' je uspješno izmijenjena.';
  }

  @override
  String fuelTypeDeleted(String name) {
    return 'Vrsta goriva \'$name\' je uspješno obrisana.';
  }

  @override
  String fuelTypeDeleteConfirm(String name) {
    return 'Da li ste sigurni da želite obrisati vrstu goriva \'$name\'?';
  }

  @override
  String get serviceCategoryListTitle => 'Kategorije usluga';

  @override
  String get serviceCategoryAdd => 'Dodaj kategoriju usluge';

  @override
  String get serviceCategoryEdit => 'Uredi kategoriju usluge';

  @override
  String serviceCategoryAdded(String name) {
    return 'Kategorija usluge \'$name\' je uspješno dodana.';
  }

  @override
  String serviceCategoryUpdated(String name) {
    return 'Kategorija usluge \'$name\' je uspješno izmijenjena.';
  }

  @override
  String serviceCategoryDeleted(String name) {
    return 'Kategorija usluge \'$name\' je uspješno obrisana.';
  }

  @override
  String serviceCategoryDeleteConfirm(String name) {
    return 'Da li ste sigurni da želite obrisati kategoriju usluge \'$name\'?';
  }

  @override
  String get tagListTitle => 'Oznake';

  @override
  String get tagAdd => 'Dodaj oznaku';

  @override
  String get tagEdit => 'Uredi oznaku';

  @override
  String tagAdded(String name) {
    return 'Oznaka \'$name\' je uspješno dodana.';
  }

  @override
  String tagUpdated(String name) {
    return 'Oznaka \'$name\' je uspješno izmijenjena.';
  }

  @override
  String tagDeleted(String name) {
    return 'Oznaka \'$name\' je uspješno obrisana.';
  }

  @override
  String tagDeleteConfirm(String name) {
    return 'Da li ste sigurni da želite obrisati oznaku \'$name\'?';
  }

  @override
  String get nameEn => 'Naziv (engleski)';

  @override
  String get nameBs => 'Naziv (bosanski)';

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
  String get workshopListTitle => 'Servisi';

  @override
  String get workshopAdd => 'Dodaj servis';

  @override
  String get workshopEdit => 'Uredi servis';

  @override
  String workshopAdded(String name, String username) {
    return 'Servis \'$name\' je uspješno dodan. Zaposlenik se sada može prijaviti kao \'$username\'.';
  }

  @override
  String workshopUpdated(String name) {
    return 'Servis \'$name\' je uspješno izmijenjen.';
  }

  @override
  String get city => 'Grad';

  @override
  String get allCities => 'Svi gradovi';

  @override
  String get selectCity => 'Odaberite grad.';

  @override
  String get status => 'Status';

  @override
  String get allStatuses => 'Svi';

  @override
  String get active => 'Aktivan';

  @override
  String get inactive => 'Neaktivan';

  @override
  String get address => 'Adresa';

  @override
  String get description => 'Opis';

  @override
  String get phone => 'Telefon';

  @override
  String get email => 'Email';

  @override
  String get tags => 'Oznake';

  @override
  String get latitude => 'Geografska širina';

  @override
  String get longitude => 'Geografska dužina';

  @override
  String get opensAt => 'Otvara se u';

  @override
  String get closesAt => 'Zatvara se u';

  @override
  String get workshopDetailsSection => 'Podaci o servisu';

  @override
  String get locationSection => 'Lokacija';

  @override
  String get contactSection => 'Kontakt i radno vrijeme';

  @override
  String get employeeAccountSection => 'Nalog zaposlenika';

  @override
  String get employeeAccountHint =>
      'Zaposlenik se ovim nalogom prijavljuje u ovu aplikaciju i upravlja servisom.';

  @override
  String get workshopActive => 'Servis je aktivan';

  @override
  String get workshopActiveHint =>
      'Neaktivni servisi se ne prikazuju u mobilnoj aplikaciji, a njihovi zaposlenici se ne mogu prijaviti.';

  @override
  String get firstName => 'Ime';

  @override
  String get lastName => 'Prezime';

  @override
  String get validationEmail =>
      'Unesite ispravnu email adresu, npr. ime@domena.ba.';

  @override
  String get validationPhone =>
      'Unesite ispravan broj telefona, npr. +387 36 123 456 ili 036/123-456.';

  @override
  String get latitudeRange =>
      'Geografska širina mora biti između -90 i 90, npr. 43.3438.';

  @override
  String get longitudeRange =>
      'Geografska dužina mora biti između -180 i 180, npr. 17.8078.';

  @override
  String get selectTime => 'Odaberite vrijeme.';

  @override
  String get openingBeforeClosing =>
      'Vrijeme otvaranja mora biti prije vremena zatvaranja.';

  @override
  String get selectAtLeastOneTag => 'Odaberite barem jednu oznaku.';

  @override
  String get services => 'Usluge';

  @override
  String get allServices => 'Sve usluge';

  @override
  String get selectAtLeastOneService => 'Odaberite barem jednu uslugu.';

  @override
  String get servicesHint =>
      'Klijenti biraju jednu od ovih usluga pri zakazivanju termina. Cijena se određuje na popravci kada je posao završen.';
}
