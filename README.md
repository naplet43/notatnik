# Notatnik i cztery rundy próśb (Zadanie 3.2)

Aplikacja desktopowa w Avalonia UI zapisująca notatki do pliku `notatki.md` w formacie z rundy 4 (polskie znaki w UTF-8, najnowsza notatka na górze, po pięciu zapisach w pliku jest pięć wpisów bez utraty danych) oraz z ręcznie dopisaną obsługą błędów zapisu (`try`/`catch` w `MainWindow.axaml.cs`).

## Przegląd rund w folderze `rundy/`

* `rundy/runda-1.md` — sama prośba bez formatu (model sam wybrał `notes.json`, uciekł polskie znaki do `\uXXXX` i zapisywał chronologicznie).
* `rundy/runda-1-powtorka.md` — drugie uruchomienie identycznej prośby z rundy 1 bez żadnych zmian.
* `rundy/runda-2.md` — dopisany format opisowy (powstał `notatki.md` z najnowszą notatką na górze i polskimi znakami, ale z sekundami w godzinie `HH:mm:ss`).
* `rundy/runda-3.md` — prośba z jednym przykładem (*one-shot*), która usunęła zbędne sekundy i ujednoliciła odstępy.
* `rundy/runda-4.md` — prośba z trzema różnymi przykładami (*few-shot*: wpis jednolinijkowy, wielolinijkowy oraz z polskimi znakami i myślnikiem w tytule) — finalny format w aplikacji.
* `rundy/runda-5.md` — wynik meta-promptu (model sam doprecyzował strukturę, ale dopisał nadmiarowe elementy: nagłówek `# Moje notatki`, etykietę `Data:` i separatory `---`).

## Porównanie powtórki (`rundy/runda-1-powtorka.md` vs `rundy/runda-1.md`)

W powtórce identycznej prośby z rundy 1 model podjął zupełnie inne decyzje niż za pierwszym razem: zamiast struktury JSON w pliku `notes.json` (z datą ISO i kodowaniem `\uXXXX`) utworzył zwykły plik tekstowy `notes.txt` w katalogu roboczym, oddzielając wpisy znacznikami `=== Tytuł ===` i `---`, bez daty utworzenia, ale z czytelnymi polskimi znakami.

Pokazuje to, że znacząca część różnic obserwowanych między wczesnymi rundami (szczególnie detale, których nie doprecyzowano w prompcie, jak lokalizacja pliku czy obecność sekund) może wynikać z samego niedeterminizmu modelu, a dopiero konkretny format i przykłady w rundach 3–4 trwale zawężają przestrzeń losowych decyzji.

## Rada z dokumentacji producenta modelu (spoza lekcji)

* **Źródło:** Google Gemini API — *Prompt design strategies* (https://ai.google.dev/gemini-api/docs/prompting-strategies)
* **Data odczytania:** 2026-12-03
* **Rada:** *Specify fallback / edge-case behavior* (jawne określanie zachowania dla przypadków brzegowych i pustych danych wejściowych, zamiast zostawiać je domysłom modelu).
* **Co zmieniła w notatniku:** Po dopisaniu reguły dla pustych pól notatnik przestał zapisywać puste wpisy, a przy wpisaniu samej treści bez tytułu automatycznie wstawia tytuł zastępczy `Bez tytułu`, zachowując poprawny nagłówek `## yyyy-MM-dd HH:mm — Bez tytułu` w `notatki.md`.
