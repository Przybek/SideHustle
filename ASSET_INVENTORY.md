# Side Hustle · zasoby Pinebay

Stan wejściowy prac nad 0.5. Audyt obejmuje pliki projektu, skrypty konwersji i katalog `../MODELE Z NETA/`. Pełna lista użytych nazw, źródeł i autorów znajduje się w [THIRD_PARTY_LICENSES.md](THIRD_PARTY_LICENSES.md). Ocena obrazu, odsłuch i pomiary podczas gry należą do [QA_REPORT.md](QA_REPORT.md).

## 1. Co trafia do gry

Odczyt wszystkich trzech plików binarnych do ostatniego bajtu potwierdził liczbę rekordów. Wszystkie 74 nazwy modeli i 18 nazw klipów występują w odpowiadających im plikach z napisami. W lokalnych paczkach odnalazłem źródła wszystkich 74 modeli. Liczby trójkątów poniżej obejmują po jednej kopii modelu w danym banku. Liczba wyświetlana w klatce zależy od widocznych instancji.

| Zasób w `Assets/Resources/` | Wynik kontroli | Ścieżka użycia |
|---|---|---|
| `Streets.bytes` | 42 siatki, 192 836 wierzchołków, 117 887 trójkątów | `Tools/bake_models.py` → `StreetModels.cs`. Auta 7, fasady 11, wnętrza 9, żywność 8, przyroda 7. [Lista](CREDITS.txt) |
| `StreetLife.bytes` | 32 siatki, 40 491 wierzchołków, 22 686 trójkątów | `Tools/bake_streetlife.py` → `StreetModels.cs`. Miasto 13, restauracja 13, żywność 5, łódź 1. [Lista](LIFE-CREDITS.txt) |
| `Residents.bytes` | 18 klipów, 1166 próbek pozy całego szkieletu, 23 kości, 30 Hz | `Tools/bake_motion.py` → `Resident.cs`. Strój i siatkę tworzy `Wardrobe.cs`. [Lista](MOTION-CREDITS.txt) |
| `Leaves_NormalTree_C.png`, `Leaf_Pine_C.png`, `Leaves.png`, `Flowers.png` | Cztery pliki zgodne bajt po bajcie z katalogiem `Textures/` w ZIP Nature | Materiały roślinności. Podczas gry sprawdzić migotanie i koszt przezroczystości. |
| `Display.ttf`, `Rounded.ttf` | Rubik Bold i Regular 1.100, Hubert & Fischer, SIL OFL 1.1, bez Reserved Font Name | Cały interfejs w stylu toon (0.7). Wersja zmodyfikowana: usunięte tabele GPOS/GDEF/DSIG, bo Unity źle rozmieszczało pary kerningowe. Licencja w [Rubik-OFL.txt](Rubik-OFL.txt). |
| `Body.ttf`, `Title.ttf` | W metadanych TTF figurują Lato Bold 2.015 i Barlow Condensed ExtraBold Italic 1.408 | HUD i napisy w świecie. Oba pliki OFL w katalogu projektu. W rejestrze zachowano obie daty copyright Lato z TTF i dokumentu OFL. |
| `CoastMenu.png`, `AppArt.png`, `Gear.png` | Ilustracje opisane w README jako wygenerowane. W kodzie widać ładowanie całości przez `Resources.Load`. | Ekran startowy, aplikacje i ekwipunek. Sprawdzić zgodność ikon ze sprzedażą i modelem trzymanym w dłoni. |
| `Harbor.png` | Brak odwołania do tej nazwy w sprawdzonych wywołaniach `Resources.Load` | Sprawdzić powiązania przez GUID i raport budowania przed ewentualnym przeniesieniem. |

Przy tworzeniu prefabów w `Assets/Pinebay/Prefabs/` i wspólnych zasobów w `Assets/Pinebay/Shared/` zachować klucz oryginału z banku. Te pochodne korzystają z wpisów Streets albo StreetLife w rejestrze. Przed akceptacją porównać pamięć i rozmiar buildu przy równoczesnej obecności siatek w scenie i w bankach.

## 2. Oryginały licencji

Źródła pozostają w `../MODELE Z NETA/`. Zachować oryginalne archiwa, ich licencje oraz przyporządkowanie do katalogu. Luźny `LICENSE.txt` w katalogu głównym dotyczy Fishing Essentials. Nie obejmuje sąsiednich paczek.

