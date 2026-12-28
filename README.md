# CT.Lazarski.EOD — kopia do przygotowania weryfikacji

Kopia robocza dodatku importującego dane EOD, target enova365 2612.0.0, .NET 10 i Soneta.Sdk 1.1.5. Oryginał pozostaje bez zmian.

Kompilacja i testy lokalne:

```sh
dotnet build CT.Lazarski.EOD.sln --configuration Release
dotnet test CT.Lazarski.EOD.Tests/CT.Lazarski.EOD.Tests.csproj --configuration Release
```

Testy jednostkowe UriExtensions używają wyłącznie syntetycznych danych i nie wykonują połączeń z API ani operacji na bazie. Nie są testami integracyjnymi Soneta.Test. Przed zgłoszeniem należy uzupełnić scenariusze importu na izolowanej bazie testowej, z kontrolowaną usługą testową, zweryfikować konfigurację usługi i poufność kodu, w tym wszelkich adresów i danych klientów. Nie publikować kluczy API ani danych produkcyjnych.

Wersje zależności zmieniono w kopii weryfikacyjnej; zgodność z docelowym środowiskiem i testy integracyjne wymagają sprawdzenia. Nie stwierdzono akceptacji przez usługę Soneta.
