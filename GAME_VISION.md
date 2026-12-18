# Side Hustle · Wizja gry

**Kupiliśmy graty po zamkniętym klubie. Wzmacniacz jest coś wart, ale nie mieści się pod roletą paki. Kto biegnie po pasy, a kto zostaje i zagaduje właściciela?**

Side Hustle to gra z perspektywy pierwszej osoby o szukaniu okazji i rozkręcaniu własnego interesu w amerykańskim Pinebay. Grasz solo albo w ekipie do czterech osób. Angielskie dialogi, ceny w USD, fikcyjne marki. Na początku masz trochę gotówki, używanego pickupa i kilka kontaktów. Z czasem kupujesz narzędzia, ziemię, warsztat i dostęp do lepszych okazji.

Ten dokument opisuje docelowe doświadczenie. [Plan prac](QUALITY_ROADMAP.md) pokazuje kolejność wdrażania, a [raport QA](QA_REPORT.md) zawiera wyniki dla konkretnych wersji.

## Za co gracz ma polubić Pinebay

1. **Potrafię zauważyć okazję.** Sprzedawca twierdzi, że wzmacniacz nie działa. Brak bezpiecznika jest wskazówką. Trzeba jeszcze sprawdzić, czy wnętrze nie było zalane. Ciekawość i doświadczenie zmieniają wynik transakcji.
2. **Towar jest naprawdę w moich rękach.** Mogę obrócić sprzęt, sprawdzić tabliczkę, postawić go na ladzie i zobaczyć, ile miejsca zabierze w aucie. Tańszy i lżejszy przedmiot czasem daje większy zysk z jednego kursu.
3. **Znam drogę na skróty.** Do lombardu jest bliżej stromą ulicą. Dłuższy objazd oszczędzi delikatną elektronikę. Przy zamykającym się sklepie decyzja robi się trudniejsza.
4. **To nasza wspólna historia.** Jedna osoba sprawdza ofertę, druga ładuje towar, ktoś inny jedzie po części. Wspólny budżet daje powód do rozmowy. Solo tę samą robotę można wykonać w kilku kursach lub z pomocą wózka.
5. **Każdy większy zakup zmienia kolejny dzień.** Pasy pozwalają przewieźć więcej. Stół roboczy obniża koszt napraw. Własny garaż daje miejsce na przechowanie rzeczy do dnia, w którym pojawi się lepszy kupiec.

**Pętla gry** · Znajdź okazję → obejrzyj towar → wybierz, co bierzesz → zapakuj i przewieź → wyceń lub napraw → sprzedaj albo zatrzymaj → zainwestuj → zdobądź dostęp do kolejnej okazji.

## Próba pierwszych 30 minut

Poniższe czasy służą do obserwacji podczas testu. Gracz może zmienić kolejność, zignorować telefon albo spędzić kilka minut na sprawdzaniu fizyki. Zegar nie wymusza przejścia dalej.

| Minuty | Co wydarza się w świecie | Decyzja gracza | Po czym poznamy, że to działa |
|---|---|---|---|
| 0–2 | Otwarty garaż, odjeżdżający van, Ray przy wózku, obok własny pickup. Właściciel wystawia sprzęt. | Pogadać, podejść do stołu czy najpierw sprawdzić auto? | Szybko dostaje kontrolę. Sam rozpoznaje okazję i swoje auto. |
| 2–5 | Na stole radio z urwanym pokrętłem. Za nim wzmacniacz z klubu. Ray potrzebuje dostawy. | Wziąć darmowe radio, kupić zestaw w ciemno czy zarobić za kurs? | Bierze rzecz do ręki i potrafi powiedzieć, co ryzykuje. |
| 5–10 | Skrzynia ze sprzętem zajmuje prawie całą pakę. Sprzedawca ma pasy. | Zabezpieczyć ładunek, zaryzykować skrót albo rozdzielić towar? | Każdy widzi stan załadunku. Pomyłkę da się odwrócić. |
| 10–15 | Pine Pawn płaci od ręki. Wave Records lepiej wycenia sprawny sprzęt muzyczny. | Wziąć gotówkę czy poświęcić czas i pieniądze na sprawdzenie sprzętu? | Gracz wie, ile dostał i dlaczego. Pierwsza wypłata otwiera kolejny wybór. |
| 15–20 | Kupiec szuka konkretnego modelu. Po zdjęciu tylnej osłony widać ślady wcześniejszej naprawy. | Zlecić diagnozę, naprawić, sprzedać taniej albo zadzwonić do kupca? | Gracz sam wybiera następny cel. Ma zdarzenie, które warto opowiedzieć. |
| 20–30 | Na Lot 07 widać miejsce pod warsztat. Na telefon przychodzi oferta odbioru z magazynu. | Odłożyć na działkę, kupić wyposażenie czy przeznaczyć gotówkę na kolejną partię? | Potrafi wyjaśnić korzyść z inwestycji i ma plan następnego wyjazdu. |

