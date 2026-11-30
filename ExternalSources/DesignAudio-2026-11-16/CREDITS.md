# Design audio: recorded performances and Foley — 16 November 2026

## Integrated sources (CC0 1.0)

- **16 Monster Growls — StarNinjas**: https://opengameart.org/content/16-monster-growls . Author profile: https://opengameart.org/users/starninjas . Mouth-performed recordings 1, 3, 4, 5, 6 and 8, trimmed, slowed individually, filtered, softly saturated, mixed with 8% of the existing original throat design and short room reflections. Used in GrowlDiscover, GrowlChaseA/B, GrowlSearch, GrowlStrike and GrowlRecover. These are performances from a sound-effects library; they do not imitate a real teacher's voice.
- **Scrapes — AntumDeluge**: https://opengameart.org/content/scrapes . An object dragged over cinder block; takes 1, 2 and 4. Trimmed to 0.21–0.25 seconds, pitched and filtered, with a small layer of the preceding wood contact. Used in Crawl1–3. The original archive includes LICENSE.txt.
- **Wooden Chair Dragged Across Floor 2_1 — Joao_Janz**: https://freesound.org/people/Joao_Janz/sounds/485143/ . Uses the publicly supplied HQ MP3 preview, not the login-required original WAV. Mono conversion, short excerpt, filtering, fades and gain adjustment. Used in Chair, triggered once at the classmate's work desk when a critique starts.

All three source pages explicitly identify CC0; page snapshots and download SHA-256 values are retained alongside this file. CC0 legal text: https://creativecommons.org/publicdomain/zero/1.0/ . Attribution is retained voluntarily.

## Candidate downloaded but not shipped

Monster snarls — Darsycho: https://opengameart.org/content/monster-snarls , monster-snarl-attack.ogg, CC0. Retained for reference only. No sample from this file is used by the current game assets.

## Editing and validation

The reproducible editor is Tools/refine_recorded_design_audio.py. Before/ preserves the replaced game WAVs. Game audio is mono PCM16 at 44.1 kHz; final single-file peaks are 0.39–0.62. Sample-level checks, waveform duration and runtime behavior are verified separately; these measurements do not establish subjective horror quality or replace headphone/speaker listening by players.

Rain, pencil, wood and jump-scare sources from earlier versions keep their existing credits. See Assets/StreamingAssets/DesignAssetCredits.txt and ThirdPartyNotices.txt.
