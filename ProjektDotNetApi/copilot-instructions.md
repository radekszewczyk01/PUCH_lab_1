# Copilot Instructions for ProjektDotNetApi

## Opis struktury projektu

Projekt składa się z następujących folderów i plików:

- `Controllers/` – zawiera kontrolery API:
  - `HelloController.cs`
  - `WeatherController.cs`
- `Properties/` – ustawienia uruchamiania projektu:
  - `launchSettings.json`
- `bin/` – pliki binarne wygenerowane podczas budowania (np. DLL, EXE, pliki konfiguracyjne).
- `obj/` – pliki tymczasowe i metadane kompilacji.
- `appsettings.json` – główny plik konfiguracyjny aplikacji.
- `appsettings.Development.json` – konfiguracja dla środowiska developerskiego.
- `Program.cs` – punkt wejścia aplikacji.
- `ProjektDotNetApi.csproj` – plik konfiguracyjny projektu głównego.
- `ProjektDotNetApi.http` – przykładowe zapytania HTTP do testowania API.

Testy jednostkowe znajdują się w folderze `ProjektDotNetApi.Tests/`:
- `HelloControllerTests.cs` – testy kontrolera Hello.
- `WeatherControllerTests.cs` – testy kontrolera Weather.
- `UnitTest1.cs` – przykładowy test.
- `ProjektDotNetApi.Tests.csproj` – konfiguracja projektu testowego.

## Komendy budowania i uruchamiania

Budowanie projektu:
```sh
dotnet build ProjektDotNetApi/ProjektDotNetApi.csproj
```

Uruchamianie aplikacji:
```sh
dotnet run --project ProjektDotNetApi/ProjektDotNetApi.csproj
```

Uruchamianie testów jednostkowych:
```sh
dotnet test ProjektDotNetApi.Tests/ProjektDotNetApi.Tests.csproj
```

Uruchamianie testów z raportem pokrycia:
```sh
dotnet test ProjektDotNetApi.Tests/ProjektDotNetApi.Tests.csproj --collect:"XPlat Code Coverage"
```

## Użyte konwencje kodowania

- Klasy, metody i właściwości: PascalCase (np. `HelloController`, `GetWeather`, `Value`).
- Testy jednostkowe: atrybut `[Fact]` z xUnit.
- Testy asynchroniczne: użycie `async`/`await` w metodach testowych.
- Pliki kontrolerów umieszczone w folderze `Controllers`.
- Pliki testowe umieszczone w folderze `ProjektDotNetApi.Tests`.
- Brak dedykowanych folderów dla modeli i usług – można je dodawać w głównym katalogu projektu.
- Konfiguracja aplikacji w plikach `appsettings.json` i `appsettings.Development.json`.
- Projekt korzysta z .NET 9.0 oraz xUnit do testów.

---

Plik wygenerowany automatycznie dla Copilota.