| Źródło lokalne | Dowód dla użytej zawartości |
|---|---|
| `Realistic Car Pack - Nov 2018`, `Ultimate Textured Building Pack - Dec 2019`, `Ultimate House Interior Pack - June 2020`, `Ultimate Food Pack - Oct 2019`, `Cute Fish Pack - Feb 2020` | Osobny `License.txt` w każdym katalogu. Quaternius, CC0 1.0. Żywność pochodzi z `paczka jeszcez jedna.zip`. |
| `Stylized Nature MegaKit[Standard].zip` | `License_Standard.txt` wewnątrz archiwum. Quaternius, CC0 1.0. |
| `Universal Animation Library[Standard]` i `Universal Animation Library 2[Standard]` | W każdej paczce `License.txt` i `README.txt`. Quaternius, CC0 1.0. |
| `KayKit_Restaurant_Bits_1.0_FREE` | `License.txt` zawiera nazwisko Kay Lousberg, datę i odnośnik do CC0 1.0. |
| `kit-cidade-lowpoly-main` | `LICENSE`, `CITATION.cff` i `README.md`. Kayque Rotondo i Cláudia Dias Roxinol, CC0 1.0. |
| Fonty | [Lato-OFL.txt](Lato-OFL.txt), [Barlow-OFL.txt](Barlow-OFL.txt) i [Rubik-OFL.txt](Rubik-OFL.txt), SIL OFL 1.1. Sprawdzić obecność wszystkich trzech dokumentów również w ZIP gry. |

Rejestr dotyczy zawartości artystycznej. Przed publicznym wydaniem osobno sprawdzić informacje licencyjne bibliotek dołączonych do gracza Unity. Do paczki gry dołączyć rejestr, oba dokumenty OFL oraz trzy pliki z napisami. Po zmianie selekcji ponownie porównać rejestr z plikami generowanymi przez skrypty.

## 3. Co można wykorzystać w pierwszej kolejności

| Priorytet | Dostępne na dysku | Pierwsza próba i warunek zaliczenia |
|---|---|---|
| 1. Kierowca i pasażer | UAL1 `Driving_Loop`, `Sitting_Enter`, `Sitting_Exit` | Dopasować biodra do siedzenia, dłonie do kierownicy i stopy do podłogi. Sprawdzić obie strony pojazdu oraz obserwatora w kooperacji. Brakuje gotowego klipu wsiadania do konkretnej kabiny. |
| 2. Załadunek | W grze `PickUp_Table`, `Walk_Carry_Loop`, `Interact`. W źródłach UAL1 `Push_Loop` i UAL2 `OverhandThrow`. | Oprzeć dłonie na uchwytach, ustawić punkt puszczenia przedmiotu w czasie rzutu i ograniczyć przenikanie przez klapę. Rzut znad głowy pasuje do małych obiektów. |
| 3. Ruch | UAL1 `Jump_Start`, `Jump_Land`, `Crouch_Fwd_Loop`. UAL2 `Hit_Knockback`. | Próba na chodniku i pochyłości. Włączyć lądowanie w momencie kontaktu stóp z podłożem. Zweryfikować prędkość kroków względem ruchu postaci. |
| 4. Garaż i podwórko | Z 207 GLB w Kit Cidade do banku trafiło 13. Do próby `garagem_economica`, `oficina`, `feira_livre`, `mercado`. | Zbudować jeden punkt odbioru z wjazdem. Sprawdzić wysokość drzwi, światło przejazdu, skalę i kierunek frontu. Modele pochodzą z zestawu do budowy miasta z lotu ptaka. |
| 5. Wyprzedaż i lombard | `KayKit_Furniture_Bits_1.0_FREE/License.txt` potwierdza CC0 1.0, Kay Lousberg. Modele `armchair`, `cabinet_small`, `book_set`. Osobne `office_pack.zip` zawiera licencję CC0 1.0 Victora Meuniera (MrEliptik) oraz `camera.glb`, `keyboard.glb`, `desktop.glb`. | Wybrać trzy przedmioty o różnej masie, dać im uchwyty, stan zużycia i odmienny sposób przewozu. Dodać do rejestru przed włączeniem do gry. |
| 6. Magazyn | `psx-industrial-props-v1.0.0-cc0.zip`, BigFatCaracal, `LICENSE_CC0.txt`, CC0 1.0. 32 modele i 8 tekstur według README. | Sprawdzić jedną skrzynię po dopasowaniu materiału. Odrzucić, jeżeli pikselowa faktura kłóci się z otoczeniem. |

**Animacje.** Każdy z dwóch plików `UAL1_Standard.glb` i `UAL2_Standard.glb` ma 43 wpisy, w tym powtarzającą się pozę `A_TPose`. Konwerter czyta warianty bez ruchu korzenia. Przy rozbudowie zachować kolejność istniejących pozycji `Motion`, ponieważ `Resident.cs` indeksuje klipy numerem. Dopisanie klipu do sekcji UAL1 może przesunąć całą sekcję UAL2. Najbezpieczniej powiązać wczytywane nazwy z wartościami `Motion` i dodać test zgodności. Sprawdzić też koniec jednorazowych gestów, bo odtwarzacz używa `Repeat`.

