# Pinebay · szczegóły techniczne

Stan prac śledzimy w [głównej liście 100 zadań](QUALITY_ROADMAP.md). Poniższe numery opisują mniejsze próby odbioru.

**Najpierw ustaw ulicę z prefabów w Unity, potem przejedź nią z pełną paką.** Pierwszy odcinek łączy wyprzedaż przy garażu, zakręt na wzniesieniu i lombard Pine Pawn. To samo miejsce posłuży do sprawdzania narzędzi, jazdy, handlu i wspólnej gry.

[Wizja i pierwsze 30 minut](GAME_VISION.md) · [Kierunek artystyczny](ART_DIRECTION.md) · [Wyniki testów](QA_REPORT.md) · [Otwarte błędy](KNOWN_ISSUES.md) · [Stan do wznowienia](NEXT_SESSION.md)

Numery wersji porządkują pracę. Każdy punkt ma własny numer, żeby można było wrócić do niego po nagraniu uwag. Status zapisuj w głównej liście SH. Dodaj dowód z numerem wersji w raporcie QA. Prace częściowe, brak odsłuchu i testy wymagające ludzi opisuj oddzielnie. Zablokowany krok można pominąć do czasu rozwiązania problemu. Błąd niszczący zapis lub zatrzymujący grę ma pierwszeństwo przed dalszą rozbudową.

| Kolejność | Co ma się zmienić dla gracza lub twórcy | Rozdziały wymagań |
|---|---|---|
| 0.5 A · Edytor Pinebay | Układanie miasta w 2D z gotowych aut, budynków i wyposażenia | najnowsza prośba o edytor, 1, 14, 17, 18, 27, 31, 32, 36 |
| 0.5 B · Foundations | Pewny ruch, powrót do jazdy po stłuczce, stabilny przewóz | 4, 7, 23, 27, 28, 33, 37 |
| 0.6 · Pinebay | Rozpoznawalna dzielnica, różnice wysokości i światło | 2, 3, 16, 20, 24, 38 |
| 0.7 · Feel | Uderzenie, materiał i ciężar słychać i widać | 5, 6, 7, 19, 25 |
| 0.8 · Hustle | Pierwszy interes, naprawa, negocjacje, rozwój | 8, 12, 21, 22, 34, 35 |
| 0.9 · Friends | Wyraziste postacie, wspólne zadania, telefon i HUD | 9, 10, 26, 33, 39 |
| 1.0 · Demo | Sprawdzone pół godziny gry i powtarzalne wydanie | 12, 18, 22, 28, 37, 38, 39, 40 |
| Każda iteracja | Samodzielna praca, testy, poprawki, odzyskiwanie i dokumentacja | 11, 13–15, 17–18, 27–32 |

## 0.5 A · Pierwszy sprint. Edytor 2D i biblioteka prefabów

Cel testu dla twórcy gry jest prosty. Otwórz plan Pinebay, przeciągnij budynek oraz dwa auta, przestaw jedno z nich, cofnij zmianę, zapisz i uruchom grę. Całość ma być możliwa bez zmiany C# i ręcznego przepisywania współrzędnych.

