# Otwarte problemy · Pinebay 0.8

Numery odnoszą się do [głównej checklisty](QUALITY_ROADMAP.md). Pełna lista odłożonej pracy jest w [LATER.md](LATER.md).

- **SH-019–024, 037–039**. Pickup jest kinematyczny z pionowym zawieszeniem. Na skrzyżowaniach zostaje czasem kolejka 2–3 aut. Ruch uliczny ignoruje światła, zaparkowane auta nie przesuwają się po uderzeniu, w ruchu nie ma radiowozów. Głowa kierowcy przebija dach pickupa.
- **SH-029–033**. Głowy dwóch osób lekko się przenikają, gdy na siebie napierają. Paka ma ograniczoną liczbę gniazd.
- **SH-034, 041–059**. Pinebay 2D nadal edytuje tylko starszą warstwę (2262 wpisy). Stoiska wyprzedaży są w środku za ciemne, plac startowy jest pusty. Zachodnie ulice czekają na wyposażenie.
- **SH-060–069**. Wszystkie dźwięki są liczone w kodzie i mają status **needs listening check**. AudioChecks() przeszedł (23 PASS), ale to pomiar, nie odsłuch. Najpierw posłuchać: beknięcie, chichot, kichnięcie, gdakanie.
- **SH-070–083**. Lokale z dochodem nie mają minigier. Balans wielu godzin i targowanie na wyprzedażach niezmierzone. Test latającego suma czasem nie trafia w gracza (losowa fizyka).
- **SH-084–100**. Brak zmiany klawiszy i obsługi ekranów innych niż 16:9. Co-op do 4 osób działa w sieci lokalnej, bez internetu. Głos i krótkofalówka nie były sprawdzone na dwóch komputerach.
- **Edytor**. Po ponownym uruchomieniu Unity wtyczka MCP nie wstaje sama. Trzeba uruchomić jej serwer z okna wtyczki.
- **Wspólne modele**. W otwartych miejscach tracą do około 0,1 ms na klatkę, zyskują w gęstych. Wyłączenie z dzielenia idzie przez wewnętrzny komponent Unity szukany po nazwie (Shared.cs). Gdy go zabraknie, wszystko jest dzielone, a test draws to zgłosi.
- **Wejście gościa**. Gość, którego komputer ładuje miasto dłużej niż 7 s, zostaje rozłączony i musi wejść drugi raz.
