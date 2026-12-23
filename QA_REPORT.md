# Pinebay · 0.10 · Nowy chód, żywsze ulice, zdjęcia, holowanie i aukcje

23.12.2026 · Unity 6000.3.2f1 · Windows x64 · baza cd2bfc1 · próby w prywatnej kopii, bez dźwięku i bez zapisu do profilu gracza.

| Zmiana | Co zmierzono | Wynik |
|---|---|---|
| Chód osobno od biegu | siedem stylów chodu: stopa stojąca na ziemi przesuwa się o 1–3 cm/s, tempo 2,7 m/s, bieg 7,1 m/s | walk 7 PASS, bez oceny gracza |
| Zaparkowane auta | uderzone auto przesuwa się o 6,2 m, włącza alarm, rano wraca pod krawężnik | w cars |
| Światła, radiowozy, omijanie się aut | próbki po 44 s w dzień | 0 stojących w kolejce, 0 nakładających się |
| Zdjęcia do gazety | rotacja 14 tematów, rozpoznawanie tematu, wypłata, jeden temat płaci raz | w trade |
| Holowanie na zlecenie | sześć adresów, naprawa na miejscu, hol, wstrząs −8%, spadający właściciel, oddanie auta, zapis | w trade |
| Aukcje magazynów | 1200 magazynów: wartość $91–1763, średnio $602. Kupowanie wszystkiego daje $6 na sztuce, obserwowanie Harveya $36, 43% to pułapki | w trade |
| Twarde rekwizyty | przez deski płotu na złomowisku dało się przejść. Naprawione | w solid |
| Duża ryba | uderzenie w nogi nie zawsze przewracało (3 z 4 rzutów przy trzech kopiach gry naraz). Naprawiona reguła trafienia | w hobby |

| Próba na gotowym wydaniu SideHustle-0.10-Windows | Wynik |
|---|---|
| Pełny przebieg solo | 279 PASS, 0 FAIL |
| Host i gość na jednym komputerze | 14 i 14 PASS |
| Ruch uliczny | cars 97 PASS. Dwie próbki dzienne: 0 aut w kolejce, 0 nakładających się. Wcześniej w tej wersji jedna próbka miała kolejkę 5 aut, przyczyny nie ustalono |
| Pozostałe części | core 74, people 65, solid 63, trade 30, rules 25, shift 19, guide 18, hobby 16, body 14, bump 14, favours 12, heavy 8, law 8, walk 7, streets 7, pages 3, live 2: wszystkie PASS |

Płynność: 1920×1080 w alei 89 kl./s, p50 11,1 ms, p95 13,9 ms, p99 16,9 ms, gdy obok działały dwie inne kopie gry.

Niewykonane: gra na żywo klawiaturą i myszą, odsłuch i AudioChecks(), nowe zajęcia i wspólna piątka z drugim graczem, głos i krótkofalówka na dwóch komputerach, balans wielu godzin, słabszy komputer.

---

# Pinebay · 0.9 · Gra podpowiada, ludzie odpowiadają, nic nie przenika

23.12.2026 · Unity 6000.3.2f1 · Windows x64 · baza 6c626b2 · zrzuty i filmy klatkowe z prywatnej kopii testowej. Wszystkie próby używały --playtest, bez zapisu do profilu gracza. Budowanie i testy szły w osobnej kopii projektu, bo wtyczka MCP nie wstała po restarcie edytora. **Nikt jeszcze nie grał w tę wersję klawiaturą i myszą i nikt nie słuchał dźwięku.**

