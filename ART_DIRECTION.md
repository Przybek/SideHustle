# Pinebay · Kierunek artystyczny

**Turkusowy pickup z kremowym dachem na tle czerwonej cegły. Żółty parasol Raya przy skrzyżowaniu. W witrynie lombardu wisi gitara z naklejką nieistniejącego już klubu.** Gracz, który po drugim kursie rozpoznaje ten róg bez minimapy, zna już kawałek Pinebay.

Pinebay wyrosło wokół portu. Partery dawnych składów zajmują dziś małe sklepy i warsztaty, wyżej stoją domy z garażami, a po drugiej stronie zatoki widać nowe wieżowce. Ta historia ma być czytelna w architekturze, wystawach i rzeczach sprzedawanych przez mieszkańców. Stylizowane low-poly 3D z ciepłym światłem i humorem sytuacyjnym. Na pierwszym planie zawsze jest czynność gracza.

## Co zachować i co poprawić

Poniższe obserwacje dotyczą zapisanych kadrów wersji 0.4. Po zmianie powtarzamy ujęcie w zwykłej grze, z włączonym interfejsem.

| Kadr wyjściowy | Co już wyróżnia Pinebay | Próba po zmianie |
|---|---|---|
| Jazda obok lombardu (`Playtest04/drive.png`) | Dwukolorowy pickup, ceglany parter i zielona markiza dobrze się rozdzielają. Prosta ulica i ciąg podobnych okien uciekają do horyzontu. | W zakręcie odsłania się wieża ciśnień. Z miejsca kierowcy widać wjazd, miejsce na rozładunek i pas dla pieszych. |
| Wózek Raya (`Playtest04/cart.png`) | Żółty parasol działa jak znak orientacyjny. Słupek przecina sylwetkę sprzedawcy, kosz zlewa się z wózkiem. | Widać dłoń podającą paczkę. Przed ladą zostaje miejsce na klienta oraz przechodnia. |
| Wentylator w dłoniach (`Playtest04/fan.png`) | Osłona, obudowa i przyciski mówią, do czego rzecz służy. Prawie idealna symetria chwytu usztywnia pozę. | Jedna dłoń podpiera podstawę, druga kontroluje uchwyt. W zbliżeniu widać ślady naprawy. Sprawdzić ruch podczas biegu. |
| Pine Pawn (`Playtest04/counter.png`) | Łatwo rozpoznać towary. Jasna lada zajmuje dużą część kadru, a równe rzędy powtarzają te same rzeczy. | Na roboczej macie leży egzemplarz sprzedawany przez gracza. Widać ekspedienta, lampę, narzędzia i półkę towaru z ostatniego kursu. |
| Przedmieście (`Playtest04/suburb.png`) i las (`Playtest04/woods.png`) | Odrębne sylwetki liściaste i iglaste. Równy teren oraz identyczna odległość domów od jezdni osłabiają różnicę między rejonami. | Podjazdy i schody wynikają z nachylenia terenu. Strumień, skały, polana i ścieżka dają wskazówki dojazdu do chaty. |
| Lucky Gull (`Playtest04/interior.png`) | Kolory odróżniają lokal od reszty miasta. Dwa napisy dominują nad pustym stołem. | Jeden szyld przy wejściu. Przy stole emocje budują ruch krupiera, żetony i reakcje ekipy. |
| Telefon (`Playtest04/phone.png`) | Położenie po prawej zostawia widok auta. Wielobarwne ikony i duża stopka konkurują z informacją o ofercie. | Widać nadawcę, towar, koszt i termin odbioru. Można wskazać trasę i wrócić do trzymanej rzeczy. |

## Zasady dla sceny i prefabów

### Kolor, powierzchnie i światło

Próbki startowe w sRGB. Porównuj je na prefabie w słońcu, cieniu i pod lampą. Podstawowe barwy otoczenia mają mniejszy kontrast od czynności gracza. W każdym ujęciu wybierz jeden akcent prowadzący wzrok.

| Kolor | Zastosowanie |
|---|---|
| `#253447` atrament | Lakierowane ramy, cienie graficzne, tło HUD |
| `#F6E8C9` kość słoniowa | Dach auta, papierowa metka, tkaniny markiz i jasny tekst |
| `#A85B43` cegła | Zabudowa przy porcie, zgaszone elewacje Old Town |
| `#258F88` morski | Pickup, skrzynki warsztatowe i elementy rodzinnego biznesu |
| `#E9AA38` bursztyn | Wózek Raya, narzędzia i wybrana akcja |
| `#59785B` zieleń | Zieleń uliczna, stare drewniane okiennice i metalowe ogrodzenia |
| `#884968` śliwka | Tkaniny i fragmenty nocnego oświetlenia Lucky Gull |
| `#A6C6D4` błękit | Odległa zabudowa, niebo i odbicia w szkle |

