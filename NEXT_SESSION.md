# Następna sesja · 0.11

**Zacznij od [LATER.md](LATER.md).** Tam jest odłożona praca, miejsce na nowe uwagi właściciela i scenariusz testu z ludźmi. Potem [QUALITY_ROADMAP.md](QUALITY_ROADMAP.md) (numery SH-001–100 są stałe), [QA_REPORT.md](QA_REPORT.md), [KNOWN_ISSUES.md](KNOWN_ISSUES.md). Projekt całej gry opisuje [SIDE_HUSTLES.md](SIDE_HUSTLES.md).

## Gdzie co jest

| Temat | Pliki w Assets/Scripts |
|---|---|
| Chód, ragdoll, zderzenia ciał | Gait, Ragdoll, Contact, Resident, Crew, CrewSeats |
| Auta, zawieszenie, ruch uliczny | Handling, Chassis, CarMesh, Traffic, Streets, Dash |
| Broń, używki, uprawa, policja, zwierzyna | StreetPlay, StreetPages, Hustle, Police, Wildlife |
| Doba, sen, nieruchomości, cele | Life, Nights, Homestead, Sites, Places |
| Ciężkie rzeczy i przeprowadzki | HeavyPlay, Showroom, JobPictures |
| Wędkarstwo i wykrywacz | Fishing, HobbyChecks |
| Koszenie i kury | OddJobs, OddModels |
| Zdjęcia dla gazety | PhotoJobs (aparat, ocena, wypłata), Gazette (sceny, znajomy w kadrze, pierwsza strona, album) |
| Zabawki na ulicy, wygłupy pod K, ich dźwięki | Toys, ToysModels, Antics, SynthFun. Wpięcie w resztę gry: Fun |
| Wspólne rysowanie powtórzonych modeli | Shared, DrawChecks, Harbor.asset, Forward.asset |
| Postacie, kreator, rozmowy, targowanie | Look, Cast*, Creator, Talk, TalkCamera, Haggle, Names |
| Holowanie na zlecenie, aukcje | Breakdown, Auction, TradeAct, TradeChecks |
| Światła, zaparkowane auta, punkty orientacyjne | Signals, Parked, Landmarks |
| Podpowiedzi „What now?”, prośby mieszkańców, zmiana za ladą | Guide, Favours, CastFavours, CastReplies, Shift |
| Kolizje całego ciała, bryły rekwizytów | Gait (Unwall), Hulls, SolidChecks |
| Wyposażenie ulic i ściany magazynów | Streetscape, StreetModels |
| Dźwięk liczony w kodzie, radio, głos | Synth*, Sfx, Studio, Radio, Voice, VoiceCode |
| Teren, trawa, drzewa, woda, światło | Turf, Meadow, Flora, Groves, Sea, Lighting + shadery w Resources |

## Zasady, które łatwo złamać

- Układ autorski ma 2262 wpisy. Nie dodawaj ani nie usuwaj wywołań Random w istniejącej generacji, bo przesuniesz całe miasto.
- Zapis to nadal format v3 (`pinebay-v3.json`). Nowe pola muszą działać z zerową wartością ze starego zapisu.
- Wszystko idzie przez hosta: Request → ApplyAction, zdarzenia przez Share → Happen. Sprawdzaj hosta i gościa.
- Nazwy miejsc bierz z Names.cs i StoreNames. Bez żartobliwych szyldów.
- Nowe rzeczy na ulicach losuj tylko przez `Rnd(x,z,k)` w Streetscape, nigdy przez `Random`.
- Id postaci i prośby są kluczami w zapisie. Nie zmieniaj numerów w Cast*.
- Powtarzaj ten sam Mesh i materiał (`sharedMesh`, `sharedMaterial`), wtedy karta rysuje kopie z jednego wzorca. Shader bez `DOTS.hlsl` i `UNITY_SETUP_INSTANCE_ID` nadal działa, ale rysuje każdą kopię osobno. Światła dodatkowe czytaj przez `LIGHT_LOOP_BEGIN`, bo gra używa Forward+.
- Kroje Rubik mają celowo usunięty kerning. Nie podmieniaj ich.
- Plików gry i katalogu MODELE Z NETA nie dodawaj do repozytorium jako luźnych paczek.

## Testy

`Side Hustle.exe --playtest` to pełny przebieg solo. Pojedyncze części: `--playtest --only=rules|walk|bump|body|heavy|law|pages|core|cars|hobby|people|solid|streets|guide|favours|shift|trade|live|audio|odd|photo|toys|antics|draws`. Kod wyjścia 3 oznacza nieudaną kontrolę, 4 wyjątek. Co-op na jednym komputerze: `--playtest --local-server` i `--playtest --local-guest`. Zrzuty trafiają do `../Playtest11/`.
Od 0.9 każdy przebieg z `--playtest` jest bezgłośny. Starsze buildy grają dźwięk, nie uruchamiaj ich w tle.
Build robi `MakeTown.Build` (folder `../SideHustle-0.11-Windows`), kopię testową `MakeTown.BuildTest`.
