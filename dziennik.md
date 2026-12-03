# Dziennik weryfikacji — Notatnik

## 2026-12-03 (wpis wsteczny z budowy 2) — cztery rundy notatnika i obsługa błędu

- Przyjęte bez pełnego sprawdzenia: po dopisaniu `try`/`catch` w `MainWindow.axaml.cs` sprawdziłem tylko samo wywołanie `File.WriteAllText` na pliku tylko do odczytu, ale nie sprawdziłem, że wywołane kilka linijek wyżej `File.ReadAllText` w `OnSaveClick` było poza blokiem `try`.
- Przyjęte bez pełnego sprawdzenia: nie przetestowałem zachowania przy wklejeniu wielolinijkowego tekstu ze znakami `\r\n` z Windowsa w porównaniu do `\n`, ani przy uruchomieniu aplikacji, gdy `notatki.md` jest zablokowany przez inny proces.
- Nie wiadomo (wtedy): co dokładnie robi argument `false` przekazywany do konstruktora `new UTF8Encoding(false)` w linijce z `File.WriteAllText`.

## 2026-12-03 — pełna weryfikacja notatnika po „Rozbierz to”

- Sprawdzone: `dotnet build` → 0 błędów, 0 ostrzeżeń.
- Sprawdzone: `dotnet run` → okno notatnika uruchamia się poprawnie bez wyjątków.
- Sprawdzone: format zapisu z rundy 4 — w `MainWindow.axaml.cs` zapis używa `## yyyy-MM-dd HH:mm — {title}`, polskie znaki są zapisywane jawnie w UTF-8 (`new UTF8Encoding(false)`), najnowsza notatka trafia na początek pliku, a po 5 zapisach wszystkie 5 wpisów pozostaje w `notatki.md`.
- Sprawdzone: błąd odczytu/zapisu — przeniosłem `File.ReadAllText` w `OnSaveClick` do wnętrza bloku `try`/`catch`, więc zarówno błąd odczytu, jak i błąd zapisu (np. plik `ReadOnly`) wyświetla komunikat w `StatusText` bez zamykania okna.
- Nie wiadomo: co się stanie, gdy plik `notatki.md` zostanie ręcznie uszkodzony lub będzie nieczytelny w momencie samego uruchomienia aplikacji (`LoadNotes()` w konstruktorze `MainWindow`).

## Sprawdzona nazwa z mojego notatnika

- **Nazwa:** `UTF8Encoding(bool encoderShouldEmitUTF8Identifier)` (wywołane w `MainWindow.axaml.cs` jako `new UTF8Encoding(false)`).
- **Źródło:** Microsoft Learn — [UTF8Encoding Constructor (.NET API)](https://learn.microsoft.com/en-us/dotnet/api/system.text.utf8encoding.-ctor)
- **Data odczytania:** 2026-12-03
- **Co robi:** Konstruktor klasy `UTF8Encoding` z parametrem `false` tworzy koder UTF-8, który **nie** dopisuje na początku pliku trzybajtowego znacznika BOM (Byte Order Mark), dzięki czemu plik `notatki.md` jest czystym UTF-8 poprawnie otwieranym przez wszystkie edytory i narzędzia.
