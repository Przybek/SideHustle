# Otwarte problemy · Pinebay 0.11

Numery odnoszą się do [głównej checklisty](QUALITY_ROADMAP.md). Pełna lista odłożonej pracy jest w [LATER.md](LATER.md).

- **SH-019–024, 037–039**. Pickup jest kinematyczny z pionowym zawieszeniem. Kolejka na skrzyżowaniu (0,0) pojawiła się w 1 z 3 pełnych przebiegów części cars przed ostatnią poprawką. Auta zablokowane ponad 11 s teraz omijają się nawzajem. Przyczyna nie została jednoznacznie ustalona.
- **SH-029–033**. Głowy dwóch osób lekko się przenikają, gdy na siebie napierają. Paka ma ograniczoną liczbę gniazd. Chodu i rąk nie ocenił jeszcze żaden gracz.
- **SH-034, 041–059**. Pinebay 2D nadal edytuje tylko starszą warstwę (2262 wpisy). Stare centrum jest płaskie.
- **SH-060–069**. Wszystkie dźwięki są liczone w kodzie i mają status **needs listening check**. AudioChecks() to pomiar, nie odsłuch. Najpierw posłuchać: beknięcie, chichot, kichnięcie, gdakanie.
- **SH-070–083**. Aukcje: licytacja jest liczona u osoby, która licytuje, host sprawdza cenę i portfel. Zdjęcie ocenia komputer osoby z aparatem, host sprawdza, czy temat naprawdę tam był. Zdjęcia, holowanie, aukcje i wspólna piątka nie były próbowane z prawdziwym gościem. Zmiana za ladą jest lokalna: znajomy widzi wypłatę, ale nie klientów i nie może pomóc. Balans wielu godzin i targowanie na wyprzedażach niezmierzone.
- **SH-084–100**. Brak zmiany klawiszy i obsługi ekranów innych niż 16:9. Co-op do 4 osób działa w sieci lokalnej, bez internetu. Głos i krótkofalówka nie były sprawdzone na dwóch komputerach.
- **Edytor**. Po ponownym uruchomieniu Unity wtyczka MCP nie wstaje sama. Trzeba uruchomić jej serwer z okna wtyczki.
- **Wspólne modele**. W otwartych miejscach tracą do około 0,1 ms na klatkę, zyskują w gęstych. Wyłączenie z dzielenia idzie przez wewnętrzny komponent Unity szukany po nazwie (Shared.cs). Gdy go zabraknie, wszystko jest dzielone, a test draws to zgłosi.
- **Wejście gościa**. Gość, którego komputer ładuje miasto dłużej niż 7 s, zostaje rozłączony i musi wejść drugi raz.
