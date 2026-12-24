# SIDE HUSTLE — Development Roadmap & Checklist

**Główna lista projektu · 0.11 · koszenie, kury, zabawki na ulicy, wygłupy i jedna gazeta · 24.12.2026**

| Gotowe | W toku | Otwarte bez wdrożenia |
|---|---|---|
| 43 | 56 | 1 |

Zaznaczenie oznacza sprawdzone kryterium w opisanym zakresie. Częściowe wdrożenia pozostają odznaczone. Numer SH jest stały. Po każdej sesji zaktualizuj właściwe wiersze, liczniki, [dowody QA](QA_REPORT.md), [usterki](KNOWN_ISSUES.md) i [stan prac](NEXT_SESSION.md).

**Teraz** — nowe uwagi właściciela i lista [LATER.md](LATER.md), potem test z ludźmi. [Projekt gry](SIDE_HUSTLES.md) · [Plan z góry](Pinebay-Plan.png) · [Edytor 2D](EDITOR_2D.md).

W 0.7.2 przeszły próby SH-031 dla dłoni, telefonu, kabiny i drzwi kierowcy oraz pasażera. SH-041 i SH-047 obejmują profil terenu, las i zieleń na nowych trasach. SH-042–046 pozostają częściowe. SH-074–076 obejmują decyzje o zakupie na trzech stoiskach, zmienne ceny i stan towaru, konkurenta, szyldy i czasowe obniżki. SH-077 wymaga dłuższej gry.

A step-by-step summary of everything that needs to be done, based on the Major Quality Overhaul (sections 1–12) and Autonomous Development (sections 13–32) documents.

Guiding principle: quality over quantity. One excellent district, one polished car, one good pawn shop and 30 interesting items beat a huge empty map, 20 unfinished cars and 500 boring items.

Target: the first 15–30 minutes of gameplay are genuinely fun, and the game looks like a professional indie title that people would buy on Steam and recommend to friends.

---

## Step 0 — Setup and audit

### Tooling and safety

- [x] **SH-001** Put the project under version control (Git with a Unity `.gitignore`, and Git LFS for large models and audio).
- [x] **SH-002** Tag the current v0.4 as a working baseline before any rebuild. Kopia i commit bazowy poprzedzają przebudowę. Tag `v0.4` przypisano później do dokładnie tego commitu.
- [x] **SH-003** Check that the Unity MCP connection (CoplayDev) works and list the tools it provides.
- [x] **SH-004** If MCP lacks a capability, build custom Editor tools or diagnostic scripts to cover it.

### Project audit

- [x] **SH-005** Review the whole project: architecture, scenes, models, materials, scripts, physics, audio, UI and gameplay.
- [x] **SH-006** Run the game, take screenshots from the player's perspective and check the Console.
- [x] **SH-007** List the following:
  - mechanics that work technically but feel bad
  - placeholders
  - physics and collision bugs
  - weak procedural generation
  - style inconsistencies
  - causes of boring gameplay
  - unnecessary or unfinished systems
- [x] **SH-008** Inventory the asset packs already downloaded or imported, so nothing gets downloaded twice.

### Continuity docs (keep these short and update them every session)

- [x] **SH-009** `AGENTS.md`: permanent rules for working on the project
- [x] **SH-010** `GAME_VISION.md`
- [x] **SH-011** `ART_DIRECTION.md`
- [x] **SH-012** `QUALITY_ROADMAP.md`
- [x] **SH-013** `ASSET_INVENTORY.md`
- [x] **SH-014** `THIRD_PARTY_LICENSES.md`
- [x] **SH-015** `QA_REPORT.md`
- [x] **SH-016** `KNOWN_ISSUES.md`
- [x] **SH-017** `NEXT_SESSION.md`

---

## Step 1 — Physics, controls and basic interactions (v0.5 Foundations)

### Vehicle physics. Find the real reason cars lock up after collisions instead of masking it with teleports.

