# CT.Lazarski.EOD — kopia do przygotowania weryfikacji

Kopia robocza dodatku importującego dane EOD, target enova365 2612.0.0, .NET 10 i Soneta.Sdk 1.1.5. Oryginał pozostaje bez zmian.

Kompilacja lokalna:

```sh
dotnet build CT.Lazarski.EOD.sln --configuration Release
```

Projekt testowy został usunięty. Repozytorium nie zawiera obecnie testów automatycznych. Zgodność z wymaganiami usługi wymaga osobnego potwierdzenia. Przed publikacją należy zweryfikować poufność kodu i nie publikować kluczy API ani danych produkcyjnych.

Wersje zależności zmieniono w kopii weryfikacyjnej; zgodność z docelowym środowiskiem i testy integracyjne wymagają sprawdzenia. Nie stwierdzono akceptacji przez usługę Soneta.
