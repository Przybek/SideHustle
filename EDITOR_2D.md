# Pinebay 2D

1. W Unity 6000.3.2f1 otwórz Assets/Pinebay.unity. Poza Play Mode wybierz **Side Hustle → Pinebay → Open 2D editor**.
2. **Start** wyśrodkowuje parking, **Fit** pokazuje cały plan. Poruszaj mapą prawym lub środkowym przyciskiem, powiększaj kółkiem. Kolory oznaczają edytowalne prefaby. Szare pola pokazują obrysy statycznego otoczenia z pomiaru. Północ jest u góry.
3. Wyszukaj Taxi albo wybierz Buildings. Przeciągnij kartę z miniaturą na plan. Przesuwaj lewym przyciskiem, obracaj R lub Shift+R, duplikuj Ctrl+D, usuwaj Delete. F centruje wybór. Alt chwilowo wyłącza siatkę. Undo i Redo cofają i ponawiają zmiany. Dwuklik w katalogu wskazuje prefab.
4. **Auto Y** dobiera wysokość obecnych płaskich ulic i chodników. Przy niestandardowej wysokości wyłącz tę opcję i edytuj Y. Pod listą możesz ustawić X, Z, kąt i skalę. **Check** sprawdza m.in. skrypty, materiały, kolidery i dostęp przy wybranych wejściach. Sprawdź dojazd w grze.
5. **Save** lub Ctrl+S zapisuje Assets/Resources/PinebayLayout.asset. **Exit 2D** przywraca widok roboczy. Uruchom Play, potem Play Solo. Zmiany mapy obowiązują też w starych zapisach. Wszystkim graczom przekaż identyczny build.

## Biblioteka

- **Generate missing prefabs** tworzy brakujące zasoby ze Streets i StreetLife. Zachowuje istniejące pliki. **Bake thumbnails** przelicza atlas 2D na CPU. Katalog zawiera m.in. 11 fasad i 8 pojazdów dekoracyjnych. Grywalny pickup oraz sklepy z obsługą nadal mają osobną logikę.
- **GameObject → Pinebay → Make reusable prefab** tworzy kopię zaznaczonego obiektu sceny w Assets/Pinebay/Custom. Sprawdź pivot i kolizję. Kliknij Refresh. Tryb z przywróconym układem okien umożliwia też przeciąganie plików .prefab z Project.
- **Apply selected block JSON** stosuje wybrany plik według wzoru Assets/Editor/Depot.json. Użyj nowego id dla kolejnego fragmentu. Powtórzenie istniejącego id zachowuje poprawki. Funkcja PinebayBlocks.Apply przyjmuje ścieżkę pod Assets.
- **Capture initial street layout** służy wyłącznie do pierwszej migracji przy braku mapy. Repozytorium zawiera gotowy układ. Obrysy PinebayContext.json są migawką, zmiany bazowej geometrii wymagają aktualizacji.
- **Test 3D suspension**, **Test editing on scratch copy** i **Validate layout** wypisują wyniki w Console. Podczas pracy w aktywnym Focus 2D ukryte jest renderowanie zakładek Scene. Utrata fokusu przywraca ich widoczność.

## Pochodzenie

Edytor jest własnym rozszerzeniem Unity. [Polecony projekt PSU](https://github.com/NexGenProjects/psu-360-beta-private-server/blob/main/missionimporter/MissionImporter.csproj) buduje osobny program WinForms dla .NET Framework 4.8. W przeglądanym drzewie nie znaleziono pliku ze zgodą na integrację. Kod i zasoby PSU nie trafiły do gry.