| Uwaga właściciela | Co zmierzono | Wynik |
|---|---|---|
| Przenikanie przez przedmioty i ściany | solid: ręce, głowa i plecy przy półkach, oponach, ladach i ścianach, przejścia i drzwi nadal otwarte | 63 PASS |
| Chód i ręce | walk 7 PASS, bump 11 PASS. W biegu dłonie do 12 cm nad stawem barku, przy nagłym stopie rzut do 30 cm. Filmy klatkowe obejrzane | przeszło, bez oceny gracza |
| Nie wiadomo, co robić | guide: list, karta, znacznik, pierwsza sprzedaż, zmiana pomysłu, przypięcie | 18 PASS |
| Rozmowy | people 65 PASS, favours 12 PASS: droga do każdej z 24 próśb, radio dla Abe'a na ekranie, reakcje na trzy tony | przeszło |
| Ludzie w autach | pomiar 30 kierowców: włosy i czapki pod dachem, najciaśniej 2 cm zapasu. Siedem zbliżeń obejrzanych | 0 z 30 przebija dach |
| Magazyn i dom na sprzedaż | brama zamknięta do zakupu, po zakupie wejście wolne | w solid |
| Puste ulice | streets: około 930 zaparkowanych aut, 106 witryn, 45 osób przy zajęciach, 66 spacerujących | 6 PASS |
| Lokale bez minigier | shift: cztery lady, widoczność kolejki, szybka ręka $279, wolna $166, bez obsługi $0, próba z drugiego końca miasta odrzucona | 19 PASS |

| Próba | Wynik |
|---|---|
| Pełny przebieg solo na finalnym kodzie | 272 PASS, 0 FAIL. Ten sam wynik na gotowym wydaniu SideHustle-0.9-Windows |
| Host i gość na jednym komputerze | 14 i 14 PASS. Nowe: zmiana za ladą i prośba przyjęta przez gościa, wypłata policzona raz |
| Ruch uliczny | cars 89 PASS, w tym w dzień 10,6 jadących aut w promieniu 90 m, najwyżej 2 stojące, 0 nakładających się. Osobno 9 próbek po 44 s w dzień: 8 bez stojących aut, 1 z kolejką 3 aut (limit 2), 0 nakładających się aut |
| Pozostałe części | core 74, rules 25, solid 63, people 65, shift 19, guide 18, hobby 16, body 14, favours 12, bump 11, heavy 8, law 8, walk 7, streets 6, pages 3: wszystkie PASS. Core najpierw miał 1 FAIL w samej próbie wykrywacza (drugi skarb leżał bliżej), po poprawce próby przeszedł |
| Płynność | 1920×1080 w alei: 87–90 kl./s, p50 11,1 ms, p95 11,3–13,8 ms, gdy obok działały dwie inne kopie gry |

Znalezione i naprawione podczas końcowych prób: zaparkowane auto stało przed lombardem i w wyjeździe z placu startowego, cztery krzaki i kamienie leżały na leśnej drodze, duża ryba zahaczała o barierkę albo traciła prędkość na zderzeniu i nie przewracała wędkarza, wysokie fryzury przebijały dach sedana, liczby na polskim Windowsie miały przecinek zamiast kropki, auto z podporządkowanej mogło czekać bez końca.

Od tej wersji --playtest jest bezgłośny, bo testy przeszkadzały właścicielowi przy tym samym komputerze.

Niewykonane: odsłuch i AudioChecks(), głos i krótkofalówka na dwóch komputerach, gra na żywo klawiaturą i myszą, balans wielu godzin, test z ludźmi.

---

# Pinebay · 0.8 · Pełna gra: praca, sen, ludzie, auta

22.12.2026 · Unity 6000.3.2f1 · Windows x64 · baza 0cf7935 · dowody w `../Playtest08/`. Wszystkie próby używały --playtest, bez zapisu do profilu gracza. Nikt jeszcze nie grał w tę wersję klawiaturą i myszą, nikt nie słuchał dźwięku, a co-op sprawdzono tylko na jednym komputerze.

