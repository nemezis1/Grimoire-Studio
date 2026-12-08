# Grimoire Studio

Fanowska wiki i generator tokenów do gry **Blood on the Clocktower**, udostępniana za darmo społeczności:
https://grimoire-studio.botc-wiki.workers.dev/

> Projekt nieoficjalny, niezwiązany z The Pandemonium Institute. Blood on the Clocktower jest znakiem towarowym The Pandemonium Institute.

## Struktura

| ścieżka | zawartość |
|---|---|
| `data/` | źródło prawdy: role, legendy (fabled), skrypty i jinxy w JSON, ikony ról i edycji |
| `GrimoireStudio.Data/` | modele danych, wczytywanie i walidacja (net8.0, współdzielone z aplikacją Blood) |
| `GrimoireStudio.Data.Tests/` | testy; sprawdzają też spójność plików w `data/` |
| `Grimoire Studio/` | aplikacja webowa (Blazor WebAssembly) |
| `GrimoireStudio.App.Tests/` | testy komponentów aplikacji (bUnit), m.in. panelu administratora i listy zmian |
| `worker/` | Cloudflare Worker: serwuje stronę i usługę zapisu zmian do repozytorium (`/api/`) |

## Dane

- `data/roles.json` – role z kolejnością nocy (`firstNight`, `otherNight`; 0 = rola się nie budzi), tekstami PL/EN i przypomnieniami.
- `data/fabled.json` – legendy (team `fabled`).
- `data/scripts.json` – skrypty jako listy id ról.
- `data/hatred.json` – jinxy: rola-właściciel i lista ról, z którymi ma specjalną zasadę.
- `data/teams.json` – drużyny: nazwy, kolory, kolejność; `extra` to drużyny spoza liczby postaci (wędrowcy, legendy, loric).
- `data/icons/{id}.png` – ikona każdej roli, `data/editions/` – ikony skryptów.

Pliki JSON mają jeden stały format (zapisuje go `DataFiles` w `GrimoireStudio.Data`), więc zmiana jednej roli to kilka
zmienionych linii. Polskie teksty przetłumaczone maszynowo są w « » – do sprawdzenia i poprawienia (na stronie
„Jinxy” jest filtr „Do sprawdzenia”).

Id roli to małe litery i cyfry (`scarletwoman`, `pithag`). Każda zmiana danych musi przejść testy:

```bash
dotnet test GrimoireStudio.Data.Tests
```

## Dane dla innych aplikacji

Strona udostępnia dane publicznie, bez klucza, pod `/data/` – np. dla aplikacji Blood, która trzyma ich kopię u siebie:

- `roles.json`, `fabled.json`, `scripts.json`, `hatred.json`, `teams.json` – jak w folderze `data/`,
- `icons/{id}.png` i `editions/{nazwa}.png` – ikony ról i obrazki skryptów,
- `version.txt` – wersja danych (skrót commita); zmienia się przy każdym wdrożeniu, więc wystarczy ją porównać, żeby
  wiedzieć, czy pobrać dane od nowa,
- `icons.json` – SHA-256 (hex, małe litery) każdej ikony i obrazka skryptu, według nazwy pliku:
  `{"icons": {"chef": "…"}, "editions": {"tb": "…"}}`; pobiera się tylko ikony nowe albo o innym skrócie. Plik
  powstaje przy budowie strony (nie ma go w `data/`).

## Uruchomienie

```bash
dotnet run --project "Grimoire Studio"
```

## Zmiany w danych

- Każdy może zmieniać role, skrypty, drużyny i jinxy w przeglądarce („Moje zmiany”) i wysłać je administratorowi jako
  plik eksportu.
- Administrator (`/?admin`) zatwierdza zgłoszenia w panelu, a potem pobiera „Pliki danych (.zip)”: zmienione pliki
  `data/` gotowe do rozpakowania w katalogu repozytorium i zacommitowania.
- Administrator zalogowany swoim kluczem może też wysłać zmiany prosto do repozytorium („Wyślij do repozytorium”) –
  przez usługę zapisu w `worker/` (opis w `worker/README.md`); konto na GitHubie nie jest potrzebne.
- Panel zatrzymuje pobieranie i wysyłanie, gdy zmiany psują dane (np. skrypt z nieistniejącą rolą, nowa rola bez ikony).

## Wdrożenie

Workflow `.github/workflows/build.yml` przy każdym pushu i pull requeście buduje projekt i uruchamia testy (w tym
walidację `data/` i testy Workera). Push do `main` wdraża stronę razem z usługą zapisu na Cloudflare Workers
(`worker/`); wersją danych (`data/version.txt`) jest wtedy skrót commita. Konfiguracja: `worker/README.md`.
