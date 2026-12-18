# Następna sesja · 0.5 Foundations

**0.6 UI:** nowe komponenty w Assets/Scripts/StreetUI.cs (Decal, KeyCap, Hint, Choice, Dialogue, Shade, CashCorner), rozmowy i ekran wymiany w Counter.cs. Build trafia do SideHustle-0.6-Windows, zrzuty do Playtest06. Następny krok UI: wnętrza aplikacji telefonu, kasyno, zmiana klawiszy, test klawiatury na żywo.

**Zacznij od [QUALITY_ROADMAP.md](QUALITY_ROADMAP.md).** Zachowuj stałe numery SH-001–100. Odhaczaj wyłącznie zakończone zadania po sprawdzeniu dowodu. Częściowe oznaczaj W TOKU. Przelicz podsumowanie i aktualizuj [QA](QA_REPORT.md) oraz [problemy](KNOWN_ISSUES.md) przy każdym etapie.

1. Sprawdź Git, Unity MCP i stan sceny Pinebay. Kod 91e354f, baza v0.4. [Instrukcja edytora](EDITOR_2D.md). Mapa ma 2262 wpisy, w tym 12 z Depot.json i krzew przesunięty ręcznie. Nie generuj jej od zera.
2. W 0.5 zmieniono obsługę kontaktu, nachylenia, ładunku, sterowanie, ustawienia i Credits. Przeszło 112 prób solo, w tym 32 jazdy, oraz 12 kontroli na dwóch procesach localhost. Nie było odsłuchu ani testów z ludźmi.
3. **SH-025**. Zbuduj próbę całkowitej blokady i ręcznego odzyskania pickupa z bezpiecznym sprawdzeniem miejsca. Zostaw aktualną korektę zwykłych otarć. Następnie **SH-026–029**. Zacznij od radia, chwytu, odkładania, rzutu i luźnego transportu. Sprawdź stan hosta, gościa, zapis i sprzedaż.
4. Powtórz test krawężnika, dodaj bramę, zaparkowany samochód i podjazd z pełną paką. Sprawdź suwaki po restarcie. Potem uzupełnij podwórko o ruchome stoisko i popraw ekonomię zegarka przy SH-077.
5. Potrzebne są nagrania silnika, kontaktu, kroków i otoczenia. [Inwentarz](ASSET_INVENTORY.md) zawiera priorytety. Nie pobieraj ponownie już dostępnych modeli. Plików gry i katalogu MODELE Z NETA nie dodawaj do repozytorium jako luźnych paczek.
