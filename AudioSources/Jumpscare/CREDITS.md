# Capture stinger sources

Retrieved 2 November 2026. All three recordings are published under CC0 1.0:
https://creativecommons.org/publicdomain/zero/1.0/

- **Horror scream1**, Vinrax: https://opengameart.org/content/horror-scream1
  Original download: https://opengameart.org/sites/default/files/scream_horror1_0.mp3
- **String and piano horror stings**, congusbongus: https://opengameart.org/content/string-and-piano-horror-stings
  Original downloads: https://opengameart.org/sites/default/files/abyss_0.ogg
  and https://opengameart.org/sites/default/files/piano_sting.mp3

The downloaded files are retained here. The piano file is a QuickTime audio container despite the author's .mp3 extension; the build tool decodes its actual contents.

`Tools/build_jumpscare_audio.py` excerpts, retunes, envelopes and mixes the recordings with a synthesized low impact. SkeletonHit emphasizes a higher, dry scream; ProfessorHit pitches the voice and chord down. Both are stereo PCM WAV at 44.1 kHz, 1.5 seconds, peak limited to -2.05 dBFS before the game's 0.85 gain. `mix-report.json` records levels and output hashes.

The in-game capture sequence stops competing room/chase audio, holds 90 ms of darkness, then starts one stinger as the face lunges. It does not change system volume.