- Nadaj większym powierzchniom subtelne różnice odcienia. Na metalu widać wąski refleks, na tkaninie pozostaje miękka plama. Guma jest matowa, ekran delikatnie odbija otoczenie, przez witrynę widać półki.
- Zużycie ma przyczynę. Na radiu wyciera się farba przy gałce, na pace zostają przetarcia wzdłuż prowadnic, w garażu ślad po oleju leży pod autem. Przy przedmiotach do identyfikacji zachowaj czytelną tabliczkę znamionową.
- W obecnym URP porównaj kierunkowe światło słońca, miękkie cienie, odbite światło, AO przy styku, reflection probes, lekką mgłę i tonemapping. Przy każdej próbie sprawdź ten sam kadr oraz czas klatki. Ogranicz bloom do jasnych źródeł. Zmiana renderera wymaga osobnego uzasadnienia i testu materiałów.
- Rano gracza prowadzi światło w drzwiach garażu. W południe zachowaj szczegóły w cieniu markizy. Po zmroku lampy wyznaczają chodnik i parking. Ciepłe wnętrza na tle chłodnego nieba zdradzają czynne lokale. Z prześwietlonej ulicy powinno być widać twarz sprzedawcy.

### Plan 2D i architektura

1. **Ustaw bryły w planie.** Przyjmij 1 jednostkę Unity za 1 metr. Obrys budynku pokazuje kierunek wejścia, obrys auta przód i zajmowaną powierzchnię. Osobno zaznacz strefy drzwi, podjazdu i rozładunku. Uwzględnij promień skrętu pickupa.
2. **Wyznacz trasę pieszego.** Od garażu przez chodnik i przejście do lady. Budynek ma fundament, odrębne otwory drzwiowe i okienne, próg oraz wnętrze, jeśli przyjmuje klientów. Na ciasnych działkach kontroluj schody przeciwpożarowe, markizy i wysokość nad głową.
3. **Złam rytm ulicy.** Przesuń część fasad, wstaw narożny lokal i bramę na zaplecze. Urozmaicaj rytm okien, wysokość, materiały parteru i funkcję. Cień wieżowca może przecinać mniejszą zabudowę, lecz panorama powinna czasem odsłonić zatokę.
4. **Dodaj ślady użytkowania.** Na tyłach sklepu paleta, kosz i wózek dostawczy. W garażu kartony po przeprowadzce. Przy hydrancie wolny chodnik. W pobliżu przejścia znak ma zostawiać widoczność. Cenny przedmiot zawsze ma pochodzenie.
5. **Porównaj z perspektywy gracza.** Powtórz przejście pieszo, dojazd, wysiadanie i rozładunek. W planie 2D ustawiamy obiekty, a w widoku 3D sprawdzamy wysokości, kadr, kolizje i światło.

### Postacie, rzeczy i ruch

- Punktem wyjścia dla dorosłych postaci jest ok. 6,5–7 wysokości głowy. Warianty różnicuj przez postawę, linię ramion, twarz, fryzurę, ubiór i sposób chodzenia. Z drugiej strony ulicy Ray jest rozpoznawalny po czapce i fartuchu. Z bliska reakcję pokazują wzrok i gest.
- Na jednym szkielecie przetestuj chód, siadanie, telefon, powitanie i dźwiganie. Dopasuj położenie stóp i dłoni przed dodaniem wariantów ubrań. Zmianę uwagi zaczynaj od oczu i głowy, potem obracaj tułów. Unikaj jednolitego ruchu całego tłumu.
- Na pierwszym planie wyodrębnij uchwyt, mechanizm oraz cechę diagnostyczną przedmiotu. Radio ma gałkę, wzmacniacz gniazda, zegarek czytelne zapięcie. W każdym prefabie sprawdź pivot, orientację, prawdziwy rozmiar i miejsca kontaktu dłoni.
- Pickup rozpoznajemy po kremowym dachu, barwnych burtach, stalowym zderzaku i drewnie na pace. Wyraźnie pokaż skręt kół, ugięcie zawieszenia, hamulec, stan zamknięcia burty i przebieg pasów. Ładunek musi być widoczny w kamerze kierowcy podczas manewrów.
- Roślinność sadź grupami zależnie od wilgoci, nachylenia i ruchu ludzi. Użyj różnych wysokości koron, drobnej zieleni przy płotach, przetartej ziemi przy skrótach. Wiatr porusza głównie końcówkami. Przy brzegu wodę definiują płytki pas, odbicie nieba i ruch fal.

### Reakcje, typografia i telefon