- [x] **SH-018** Check the Rigidbody, colliders, WheelColliders or suspension, friction, center of mass, masses, damping, collision detection mode, fixed timestep, collision layers and control logic.
- [ ] **SH-019** `W TOKU` Make acceleration and braking feel natural. 0.9: auto uderzone przez pickup odjeżdża, pickup jedzie dalej. Brak oceny człowieka za kierownicą.
- [ ] **SH-020** `W TOKU` Get the suspension working. 0.8: zawieszenie z pionem, auto odrywa się od ziemi, dobija i wyrzuca ludzi z paki. 0.9: wyższe kabiny, ludzie siedzą pod dachem i widać ich przez okna.
- [ ] **SH-021** `W TOKU` Make the car behave sensibly in collisions. 0.9: zderzenia z autami zachowują pęd, w 9 próbkach ruchu ulicznego 0 nakładających się aut. Zaparkowane auta nadal stoją jak mur. 0.10: zaparkowane auta przesuwają się po uderzeniu i włącza się w nich alarm.
- [x] **SH-022** Make sliding depend on the surface.
- [ ] **SH-023** `W TOKU` Add weight transfer when turning. 0.8: przechył 8–10° w zakręcie i nurkowanie przy hamowaniu. Bez próby człowieka za kierownicą.
- [ ] **SH-024** `W TOKU` Make the car able to drive on hills and uneven terrain.
- [x] **SH-025** Add a recovery system for cases where the car is genuinely stuck.

### Item physics

[Próby 0.7.1](QA_REPORT.md) obejmują chwyt, obrót, półkę, upadek, rzut, belki bramy, holowanie oraz przewóz z pasami i bez nich. Model paki używa ograniczonego ruchu w gniazdach i osobnego lotu po wypadnięciu. SH-029 nadal otwarte.

- [x] **SH-026** Let the player pick up, rotate, inspect up close, put down, throw, shelve and drop items.
- [x] **SH-027** Make cargo physical: items get loaded onto the truck bed and can fall off.
- [x] **SH-028** Make behavior depend on mass, size and material.
- [ ] **SH-029** `W TOKU` Eliminate the following: 0.9: 63 próby pełnego ciała (ręce, głowa, plecy) przy półkach, ścianach, oponach i ladach.
  - clipping
  - physics explosions
  - items being randomly launched
  - jitter
  - collision misses at high speed
  - Rigidbodies stopping for no reason

### Character controls and game feel

- [ ] **SH-030** `W TOKU` Polish movement, acceleration and stopping, jumping and the camera. 0.8: chód z przenoszeniem ciężaru, ciężkie ręce, ragdoll i zderzenia z ludźmi. Próby automatyczne przeszły, brak oceny gracza. 0.9: nowy bieg i chód (nogi podnoszone, tułów pochylony, ręce blisko ciała), ciało nie wchodzi w ściany. Brak oceny gracza. 0.10: chód zrobiony od nowa, osobno od biegu, wolniejszy (2,7 m/s, bieg 7,1 m/s). Bez oceny gracza.
- [x] **SH-031** Polish hand animations, pulling out the phone, picking up and throwing, opening doors and getting into the car.
- [ ] **SH-032** `W TOKU` Add subtle feedback through animation, audio and physical reactions.
- [ ] **SH-033** `W TOKU` Avoid excessive camera shake, aggressive head bob and input lag, and make them adjustable.

### Architecture

- [ ] **SH-034** `W TOKU` Move the map from runtime procedural generation to editable Unity scenes and prefabs.
- [x] **SH-035** Design systems so multiplayer stays possible later.

### Acceptance

- [x] **SH-036** Test at least 20 representative vehicle collisions.
- [ ] **SH-037** `W TOKU` A normal fender bender never permanently locks the controls.
- [x] **SH-038** Items can be transported stably.
- [ ] **SH-039** `W TOKU` There are no recurring game-breaking physics bugs.

---

## Step 2 — Terrain, map and lighting (v0.6 Pinebay)

### World design. Pinebay is a distinctive American small town. Polish one representative district first, then expand.

- [x] **SH-040** Plan the districts:
  - South End: pawn shops, alleys, stores
  - Oak Heights: hilly suburbs, driveways, garages
  - Industrial District: warehouses, workshops, scrapyards, abandoned buildings
  - Waterfront: harbor, piers, boats, restaurants, fishing
  - Forest Hills: forest, winding roads, cabins, hidden spots
  - Downtown: the town center
