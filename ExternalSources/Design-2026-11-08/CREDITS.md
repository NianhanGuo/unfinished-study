# Design level external assets — November 2026

Downloaded 8 November 2026. Integrated and verified 9 November 2026.
All newly downloaded models, textures and recordings below are CC0; no attribution is required, but authors and provenance are retained here. Original download URLs and SHA-256 checksums are in `manifest.json` alongside this file.

| Source | Author | License |
| --- | --- | --- |
| [desk_lamp_arm_01](https://polyhaven.com/a/desk_lamp_arm_01) | Yann Kervran, Kuutti Siitonen | CC0-1.0 |
| [painted_wooden_chair_02](https://polyhaven.com/a/painted_wooden_chair_02) | Kirill Sannikov | CC0-1.0 |
| [book_encyclopedia_set_01](https://polyhaven.com/a/book_encyclopedia_set_01) | John Malcolm | CC0-1.0 |
| [stationery_supplies](https://polyhaven.com/a/stationery_supplies) | Mateusz Sadek | CC0-1.0 |
| [industrial_wall_lamp](https://polyhaven.com/a/industrial_wall_lamp) | Kuutti Siitonen | CC0-1.0 |
| [worn_plaster_wall](https://polyhaven.com/a/worn_plaster_wall) | Dimitrios Savva | CC0-1.0 |
| [rusty_painted_metal](https://polyhaven.com/a/rusty_painted_metal) | Amal Kumar | CC0-1.0 |
| [sounds.zip](https://opengameart.org/content/various-sound-effects) | laleksic | CC0-1.0 |
| [rain.wav](https://opengameart.org/content/amb-rain-loop-1) | Kresiek The Furry | CC0-1.0 |
| [tree_creak.flac](https://opengameart.org/content/tree-creaking) | Department64 / AntumDeluge | CC0-1.0 |

Poly Haven license: https://polyhaven.com/license
CC0 legal text: https://creativecommons.org/publicdomain/zero/1.0/

## Changes for this game

- Models converted from glTF into native Unity meshes and prefabs; book geometry reduced to 22% before export; centered pivots and common metre units; shared material/mesh instances.
- 1K albedo, normal, ambient occlusion and metallic/roughness maps converted to Standard metallic/smoothness packing. Material scale, tint, emission and lighting adjusted to the old studio palette.
- Photographed plaster used at a consistent physical scale; old painted metal used on frames and conduits. Existing authored floor/table relief is preserved.
- laleksic recordings: floor_creak1–3, drawer_open, drawer_close, pickup_keys, bell, grind_metal, clang_metal and turn_page. Edited, filtered, pitched and mixed into movement, professor state cues and work interactions.
- Rain recording trimmed, filtered, converted to mono 44.1 kHz and crossfaded to a 24-second loop. Spatially anchored at the window.
- Tree creak pitched and filtered into ceiling strain and neck-probe layers.
- Existing `PencilEdited.wav` reused for grading; recorded by AlterKartoffelsack, CC0, https://freesound.org/people/AlterKartoffelsack/sounds/465944/ (HQ preview edited). Its original attribution is retained in `Assets/Study/ArtV2/SOURCES.txt`. Existing synthetic layers and jump-scare recordings keep their existing licenses.

The historical Max Planck image remains an anatomical reference for the fictional professor, not an imported likeness or a claim about that historical person. The character's existing geometry was repaired and resculpted locally.

## 10 November playtest audio revision

WheelsRefined is filtered and crossfaded from the existing WheelsEdited recording (original credits: Assets/Study/ArtV2/SOURCES.txt). CritiqueImpact combines laleksic CC0 drawer_close and floor_creak1 with a quiet layer of the existing ProfessorHit mix (Vinrax and congusbongus CC0 sources: AudioSources/Jumpscare/CREDITS.md). No source notices were removed. See Tools/refine_playtest_audio.py.