| Próba | Wynik |
|---|---|
| Zasady (rules), strony (pages) | 25 PASS i 3 PASS |
| Chód (walk), zderzenia ludzi (bump) | 7 PASS i 10 PASS. Potrącona osoba przesuwa się o 2,6 m i stoi, bieg kończy się upadkiem. Filmy klatkowe obejrzane |
| Broń, ragdoll, używki (body) | 14 PASS |
| Ciężkie rzeczy (heavy), policja i polowanie (law) | 8 PASS i 8 PASS |
| Wędkarstwo i wykrywacz (hobby) | 15 PASS. Wcześniejszy przebieg miał raz chybionego suma, wynik zależy od losowej fizyki |
| Ludzie, rozmowy, kreator, sklepy, telefon (people) | 65 PASS, zrzuty ekranów w Playtest08 |
| Auta i ruch (cars) | 87 PASS, **1 FAIL**. Na żywo średnio 10,7 jadących aut w promieniu 90 m, ale 3 z 22 stały w kolejce na skrzyżowaniu dłużej niż 12 s (limit testu to 2). Przed poprawką stało 15 |
| Pełny przebieg solo na finalnym kodzie | **272 PASS, 0 FAIL** |
| Host i gość na jednym komputerze | 12 PASS i 12 PASS: przedmioty, ładunek, jazda, ruch uliczny, powrót do sesji, zakup |
| Płynność | Aleja, 1920 × 1080, 240 klatek: 90,2 FPS przy limicie 90, p99 11,6 ms, CPU 11,7 ms, GPU 4,1 ms |
| Niewykonane | Odsłuch dźwięku i AudioChecks(), głos i krótkofalówka na dwóch komputerach, dłuższa gra i balans, test z ludźmi |

---

# Pinebay · 0.7.2 · Region, wyprzedaże i fizyka

21.12.2026 · Unity 6000.3.2f1 · Windows x64 · baza 7a8d09f · lokalne dowody w `../Playtest072/`. Poprzedni build pozostaje dostępny. Wszystkie sesje QA używały --playtest, bez zapisu do profilu gracza.

