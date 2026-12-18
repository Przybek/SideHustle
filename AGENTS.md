# Side Hustle / Pinebay

Unity 6000.3.2f1, URP, Windows x64. Rozmawiamy po polsku. Teksty dla gracza po angielsku, ceny w USD, fikcyjne marki.

1. QUALITY_ROADMAP.md jest główną listą 100 wymagań właściciela. Przed pracą przeczytaj NEXT_SESSION.md, KNOWN_ISSUES.md i aktywny krok. Po każdej zmianie oznacz odnośne SH jako gotowe po teście, częściowe lub otwarte. Zachowaj numery, zaktualizuj liczniki, dopisz dowód do QA_REPORT.md. Sprawdź git status oraz punkt przywracania. Zachowaj pracę właściciela, stare buildy, zapis i ręcznie ustawione elementy świata.
2. Użyj lokalnego Unity MCP. Odczytaj instances, custom-tools, editor/state, project/info, aktywną scenę i Console. Sprawdź ścieżkę projektu i isDirty. Nie zamykaj sceny ze zmianami. W razie awarii zdiagnozuj transport, zapisz ograniczenie i wykorzystaj Editor Tools oraz grę testową.
3. Uruchom poprzednią wersję z --playtest, obejrzyj kadry, ustal problem, sprawdź zależności i zaprojektuj test. Izoluj katalog testowy od zapisów użytkownika. Przy zmianach fizyki sprawdź sterowanie i konsolę po kompilacji, a potem wykonaj próby w grze.
4. Najpierw pracuj na małym fragmencie mapy. Używaj Pinebay 2D i istniejących prefabów. Nie zastępuj ręcznej kompozycji nowym losowaniem. Po edycji zbadaj kolizje, dojścia, wpływ na rozgrywkę i wczytanie starszego zapisu. Sprawdź zgodność hosta i gościa.
5. Każdy istotny etap kończ porównaniem przed i po, pomiarami, naprawą regresji i powtórką testu. Odnotuj zakres oraz niewykonane próby w QA_REPORT.md, KNOWN_ISSUES.md, NEXT_SESSION.md i na liście kroków. Odróżniaj odczyt logu, ocenę obrazu, odsłuch oraz sesje z ludźmi.
6. Korzystaj z lokalnych zasobów i potwierdzonych licencji komercyjnych. Utrzymuj ASSET_INVENTORY.md, THIRD_PARTY_LICENSES.md, oryginały licencji i Credits. Przed importem sprawdź źródło, skalę, pivot, materiały, cienie, animacje, kolizje i koszt. Bez losowych skryptów, pobierania prywatnych danych ani omijania logowania.
7. Decyzje projektowe podejmuj samodzielnie w ramach GAME_VISION.md i ART_DIRECTION.md. Twórz lokalne checkpointy. Wydatki, udostępnianie zawartości projektu, push do publicznego repozytorium i publikacja wymagają polecenia właściciela.
