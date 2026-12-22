# ChangeOil - desktop (administration)

Flutter Windows application for the platform administrator (role `Admin`) and workshop employees (role `Workshop`).

## Running

The backend must be running first (see the README in the repository root).

```bash
flutter pub get
flutter run -d windows --dart-define=BASE_URL=http://localhost:5126/
```

The API address is set only through `--dart-define=BASE_URL=...`. If the parameter is omitted, `http://localhost:5126/` is used.

Credentials: `admin` / `test` (platform administrator) and `workshop` / `test` (workshop employee).