## Jak sprawdzić, czy wybory mają sens

**Trzy różne początki na tym samym układzie świata**

| Podejście | Co zyskuje | Co traci | Ryzyko dla projektu |
|---|---|---|---|
| Kurs dla Raya | Pewne pieniądze bez wkładu | Czas i możliwą okazję w garażu | Powtarzalne dostawy wypierają handel. |
| Wyprzedaż w ciemno | Szansę na rzadki sprzęt i duży zysk | Budżet, miejsce na pace i koszt diagnozy | Losowanie decyduje o wszystkim, oględziny są zbędne. |
| Radio za darmo, potem naprawa | Pierwsze doświadczenie z wyceną i odbudową rzeczy | Mniejszy przychód i konieczność znalezienia części | Bezpłatna rzecz pojawia się w nieskończoność. |

Dla każdej drogi zapisujemy czas do pierwszej wypłaty, pozostałą gotówkę, wynik po kosztach, liczbę kursów, wybór drugiej okazji i moment zakupu ulepszenia. Porównujemy wiele dni oraz identyczne warunki startowe solo i w grupie. Gdy jedna strategia wygrywa bez względu na stan przedmiotu, odległość i popyt, wracamy do cen lub dostępności.

### Przykład kontrolny dla balansu

W [TownState.cs](Assets/Scripts/TownState.cs) w wersji 0.4 start to $200, działka kosztuje $800, a niesprawdzony Auremont ma cenę $2,500. W puli Ranger cabin zegarek ma stałe miejsce. Jedna wizyta wystarcza do pokrycia ponad trzykrotności ceny działki. To ważniejszy problem ekonomii niż liczba dostępnych towarów.

Docelowy Auremont Mariner za $15,000–$40,000 pozostaje rzadkim wydarzeniem. Grawer, dokumenty zakupu i stan koperty pomagają ocenić ryzyko. Kupiec oferuje ostrożną kwotę za egzemplarz bez ekspertyzy. Podróbka ma jawną, niewielką wartość po sprawdzeniu. Próba ponownego wczytania, przespania nocy lub przekazania rzeczy drugiemu graczowi zachowuje tożsamość tego egzemplarza.

### Reguły wspólnej gry

- Host rozstrzyga, kto trzyma konkretny przedmiot, czy transakcja zaszła i gdzie znajduje się pojazd. Po ponownym połączeniu ekipa widzi zgodne saldo i stan ładunku.
- Każdy widzi kwotę i autora wydatku. Właściciel świata kontroluje większe zakupy, rozbiórkę i dostęp do wspólnych pieniędzy w kasynie. Gość wraca do własnego zapisu bez utraty majątku.
- Przy dwóch miejscach w kabinie sprawdzamy podział zadań na miejscu i w trasie. Jeśli dwie osoby spędzają większość kursu na czekaniu, zmieniamy wariant transportu.
- Kosztowna pomyłka ma zostawiać wyjście. Gdy portfel jest pusty, dostępne są dostawa, drobny odzysk lub naprawa za robociznę. Lucky Gull, bank i giełda obracają wyłącznie fikcyjną walutą.

## Co otwiera kolejny etap

Pierwszym sprawdzianem jest jedna dzielnica, jeden pickup, jeden lombard i 30 rozpoznawalnych przedmiotów. Liczy się chęć wykonania następnego kursu po pierwszych 15–20 minutach. Każdy dodatkowy rejon ma zmienić przynajmniej jedną decyzję gracza.

- **Old Town i South End** dają natychmiastową sprzedaż, wyspecjalizowanych kupców, małe zlecenia i kontakty.
- **Oak Heights** kusi wyprzedażami na stromych podjazdach, działką i warsztatem.
- **West Docks i strefa przemysłowa** oferują duże partie towaru, złom, naprawy, magazyny i ryzyko zakupu zamkniętego boksu.
- **Nabrzeże oraz Pine Woods** dają odpoczynek, połów, zagubione przedmioty i ukryte miejsca do odkrycia.
- **Downtown** skupia bank, kupców dóbr luksusowych i kasyno Lucky Gull. Wieżowiec może mieć dostępny tylko dopracowany parter.

O rozbudowie decyduje obserwacja graczy. Po sesji zapytaj, co by kupili za następne $200, którą drogę wybrali i którą historię opowiedzieliby znajomemu. Zapisz miejsca, gdzie nie wiedzieli, co robić, lub pracowali według jednego schematu.
