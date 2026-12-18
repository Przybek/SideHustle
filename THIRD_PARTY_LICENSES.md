# Side Hustle · Third-party assets

This notice covers the external art, motion and fonts in the Pinebay asset banks. Links lead to the credited creators, repositories or license texts. The names below match the entries stored in the game. Project paths are relative to the Unity project.

## Models and textures

All models and textures in this section were released under [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/). The credits are voluntary. Each heading applies to every item listed under it.

**Streets** means `Assets/Resources/Streets.bytes`. The conversion tool `Tools/bake_models.py` triangulated and indexed the OBJ meshes, changed the coordinate convention and converted material colors into vertex data. The game applies its own scale, placement and shaders.

**StreetLife** means `Assets/Resources/StreetLife.bytes`. The tool `Tools/bake_streetlife.py` converted GLB and OBJ models into indexed meshes, adapted axes and colors, removed water surfaces on river props and sampled the KayKit palette for vertex colors.

Editor prefabs derived from these banks in `Assets/Pinebay/Prefabs/` and their shared resources in `Assets/Pinebay/Shared/` use the same source models and credits. The prefab variants add project-specific settings and placement.

### Realistic Car Pack · November 2018

[Quaternius](https://quaternius.com/) · Streets · 7 models

`NormalCar1`, `NormalCar2`, `SportsCar`, `SUV`, `Taxi`, `Cop`, `SportsCar2`.

### Ultimate Textured Building Pack · December 2019

[Quaternius](https://quaternius.com/) · Streets · 11 models

`2Story_Balcony_Mat`, `2Story_Center_Mat`, `2Story_GableRoof_Mat`, `3Story_Balcony_Mat`, `4Story_Center_Mat`, `4Story_Wide_2Doors_Mat`, `4Story_Wide_2Doors_Roof_Mat`, `6Story_Stack_Mat`, `2Story_Wide_Mat`, `1Story_GableRoof_Mat`, `2Story_Columns_Mat`.

### Ultimate House Interior Pack · June 2020

[Quaternius](https://quaternius.com/) · Streets · 9 models

`Houseplant_6`, `Houseplant_8`, `Houseplant_4`, `Trashcan_Green`, `Trashcan_Cylindric`, `Couch_Medium1`, `Light_Chandelier`, `Chair_1`, `Table_RoundSmall`.

### Ultimate Food Pack · October 2019

[Quaternius](https://quaternius.com/) · 13 models

- Streets · `Bread`, `Apple_Green`, `Pizza`, `Soda`, `Donut1`, `Orange`, `Burger`, `Bottle1`.
- StreetLife · `Hotdog`, `Croissant`, `Fries`, `BurgerLarge`, `Bottle2`.

### Stylized Nature MegaKit · Standard

[Quaternius](https://quaternius.com/) · Streets · 7 models and 4 textures

`CommonTree_1`, `CommonTree_2`, `Pine_2`, `Pine_4`, `Bush_Common_Flowers`, `Rock_Medium_1`, `Fern_1`.

The source PNGs were copied unchanged into `Assets/Resources/` as `Leaves_NormalTree_C.png`, `Leaf_Pine_C.png`, `Leaves.png` and `Flowers.png`. Unity may re-encode textures when building the game.

### Kit Cidade Low Poly · Low Poly City Kit

[Kayque Rotondo and Cláudia Dias Roxinol](https://github.com/kayquer/kit-cidade-lowpoly) · [Creator page](https://kkyqr.itch.io/low-poly-city-kit) · StreetLife · 13 models

`ponto_onibus`, `bicicletario`, `bicicleta`, `lixeira_seletiva`, `banco_praca`, `vaso_planta`, `bebedouro`, `orelhao`, `caminhao`, `barco_pesca`, `canoa`, `boia_rio`, `garca`.

### KayKit Restaurant Bits · 1.0 Free

[Kay Lousberg](https://www.kaylousberg.com/) · StreetLife · 13 models

`crate_buns`, `crate_lettuce`, `crate_carrots`, `crate_tomatoes`, `crate_potatoes`, `crate_onions`, `chair_A`, `chair_B`, `table_round_A_small_decorated`, `ketchup`, `mustard`, `menu`, `pot_A_stew`.

The palette comes from `restaurantbits_texture.png` in the same pack.

### Cute Fish Pack · February 2020

[Quaternius](https://quaternius.com/) · StreetLife · 1 model

`Boat`.

## Character motion

Both Standard libraries by [Quaternius](https://quaternius.com/animviewer.html) were released under [CC0 1.0 Universal](https://creativecommons.org/publicdomain/zero/1.0/). Credit is voluntary. The tool `Tools/bake_motion.py` extracted local transforms from the in-place GLBs at 30 samples per second, keeping 23 bones in `Assets/Resources/Residents.bytes`. The game blends poses on its own characters.

**Universal Animation Library 1** · `UAL1_Standard.glb` · 13 clips

`Idle_Loop`, `Idle_Talking_Loop`, `Walk_Loop`, `Walk_Formal_Loop`, `Jog_Fwd_Loop`, `Sprint_Loop`, `Sitting_Idle_Loop`, `Sitting_Talking_Loop`, `Dance_Loop`, `Fixing_Kneeling`, `PickUp_Table`, `Interact`, `Jump_Loop`.

**Universal Animation Library 2** · `UAL2_Standard.glb` · 5 clips

`Idle_FoldArms_Loop`, `Idle_TalkingPhone_Loop`, `Walk_Carry_Loop`, `Yes`, `Idle_No_Loop`.

## Fonts

All three fonts use the [SIL Open Font License 1.1](https://openfontlicense.org/open-font-license-official-text/). Keep the copyright notices and full license texts in [Lato-OFL.txt](Lato-OFL.txt), [Barlow-OFL.txt](Barlow-OFL.txt) and [Rubik-OFL.txt](Rubik-OFL.txt) with redistributed copies. The project uses local filenames for all fonts. Lato and Barlow are unchanged. Rubik is modified as recorded below.

### Lato Bold · version 2.015

[Lato](https://www.latofonts.com/) by tyPoland Lukasz Dziedzic with Adam Twardoch and Botio Nikoltchev. Project file `Assets/Resources/Body.ttf`.

The font metadata and the accompanying license file carry different date ranges. Both notices are retained here.

> Copyright (c) 2011-2015 by tyPoland Lukasz Dziedzic (http://www.typoland.com/) with Reserved Font Name "Lato".

> Copyright (c) 2010-2014 by tyPoland Lukasz Dziedzic (team@latofonts.com) with Reserved Font Name "Lato"

### Barlow Condensed ExtraBold Italic · version 1.408

[Barlow](https://github.com/jpt/barlow) by Jeremy Tribby, The Barlow Project Authors. Project file `Assets/Resources/Title.ttf`.

> Copyright 2017 The Barlow Project Authors (https://github.com/jpt/barlow)

### Rubik Bold and Rubik Regular · version 1.100

[Rubik](https://github.com/googlefonts/rubik) by Hubert & Fischer, Hebrew by Meir Sadan. Project files `Assets/Resources/Display.ttf` (Bold) and `Assets/Resources/Rounded.ttf` (Regular), copied from the Windows font folder on 2026-12-19. The license field in each file names SIL OFL 1.1. Rubik carries no Reserved Font Name.

**Modified version.** The GPOS, GDEF and DSIG tables were removed from both files. Unity's legacy font importer misplaced Rubik's class-based kerning pairs (for example T-r and V-a), so letters overlapped. Glyph outlines, metrics and names are unchanged. The modified files remain under OFL 1.1 and are imported in Unity under the names "Pinebay Display" and "Pinebay Rounded".

> Copyright (c) 2015 by Hubert & Fischer. Hebrew characters (c) 2016 by Meir Sadan.

The companion lists [CREDITS.txt](CREDITS.txt), [LIFE-CREDITS.txt](LIFE-CREDITS.txt) and [MOTION-CREDITS.txt](MOTION-CREDITS.txt) identify the original pack names used by the conversion tools.
