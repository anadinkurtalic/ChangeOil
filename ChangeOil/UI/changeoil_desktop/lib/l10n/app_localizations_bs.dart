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

  @override
  String get appointmentListTitle => 'Termini';

  @override
  String get appointmentAdd => 'Novi termin';

  @override
  String get appointmentEdit => 'Izmjena termina';

  @override
  String appointmentAdded(String client, String time) {
    return 'Termin za klijenta $client ($time) je dodan.';
  }

  @override
  String appointmentUpdated(String client, String time) {
    return 'Termin za klijenta $client je pomjeren na $time.';
  }

  @override
  String appointmentApproved(String client) {
    return 'Termin za klijenta $client je odobren.';
  }

  @override
  String appointmentCancelled(String client) {
    return 'Termin za klijenta $client je otkazan.';
  }

  @override
  String get approve => 'Odobri';

  @override
  String get cancelAppointment => 'Otkaži termin';

  @override
  String cancelAppointmentConfirm(String client, String time) {
    return 'Otkazati termin klijenta $client ($time)? Klijent će vidjeti da je termin otkazan.';
  }

  @override
  String get back => 'Nazad';

  @override
  String get statusPending => 'Na čekanju';

  @override
  String get statusApproved => 'Odobren';

  @override
  String get statusCompleted => 'Završen';

  @override
  String get statusCancelled => 'Otkazan';

  @override
  String get dateAndTime => 'Datum i vrijeme';

  @override
  String get client => 'Klijent';

  @override
  String get vehicle => 'Vozilo';

  @override
  String get service => 'Usluga';

  @override
  String get searchAppointments => 'Klijent, vozilo ili tablice';

  @override
  String get allDates => 'Svi datumi';

  @override
  String dateFrom(String date) {
    return 'Od $date';
  }

  @override
  String get clearPeriod => 'Prikaži sve datume';

  @override
  String get registeredClient => 'Klijent s nalogom';

  @override
  String get walkInClient => 'Klijent bez naloga';

  @override
  String get vehicleSearchHint => 'Upišite tablice, vozilo ili vlasnika';

  @override
  String get selectVehicle => 'Odaberite vozilo klijenta.';

  @override
  String get selectService => 'Odaberite uslugu.';

  @override
  String get customerName => 'Ime i prezime klijenta';

  @override
  String get vehicleDescription => 'Vozilo (marka i model)';

  @override
  String get vehicleDescriptionHint => 'npr. Opel Astra';

  @override
  String get note => 'Napomena';

  @override
  String get date => 'Datum';

  @override
  String get selectDate => 'Odaberite datum.';

  @override
  String get noFreeSlots => 'Ovaj dan nema slobodnih termina.';

  @override
  String get slotsHint => 'Zeleni termini su slobodni, crveni su zauzeti.';

  @override
  String get licensePlate => 'Registarske tablice';

  @override
  String get licensePlateHint => 'npr. A11-B-111';

  @override
  String get validationLicensePlate =>
      'Unesite ispravne registarske tablice (slova, brojevi, razmaci i crtice), npr. A12-B-345.';

  @override
  String get repairListTitle => 'Popravke';

  @override
  String get tabInProgress => 'U toku';

  @override
  String get tabWaitingForParts => 'Čekanje dijelova';

  @override
  String get tabFinished => 'Završeno';

  @override
  String get repairOpen => 'Otvori popravku';

  @override
  String get repairEdit => 'Uredi popravku';

  @override
  String repairOpened(String id, String vehicle) {
    return 'Popravka #$id za $vehicle je otvorena.';
  }

  @override
  String repairUpdated(String id) {
    return 'Popravka #$id je izmijenjena.';
  }

  @override
  String get repairNumber => 'Br.';

  @override
  String get problemDescription => 'Opis kvara';

  @override
  String get estimate => 'Procjena';

  @override
  String estimateRange(String min, String max) {
    return '$min–$max dana';
  }

  @override
  String get started => 'Početak';

  @override
  String get finishedOn => 'Završeno';

  @override
  String get totalPrice => 'Ukupno';

  @override
  String get payment => 'Plaćanje';

  @override
  String get paidCash => 'Plaćeno gotovinom';

  @override
  String get paidPayPal => 'Plaćeno PayPalom';

  @override
  String get notPaid => 'Nije plaćeno';

  @override
  String get markWaitingForParts => 'Čeka dijelove';

  @override
  String get resumeRepair => 'Dijelovi stigli, nastavi';

  @override
  String get finishRepair => 'Završi popravku';

  @override
  String repairFinishTitle(String id) {
    return 'Završi popravku #$id';
  }

  @override
  String get repairFinishHint =>
      'Klijent plaća rad i utrošene dijelove. Završena popravka se više ne može mijenjati.';

  @override
  String get labourPrice => 'Cijena rada (KM)';

  @override
  String get partsPrice => 'Dijelovi';

  @override
  String repairFinished(String id, String total) {
    return 'Popravka #$id je završena. Ukupno: $total.';
  }

  @override
  String repairWaitingForParts(String id) {
    return 'Popravka #$id čeka dijelove.';
  }

  @override
  String repairResumed(String id) {
    return 'Popravka #$id se nastavlja.';
  }

  @override
  String get recordCashPayment => 'Evidentiraj gotovinsku uplatu';

  @override
  String recordCashPaymentConfirm(String amount, String id) {
    return 'Evidentirati gotovinsku uplatu od $amount za popravku #$id?';
  }

  @override
  String cashPaymentRecorded(String id) {
    return 'Gotovinska uplata za popravku #$id je evidentirana.';
  }

  @override
  String get appointment => 'Termin';

  @override
  String get selectAppointment => 'Odaberite termin.';

  @override
  String get noApprovedAppointments =>
      'Nema odobrenih termina iz kojih se može otvoriti popravka.';

  @override
  String get estimatedDaysMin => 'Najkraće (dana)';

  @override
  String get estimatedDaysMax => 'Najduže (dana)';

  @override
  String get validationEstimatedDays => 'Unesite broj dana od 1 do 60.';

  @override
  String get validationEstimatedDaysOrder =>
      'Ne može biti kraće od najkraće procjene.';

  @override
  String get validationLabourPrice =>
      'Unesite cijenu veću od 0 i najviše 100000 KM, npr. 120 ili 120,50.';

  @override
  String get searchRepairs => 'Br., klijent, vozilo ili tablice';

  @override
  String get receiveVehicle => 'Vozilo stiglo – otvori popravku';

  @override
  String get partListTitle => 'Dijelovi';

  @override
  String get partAdd => 'Dodaj dio';

  @override
  String get partEdit => 'Uredi dio';

  @override
  String partAdded(String name) {
    return 'Dio \'$name\' je dodan.';
  }

  @override
  String partUpdated(String name) {
    return 'Dio \'$name\' je izmijenjen.';
  }

  @override
  String partDeleted(String name) {
    return 'Dio \'$name\' je obrisan.';
  }

  @override
  String partDeleteConfirm(String name) {
    return 'Da li ste sigurni da želite obrisati dio \'$name\'?';
  }

  @override
  String get partNumber => 'Kataloški broj';

  @override
  String get partNumberHint => 'Nije obavezno, npr. 1K0615301AA';

  @override
  String get partNameExample => 'npr. Filter ulja';

  @override
  String get price => 'Cijena (KM)';

  @override
  String get searchParts => 'Naziv ili kataloški broj';

  @override
  String get validationPrice =>
      'Unesite cijenu veću od 0 i najviše 100000 KM, npr. 85 ili 85,50.';

  @override
  String get repairDetails => 'Detalji';

  @override
  String repairDetailsTitle(String id) {
    return 'Popravka #$id';
  }

  @override
  String get usedParts => 'Utrošeni dijelovi';

  @override
  String get noUsedParts => 'Još nisu upisani dijelovi.';

  @override
  String get part => 'Dio';

  @override
  String get quantity => 'Količina';

  @override
  String get unitPrice => 'Cijena po komadu';

  @override
  String get addPart => 'Dodaj dio';

  @override
  String get removePart => 'Ukloni dio';

  @override
  String get selectPart => 'Odaberite dio.';

  @override
  String get validationQuantity => 'Unesite količinu od 1 do 1000.';

  @override
  String partAddedToRepair(String part, String id) {
    return '$part: dodano na popravku #$id.';
  }

  @override
  String partRemovedFromRepair(String part, String id) {
    return '$part: uklonjeno s popravke #$id.';
  }

  @override
  String get labour => 'Rad';

  @override
  String get replacementVehicle => 'Zamjensko vozilo';

  @override
  String get noReplacementVehicle => 'Zamjensko vozilo nije dodijeljeno.';

  @override
  String get assignReplacementVehicle => 'Dodijeli zamjensko vozilo';

  @override
  String get cancelReservation => 'Otkaži rezervaciju';

  @override
  String cancelReservationConfirm(String vehicle) {
    return 'Otkazati rezervaciju vozila $vehicle? Vozilo ponovo postaje slobodno.';
  }

  @override
  String replacementVehicleAssigned(String vehicle, String date) {
    return '$vehicle je rezervisano do $date.';
  }

  @override
  String reservationCancelled(String vehicle) {
    return 'Rezervacija vozila $vehicle je otkazana.';
  }

  @override
  String get freeNow => 'slobodno';

  @override
  String freeFrom(String date) {
    return 'slobodno od $date';
  }

  @override
  String get selectReplacementVehicle => 'Odaberite zamjensko vozilo.';

  @override
  String get period => 'Period';

  @override
  String get noReplacementVehicles => 'Servis nema zamjenskih vozila.';

  @override
  String get close => 'Zatvori';

  @override
  String get replacementVehicleListTitle => 'Zamjenska vozila';

  @override
  String get replacementVehicleAdd => 'Dodaj vozilo';

  @override
  String get replacementVehicleEdit => 'Uredi vozilo';

  @override
  String replacementVehicleAdded(String vehicle) {
    return '$vehicle je dodano u vozni park.';
  }

  @override
  String replacementVehicleUpdated(String vehicle) {
    return '$vehicle je izmijenjeno.';
  }

  @override
  String replacementVehicleDeleted(String vehicle) {
    return '$vehicle je uklonjeno iz voznog parka.';
  }

  @override
  String replacementVehicleDeleteConfirm(String vehicle) {
    return 'Ukloniti $vehicle iz voznog parka?';
  }

  @override
  String get allVehicles => 'Sva';

  @override
  String get availableVehicles => 'Dostupna';

  @override
  String get busyVehicles => 'Zauzeta';

  @override
  String get available => 'Slobodno';

  @override
  String busyUntil(String date) {
    return 'Zauzeto do $date';
  }

  @override
  String get photo => 'Slika';

  @override
  String get choosePhoto => 'Odaberi sliku';

  @override
  String get removePhoto => 'Ukloni sliku';

  @override
  String get photoTooLarge => 'Slika može imati najviše 2 MB.';

  @override
  String get vehicleBrand => 'Marka';

  @override
  String get selectVehicleBrand => 'Odaberite marku.';

  @override
  String get model => 'Model';

  @override
  String get modelExample => 'npr. Fabia';

  @override
  String get fuelType => 'Gorivo';

  @override
  String get selectFuelType => 'Odaberite vrstu goriva.';

  @override
  String get year => 'Godina proizvodnje';

  @override
  String validationYear(String max) {
    return 'Unesite godinu od 1950 do $max.';
  }

  @override
  String get searchReplacementVehicles => 'Marka, model ili tablice';

  @override
  String get clientListTitle => 'Klijenti';

  @override
  String get searchClients => 'Ime, email, telefon ili tablice';

  @override
  String get contact => 'Kontakt';

  @override
  String get vehicles => 'Vozila';

  @override
  String get repairs => 'Popravke';

  @override
  String get firstVisit => 'Klijent od';

  @override
  String get lastVisit => 'Zadnja posjeta';

  @override
  String get totalPaid => 'Plaćeno';

  @override
  String get repairHistory => 'Historija popravki';

  @override
  String clientHistoryTitle(String name) {
    return '$name – historija popravki';
  }

  @override
  String get noRepairsForVehicle => 'Još nema popravki u ovom servisu.';

  @override
  String get noVehicles => 'Klijent nema vozila.';

  @override
  String partsUsed(String parts) {
    return 'Dijelovi: $parts';
  }

  @override
  String get reviewListTitle => 'Recenzije';

  @override
  String get averageRating => 'Prosječna ocjena';

  @override
  String get rating => 'Ocjena';

  @override
  String get allRatings => 'Sve ocjene';

  @override
  String get comment => 'Komentar';

  @override
  String get searchReviews => 'Klijent ili komentar';

  @override
  String get repair => 'Popravka';

  @override
  String reviewCount(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count recenzija',
      few: '$count recenzije',
      one: '$count recenzija',
      zero: 'Još nema recenzija',
    );
    return '$_temp0';
  }

  @override
  String get earningsThisMonth => 'Zarada ovog mjeseca';

  @override
  String get appointmentsThisMonth => 'Termini ovog mjeseca';

  @override
  String get vehiclesInWorkshop => 'Vozila na popravci';

  @override
  String get newClientsThisMonth => 'Novi klijenti ovog mjeseca';

  @override
  String changeVsLastMonth(String change) {
    return '$change u odnosu na iste dane prošlog mjeseca';
  }

  @override
  String get noComparison => 'Nema poređenja s prošlim mjesecom';

  @override
  String get inWorkshopNow => 'U toku ili čekaju dijelove';

  @override
  String get weeklyChartTitle => 'Termini po danima';

  @override
  String get thisWeek => 'Ova sedmica';

  @override
  String get lastWeek => 'Prošla sedmica';

  @override
  String get recentActivities => 'Zadnje aktivnosti';

  @override
  String get noActivities => 'Još nema aktivnosti.';

  @override
  String get refresh => 'Osvježi';

  @override
  String get mondayShort => 'Pon';

  @override
  String get tuesdayShort => 'Uto';

  @override
  String get wednesdayShort => 'Sri';

  @override
  String get thursdayShort => 'Čet';

  @override
  String get fridayShort => 'Pet';

  @override
  String get saturdayShort => 'Sub';

  @override
  String get extendReservation => 'Produži';

  @override
  String get extendReservationHelp => 'Novi datum vraćanja';

  @override
  String get extendConflictTitle => 'Druge rezervacije će biti otkazane';

  @override
  String get extendConflictMessage =>
      'Vozilo je u ovom periodu obećano drugim klijentima. Ako produžite, ove rezervacije se otkazuju:';

  @override
  String get extendAndCancel => 'Produži i otkaži';

  @override
  String reservationExtended(String vehicle, String date) {
    return '$vehicle je sada rezervisano do $date.';
  }

  @override
  String get cancelledReservationsTitle => 'Otkazane rezervacije';

  @override
  String get cancelledReservationsMessage =>
      'Dodijelite ovim klijentima drugo zamjensko vozilo u detaljima njihove popravke:';

  @override
  String get markReturned => 'Vozilo vraćeno';

  @override
  String markReturnedConfirm(String vehicle) {
    return 'Potvrditi da je klijent danas vratio $vehicle? Vozilo je ponovo slobodno od danas.';
  }

  @override
  String vehicleReturned(String vehicle) {
    return '$vehicle je vraćeno i ponovo je slobodno.';
  }

  @override
  String returnedOn(String date) {
    return 'vraćeno $date';
  }

  @override
  String estimateDays(int days) {
    String _temp0 = intl.Intl.pluralLogic(
      days,
      locale: localeName,
      other: '$days dana',
      few: '$days dana',
      one: '$days dan',
    );
    return '$_temp0';
  }

  @override
  String get businessReports => 'Poslovni izvještaji';

  @override
  String get backToRepairs => 'Nazad na popravke';

  @override
  String get downloadPdf => 'Spremi kao PDF';

  @override
  String pdfSaved(String path) {
    return 'Izvještaj je spremljen: $path.';
  }

  @override
  String get earnings => 'Zarada';

  @override
  String earningsSplit(String cash, String paypal) {
    return 'Gotovina $cash · PayPal $paypal';
  }

  @override
  String get finishedRepairs => 'Završene popravke';

  @override
  String averageDuration(String days) {
    return 'Prosječno trajanje: $days';
  }

  @override
  String get averagePrice => 'Prosječna cijena popravke';

  @override
  String get unpaidRepairs => 'Završeno, još nije plaćeno';

  @override
  String get workByService => 'Posao po uslugama';

  @override
  String get mostUsedParts => 'Najviše trošeni dijelovi';

  @override
  String get amount => 'Iznos';

  @override
  String get noDataInPeriod => 'Nema podataka u ovom periodu.';

  @override
  String get thisMonth => 'Ovaj mjesec';

  @override
  String get lastMonth => 'Prošli mjesec';

  @override
  String daysAmount(String days) {
    return '$days dana';
  }

  @override
  String repairCount(int count) {
    String _temp0 = intl.Intl.pluralLogic(
      count,
      locale: localeName,
      other: '$count popravki',
      few: '$count popravke',
      one: '$count popravka',
      zero: 'Nema popravki',
    );
    return '$_temp0';
  }

  @override
  String get sendToAccountant => 'Pošalji knjigovođi';

  @override
  String get send => 'Pošalji';

  @override
  String get accountantEmail => 'Email knjigovođe';

  @override
  String get sendReportHint =>
      'PDF izvještaj se šalje emailom u pozadini, možete nastaviti s radom.';

  @override
  String reportSent(String email) {
    return 'Izvještaj se šalje na $email.';
  }

  @override
  String get previousMonth => 'Prethodni mjesec';

  @override
  String get nextMonth => 'Sljedeći mjesec';
}
