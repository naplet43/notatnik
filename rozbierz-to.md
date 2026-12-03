# Rozbierz to — analiza fragmentu `NotesWindow.axaml.cs` (Zadanie 3.4)

Pierwszy błąd z fragmentu z lekcji został omówiony wspólnie (`SaveFileDialog` usunięty w Avalonia 12 — zastąpiony przez `IStorageProvider.SaveFilePickerAsync`, ujawnia się przy budowaniu). Poniżej znajdują się **trzy pozostałe błędy** oraz weryfikacja, czy występują w moim notatniku.

---

## Błąd 1: Aktualizacja interfejsu (`StatusText.Text`) z wątku w tle przez `System.Timers.Timer`

* **Na czym polega:** `System.Timers.Timer` uruchamia zdarzenie `Elapsed` na wątku z puli wątków (`ThreadPool`), a nie na wątku interfejsu użytkownika. Próba ustawienia `StatusText.Text = "Zapisano"` spoza wątku UI w Avalonia UI kończy się wyjątkiem `InvalidOperationException` (`Call from invalid thread`). Dodatkowo timer w ogóle nie zapisuje notatki — jedynie wypisuje komunikat „Zapisano”.
* **Kształt halucynacji:** **Coś, co istnieje, użyte źle** (klasa `System.Timers.Timer` istnieje w .NET, ale do kontrolek UI w Avalonii należy używać `Avalonia.Threading.DispatcherTimer`).
* **Kiedy się ujawni:** **Przy uruchomieniu / w trakcie działania** — projekt kompiluje się bez ostrzeżeń i błędów, a aplikacja zamyka się z wyjątkiem przy pierwszym tyknięciu zegara (po 60 sekundach).
* **Czym sprawdzić:** Uruchomić aplikację przez `dotnet run` i odczekać 60 sekund (lub skrócić interwał do 1000 ms na czas próby) oraz sprawdzić wymagania wątkowania w dokumentacji Avalonia UI (`Threading` / `DispatcherTimer`).
* **Mój notatnik:** Mój notatnik nie ma tego błędu — sprawdziłem `MainWindow.axaml.cs`: nie używa żadnego `System.Timers.Timer`, a wszystkie zmiany kontrolek UI (`StatusText.Text`, `NotesList.ItemsSource`) dzieją się wyłącznie na wątku interfejsu wewnątrz `OnSaveClick` i `LoadNotes`.

---

## Błąd 2: `File.WriteAllText(path, NoteBox.Text)` po cichu kasuje wszystkie wcześniejsze notatki

* **Na czym polega:** `File.WriteAllText(path, NoteBox.Text)` za każdym zapisem nadpisuje cały plik wyłącznie bieżącą treścią pola `NoteBox.Text`, bez wcześniejszego wczytania i połączenia poprzednich wpisów. Dodatkowo, jeśli użytkownik kliknie „Anuluj” w oknie wyboru pliku, `path` jest równe `null`, co wywołuje `ArgumentNullException`.
* **Kształt halucynacji:** **Coś, co istnieje, użyte źle** (metoda `File.WriteAllText` jest prawdziwa i działa poprawnie według dokumentacji .NET, ale użyta w ten sposób niszczy poprzednie wpisy zamiast budować historię z najnowszą notatką na górze).
* **Kiedy się ujawni:** **Dopiero po kilku zapisach** — pierwszy zapis wygląda poprawnie, ale już po drugim zapisie i otwarciu pliku w edytorze widać, że pierwsza notatka zniknęła.
* **Czym sprawdzić:** Zapisać 5 notatek jedna po drugiej i otworzyć plik `notatki.md` w edytorze tekstu, sprawdzając, czy w pliku jest 5 wpisów w kolejności od najnowszego.
* **Mój notatnik:** Mój notatnik nie ma tego błędu — sprawdziłem w `MainWindow.axaml.cs` oraz w próbie 5 zapisów, że przed zapisem wczytuje istniejący plik (`File.ReadAllText`), wstawia nową notatkę na górze (`entry + "\n\n" + existing + "\n"`) i dopiero zapisuje całość, więc po 5 zapisach w `notatki.md` zostaje 5 wpisów.

---

## Błąd 3: Nieprawdziwy komentarz `// Obsługa błędów zapisu jest w środku.`

* **Na czym polega:** Komentarz nad metodą `SaveButton_Click` zapewnia, że obsługa błędów zapisu znajduje się w środku, podczas gdy w metodzie nie ma żadnego bloku `try`/`catch` ani sprawdzenia błędów I/O. Gdy plik jest tylko do odczytu albo zapis się nie uda, aplikacja nagle zamyka się z nieobsłużonym wyjątkiem.
* **Kształt halucynacji:** **Zdanie o kodzie, które nie jest prawdą** (kompilator ignoruje komentarze, więc nie zgłasza żadnego problemu).
* **Kiedy się ujawni:** **Przy czytaniu kodu** albo **w trakcie działania**, dopiero gdy wystąpi błąd zapisu (np. plik tylko do odczytu).
* **Czym sprawdzić:** Przeczytać ciało metody w pliku źródłowym oraz ustawić plikowi docelowemu atrybut „tylko do odczytu” (`ReadOnly`) i spróbować zapisać notatkę.
* **Mój notatnik:** Sprawdziłem `MainWindow.axaml.cs`: zapis `File.WriteAllText` był owinięty w `try`/`catch`, ale podczas weryfikacji znalazłem pokrewny problem — wcześniejszy odczyt `File.ReadAllText` w `OnSaveClick` stał jeszcze poza `try`, więc przy zablokowanym pliku mógł przerwać program; przeniosłem go do środka `try` w osobnym commicie naprawczym.