- [x] **SH-041** Give the terrain natural shape: hills, valleys, slopes and embankments.
- [ ] **SH-042** `W TOKU` Make roads follow the terrain, with winding roads, driveways, intersections, roundabouts and varied widths.
- [ ] **SH-043** `W TOKU` Place buildings irregularly, give them proper foundations and use variants instead of repeated copies.
- [ ] **SH-044** `W TOKU` Connect sidewalks, and make sure NPCs and vehicles can navigate everywhere. 0.9: auta na skrzyżowaniach jadą w kolejności czekania. W 9 próbkach dziennych 8 bez korka, w jednej 3 stojące auta. 0.10: sygnalizacja świetlna na skrzyżowaniach i radiowozy w ruchu.
- [ ] **SH-045** `W TOKU` Add landmarks, parks, alleys and parking lots. 0.10: wielki okoń nad dawnym sklepem wędkarskim przy Pine Street, widoczny z placu startowego.
- [ ] **SH-046** `W TOKU` Add street props: fences, dumpsters, signs, hydrants, benches and billboards. 0.9: ulice dostały latarnie, girlandy, ławki, kwietniki, stojaki, skrzynki, zaparkowane auta i wózki z jedzeniem.
- [x] **SH-047** Use varied vegetation instead of a flat green surface.
- [ ] **SH-048** `W TOKU` Furnish the interiors of accessible buildings.
- [ ] **SH-049** `W TOKU` Add environmental storytelling: abandoned items, old ads, neglected garages, wealth differences between districts. 0.9: ściany magazynów z szyldami firm, bramami, rampami i drzwiami dla palaczy.
- [ ] **SH-050** `W TOKU` Rule out the following: 0.9: niekupiony magazyn i dom są zamknięte bramą z tablicą FOR SALE.
  - floating objects
  - invisible walls
  - random clutter
  - huge empty lawns
  - unnatural map edges
  - empty interiors

### Art direction and lighting

- [x] **SH-051** Write `ART_DIRECTION.md` covering the palette, materials, character proportions, architecture, vegetation, vehicles, items, lighting, VFX and UI.
- [ ] **SH-052** `W TOKU` Aim for stylized low-poly with a comedic tone, but not Roblox-like.
- [ ] **SH-053** `W TOKU` Unify asset scale, materials and colors.
- [ ] **SH-054** `W TOKU` Set up GI, shadows, AO, reflection probes, tonemapping, color grading, fog, sky and clouds.
- [ ] **SH-055** `W TOKU` Improve the water and grass, add wind on vegetation and show wear on items. 0.8: źdźbła trawy z wiatrem, falująca woda z pianą.
- [ ] **SH-056** `W TOKU` Add a day/night cycle, street lights and lit interiors at night. 0.10: światła na straganach i poprawione lampy uliczne.
- [ ] **SH-057** `W TOKU` Don't fix the look with saturation or bloom alone.
- [x] **SH-058** Don't switch the render pipeline without a risk analysis.
- [ ] **SH-059** `W TOKU` Make sure the game looks good during normal play, not only in staged screenshots.

---

## Step 3 — Audio and particle systems (v0.7 Feel)

### Audio. Use real recordings only, with no synthetic beeps or sine waves.

- [ ] **SH-060** `W TOKU` Source sounds from Sonniss GDC bundles, Freesound (CC0 preferred, CC BY with attribution), Kenney, Pixabay, OpenGameArt and ZapSplat. 0.8: zamiast nagrań dźwięki liczone w kodzie, bez cudzych plików. Nikt ich jeszcze nie odsłuchał.
- [ ] **SH-061** `W TOKU` Vehicle sounds: 0.8: silnik, opony, uderzenia, klakson i drzwi z syntezy. Needs listening check.
  - ignition, shutdown and idle
  - load and RPM layers, gear shifts
  - tire roll, skids and brakes
  - suspension and undercarriage hits
  - horn, doors, tailgate and shifting cargo
- [ ] **SH-062** `W TOKU` Ambience: distant traffic, passing cars, birds, wind, leaves, water, rain, distant chatter, shops, industry, and separate day and night moods. 0.8: tła dnia i nocy z syntezy. Needs listening check.
- [ ] **SH-063** `W TOKU` Interaction sounds: 0.8: osobne dźwięki czynności i kroki zależne od nawierzchni. Needs listening check. 0.11: 34 nowe dźwięki prac, zabawek i wygłupów, zmierzone, nieodsłuchane.
  - footsteps per surface (asphalt, grass, wood, metal, gravel)
  - pickup and drop
  - metal, wood, plastic and glass impacts
  - drawers and doors, searching containers, packing
  - phone, transactions, counting money
  - fishing and repairs