**Postacie.** Biblioteki zawierają szkielety demonstracyjne. Spośród brakujących zasobów najwięcej da jeden zestaw współczesnych ubrań i fryzur na wspólnym szkielecie z dłońmi. Najpierw przymierzyć jedną kurtkę kierowcy w trzech pozach. Konkretne propozycje są w [ASSETY.md](ASSETY.md).

**Do wyjaśnienia przed importem.** W `LowPolyAssetPack_Free/NOTES.txt` jest CC0 1.0, ale w tej notatce brakuje autora i źródła 217 plików FBX. Uzupełnić dane przed wyborem aparatów, czytnika kart i konsol. `Office Pack-zip.zip` to osobna kolekcja z wieloma folderami. Nie stosować do niej licencji MrEliptik z `office_pack.zip`. W `Gadgets&Electronics.rar` brak pliku licencyjnego w spisie. Dla każdej pozycji z tych paczek odnaleźć autora, źródło i warunki. Wyłączyć rozpoznawalne cudze marki i postacie z selekcji.

## 4. Nagrania do zdobycia

W audycie plików `Assets`, katalogu z modelami oraz nazw wpisów w 17 ZIP i jednym RAR brak osobnych nagrań audio. Kod bazowej wersji 0.4 tworzy m.in. kroki, dźwięk sprzedaży, silnik, zderzenia i kliknięcia przez `AudioClip.Create`. Odsłuchu nie wykonano. Poniższe liczby to propozycja pierwszego kompletu.

| Etap | Brakujące nagrania |
|---|---|
| A. Pickup | Jeden spójny silnik. Zapłon, gaszenie, jałowy, niski, średni i wysoki zakres obrotów pod obciążeniem oraz na odpuszczonym gazie, zmiana biegu, hamulec, klakson. Pętle toczenia po asfalcie i żwirze, poślizg, praca zawieszenia, uderzenie podwozia. |
| A. Transport | Drzwi kabiny i klapa paki w obu kierunkach, zatrzask, pasy, przesunięcie ładunku, tarcie karoserii. Lekki i mocny kontakt z metalem, drewnem, plastikiem i szkłem, po trzy warianty. |
| B. Spacer | Po sześć kroków na asfalcie, trawie, drewnie, metalu i żwirze. Osobne lądowanie oraz szelest ubrania. |
| B. Handel | Podniesienie, odstawienie, pakowanie, przeszukanie pojemnika, otwarcie i zamknięcie szuflady, dzwonek sklepu, kasa, odliczanie pieniędzy, wyciąganie telefonu, powiadomienie, naprawa elektroniki. |
| C. Dzielnice | Długi podkład ulicy w dzień i nocą, pojedyncze przejazdy, odległe rozmowy, wnętrze lombardu i lokalu, magazyn, wiatr w liściach, ptaki, deszcz, woda nad zatoką. Wędka, kołowrotek i plusk przy wdrażaniu łowienia. |

Pierwsze adresy do sprawdzenia są w [ASSETY.md](ASSETY.md). Przed importem zachować dokładną stronę i licencję konkretnego nagrania. Preferować WAV, źródła punktowe mono i tła stereo. Odsłuchać przejścia między obrotami, szwy pętli, tłumienie za drzwiami i kontrast cichej rozmowy z kolizją. W mikserze rozdzielić silnik, otoczenie, efekty, UI i muzykę. Ograniczyć liczbę jednoczesnych głosów, unikać kolejnych identycznych próbek, sprawdzić pogłos pomieszczeń i Dopplera przejeżdżających aut.

## 5. Odbiór kolejnego zasobu

- [ ] Zapisać nazwę, autora, stronę, wersję licencji, oryginał tekstu, warunki atrybucji, zakres modyfikacji i ścieżkę w projekcie. Dla mieszanych paczek sprawdzić każdy wybrany model.
- [ ] Sprawdzić sylwetkę w skali gracza, jednostki, osie, punkt obrotu, kolory, materiały i zgodność z URP w słońcu i we wnętrzu.
- [ ] Przygotować prefab z właściwym typem kolizji. Dla ruchomych obiektów sprawdzić masę, środek ciężkości, Rigidbody, uchwyt oraz zachowanie po upuszczeniu. Dla postaci sprawdzić szkielet, animacje i kontakt dłoni.
- [ ] Porównać kadr z bliska i z daleka, czasy CPU i GPU, pamięć oraz potrzebę LOD. Sprawdzić działanie w grze po zapisaniu i wczytaniu oraz w sesji dwóch klientów, jeśli obiekt jest współdzielony.
- [ ] Zaktualizować napisy w menu, pliki dystrybucyjne i wynik testów. Oddzielić zasoby obecne na dysku od sprawdzonych w grze.
