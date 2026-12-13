# ChangeOil - mobile (client)

Flutter Android application for service clients (role `Klijent`).

## Running

The backend must be running first (see the README in the repository root).

```bash
flutter pub get
flutter run --dart-define=BASE_URL=http://10.0.2.2:5126/
```

`10.0.2.2` is the address of the host computer as seen from the Android emulator. The API address is set only through
`--dart-define=BASE_URL=...`; if the parameter is omitted, `http://10.0.2.2:5126/` is used.

Credentials: username `mobile`, password `test`.
