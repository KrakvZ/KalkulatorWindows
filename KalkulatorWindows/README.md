# Kalkulator Windows

Nowoczesny kalkulator desktopowy stworzony w technologii C# i WPF.

## Spis treści

- [O projekcie](#o-projekcie)
- [Funkcjonalności](#funkcjonalności)
- [Działania matematyczne](#działania-matematyczne)
- [Obsługa procentów](#obsługa-procentów)
- [Obsługa klawiatury](#obsługa-klawiatury)
- [Historia obliczeń](#historia-obliczeń)
- [Schowek](#schowek-systemowy)
- [Podgląd wyniku](#podgląd-wyniku)
- [Personalizacja i interfejs](#personalizacja-i-interfejs)
- [Wyświetlacz](#wyświetlacz)
- [Technologie i narzędzia](#technologie-i-narzędzia)
- [Struktura projektu](#struktura-projektu)
- [Autorzy](#Autorzy)

## O projekcie

**Kalkulator Windows** to aplikacja desktopowa stworzona w ramach projektu szkolnego. Jej celem było zaprojektowanie i wykonanie funkcjonalnego kalkulatora z nowoczesnym interfejsem graficznym oraz dodatkowymi możliwościami, które zwiększają wygodę codziennego korzystania z programu.

Aplikacja umożliwia wykonywanie podstawowych działań matematycznych, przechowywanie historii obliczeń, korzystanie ze schowka systemowego oraz dostosowanie wyglądu programu do własnych preferencji.

Projekt został przygotowany z wykorzystaniem języka C# oraz technologii WPF. Podczas jego realizacji korzystano również z narzędzia **Jira**, które służyło do organizacji pracy i zarządzania zadaniami projektowymi.

Program obsługuje dwa języki interfejsu — polski i angielski — oraz oferuje jasny i ciemny motyw.

## Funkcjonalności

### Działania matematyczne

Kalkulator obsługuje podstawowe operacje matematyczne:

| Symbol | Działanie |
|---|---|
| `+` | Dodawanie |
| `−` | Odejmowanie |
| `×` | Mnożenie |
| `÷` | Dzielenie |
| `%` | Procent |
| `=` | Obliczenie wyniku |
| `±` | Zmiana znaku liczby |
| `AC` | Wyczyszczenie kalkulatora |
| `⌫` | Usunięcie ostatniego znaku |
| `.` | Separator dziesiętny |

Działania wykonywane są po kolei, zgodnie z kolejnością wprowadzania operatorów. Kalkulator nie stosuje standardowej kolejności wykonywania działań matematycznych.

Przykład:

```text
2 + 3 × 4 = 20
```

### Obsługa procentów

Program obsługuje procenty w zależności od rodzaju wykonywanego działania.

Przykłady:

| Działanie | Wynik |
|---|---:|
| `200 + 10 %` | 220 |
| `200 − 10 %` | 180 |
| `200 × 10 %` | 20 |
| `200 ÷ 10 %` | 2000 |

Dzięki temu możliwe jest szybkie obliczanie procentowego zwiększenia lub zmniejszenia wartości, a także wykonywanie mnożenia i dzielenia z wykorzystaniem procentów.

### Obsługa klawiatury

Kalkulator umożliwia wykonywanie operacji zarówno za pomocą przycisków interfejsu, jak i fizycznej klawiatury.

| Skrót / klawisz | Działanie |
|---|---|
| `0–9` | Wprowadzanie cyfr |
| `+`, `-`, `*`, `/`, `%` | Wprowadzanie działań |
| `.` lub `,` | Separator dziesiętny |
| `Enter` lub `=` | Obliczenie wyniku |
| `Backspace` | Usunięcie ostatniego znaku |
| `Esc` lub `Delete` | Wyczyszczenie kalkulatora |
| `F9` | Zmiana znaku liczby |
| `Ctrl+C` | Kopiowanie wyniku |
| `Ctrl+V` | Wklejanie liczby |
| `Ctrl+H` | Otwieranie i zamykanie historii |

Klawisz `Esc` najpierw zamyka otwarty panel historii, a dopiero w przypadku jego zamknięcia czyści kalkulator.

### Historia obliczeń

Aplikacja posiada panel historii, w którym zapisywane są wykonane działania oraz ich wyniki.

Najważniejsze możliwości:
- Automatyczne zapisywanie każdego wykonanego obliczenia.
- Przechowywanie maksymalnie 50 ostatnich wpisów.
- Otwieranie i zamykanie panelu za pomocą przycisku `↺`.
- Obsługa skrótu klawiaturowego `Ctrl+H`.
- Przywracanie wyniku po kliknięciu wybranego wpisu.
- Automatyczne zamknięcie panelu po wybraniu wpisu.
- Usuwanie wszystkich zapisanych wpisów za pomocą przycisku „Wyczyść”.

Panel historii wysuwa się z interfejsu, dzięki czemu można szybko sprawdzić wcześniejsze obliczenia bez konieczności otwierania osobnego okna.

### Schowek systemowy

Kalkulator obsługuje kopiowanie i wklejanie danych za pomocą standardowych skrótów systemowych.

- `Ctrl+C` — kopiuje liczbę aktualnie wyświetlaną na ekranie.
- `Ctrl+V` — wkleja liczbę ze schowka do kalkulatora.

Program rozpoznaje liczby zapisane z przecinkiem lub kropką dziesiętną, a także wartości zawierające spacje, np. `1,5` lub `1 000`.

Jeśli zawartość schowka nie jest prawidłową liczbą, operacja wklejania zostaje zignorowana.

### Podgląd wyniku

Kalkulator oferuje funkcję podglądu wyniku jeszcze przed zatwierdzeniem działania.

Po wprowadzeniu operatora i drugiej liczby nad głównym wyświetlaczem pojawia się przewidywany wynik.

Przykład:

```text
8 + 4
= 12
```

Podgląd pozwala szybciej sprawdzić rezultat wykonywanego działania bez konieczności naciskania przycisku `=`.

## Personalizacja i interfejs

### Motyw jasny i ciemny

Aplikacja umożliwia przełączanie pomiędzy dwoma wariantami kolorystycznymi:
- **Motyw jasny** — jasna kolorystyka interfejsu.
- **Motyw ciemny** — ciemna kolorystyka, dostosowana do pracy przy ograniczonym oświetleniu.

Zmiana motywu odbywa się za pomocą przycisku `☼/☾` na górnym pasku.

### Obsługa języków

Program oferuje dwa języki interfejsu:
- Polski (PL).
- Angielski (EN).

Przełączanie języka odbywa się za pomocą przycisku `PL/EN`. Zmianie podlegają między innymi nazwy elementów interfejsu, podpowiedzi oraz komunikaty.

### Efekty dźwiękowe

Kalkulator posiada krótkie efekty dźwiękowe odtwarzane podczas naciskania przycisków.

Różne rodzaje klawiszy mają przypisane odmienne dźwięki, między innymi:
- Cyfry.
- Operatory matematyczne.
- Przycisk wyniku.
- Pozostałe przyciski kalkulatora.

Dźwięki można w dowolnym momencie włączyć lub wyłączyć za pomocą przycisku `🔊/🔇` znajdującego się na górnym pasku.

### Animacje

Interfejs wykorzystuje animacje, które poprawiają płynność obsługi programu.

Przyciski reagują na najechanie kursorem i kliknięcie poprzez zmianę rozmiaru oraz animowane efekty wizualne.

Panel historii również wysuwa się w sposób animowany.

### Górny pasek aplikacji

Górny pasek zawiera najważniejsze funkcje sterujące programem.

| Przycisk | Funkcja |
|---|---|
| `?` | Otwiera plik pomocy |
| `↺` | Otwiera lub zamyka historię |
| `🔊/🔇` | Włącza lub wyłącza dźwięki |
| `PL/EN` | Zmienia język interfejsu |
| `☼/☾` | Zmienia motyw |
| `—` | Minimalizuje okno |
| `□` | Maksymalizuje lub przywraca okno |
| `×` | Zamyka aplikację |

Okno programu można przesuwać, przeciągając puste miejsce na górnym pasku. Dwukrotne kliknięcie tego obszaru powoduje maksymalizację okna.

## Wyświetlacz

Główny wyświetlacz prezentuje aktualnie wprowadzaną liczbę oraz wynik wykonywanego działania.

Zastosowano kilka mechanizmów poprawiających czytelność i kontrolę wprowadzanych danych:
- Automatyczne zmniejszanie rozmiaru tekstu przy wyświetlaniu długich liczb.
- Ograniczenie długości wprowadzanej wartości do 16 znaków.
- Wyświetlanie podglądu wyniku nad główną wartością.
- Wyświetlanie komunikatu błędu w przypadku dzielenia przez zero lub przekroczenia zakresu liczbowego.

W przypadku wystąpienia błędu kalkulator wyświetla komunikat `Błąd` w polskiej wersji językowej lub `Error` w angielskiej.

## Technologie i narzędzia

| Technologia / narzędzie | Zastosowanie |
|---|---|
| C# | Implementacja logiki kalkulatora |
| WPF | Budowa interfejsu graficznego |
| XAML | Definiowanie wyglądu i układu aplikacji |
| .NET | Platforma aplikacji |
| Git | Kontrola wersji kodu |
| GitHub | Repozytorium projektu |
| Jira | Organizacja pracy i zarządzanie zadaniami |

## Struktura projektu

```text
KalkulatorWindows/
├── Klasy/
│   └── Calculator.cs
├── Languages/
│   └── English.xaml
│   └── Polish.xaml
├── Themes/
│   └── DarkTheme.xaml
│   └── LightTheme.xaml
├── App.xaml
├── App.xaml.cs
├── MainWindow.xaml
├── MainWindow.xaml.cs
├── Pomoc.txt
├── KalkulatorWindows.csproj
├── .gitignore
└── README.md
```

- **Klasy** — miejsce na klasy i elementy logiki aplikacji.
- **Languages** — pliki związane z obsługą języków.
- **Themes** — zasoby odpowiedzialne za wygląd jasnego i ciemnego motywu.
- **App.xaml** — konfiguracja zasobów i uruchamiania aplikacji.
- **MainWindow.xaml** — definicja głównego interfejsu graficznego.
- **MainWindow.xaml.cs** — logika obsługi głównego okna.
- **Pomoc.txt** — instrukcja obsługi programu.
- **README.md** — dokumentacja projektu.


## Pobieranie i uruchamianie aplikacji

Projekt nie udostępnia gotowych instalatorów ani wydań Release. Aby skorzystać z kalkulatora, należy pobrać kod źródłowy z repozytorium GitHub i uruchomić go lokalnie.

### 1. Pobranie projektu

1. Otwórz stronę repozytorium projektu na GitHubie.
2. Kliknij zielony przycisk **Code**.
3. Wybierz opcję **Download ZIP**.
4. Poczekaj na pobranie archiwum z kodem źródłowym.

### 2. Rozpakowanie plików

1. Odszukaj pobrane archiwum ZIP na komputerze.
2. Kliknij je prawym przyciskiem myszy.
3. Wybierz opcję **Wyodrębnij wszystko**.
4. Wskaż lokalizację, w której ma znaleźć się folder projektu.

### 3. Przygotowanie środowiska

Do uruchomienia projektu potrzebne są:
- System Windows.
- Visual Studio z zainstalowanym obciążeniem **Programowanie aplikacji klasycznych .NET ( .NET desktop development )**.
- Wersja .NET SDK zgodna z konfiguracją projektu.

### 4. Uruchomienie aplikacji

1. Otwórz rozpakowany folder projektu.
2. Znajdź plik rozwiązania z rozszerzeniem `.sln`. Jeśli go nie ma, otwórz plik projektu `.csproj`.
3. Otwórz go w Visual Studio.
4. Poczekaj na załadowanie projektu i przywrócenie wymaganych zależności.
5. Uruchom aplikację przyciskiem **Start** lub klawiszem `F5`.

Po poprawnym zbudowaniu projektu powinno otworzyć się okno kalkulatora.

### Ważne informacje

- Pobranie archiwum ZIP nie oznacza pobrania gotowego programu — zawiera ono pliki źródłowe projektu.
- Do uruchomienia aplikacji wymagane jest środowisko programistyczne obsługujące WPF.
- Nie trzeba instalować Git ani klonować repozytorium, ponieważ projekt jest pobierany bezpośrednio jako archiwum ZIP.
- Zaleca się pobieranie najnowszej wersji kodu dostępnej w głównej gałęzi repozytorium (`main`).

## Autorzy

Projekt został zrealizowany w ramach projektu szkolnego.

### Zespół projektowy

| Osoba | Rola | Zakres odpowiedzialności |
|---|---|---|
| **Oskar Gnoiński** | Project Manager & GitHub Administrator | Koordynacja projektu, nadzorowanie realizacji zadań oraz zarządzanie repozytorium GitHub. |
| **Bartosz Przybyłowski** | QA Engineer & Bug Fixing Specialist | Testowanie aplikacji, wykrywanie błędów, weryfikacja poprawności działania oraz usuwanie usterek. |
| **Roman Cielecki** | C# Developer | Implementacja logiki aplikacji, obsługa obliczeń oraz rozwój funkcjonalności w języku C#. |
| **Wojtek Leski** | UI Developer (XAML / WPF) | Projektowanie i implementacja interfejsu graficznego z wykorzystaniem XAML i technologii WPF. |

---

*Projekt edukacyjny – Kalkulator Windows.*