- [ ] **SH-064** `W TOKU` Systems:
  - Audio Mixer with volume groups
  - 3D spatial audio and Doppler
  - recording variants and pitch randomization
  - environment reverb and voice limiting
  - proper loops and smooth layer transitions
- [x] **SH-065** Mark any sound that hasn't actually been listened to as "needs listening check".

### Particles and feedback

- [ ] **SH-066** `W TOKU` Add effects: wheel dust, exhaust, tire smoke and skid marks, sparks, debris, water splashes, rain, leaves, dust in abandoned buildings, digging and fishing effects, and a subtle "valuable find" effect. 0.8: kurz, dym, deszcz, rozpryski, iskry i gwiazdki po upadku.
- [ ] **SH-067** `W TOKU` Trigger every effect from real events, surfaces and intensity, never randomly. 0.8: efekty wywołują zdarzenia gry. Bez pełnego przeglądu.
- [ ] **SH-068** `W TOKU` Link physics, audio and VFX together. A crash should produce a sound, particles, a vehicle reaction, a subtle camera reaction and a cargo reaction.
- [ ] **SH-069** `W TOKU` Use pooling and emission limits. 0.8: wspólna pula cząsteczek z limitem na efekt. Niezmierzone pod obciążeniem.

---

## Step 4 — Core gameplay loop (v0.8 Hustle)

Loop: discover an opportunity → decide → acquire the item → transport it → appraise it → sell or invest → grow your wealth → unlock new options

- [ ] **SH-070** `W TOKU` Get rid of "go to A, press E, return to B" tasks.
- [ ] **SH-071** `W TOKU` Item properties: condition, authenticity, rarity, brand, demand, weight, size, repairability, history, and different prices from different buyers.
- [ ] **SH-072** `W TOKU` Money-making systems, polishing the best ones first: 0.8: uprawa, wraki, polowanie, wędkarstwo, wykrywacz, przeprowadzki, cztery lokale, dom i magazyn. 0.9: każdy z czterech lokali ma minutową zmianę za ladą z kolejką klientów, serią i napiwkami. 0.10: zdjęcia do gazety (14 tematów, trzy dziennie), holowanie na zlecenie z właścicielem na dachu, aukcje magazynów z latarką i trójką licytujących. 0.11: koszenie dwóch trawników, łapanie kur, trzy nowe dostawy, jedna gazeta z 24 tematami zdjęć.
  - flipping used items
  - garage sales ✅ 0.7.2 · Old Town, Oak Heights, Glass Yard
  - storage auctions where you buy blind
  - deal hunting and haggling
  - electronics repair
  - watch and jewelry authentication
  - fishing and scrap
  - transport jobs
  - resident requests
  - rare collectibles
  - your own business
- [ ] **SH-073** `W TOKU` Make the player feel curiosity, surprise, risk and satisfaction, and laugh at physics moments. 0.8: dużo sytuacji z fizyki. Śmiech trzeba sprawdzić z ludźmi. 0.11: siłomierz, automat telefoniczny, kucyk, kapsułki, puszki, osiem wygłupów z reakcjami przechodniów.
- [x] **SH-074** Let the player make mistakes, find great deals, take risks and use their own knowledge.
- [x] **SH-075** Add limited-time opportunities, random world events and price differences between sellers.
- [x] **SH-076** Let some tasks emerge from the world instead of from a mission list. 0.9: 24 osobiste prośby mieszkańców (znak ! nad głową).
- [ ] **SH-077** `W TOKU` Balance the economy for many hours of progression. For example, there shouldn't be a guaranteed $2,500 watch on day one. 0.6: zegarek pojawia się w 40% dni, niezweryfikowany daje $120, oryginał 12% za $2,400–4,800, wycena $150. Długi balans nie był mierzony. 0.10: symulacja 1200 magazynów: kupowanie wszystkiego daje średnio $6 na sztuce, 43% to pułapki, obserwowanie Harveya $36.

### The first 30 minutes