| Zdarzenie | Co widzimy | Co sprawdzić w odsłuchu |
|---|---|---|
| Otarcie metalowej burty o barierę | Krótki przechył, ruch luźnego towaru, przy większej sile kilka iskier | Miejsce styku, długość tarcia, przejście w ciszę po odjeździe |
| Zjazd z asfaltu na żwir | Drobiny za obciążonymi kołami, inny ślad opon | Zmianę toczenia i odgłosy zawieszenia |
| Postawienie wzmacniacza | Opóźnione puszczenie uchwytu, krótki ruch korpusu | Drewno na drewnie lub głuchy stuk na macie |
| Udana sprzedaż | Ruch dłoni sprzedawcy, kwota i krótki wpis w historii | Szufladę, banknoty i wygaszenie potwierdzenia przed dialogiem |

Efekty biorą pozycję, materiał i intensywność z tego samego zdarzenia. Ogranicz powtórki, jednoczesne dźwięki i emisję cząstek. Drgania kamery oraz kołysanie można wyzerować.

Barlow Condensed zostaw na szyldy, kwoty i krótkie nagłówki. Lato stosuj do wiadomości, przycisków i dialogu. HUD ma odsłaniać środek obrazu. Kompaktowy dialog zostawia w kadrze twarz i ladę. Używaj ikony i słowa obok koloru. Telefon wsuwa się z boku, pokazuje aktualny stan oferty i zamyka się jednym gestem. Na 720p, 1080p i ekranie ultrapanoramicznym sprawdź długą nazwę, pięciocyfrową cenę, powiadomienie i dostęp do akcji bez przewijania całego ekranu.

## Gry odniesienia i zastosowanie w Pinebay

Podstawą są publiczne opisy twórców i materiały ilustracyjne, w tym dwa kadry dostarczone przez autora projektu. Poniżej oddzielamy obserwacje od własnych decyzji. Nie potwierdzono odsłuchu gier, tempa animacji w ruchu ani parametrów symulacji. Przed zamknięciem etapu audio i animacji trzeba jeszcze porównać nagrania z rozgrywki.

| Źródło i obserwacja | Własna zasada | Próba w Pinebay |
|---|---|---|
| [How to Fish](https://store.steampowered.com/app/4001890/How_to_Fish/) · Na dostarczonym kadrze dłonie, wędka i złowiona ryba tworzą czytelny pierwszy plan. Jasna plaża i niebo podkreślają sylwetkę wspólnika. | Podczas oględzin pokaż detal, ręce i reakcję drugiej osoby w jednym ujęciu. | Obróć radio przy otwartej bramie. Sprawdź czytelność gałki w cieniu i mimikę sprzedawcy. |
| [Broke Street](https://store.steampowered.com/app/4674810/Broke_Street/) · Na kadrach biuro tworzy tło dla ludzi, monitorów i ruchu pieniędzy. Wspólne saldo łączy decyzje finansowe ekipy. | Wnętrze ma wyraźną funkcję. Humor wynika z widocznych konsekwencji wspólnego wydatku. | Mechanik wystawia rachunek przy otwartym wzmacniaczu. Partner widzi, dlaczego zabrakło pieniędzy na drugi zakup. |
| [RV There Yet?](https://store.steampowered.com/app/3949040/RV_There_Yet/) · Jazda po trudnym terenie i obsługa wyciągarki rozdzielają odpowiedzialność między uczestników. | Kształt drogi i ciężar ładunku dają powód do współpracy. | Jeden gracz cofa w stromą bramę, drugi naprowadza i sprawdza mocowanie. |
| [Gamble With Your Friends](https://store.steampowered.com/app/3892270/Gamble_With_Your_Friends/) · Jedno konto i ograniczony czas tworzą presję dla całej grupy. | Rzadką okazję podkreśla lokalny kontrast i czytelna stawka. Zegar dotyczy konkretnej oferty. | W Lucky Gull da się odczytać kwotę na stole i zobaczyć reakcję innych. Po wyjściu miasto działa we własnym rytmie. |
| [Schedule I](https://store.steampowered.com/app/3164500/Schedule_I/) · Rozbudowa biznesu i kupowanie nieruchomości zmieniają sposób korzystania z miasta. | Progresję pokazuj przez znaną posesję i nowe czynności. | Porównaj ten sam widok Lot 07 przed zakupem, po ustawieniu stołu i po pierwszej naprawie. |

Korzystamy z własnych projektów miejsc, postaci, przedmiotów i oprawy. Dla każdej paczki zewnętrznej sprawdź [pochodzenie i licencję](THIRD_PARTY_LICENSES.md). W [raporcie QA](QA_REPORT.md) zachowaj ujęcia przed zmianą i po niej, zwykłe ustawienia gracza, porę, lokalizację oraz koszt renderowania.
