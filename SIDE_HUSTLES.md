# Side Hustle: projekt pełnej gry

Dokument roboczy od wersji 0.8. Status każdej pozycji: **[0.8]** wchodzi w tej wersji, **[dalej]** zaprojektowane, jeszcze bez kodu.
Stan rzeczywisty po testach jest zawsze w QA_REPORT.md i QUALITY_ROADMAP.md.

## Zdanie, które rozstrzyga spory

Do czterech znajomych mieszka w starej przyczepie i próbuje się dorobić wszystkim naraz. Każdy pomysł na zarobek jest osobną zabawą,
każdy może się efektownie wywalić, a wywrotka jest śmieszniejsza niż sukces.

Trzy zasady:

1. **Rzeczy są fizyczne.** Towar leży na pace, niedźwiedzia trzeba dociągnąć, kumpel wypada na wyboju. Nic nie dzieje się wyłącznie w tabelce.
2. **Świat jest poważny, ludzie nie.** Nazwy, szyldy i ceny wyglądają wiarygodnie. Humor robią postacie, ruch i konsekwencje.
3. **Hustle się zazębiają.** Pickup z wraków wozi zwierzynę, magazyn trzyma towar z wyprzedaży, kawa pozwala dowieźć nocne zamówienie.

## Czego uczą inne gry

Źródło: opisy na Steamie i najwyżej ocenione recenzje graczy (grudzień 2026) How to Fish, Schedule I, RV There Yet?, do tego PEAK i R.E.P.O.
Bierzemy zasady, nie postacie, nazwy, mapy ani wygląd.

| Co mówią gracze | Co z tego robimy | Status |
|---|---|---|
| Najlepsze historie to wywrotki, nie wygrane | omdlenia, wypadanie z auta, ucieczka przed niedźwiedziem, kumpel budzi cię plaskaczem | [0.8] |
| Broń przy spokojnym zajęciu jest śmieszna sama z siebie | polowanie z dowolną bronią, także kijem i pickupem | [0.8] |
| Mnożnik za popisowy strzał trzyma przy grze | premia za strzał w skoku, z jadącego auta i z daleka | [0.8] |
| "Wygrałem wszystko i przegrałem na czerwonym" | kasyno przyjmuje duże stawki, a strata boli całą ekipę | jest |
| Rzadkie warianty zbiera się godzinami | rzadkie okazy zwierząt i ściana trofeów w domu | [0.8] okazy, [dalej] ściana |
| Papierosy, piwo i leki z efektem ubocznym to pół zabawy | każda używka coś daje i coś psuje | [0.8] |
| W kamperze jeden prowadzi, reszta czeka | pasażerowie strzelają, palą, pilnują radia i ładunku, jadą na pace | [0.8] |
| Późna gra to klikanie po więcej pieniędzy bez powodu | nowe hustle zmieniają sposób gry, a pasywny dochód wymaga decyzji | [0.8] częściowo |
| Zjedzone zapisy i znikające przedmioty to najgorsza rzecz | broń, towar, zwierzyna i auta są w zapisie, kopia przed każdym zapisem | [0.8] |
| Obcy wchodzą do prywatnej gry | sesja tylko z PIN-em hosta | jest |
| Zbyt lekkie auto i rzeczy bez wagi | masa ładunku wpływa na jazdę, zawieszenie dobija | [0.8] |
| Solo bywa nudną logistyką | każda praca da się zrobić samemu, we dwóch jest szybciej | [0.8] |

## Rytm doby

- Doba trwa 24 minuty (1 godzina gry = 60 s). **[0.8]**
- Licznik czuwania rośnie co godzinę. 0-16 h norma, 16-24 h ziewanie i wolniejszy sprint, 24-36 h chwianie i potknięcia, 36-48 h mikrosny, 48 h utrata przytomności: rachunek za karetkę i utrata towaru przy sobie. **[0.8]**
- Łóżko: wybór od 1 do 12 godzin, podgląd godziny pobudki i tego, ile zmęczenia zejdzie. W co-opie każdy melduje się przy łóżku, a liczbę godzin zatwierdza host. **[0.8]**
- Kawa z automatu odejmuje 4 h zmęczenia, energetyk 7 h i daje krótki zryw. Każda kolejna porcja przed snem działa słabiej, po trzeciej trzęsą się ręce. **[0.8]**
- Różne hustle żyją o różnych porach: wyprzedaże rano, sklepy w dzień, zamówienia i zwierzyna o zmierzchu, policja nocą. **[0.8]**

## Hustle