- [x] **SH-078** The player understands their situation quickly and has control almost immediately. 0.9: list od wujka na start i karta „What now?” z jednym pomysłem i drogą. U daje inny pomysł.
- [x] **SH-079** They find their first opportunity and interact physically with items. 0.9: karta prowadzi do naczepy obok gracza, potem do lombardu z zamówieniem.
- [ ] **SH-080** `W TOKU` They make a meaningful decision, use the vehicle and earn their first money. 0.9: ta sama karta prowadzi przez załadunek, jazdę i pierwszą sprzedaż. Czas do pierwszej sprzedaży trzeba zmierzyć z ludźmi.
- [ ] **SH-081** `W TOKU` They discover a bigger opportunity and see an attractive long-term goal. 0.9: cele i najtańszy biznes są podpowiadane po pierwszych sprzedażach.
- [ ] **SH-082** `W TOKU` There are no long tutorials or walls of text. Mechanics are taught through natural situations. 0.9: podpowiedź to jedna karta i znacznik w świecie, bez okien z samouczkiem.
- [ ] **SH-083** `W TOKU` Design moments players will remember or show their friends. 0.10: właściciel zepsutego auta spada z dachu przy mocnym uderzeniu i trzeba na niego poczekać.

---

## Step 5 — Characters, animations and NPCs

- [ ] **SH-084** `W TOKU` Replace the current characters with polished stylized models (Quaternius Universal Base Characters, Ultimate Modular Characters, Animated Women). 0.8: własny generator postaci i ręcznie zaprojektowani główni bohaterowie.
- [ ] **SH-085** `W TOKU` Use the Universal Animation Library 1 and 2 and Mixamo.
- [ ] **SH-086** `W TOKU` Add hair, clothing, backpacks, accessories, work outfits and streetwear, selected to fit the style.
- [ ] **SH-087** `W TOKU` NPC behavior: 0.8: charaktery, rozmowy, reakcje na strzał, klakson, upadek i zderzenie. 0.9: gracz odpowiada tonem (miło, żartem, o pieniądzach), a 18 temperamentów różnie to przyjmuje i zapamiętuje.
  - natural movement
  - varied body types and outfits
  - reactions to the player and to events
  - daily routines
  - being in places that fit their role
  - distinctive behaviors
- [ ] **SH-088** `W TOKU` Add idle animations, gestures, head turning and smooth transitions. 0.9: miny i gesty na odpowiedź gracza.

---

## Step 6 — UI and UX

- [x] **SH-089** Replace the "web app in the middle of the screen" look with a professional game UI. 0.6: koniec kremowych modali z Close. Cieniowanie nad światem, naklejki, klawisze akcji, ekran wymiany z listą i inspekcją. Dowód: Playtest06 search, pawn, bag, ray, shop, map, cards.
- [ ] **SH-090** `W TOKU` Use compact NPC dialogues that don't cover the world, with character animation and reactions. 0.6: dolny pas, maszyna do pisania, numerowane wybory 1–3, karta zlecenia. 0.7: karta mowy z przechyloną plakietką imienia, wybory jako pigułki, karta GIG OFFER / CURRENT GIG. Brak reakcji i animacji postaci. 0.8: kamera kadruje rozmówcę, każdy ma własne kwestie. 0.9: trzy tony odpowiedzi, reakcja i wskaźnik nastroju przy imieniu.
- [x] **SH-091** Give the pause menu a distinctive style. 0.6: lewe cieniowanie, duży tytuł, nawigacja W/S i Enter, wspólny styl z ustawieniami. Dowód: pause.png.
- [ ] **SH-092** `W TOKU` Make the phone a real gameplay tool, with smooth pull-out animations and these apps: Marketplace, Messages, Map, Contacts, Bank, Jobs, Listings and Item Info. 0.7: telefon wysuwa się z animacją; działają Flippr (Marketplace, zakładki Browse / My Junk / Wishlist), Texts, Map, Gigs, Bank-ish, Stonks, Brickly i Hot Tips, karta bieżącego zlecenia oraz lista okazji dnia. Item Info jest w plecaku. Brak Contacts i odpowiadania na wiadomości. Dowód: Playtest07 phone, jobs, stocks. 0.8: aplikacje Contacts i News, zdjęcia zleceń z prawdziwych modeli. 0.11: Contacts pokazuje, kto ma kurs i kto czeka na dostawę, także osobę jeszcze niepoznaną. Dowód: Playtest08 phone-contacts-offer, phone-contacts-run.
- [x] **SH-093** Show items visually in the inventory.
- [x] **SH-094** Keep notifications short, the HUD minimal, and typography, colors and icons consistent. 0.7: jeden zestaw toon (Toon.cs) na wszystkich ekranach: Rubik, kremowe karty z obrysem, naklejka gotówki, zakładki hubu, pasek klawiszy, wspólna paleta i glify. HUD to minimapa, gotówka i prompt. Dowód: Playtest07 town, drive, bag, phone, map, jobs, pause, controls, slots, cards, credits, title.
- [ ] **SH-095** `W TOKU` Settings: volume, mouse sensitivity, FOV, camera shake and head bob, clear key bindings, and support for different resolutions. 0.6: dodano odwrócenie myszy, tryb okna i rozdzielczość. 0.7: nowy ekran z suwakami i przełącznikami. Brak zmiany klawiszy i układu dla proporcji innych niż 16:9. 0.8: ekran z listą wszystkich klawiszy. Nadal bez zmiany przypisania.
- [x] **SH-096** Add a Credits / Third-Party Assets screen.

