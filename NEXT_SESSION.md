# Następna sesja · 0.7.1

**Bieżąca wersja** ma UI 0.7 i obsługę przedmiotów, pasów i holowania z SH-025–028. Build w `../SideHustle-0.7.1-Windows`, ZIP `../Side-Hustle-0.7.1-Win64.zip`, testy w `../Playtest071`. W LAN obaj gracze muszą mieć 0.7.1. Zachowano format zapisu v3. Skróty opisuje [PLAY.txt](PLAY.txt).

**0.7 UI według makiet właściciela:** zestaw komponentów w Assets/Scripts/Toon.cs (paleta, Slab, ToonBtn, Chip, Tile, KeyBar, Header z zakładkami, naklejka gotówki, rozmyte tło). Telefon i aplikacje w PhoneUI.cs, plecak i ekrany wymiany (Stash) w Counter.cs, dialogi i pauza w StreetUI.cs, Gigs w NeighborJobs.cs, mapa w Atlas.cs, ustawienia i Credits w Comfort.cs. Fonty Rubik (Display/Rounded) mają usunięty kerning, bo Unity go psuło. Nie podmieniaj ich na oryginały. Klawisze hubu: Tab telefon, I plecak, M mapa, J zlecenia, L dziennik. Licencje trafiają do Licenses/. Następne kroki UI: test klawiatury i myszy na żywo, Contacts, reakcje NPC w rozmowie, zmiana klawiszy, proporcje inne niż 16:9.

**Zacznij od [QUALITY_ROADMAP.md](QUALITY_ROADMAP.md).** Zachowuj stałe numery SH-001–100. Odhaczaj wyłącznie zakończone zadania po sprawdzeniu dowodu. Częściowe oznaczaj W TOKU. Przelicz podsumowanie i aktualizuj [QA](QA_REPORT.md) oraz [problemy](KNOWN_ISSUES.md) przy każdym etapie.

1. Sprawdź Git, Unity MCP i stan sceny Pinebay. Baza sprzed mechanik 0.7.1 to 9dd0de0. [Instrukcja edytora](EDITOR_2D.md). Mapa ma 2262 wpisy, w tym 12 z Depot.json i krzew przesunięty ręcznie. Nie generuj jej od zera.
2. Ostatnie testy to 174 PASS solo i po 11 PASS dla hosta i gościa na jednej maszynie. Uruchom poprzedni build z --playtest. Obejrzyj inspect-radio, shelf, secured, drive i courtyard. Nie nadpisuj dowodów 0.7.1.
3. **SH-029–033 i 037–039.** Przetestuj przy różnym FPS kolizje przedmiotów z ruchem ulicznym, ciasne przejścia, celowanie przy ścianie i przekazanie przedmiotu między graczami. Popraw animacje dłoni, drzwi i wsiadania. Sprawdź suwaki po restarcie na odrębnym profilu. Zbadaj holowanie przez gościa oraz opóźnienia na dwóch komputerach.
4. **SH-074–077.** Następna okazja zarobku to planowana wyprzedaż na podwórku. Zadbaj o własną trasę, czas i ryzyko zakupu. Losowanie zegarka zmieniono już w 0.6. Sprawdź balans dłuższej sesji.
5. Potrzebne są nagrania silnika, kontaktu, kroków i otoczenia. [Inwentarz](ASSET_INVENTORY.md) zawiera priorytety. Nie pobieraj ponownie już dostępnych modeli. Plików gry i katalogu MODELE Z NETA nie dodawaj do repozytorium jako luźnych paczek.