| Hustle | Pętla | Ryzyko i śmiech | Status |
|---|---|---|---|
| Handel rzeczami | znajdź, oceń, napraw, sprzedaj | podróbki, wypadanie z paki | jest |
| Wyprzedaże garażowe | negocjuj, zanim ktoś wykupi | tłumaczenie się sprzedawcy | jest |
| Zioło | sadzenie, podlewanie, pakowanie, ulica i zamówienia | donos, przeszukanie, pościg | [0.8] |
| Wraki | kup, zaholuj, wymień części, sprzedaj | hol zarzuca na zakrętach | [0.8] |
| Kłusownictwo | wytrop, powal, dociągnij, wrzuć na pakę, sprzedaj | niedźwiedź oddaje | [0.8] |
| Nieruchomości | dom z większą uprawą, magazyn, lokale z dochodem | czynsz i drobne awarie | [0.8] |
| Lokale z dochodem | automaty z napojami, pralnia, myjnia, budka z jedzeniem: dowoź towar, wybieraj gotówkę | puste półki nie zarabiają | [0.8] dochód, [0.9] zmiana za ladą: minuta, kolejka, cztery rzeczy do podania, seria i napiwki |
| Zdjęcia do gazety | aparat pod P, trzy tematy dziennie z 24, gwiazdki za kadr, lepsze ujęcie dopłaca różnicę, znajomy przy temacie +25% | niedźwiedź płaci najwięcej z bliska | [0.10] |
| Holowanie na zlecenie | naprawa na miejscu za połowę albo hol do Keller Motors z właścicielem na dachu | każdy wstrząs −8%, spadający właściciel to połowa stawki | [0.10] |
| Aukcje magazynów | siedem sekund z latarką, licytacja z trzema osobami, łup na chodniku do zwiezienia | 43% magazynów to pułapki, pot i wahanie zdradzają limit | [0.10] |
| Koszenie trawników | dwa trawniki, wypłata za skoszony procent, kosiarka wraca na miejsce | za szybko i silnik gaśnie, kwiaty obcinają wypłatę, kosiarka podcina znajomych | [0.11] |
| Uciekające kury | cztery kury do zaniesienia do kurnika, Alt do skradania | słyszą, kto biegnie | [0.11] |
| Zabawki na ulicy | siłomierz, kucyk, kapsułki, puszki, budki telefoniczne za dolara lub dwa | robią hałas i publiczność, nie zarobek | [0.11] |
| Wędkarstwo z nabrzeża | rzut, branie, hol, sprzedaż u Marge | duża ryba wciąga gracza do wody | [0.8], łodzie [dalej] |
| Wykrywacz metalu | idź za sygnałem w parku, kop | złom, skarb albo pęknięta rura | [0.8] |
| Przeprowadzki | dociągnij lub wnieś kanapę we dwóch, zawieź pod drzwi | ciężar przewraca, meble spadają z paki | [0.8] |
| Food truck z obsługą | składniki, kolejka, kontrola | pożar frytkownicy | [dalej] |
| Holowanie z ulicy | zlecenia od parkingów | właściciel biegnie za autem | [dalej] |
| Nocne wyścigi | zakład, trasa, własny wrak | auto rozpada się na trasie | [dalej] |
| Kasyno | sloty, blackjack | cała kasa ekipy w jednym spinie | jest |

## Co robić teraz

- List od wujka na starcie, potem jedna karta „What now?”: pomysł, powód i odległość. Klawisz U daje inny pomysł, więc ścieżki zostają otwarte. **[0.9]**
- Pomysły biorą się ze stanu gry: pełna torba, zamówienie w lombardzie, pusta półka w lokalu, prośba sąsiada, zmęczenie. **[0.9]**
- 24 osobiste prośby od mieszkańców, na przykład konkretny przedmiot, kawa albo wiadomość dla kogoś innego. **[0.9]**

## Ludzie

- Na wypowiedź można odpowiedzieć miło, żartem albo o pieniądzach. Każdy z 18 temperamentów lubi coś innego. **[0.9]**

- Przechodnie powstają z części: 12 kształtów głów, sylwetka, skóra, fryzura, nakrycie głowy, okulary, zarost, strój, buty, dodatki. Każdy fragment ulicy ma własnych stałych mieszkańców. **[0.8]**
- Każdy przechodzień ma charakter i swój sposób mówienia: pijak, stoner, biznesmen, paranoik, plotkara, trener, artysta, emeryt, romantyk, hazardzista, ponurak, nowy w mieście. **[0.8]**
- Rozmowa ma tematy (co słychać, plotka, żart, propozycja handlu, papieros). Charakter decyduje, na co ktoś reaguje dobrze, a na co się obraża. **[0.8]**
- Postacie główne są zaprojektowane ręcznie: sprzedawcy, stali klienci, kłusownik, policjant. **[0.8]**
- Kreator postaci przy pierwszym starcie. Zmiana fryzury i ubrań u sprzedawcy na Second Street. Wygląd widzą wszyscy w sesji. **[0.8]**

## Policja

- Uwaga policji rośnie od konkretnych rzeczy: strzał, broń w ręku, handel przy funkcjonariuszu, donos. Spada z czasem i po śnie. **[0.8]**
- Patrol zatrzymuje do kontroli. Można dać się przeszukać, zapłacić łapówkę albo uciekać. Czyste kieszenie kończą sprawę bez kary. **[0.8]**
- Ucieczka: zerwanie kontaktu wzrokowego albo dystans. Złapanie to mandat i utrata towaru, bez końca gry. **[0.8]**
- Blokady drogowe i psy tropiące. **[dalej]**

## Auta

- Kabina jest otwarta: widać kierowcę, pasażera i to, jak rzuca nimi na zakrętach. **[0.8]**
- Zawieszenie ma pion: auto odrywa się od ziemi, dobija i podskakuje. Mocne dobicie wyrzuca ludzi z paki i niezabezpieczony towar. **[0.8]**
- Auta mieszkańców mają kierowców w środku i rozmiar zgodny z pickupem. **[0.8]**

## Dźwięk

- Osobny dźwięk na każdą czynność, liczony w kodzie, bez cudzych nagrań. Kroki zależą od nawierzchni. **[0.8]**
- Muzyka gra wyłącznie z radia. Radio można włączyć, wyłączyć, zabrać do auta albo zostawić w domu. **[0.8]**

## Świat

- Towar leży tam, gdzie naprawdę można go znaleźć: naczepa po przeprowadzce, sterta gabarytów, stoły z wyprzedaży, szafki. Bez kartonów z napisem FREE. **[0.8]**
- Drzewa z pniem, gałęziami i nieregularną koroną. Brud: zacieki, łatany asfalt, śmieci, rdza. Mniej pasteli. **[0.8]**
- Nierówności na płaskich terenach: nasypy, wały, dziury i progi na drogach. **[0.8]**, pełna rzeźba starego centrum **[dalej]**.