---

## Step 7 — Content expansion → v0.9 Friends → v1.0 Demo

- [ ] **SH-097** `W TOKU` Expand to more districts using the proven approach from the first one. 0.8: doszły tylko nowe sklepy i miejsca w istniejących dzielnicach.
- [ ] **SH-098** `W TOKU` Add more items, vehicles, locations and opportunities, keeping quality first.
- [ ] **SH-099** `W TOKU` Build proper online co-op with synced physics and proximity voice chat. 0.8: co-op do 4 osób w sieci lokalnej, głos w pobliżu i krótkofalówka. Bez próby na dwóch komputerach.
- [ ] **SH-100** Deliver a polished, demo-ready first 30 minutes, then prepare for Steam.

---

## Ongoing rules (every session)

Work loop: analyze → run the game → find the biggest problem → design → implement → run again → test → screenshot → evaluate → fix → retest → save progress → next problem.

Don't stop after a plan, a first implementation, a successful compile, a few assets or one fixed bug.

If the result still looks mediocre, keep going.

### After each stage

Run the game, playtest, check the Console, take player-view screenshots, compare before and after, measure performance, fix regressions and log the results.

Never claim something works based on compilation alone. If something couldn't be tested visually or by ear, say so.

### Assets and licenses

Use only CC0, CC BY, MIT or other licenses that clearly allow commercial use.

Never use NonCommercial, Editorial, Personal-use or unclear-license assets.

Check every asset for license, quality, style, scale, orientation, pivot, materials, pipeline compatibility, colliders, Rigidbody, animations, performance and LODs.

Turn every asset into a configured prefab. A downloaded pack doesn't count as integrated.

Record each asset in `THIRD_PARTY_LICENSES.md`: name, author, source, license and version, license link, attribution, modifications and location. Keep the original license files.

If a download needs a login, CAPTCHA or payment, list the missing files and move on. Never bypass access restrictions.

### Automated QA tools

Test scenes, vehicle collision tests, slope driving tests and cargo transport tests.

Checks for prefabs, missing materials, missing scripts and invalid colliders.

NPC navigation, economy and save/load tests.

Screenshots from fixed positions, plus error and performance logging.

An optional test agent that plays the core loop.

Automated tests catch bugs. They don't prove the game is fun.

### Performance

Set up a test configuration and measure FPS, frame time, CPU, GPU, memory and active object count.

The target is a stable 60 FPS at 1080p on an RTX 4060 Ti-class PC.

Never claim the target is met without measurements.

### Self-assessment (0–10) after each major iteration

Rate graphics, art direction, world design, lighting, physics, controls, game feel, audio, particles, animations, NPCs, gameplay, progression, UI/UX, performance and stability.

Back every score with evidence and don't inflate scores.

9/10 is the aspiration. Weak categories go into the task queue.

### Safety

Keep rollback possible and use Git checkpoints.

Don't delete data, scenes or assets without a reason, and don't overwrite the user's changes.

No paid dependencies, no spending money, and no publishing or uploading private content without consent.

No random libraries or untrusted scripts. Verify package sources.

### End of each session. Record the following in `NEXT_SESSION.md`:

what changed

what was actually tested and the results

what still looks or works badly

which assets are needed

what to do next