| Próba | Wynik |
|---|---|
| Punkt wyjścia | Kopia 0.7.1, baseline.log, 174 PASS. Na wschodzie prosta siatka, las na płaskiej płycie. Referencjami były zrzut użytkownika oraz [Hyland Point](https://www.number13.de/schedule-1-map-alle-laeden-businesses-und-properties/) i [zdjęcia gry](https://store.steampowered.com/app/3164500/Schedule_I/). Plan Pinebay i geometria powstały w projekcie. |
| Edytor | Na początku odczytano stan Pinebay przez Unity MCP. Po zamknięciu edytora port 8080 odmawiał połączenia. Kolejne kompilacje i testy uruchamiano lokalnie przez MakeTown.Build w trybie batch. p6.build.log zawiera Build Finished, Result Success. Logi kompilacji i gracza bez błędów C# oraz wyjątków. Brak końcowego odczytu Console przez MCP. |
| 0.7.2 solo | p1.log 233 PASS po animacjach i otwarciu pierwszych dwóch stoisk, p2.log 233 po wdrożeniu terenu. p3 i p4 po 254, p5 256, p6 **259 PASS, 0 FAIL**, kod wyjścia 0. Sprawdzono starsze formaty, brak ofert w zapisie v3, odtworzenie parkingu zablokowanego przez nowy dom i zachowanie 2262 wpisów warstwy autorskiej. |
| SH-029, 031, 037–039 | 11 prób dłoni i telefonu oraz 9 kabiny, drzwi i kamery. 20 prób przy krokach 15, 30, 60 i 144 FPS obejmowało rzut przez cienką ścianę, kontakt dwóch lecących przedmiotów, odwróconą kolejność listy, telewizor i nadjeżdżającą taksówkę. Próby objęły też wcześniejsze scenariusze jazdy i paki. Nie mierzono latencji urządzeń wejściowych. |
| SH-041–047 | [Plan](Pinebay-Plan.png) i siatka 401 × 321 próbek co 4 m. W pięciu punktach trafienia mieściły się w 1 cm od interpolacji. Przejazd pickupem na wschód przez cztery mosty, jazda na wzniesieniu, zapis, wysiadanie i holowanie na Crown Hill. Na osi nowych dróg 8516 próbek co najwyżej co 3 m, bez statycznej przeszkody w sprawdzanym przekroju. Piesi w trzech okolicach, 376 + 316 + 183 pozycji bez kontaktu kapsuły z przeszkodą. To próbki, pełna szerokość każdej drogi, pobocza i wszystkie wejścia wymagają dalszej jazdy. |
| SH-072 i 074–076 | 22 próby sprzedaży. Podejście do wszystkich 9 produktów, szyld, darmowe oględziny, płatność, brak gotówki, rywal, przecena, zamknięcie, odtworzenie zakupu i zmiana dnia. Oględziny sprawdzają stan. Wartość zależy od towaru i odbiorcy. Bez wielogodzinnego testu balansu. |
| LAN | Dwie instancje na 127.0.0.1. server.log i guest.log po 12 PASS, obie zakończone kodem 0. Jeden współdzielony przedmiot, rzut, pasy, oba miejsca, ruch, wyjście, ponowne dołączenie i konkurencyjny zakup tego samego radia. Jedna sztuka i jedna opłata 35 USD. Bez próby na osobnych komputerach. |
| Ocena kadrów | Oak Heights, Timber Pass i Crown Hill po pierwszym przejeździe wymagały zróżnicowania zieleni, poprawy podjazdów i zasłonięcia krawędzi terenu. Dodano ogrody, skrzynki, ogrodzenia, pofałdowane tło, szersze pasy zieleni i gęstszy las. Porównano oak-bend, ridge, timber, pass-road, lookout, suburb, bridge, northbank, glass, map, route-east i stoiska. W oddali widać odcięcia sylwetek we mgle. Wschód wciąż ma puste fasady i zbyt mało celów. |
| Wydajność | Avenue, D3D11, 1920 × 1080, 240 klatek przy limicie 90. Punkt wyjścia 90,2 FPS, p95 11,14 ms i 174 MiB. p6 90,3 FPS, p95 11,12 ms i 252 MiB. Wzrost użycia pamięci o 78 MiB. Jeden widok nie określa wydajności całego regionu. |
| Dystrybucja | Archiwum Windows ma 178 plików z planem, PLAY, JOBS i siedmioma plikami licencji. Pominięto katalog DoNotShip. Nie dodano zewnętrznych paczek ani nie zmieniono stylu UI. Atlas korzysta z nowej geografii, tras oraz pozycji stoisk. |

### Ocena robocza po 0.7.2

| Obszar | Ocena i przesłanka |
|---|---|
| Grafika | 6/10 · czytelne wzgórza i domy, nieciągłości odległego tła |
| Kierunek artystyczny | 6/10 · zachowano paletę, fasady wciąż podobne |
| Świat | 6/10 · dwie miejskie części, zielony pas i różne przejazdy przez kanał |
| Światło | 5/10 · działający cykl dobowy, do sprawdzenia nocne oznakowanie |
| Fizyka | 7/10 · koła na zboczach i wzajemne kontakty przedmiotów, pickup pozostaje kinematyczny |
| Sterowanie | 6/10 · płynniejsze wsiadanie, potrzebna próba na żywo |
| Odczucia z gry | 6/10 · zakupy o określonej porze i wybór trasy, brak testu z grupą |
| Audio | 3/10 · bez odsłuchu w tej sesji |
| Cząstki | 2/10 · brak nowego kurzu i efektów kontaktu kół |
| Animacje | 6/10 · chwyt, telefon, drzwi, sprzedawca i rywal |
| NPC | 5/10 · piesi na nowych chodnikach, ograniczone ścieżki |
| Rozgrywka | 7/10 · trzy lokalizacje i dziewięć ofert dziennie |
| Progresja | 4/10 · brak długiej próby cen i rozwoju |
| UI/UX | 6/10 · zmieniono dane mapy, pozostał dotychczasowy styl |
| Wydajność | 6/10 · podobny czas klatki w badanym miejscu, wyższy koszt pamięci |
| Stabilność | 6/10 · automaty i lokalny LAN przeszły, długa sesja pozostaje otwarta |

# Pinebay · 0.7.1 · Pickup i przedmioty

19.12.2026 · baza 9dd0de0 (UI 0.7) · Unity 6000.3.2f1 Windows x64. Dowody lokalne w `../Playtest071/`. Poprzedni build i zapis gracza zachowane.

| Próba | Wynik |
|---|---|
| Baza 0.7 | Kopia uruchomiona z `--playtest`. 113 PASS w baseline.log. hands.png i drive.png w Baseline/Playtest07. Przed zmianą odkładanie zerowało wysokość, rzeczy były przypięte do paki, brakowało holowania i obrotu. |
| Unity MCP | Pinebay, 1 korzeń, scena zapisana przed i po. Naprawiono konflikt nazw Round i zakończenie korutyny Toss. Finalny build Success, brak błędów Console po kompilacji. Mimo przekroczenia czasu odpowiedzi MCP podczas pierwszego buildu Editor.log potwierdził sukces. |
| Windows solo | p1.log 138 PASS. W p2.log radio odbiło się od burty i trzy powiązane kontrole nie przeszły. Po dodaniu niskiego rzutu celowanego z uniesieniem nad burtę p3.log 170 PASS. Po zmianie pasów i dodaniu zderzeń p4.log 174 PASS. Finalny p5.log **174 PASS, 0 FAIL**, kod wyjścia 0. Sprawdzono też zgodność 2262 wpisów mapy. |
| SH-025, SH-036 | 48 kontroli jazdy, w tym 16 nowych dla bramy, zaparkowanego pojazdu i podjazdu 7° z grzbietem, pusto i z 12 CRT w dwie strony. Osobno 9 prób odzyskiwania. Pojedyncza ściana pozwala wycofać. Pełna blokada pozwala na hol po 2 s. Ruch, puszczenie klawisza, zniknięcie przeszkody lub brak nawierzchni wstrzymują akcję. Sprawdzono wyjazd i zapis pozycji z ładunkiem. |
| SH-026–028 | Obrót i powrót chwytu radia, zegarka i wzmacniacza. Radio na górnej półce szopy, odmowa drugiego przedmiotu w tym samym miejscu i rozbiórki. Upadek wzmacniacza, rzut radiem w ścianę 25 mm, podniesienie i krótki rzut na pakę. Sprawdzono zależność prędkości od masy i wymiarów, różne odbicie materiałów oraz serializację JSON półki, lotu i pasów. |
| SH-027, SH-038 | Dwa przejazdy pełną paką w fizyczną barierę przy 16 m/s. Na pasach pozostało 8/8, bez pasów 7/8 i jedna sztuka na ziemi. Osobno sprawdzono zebranie zguby, ochronę przed serią wypadnięć i dwukrotną próbę wypłaty za dwie dostarczone sztuki. Utrata po zderzeniu jest sterowana progiem siły. W czasie przewozu przedmioty mają ograniczony ruch w wyznaczonych miejscach. |
| LAN na jednym komputerze | server.log i guest.log po 11 PASS, kody 0. Jednoczesny chwyt, rzut gościa rozliczony przez hosta, ponowny chwyt, pasy, gość za kierownicą, pasażer, ruch uliczny, rozłączenie i powrót do jednego zabezpieczonego radia. Oba logi D3D12 zawierają ostrzeżenie o interfejsie info queue 0x80004002. |
| Wydajność | Avenue, D3D11, 1920 × 1080, 240 klatek przy limicie 90. 0.7 średnio 90,3 FPS, p95 11,15 ms i 173 MiB. 0.7.1 średnio 90,2 FPS, p95 11,16 ms i 174 MiB. To krótka próbka jednego widoku. |
| Obraz i paczka | Obejrzano hands, drive, inspect-radio, radio-back, inspect-watch, inspect-amp, throw, shelf, secured, courtyard, pause i phone. Początkowo jeden pas wisiał nad niższymi rzeczami. Końcowy kadr pokazuje osobne pasy. ZIP ma 179 wpisów, instrukcje, siedem plików licencji i napisów, zgodny skrót biblioteki gry. Bez DoNotShip. |

**Granice testu.** Scenariusze wywołują metody gry, fizykę Unity i dwa procesy TCP. Pozostają ręczna próba klawiszy, regulacja suwaków i ponowne uruchomienie, holowanie przez gościa, dwa komputery z opóźnieniem, odsłuch oraz długa sesja. Serializacja stanu w pamięci nie sprawdza przerwanego zapisu na dysk. Nowe elementy są wykonane w kodzie z materiałów projektu. Brak nowych zasobów zewnętrznych.

### Ocena robocza po 0.7.1

| Obszar | Ocena i przesłanka |
|---|---|
| Grafika | 6/10 · radio ma czytelny przód i tył, ściany podwórka są nadal ubogie |
| Kierunek artystyczny | 6/10 · wspólna paleta rekwizytów i pickupa, kontrast szczegółowości między ulicą i szopą |
| Świat | 5/10 · 2262 ustawienia zgodne z edytorem, w courtyard wciąż niewiele do zrobienia |
| Światło | 5/10 · czytelny dzień na ulicy, jednolite cieniowanie w szopie |
| Fizyka | 7/10 · 48 prób pojazdu, 9 holowania, test ściany i dwóch ładunków. Brak swobodnego piętrowania |
| Sterowanie | 6/10 · sprawdzony obrót oraz powrót do chwytu. Brak ręcznej oceny czułości |
| Odczucia z gry | 6/10 · strata i odzyskanie rzeczy mają konsekwencje przy sprzedaży. Brak opinii graczy |
| Audio | 3/10 · nadal dźwięki syntetyczne. Ocena zakresu, odsłuch wymagany |
| Cząstki | 2/10 · brak nowych efektów przy kontakcie |
| Animacje | 5/10 · powrót dłoni po oglądaniu i 18 ścieżek ruchu sprawdzone programowo. Brak pełnego chwytu każdego narzędzia |
| NPC | 5/10 · ukończone spotkania i dostawa, ograniczone reakcje |
| Rozgrywka | 6/10 · pełny kurs do lombardu, ryzyko utraty sztuki i odzyskanie |
| Progresja | 4/10 · zakupy, sprzedaż i ulepszenia działają w krótkiej próbie, brak długiego balansu |
| UI/UX | 6/10 · czytelne pause i phone w 16:9, brak próby innych proporcji |
| Wydajność | 7/10 · stabilne p95 w pojedynczej próbie Avenue |
| Stabilność | 6/10 · 174 + 22 PASS, nadal brak długiej sesji i próby dwóch maszyn |

---

# Pinebay · 0.6 UI pass

18.12.2026 · na bazie 70794fd · build w SideHustle-0.6-Windows (0.5 zachowane) · dowody w Playtest06 (p1.log, p2.log, PNG).

| Próba | Wynik |
|---|---|
| Kompilacja przez Unity MCP | 0 błędów, 0 ostrzeżeń projektu po poprawce nazwy LotOffer. Scena Pinebay nie była brudna przed buildem. |
| Windows --playtest 1 | 113 PASS, 0 FAIL, wyjście 0. Ocena obrazu: cieniowanie dialogu rysowało się u góry ekranu (błąd RotateAroundPivot przy skalowanej macierzy GUI). Ceny wyborów za daleko w prawo. |
| Windows --playtest 2 | 113 PASS, 0 FAIL, wyjście 0. Po poprawce: ray.png i shop.png z widocznym NPC, pełnym tekstem i cenami przy wyborach. Obejrzano search, pawn, bag, pause, controls, map, cards, town, built. |
| Ekonomia zegarka | Nowe testy: niezweryfikowany zegarek $120, wycena i jednokrotna sprzedaż, restock bez gwarancji zegarka. |

Ograniczenia: ocena wyłącznie z kadrów i logu. Bez sesji z ludźmi, bez sprawdzenia klawiatury na żywo (klawisze 1–3, E, W/S, G, O, V, T czytane w przebiegu Layout). Bez testu na monitorach innych niż 16:9.

# Pinebay · testy 0.5 Foundations

18.12.2026 · kod 91e354f · Unity 6000.3.2f1 URP · Windows x64 · D3D11 · GeForce RTX 4060 Ti.

## Dowody

| Próba | Wynik |
|---|---|
| Baza v0.4, commit 3c29393 | 76 PASS. Uruchomienie z ukrytym oknem dało czarne kadry. Powtórka w widocznym oknie dała 42 użyteczne zrzuty, 48 klatek na alei w 0,523 s. |
| MCP | Połączono z SideHustle, otwarto Pinebay z czystej Untitled, sprawdzono hierarchię i konsolę. Po utracie keep-alive przy pierwszym buildzie połączenie wróciło. Ostatnia walidacja przed buildem bez błędów i ostrzeżeń. |
| Biblioteka i edycja | 74 utworzone, ponowienie 0 nowych i 74 użyte ponownie. 2249 wpisów z generatora, 2227 obrysów tła. Test na kopii potwierdził dom, dwa auta, przesunięcie, cofnięcie i ponowienie. Wykryto sztucznie zablokowane wejście, pustą referencję i duplikat id. |
| Tryb 2D | Dwa testowe widoki Scene, 12 wymuszonych odświeżeń na fazę. Zarejestrowano 167 wywołań kamer przed, 0 w 2D, 24 po przywróceniu. To liczba wywołań przy różnym tempie odmalowywania. Nie wyliczano procentu oszczędności GPU. |
| Ręczne użycie | Pierwsze przeciągnięcie zgubiło prefab. Po poprawce krzew trafił do (36, 0.11, −22.25). Kliknięto Save, sprawdzono plik i uruchomiono build. Z 12 dodatkami Depot gra odczytała 2262 wpisy i porównała wszystkie pozycje. Zawartość Pinebay.unity pozostała zgodna z bazą. |
| Pierwsza próba 0.5 | Cztery porażki przy ścianie po obu stronach. Poprawiono zerowy dystans kontaktu i sondę penetracji. Druga próba 110 PASS. |
| Końcowy Windows --playtest | 112 PASS, wyjście 0. Obejmuje ruch pieszy, zastosowanie FOV, Moving day, załadunek, podjazd do Pine Pawn, wejście do sklepu i sprzedaż, ekonomię, zapis tymczasowy, zadania oraz animacje. Obejrzano m.in. controls.png i courtyard.png. |
| 0.7 Toon UI, Windows --playtest | Pięć przebiegów po 113 PASS, wyjście 0, build SideHustle-0.7-Windows, zrzuty Playtest07. Obejrzano: title, controls, credits, town, drive, pause, bag, search, pawn, phone, jobs, stocks, map, ray, shop, slots, cards. Ocena obrazu wewnętrzna, bez testu z ludźmi. |
| Kerning Rubika | p1–p3: Unity źle rozmieszczało pary kerningowe GPOS (np. „T  ruck”, „EstV alue”). Log rebuildów atlasu: 1 przebudowa przy starcie, więc nie atlas. Po usunięciu GPOS/GDEF/DSIG w p4 i p5 wszystkie teksty czyste. |
| Dwa procesy --local-server i --local-guest | 6 + 6 PASS, oba wyjścia 0. Jednokrotne podniesienie, wspólna paka, kierowca i pasażer, ruch pojazdu i ruch uliczny. Wyłącznie lokalny loopback. |

## SH-018 i SH-036

Własny solver kinematyczny, podkroki ruchu, zapytania PhysX i bryły pudełkowe. Brak dynamicznego Rigidbody i WheelColliderów podwozia. Masa ładunku, przyczepność i przechył są przybliżone. Cztery sondy ustalają położenie kół. [Scenariusze](Assets/Scripts/DriveChecks.cs) po naprawie przeszły 32/32.

- 12/12. Ściana i wąski słupek w trzech przesunięciach przy 4, 22 oraz −8 m/s. Odbicie i wycofanie.
- 6/6. Dojazd pod kątem ±15°, ±35° i ±62°, hamowanie i odjazd.
- 4/4. Poślizg boczny w słupek lub ścianę z lewej oraz prawej.
- 4/4. Skręt spod ściany i płytkie zakleszczenie po obu stronach.
- 6/6. Przyspieszanie i hamowanie z ładunkiem, wjazd oraz zjazd po 7°, przejście na luźną nawierzchnię i krawężnik 11 cm.

Transport SH-038 sprawdzono przy dotychczasowym mocowaniu do paki. Pełna fizyka luzem pozostaje otwarta. Próby nie gwarantują wyeliminowania wszystkich możliwych zakleszczeń.

## Pomiar i ograniczenia

240 klatek nieruchomej kamery na alei przy 1920 × 1080. Średnio 90,3 FPS, p50 i p95 11,11 ms, p99 11,24 ms, CPU 11,44 ms, GPU 3,10 ms, przydzielone przez Unity 232 MiB, 9186 aktywnych transformacji. To krótka próbka z limitem 90 FPS. Nadal potrzebny pomiar całej trasy. Brak odsłuchu, testu internetowego i pełnych 30 minut z graczami. Dowody lokalne w katalogu obok projektu Playtest05, pliki baseline-visible.log, p1.log, p2.log, p3.log, server.log, guest.log i kadry PNG.

## Ocena wewnętrzna 0–10

| Obszar | Ocena i obserwacja |
|---|---|
| Grafika | 5 · puste elewacje w courtyard.png |
| Kierunek artystyczny | 6 · spójne miniatury, zbyt duża różnica między okładką a światem |
| Świat | 4 · obiekty na podwórku, nadal regularna siatka |
| Światło | 5 · cienie drzew, płaskie ściany w cieniu |
| Fizyka | 6 · 32 udane próby, sztywna paka |
| Sterowanie | 6 · test reakcji ruchu i FOV, brak pełnych prób ręcznych |
| Odczucia z gry | 4 · potwierdzony transport, niezweryfikowana przyjemność |
| Audio | 2 · synteza w kodzie, wszystko needs listening check |
| Cząsteczki | 1 · brak docelowych efektów kontaktu |
| Animacje | 5 · test 18 klipów, ograniczone chwyty |
| NPC | 4 · sześć spotkań, ograniczone reakcje |
| Rozgrywka | 5 · pełna dostawa i sprzedaż, liniowe zlecenia |
| Progresja | 3 · zegarek daje za duży zysk |
| UI i UX | 5 · czytelne suwaki, rozbudowane panele |
| Wydajność | 7 · dobra próbka z jednego miejsca |
| Stabilność | 6 · testy lokalne przeszły, krótki czas obserwacji |

## Narzędzia zgłoszone przez MCP

batch_execute, blender_bridge, debug_request_context, execute_code, execute_custom_tool, execute_menu_item, find_gameobjects, find_in_file, generate_audio, generate_image, generate_model, import_model, import_model_file, manage_animation, manage_asset, manage_build, manage_camera, manage_components, manage_editor, manage_gameobject, manage_graphics, manage_material, manage_packages, manage_physics, manage_prefabs, manage_probuilder, manage_profiler, manage_scene, refresh_unity, apply_text_edits, create_script, delete_script, validate_script, manage_script, manage_script_capabilities, get_sha, manage_scriptable_object, manage_shader, manage_texture, manage_tools, manage_ui, manage_vfx, read_console, run_tests, get_test_job, script_apply_edits, set_active_instance, unity_docs, unity_reflect.