- ✓ **01** Sprawdź dostępne narzędzia Unity MCP, połączenie z właściwą instancją, aktywną scenę, hierarchię i Console. W razie awarii zapisz przyczynę i wynik diagnostyki z Unity Editor lub narzędzia lokalnego.
- ✓ **02** Zabezpiecz źródła, pliki .meta, scenę, ustawienia i ostatnią działającą wersję. Oddziel testowy profil od zapisu gracza. Sprawdź możliwość odtworzenia checkpointu.
- ✓ **03** Uruchom wersję wyjściową. Odtwórz trasę Moving day → pickup → Pine Pawn. Zapisz kadry, czas klatek i problemy w sterowaniu, grze, audio, grafice i UI. Ustal, które elementy świata dziś powstają wyłącznie w Play Mode.
- ✓ **04** Sprawdź zakres kodu i licencję wskazanego [repozytorium](https://github.com/NexGenProjects/psu-360-beta-private-server). Zapisz decyzję o integracji. Gdy nie da się potwierdzić możliwości użycia, zbuduj potrzebne narzędzia w Unity we własnym zakresie.
- **05** Rozdziel zapis mapy, generowanie obiektów i kompilację. Powtórne przygotowanie projektu i dwa kolejne buildy zachowują ręczny obiekt, jego transformację i zmiany w scenie.
- ✓ **06** Wprowadź plan z góry w osiach X/Z. Zbliżenie, przesuwanie widoku, siatka i obrys zajmowanej powierzchni pozwalają ocenić przejazd auta między budynkami.
- **07** W trybie pracy 2D wstrzymaj renderowanie zbędnych widoków 3D w edytorze. Porównaj liczbę renderowanych klatek lub czas CPU/GPU w tym samym układzie okien. Zamknięcie, utrata widoczności, odświeżenie skryptów i wejście w Play Mode przywracają poprawny obraz. Sprawdź też drugie okno Scene.
- ✓ **08** Wygeneruj gotowe prefaby aut, budynków i rekwizytów. Sprawdź skalę, przód, punkt osadzenia, materiały, kolizję i nazwę. Przy drugim przebiegu generator wykorzystuje istniejące zasoby, zachowuje referencje oraz ręczne poprawki.
- ✓ **09** Dodaj katalog z kategoriami, filtrowaniem po nazwie i szybkim przejściem do pliku prefab. Łatwo odróżnić pojazd grywalny od zaparkowanej dekoracji i sklep z wnętrzem od fasady.
- **10** Obsłuż przeciąganie z katalogu i Project, obrót, przesuwanie, duplikowanie, kasowanie oraz Undo/Redo. Anulowanie przeciągania nie zostawia obiektu. Po ponownym otwarciu układ jest identyczny.
- **11** Ułóż pierwszy fragment ulicy z tego katalogu. Dodaj wejście, miejsce postojowe i wjazd na posesję. Powtórz test twórcy z początku sprintu w edytorze i sprawdź wynik w wersji Windows. Brak podwójnego spawnu i kolizji z niewidoczną starą zabudową.
- **12** Uruchom walidację mapy. Raport wskaże brakujący prefab, skrypt lub materiał, błędny collider, duplikat identyfikatora oraz zastawione wejście. Dodaj krótką instrukcję obsługi i sprawdź czas układania tej samej ulicy przed i po.

## 0.5 B · Foundations. Sterowanie, auto i ładunek

- **13** Odtwórz blokadę po stłuczce na prostej i przy skręcie. Zapisz bryłę, normalną kontaktu, prędkość, krok symulacji, wejście kierowcy i pozycję przed oraz po. Sprawdź warstwy kolizji, wykrywanie ciągłe, tarcie, masę i faktycznie użyty model zawieszenia.
- **14** Ustaw ruszanie, hamowanie, cofanie, skręt i reakcję przy kontakcie bokiem. Koło, narożnik oraz tył respektują przeszkody. Po lekkim otarciu można odjechać. Ręczne odzyskanie naprawdę zakleszczonego pojazdu sprawdza wolne miejsce.
- **15** Zautomatyzuj co najmniej 20 różnych prób z tabeli niżej. W raporcie podaj wynik każdego przypadku, brak przenikania i faktyczną możliwość odjechania. Powtórz awarie po każdej poprawce.
- **16** Przejedź po podjeździe, szczycie i uskoku z pustym i pełnym autem. Zbadaj kontakt czterech kół, przechył, tłumienie po lądowaniu, transfer obciążenia i różnicę między asfaltem a żwirem. Powtórz w obie strony i po zatrzymaniu na stoku.
- **17** Dopracuj ruch pieszy, rozruch, wyhamowanie, skok, schody, wejście do lokalu i wsiadanie od obu stron. Kamera nie przecina ścian. Po wyjściu obok słupa obie stopy stoją na wolnym terenie.
- **18** Ustaw czułość, FOV, siłę kołysania i drgań z możliwością wyłączenia. Pokaż przypisania klawiszy, przetestuj przywrócenie ustawień i zapis między uruchomieniami.
- **19** Na radiu, zegarku i wzmacniaczu sprawdź osobne chwyty, oglądanie z bliska, obrót, podanie, rzut, upuszczenie i odkładanie na półkę. Masa i rozmiar wpływają na ruch. Dłonie trafiają w uchwyty, model nie przecina ściany.
- **20** Załaduj przedmioty fizycznie na pakę. Porównaj hamowanie, slalom i uderzenie z ładunkiem luzem oraz zabezpieczonym. Przy zwykłej jeździe nic nie drży. Po ostrym manewrze zgubę można odzyskać, a sprzedaż obejmuje wyłącznie dowiezione sztuki.
- **21** Utrzymuj jeden stan przedmiotu na hoście. Dwa jednoczesne chwyty, wyjście pasażera, sprzedaż i ponowne dołączenie nie powielają przedmiotu ani pieniędzy. Sprawdź zapis w połowie transportu.
- **22** Wczytaj kopie zapisów v1, v2 i v3, w tym auto zaparkowane w miejscu nowej przeszkody. Sprawdź migrację działki, majątku, pojazdu i ładunku, bezpieczny zapis tymczasowy, przerwany zapis i powrót do poprzedniej kopii.

### Minimalny zestaw zderzeń do powtarzania

Każda komórka to osobna próba z wejściem kierowcy. Dla każdej zapisz prędkość początkową, kąt, przewidywany kierunek wyjazdu i wynik. Po kontakcie sprawdź odjazd sterowaniem bez użycia odzyskiwania. Oprócz tych prób sprawdź różne czasy klatki i auto w ruchu ulicznym.

| Przeszkoda | Powolny dojazd | Przy prędkości ulicznej | Ukośnie | Cofanie |
|---|---|---|---|---|
| Ściana | 01 przodem | 02 hamowanie | 03 ślizg po lewej | 04 tyłem |
| Wąski słup | 05 środkiem | 06 najwyższa prędkość | 07 prawy narożnik | 08 tylny narożnik |
| Zaparkowane auto | 09 zderzak | 10 w bok | 11 otarcie lusterkiem | 12 po łuku |
| Wjazd do bramy | 13 skręt na styk | 14 o filar | 15 kontakt przy skręcie | 16 wyjazd przez próg |
| Bariera na zakręcie | 17 dociśnięcie | 18 z pełną paką | 19 odbicie od końca | 20 cofanie wzdłuż |

## 0.6 · Pinebay. Jedna dzielnica od garażu po ladę

- **23** Zbuduj różnicę wysokości między garażem a handlem. Wytycz dłuższą bezpieczną drogę i skrót z ciasnym łukiem. Dodaj skarpę, łącznik pieszy, podjazdy, skrzyżowanie i zmienne szerokości ulic. Rondo umieść tam, gdzie rozdziela ruch.
- **24** Połącz teren, jezdnię, krawężniki, chodniki i fundamenty. Sprawdź każdy próg pieszo i z ładunkiem. Ulice, znaki, minimapa, trasy GPS, piesi i ruch pojazdów mają korzystać z tej samej geometrii.
- **25** Ułóż nieregularne pierzeje i działki. Daj graczowi punkty orientacyjne, park, przystanek, zaułek, parking oraz powód wejścia na podwórko. Przejdź do lombardu bez strzałki. Sprawdź widoczność ze środka ulicy i miejsca kierowcy.
- **26** Dokończ garaż i Pine Pawn. Rozdziel drzwi, witryny i ścieżkę klientów. Dodaj zaplecze, ślady działalności i przedmioty z czytelnym pochodzeniem. Wyeliminuj losowy łup na jezdni, lewitujące modele i puste pokoje.
- **27** Porównaj oświetlenie pośrednie, cienie, AO, odbicia, mgłę, tonemapping i korekcję barw w obecnym URP. Oceń koszt każdej zmiany. Sprawdź ulice, wnętrza, lampy i czytelność ekranu telefonu w południe, o zmierzchu i nocą.
- **28** Zróżnicuj niebo, chmury, wodę, trawę, skupiska drzew i ruch liści. Podziel widoki na plany. Zastąp ostre granice mapy skarpami, zabudową lub zatoką. Przejście w las i port ma być naturalne.
- **29** Profiluj przejazd przez granicę dzielnicy. Dobierz LOD, łączenie statycznych siatek, wyłączanie niewidocznych elementów i ładowanie fragmentów na podstawie pomiarów. Powrót zachowuje położenie łupu, NPC, ruch i stan sklepów.

## 0.7 · Feel. Co gracz widzi i słyszy przy każdym ruchu

- **30** Zbierz konkretne, licencjonowane nagrania z lokalnej biblioteki i uzupełnij braki. Priorytet mają silnik, kroki, uderzenia i drzwi. Zapisz braki i status odsłuchu w [inwentarzu](ASSET_INVENTORY.md). Wycofaj syntetyczne zastępstwa realnych odgłosów.
- **31** Skonfiguruj Audio Mixer z regulacją pojazdów, otoczenia, efektów, muzyki i UI. Sprawdź pętle, dynamikę, przejścia, tłumienie 3D, pogłos wnętrz, Dopplera, warianty, niewielkie zmiany wysokości tonu i limit równoczesnych źródeł.
- **32** Nagraj test zapłonu, biegu jałowego, przyspieszenia pod obciążeniem, zmiany biegu, hamowania i zgaszenia silnika. Oceń też toczenie, poślizg, zawieszenie, podwozie, klakson, drzwi, burtę i przesuwanie ładunku.
- **33** Rozróżnij kroki po asfalcie, drewnie, trawie, żwirze i metalu. Dodaj nagrania drzwi, szuflad, przeszukiwania, pakowania, podnoszenia i odkładania. Na trasie sprawdź przejścia ruch uliczny → sklep → port → las, wiatr, ptaki, fale, przemysł, rozmowy i deszcz za dnia i nocą.
- **34** Z jednego kontaktu wyprowadź reakcję pojazdu, kamery, ładunku, dźwięk i VFX. Porównaj plastik, szkło, drewno i metal przy trzech siłach uderzenia. Ciągłe otarcie nie uruchamia serii wybuchów. Ogranicz liczbę cząstek i wykorzystuj ponownie ich emitery.
- **35** Powiąż kurz, spaliny, ślady opon, dym, iskry, odpryski i wodę ze stanem auta i podłoża. Przy właściwych aktywnościach dodaj efekty deszczu, liści, kurzu we wnętrzach, kopania, połowu, naprawy i odkrycia rzadkiej rzeczy.
- **36** Dopasuj ruch dłoni do podniesienia telefonu, drzwi, paki i transakcji. Zsynchronizuj stuk, szelest pieniędzy, obsługę telefonu i potwierdzenie płatności z ruchem. Odsłuchaj sekwencję kilka razy w grze.

## 0.8 · Hustle. Pierwsze pieniądze i drugi interes

- **37** Przetestuj trzy początki opisane w [wizji](GAME_VISION.md). Darmowe zlecenie daje drogę wyjścia z bankructwa. Zakup w ciemno może przynieść stratę. Znajomość modelu może pomóc wybrać lepszą ofertę.
- **38** Wprowadź handel z wyprzedaży garażowej. Pokaż sprzedawcę, podpowiedzi o stanie i termin odbioru. Oględziny lub negocjacja zmieniają decyzję. Odrzucenie oferty pozostawia alternatywę.
- **39** Zróżnicuj wyceny Pine Pawn, Wave Records i kupca z ogłoszenia. Pokaż koszt naprawy, czas dojazdu i zysk po kosztach. Pozwól naprawić elektronikę, sprawdzić autentyczność biżuterii oraz odkryć historię towaru.
- **40** Usuń stałą drogę do fortuny przez odnawialny zegarek. Testuj wycenę Auremont przed i po ekspertyzie, podróbki, powtórki po północy, motelu i ponownym wczytaniu. Porównaj trzy strategie w wielu dniach. Odnotuj medianę zarobku i skrajne przypadki.
- **41** Doprowadź do pierwszej inwestycji w wyposażenie paki, narzędzia lub działkę Lot 07. Następne zlecenie powinno pokazać jej skutek. Sprawdź wpływ giełdy, banku i kasyna na tempo odblokowań oraz możliwość odzyskania płynności.
- **42** Dopracuj 30 przedmiotów. Każdy ma odmienną rolę, sylwetkę, stan i sposób obsługi. Przetestuj wagę, wymiary, wartość, naprawialność, popyt, markę i pochodzenie. Sprawdź losowe okazje w opuszczonych lokalach i u mieszkańców.

## 0.9 · Friends. Mieszkańcy, wspólnicy i interfejs

- **43** Dopasuj jedną postać i ubranie do lokalnych klipów UAL. Oceń postój, chód, siadanie, telefon i noszenie kartonu. Skontroluj pozycję stóp, kolana, dłonie, przenikanie, wzrok, gestykulację i przejścia. Dopiero potem rozszerz sylwetki, twarze, fryzury i stroje robocze.
- **44** Nadaj mieszkańcom miejsca pracy, codzienne trasy i reakcje na gracza, stłuczkę oraz spadający towar. Skontroluj przejścia dla pieszych, ustępowanie aut, kolejkę przy ladzie i miejsce wokół wózka Raya. Powtórz na hoście i u gościa.
- **45** Zbuduj wspólny transport ciężkiego przedmiotu, asekurację na wzniesieniu i możliwość oddzielnych zakupów. Rozwiąż podróż czterech osób przy dwóch miejscach w pickupie. Każde zadanie ma wariant solo.
- **46** Dodaj czytelną historię wydatków ekipy, uprawnienia do dużych zakupów i zabezpieczenie działki przed przypadkową rozbiórką. Sprawdź konflikt zakupu, spóźnione dołączenie, rozłączenie z przedmiotem, opóźnienie, zamknięcie hosta i różne wersje klientów.
- **47** Uprość HUD i menu pauzy. Zachowaj widok na twarz rozmówcy, dłonie i towar. Pokaż krótkie powiadomienia z kwotą, ikoną i przyczyną. Ekwipunek ma pozwalać rozpoznać rzecz bez czytania nazwy.
- **48** Doprowadź telefon do pełnej ścieżki Marketplace → wiadomość → mapa → oględziny → płatność → historia. Połącz kontakty, bank, zlecenia, ogłoszenia i informacje o towarze. Sprawdź cofanie, zmianę rozmiaru UI i ekran 720p, 1080p oraz ultrapanoramiczny.
- **49** Rozegraj sesję na dwóch osobnych komputerach i z pełną ekipą. Porównaj przepływ pieniędzy, pozycje, animacje oraz zawartość paki po każdej zmianie kierowcy. Zachowaj odrębne wyniki testu dwóch procesów na jednym komputerze.

## 1.0 · Demo i gotowość do dalszej rozbudowy

- **50** Daj nowym graczom 30 minut bez instruktażu. Zapisz czas pierwszej decyzji, kursu, zysku i inwestycji. Zapytaj, co zapamiętali i co chcieliby zrobić jeszcze raz. Powtórz solo i w kooperacji po usunięciu najczęstszych blokad.
- **51** Wykonaj pełną regresję obejmującą fizykę, dostępność lokali, handel, trzy zlecenia, budowę, kasyno, zapis, sieć, grafikę i audio. Napraw błędy uniemożliwiające dalszą grę. Powtórz trasę na czystym profilu i po migracji.
- **52** Zmierz dłuższą trasę na docelowym sprzęcie. Przetestuj wahania czasu klatek podczas wczytywania, noc, ruch, VFX i powrót do miasta. Potwierdź lub wyklucz osiągnięcie celu wydajności.
- **53** Dołącz działające Credits / Third-Party Assets, oryginalne licencje i instrukcję. Zweryfikuj źródła każdego użytego modelu, klipu, dźwięku, kroju i zależności w [rejestrze](THIRD_PARTY_LICENSES.md). Usuń z paczki pliki robocze.
- **54** Przygotuj lokalną, wersjonowaną paczkę Windows, sprawdź instalację w czystym folderze i start bez edytora. Oddziel przyszłe usługi Steam od podstawowej gry. Spisz decyzje o zaproszeniach, osiągnięciach, zapisie w chmurze i konfliktach zapisów. Publikacja wymaga osobnej zgody.
- **55** Rozszerzaj sprawdzone rozwiązania kolejno na sąsiednie rejony. Każda nowa aktywność dostaje własny powód powrotu, koszt, ryzyko, kupca i scenariusz współpracy. Kandydatami są złomowisko, aukcja magazynu, połów, kolekcje i własny sklep.

## Kontrola po każdej większej zmianie

1. **Zanim zaczniesz** przeczytaj [zasady projektu](AGENTS.md), najnowszy raport i listę usterek. Sprawdź Unity MCP, zabezpiecz pracę i odtwórz problem. Zmierz wersję wyjściową.
2. **Wybierz poprawkę** o największym wpływie na gracza. Użyj dostępnych zasobów. Sprawdź pochodzenie, uprawnienia komercyjne, zgodność z URP i prefab przed importem. Omiń paczki o niejasnych prawach. Zapisz konkretne braki i kontynuuj pozostałe prace. Bez zakupów, publikowania, wysyłania prywatnych danych i uruchamiania obcych skryptów.
3. **Po zmianie** uruchom grę, przejdź tę samą trasę, porównaj kadry z perspektywy gracza, sprawdź Console i log gracza. Użyj automatycznych prób na testowym profilu. Sprawdź ręcznie wrażenia z gry i odsłuch. Zapisz osobno rzeczy sprawdzone, częściowe i niezweryfikowane.
4. **Zmierz wydajność** na powtarzalnej trasie, po rozgrzaniu, przy tej samej rozdzielczości i ustawieniach. Zapisz czas trwania, sprzęt, FPS, czas klatki typowy i w najwolniejszym 1%, CPU, GPU, pamięć, aktywne obiekty i momenty przycięć. Celem jest stabilne 60 FPS w 1920 × 1080 na sprzęcie klasy RTX 4060 Ti, około 16,7 ms na klatkę. Brakujące pomiary oznacz wprost.
5. **Oceń 0–10** grafikę, kierunek artystyczny, świat, światło, fizykę, sterowanie, odczucia z gry, audio, cząstki, animacje, NPC, rozgrywkę, progresję, UI/UX, wydajność i stabilność. Do każdej oceny dodaj obserwację lub wynik. Zostaw puste pole przy braku danych. Wewnętrzny cel to 9/10. Zapisz następną poprawkę słabszego obszaru.
6. **Napraw regresje i powtórz test.** Odnotuj wersję, zapis, kroki, oczekiwanie, wynik, dowód i ograniczenia. Zaktualizuj raport, otwarte problemy, braki i najbliższy krok. Utwórz kolejny checkpoint i przejdź do następnej poprawki.
