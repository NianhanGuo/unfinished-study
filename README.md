# Unfinished Study

A first-person horror game about finishing art-school assignments while the studio turns against you. Choose between two independently accessible chapters: **Drawing**, where looking away gives skeletons time to move, and **Design: Office Hours**, where collecting materials can bring you into the professor's path.

Created by **Nianhan Guo**. This repository contains the Unity project and editable development assets. The game is an evolving playable prototype.

| Drawing | Design: Office Hours |
| --- | --- |
| ![A skeleton among easels and still-life subjects](Assets/Study/Resources/MenuDrawing.png) | ![The worn design workshop and its illuminated model table](Assets/Study/Resources/MenuDesign.png) |

Captured from the current Unity scenes. Static menu images omit film grain for clarity.

[Play in your browser](https://nianhanguo.itch.io/unfinished-study) · [Download releases](https://github.com/NianhanGuo/unfinished-study/releases)

## Play in Unity

1. Install **Unity 6000.0.34f1** through Unity Hub.
2. Clone this repository and add its root folder as a Unity project.
3. Allow Unity to import assets and resolve packages. Git is required for the editor's Git-based Unity MCP package.
4. Open `Assets/Study/Studio.unity` and press **Play**.
5. Select **Begin**, then choose either assignment. Read the handwritten briefing before entering the room.

The project uses Unity's **Built-in Render Pipeline**. Design is assembled into its own scene at runtime; enter it through the assignment menu. Blender and Python are only needed to regenerate source artwork, not to play.

## The assignments

### Drawing

Observe three still-life subjects, memorize them, and draw from memory. Release the drawing input to look up and replenish your memory. Your light stops the skeletons, but drawing divides your attention; watch behind you as well as in front. Finish all three drawings to complete the assignment.

### Design: Office Hours

Repair your model's **base, facade, and display** by collecting supplies and completing tasks around the workshop. Repairs can be approached in different orders. Some materials require entering the professor's office while he works. Being noticed can trigger a pursuit; later, he leaves the office to patrol. Use tables and partitions to break sightlines, manage your sprint, and move when his neck reaches into hiding places. The sketchbook contains a room map and repair diagrams. Submit the completed model to finish.

Classmates and critique events contribute to the classroom atmosphere. Both chapters include capture sequences with jump scares.

## Controls

| Action | Drawing | Design |
| --- | --- | --- |
| Move | W A S D | W A S D |
| Look | Mouse | Mouse |
| Draw | Hold Space or left mouse button | — |
| Observe / memorize | Release drawing input and face a subject | — |
| Sprint | — | Hold left Shift |
| Crouch | — | Hold C or left Ctrl |
| Interact / work | — | E / hold E when prompted |
| Map and repair diagrams | — | Tab |
| Pause | Esc | Esc |

In the pause menu, the **small notebook icon beside Controls** reopens the current assignment's instructions. Escape returns to the pause menu. The volume slider controls master volume, including interface sounds.

## Latest changes

- v0.8.2 replaces the sharp instruction-page scratch with short, softened paper-open and paper-close recordings in both chapters. Buttons and volume ticks are about 3 dB louder; master-volume settings remain unchanged. Mouse and keyboard navigation share the same cues.

- v0.8.1 removes animated film grain, bypasses screen-space contact shading on the rotating cover, and replaces the chapter-card glyph lettering with complete brush-painted words. Selected cards use brighter ink, a thicker border, and a scratch underline.
- Movement-driven camera motion: idle breathing and walking sway in both chapters, plus sprint and crouched movement in Design. Crouching changes camera height smoothly. Drawing and working reduce motion; paused and notebook views remain steady.
- Current scene screenshots for both chapter cards, without baked film grain.
- Hand-painted interface lettering, taller pause-menu text, and restrained red selection feedback.
- A notebook icon replaces the long assignment-notes button. The volume slider displays its complete circular handle.
- Distinct short sounds for button activation, returning, opening notes, and adjusting volume. A persistent 2D audio source preserves clicks across scene changes and limits rapid repetition.
- Worn furniture, damaged windows, sculpted character details, blood marks, material relief, and chapter-specific lighting and audio.

## Builds and versions

[GitHub Releases](https://github.com/NianhanGuo/unfinished-study/releases) is the destination for versioned builds. Each published version should retain its own tag, source snapshot, browser ZIP, and Mac ZIP. New versions must not overwrite earlier release files. Check the release assets for availability.

For browser play, upload the Web ZIP to itch.io as an HTML game with `index.html` at the archive root. A fresh build is required to include source changes. Local Unity output folders, applications, and build archives are excluded from Git history.

To build a versioned release, use **Study → Release → Build Web / Build Mac**. Output goes to the adjacent `Releases/v{version}-{date}` folder. Alternatively, use Unity's **Build Profiles** with `Assets/Study/Studio.unity` included. Install the matching macOS or Web platform module first. macOS builds created locally are not Apple-notarized distributions.

## Project structure

| Location | Contents |
| --- | --- |
| `Assets/Study/Scripts` | Drawing, shared UI, camera motion, sound, and runtime checks |
| `Assets/Study/Scripts/Design` | Office Hours tasks, professor, classmates, navigation, and presentation |
| `Assets/Study/Resources` | Runtime meshes, materials, textures, shaders, and audio |
| `Assets/StreamingAssets` | Distributed asset credits and notices |
| `Assets/Study/Editor` | Importers, scene builders, and development tools |
| `Blender` | Editable modeling sources |
| `Tools` | Optional artwork, audio, and validation scripts |

`StudyTuning.cs` centralizes gameplay tuning. Editor builders regenerate artwork and scenes; duplicate a scene before rebuilding if you have made manual edits.

Recent validation includes Unity compilation, camera-motion behavior, menu-image loading, assignment-note opening/return behavior, and interface-audio loading. Automated checks and staged art screenshots are development aids, not a complete human playthrough. Further playtesting and performance work remain.

## Credits and process

Concept, creative direction, playtest feedback, and iteration decisions are by Nianhan Guo. Development uses AI-assisted programming and art workflows alongside original procedural work and third-party assets. Not every included asset was authored manually or from scratch.

Asset-specific notices are retained in [`Assets/StreamingAssets`](Assets/StreamingAssets) and source folders. Historical development notes may use Chinese; the README files are in English.

Interface clicks use **Kenney's [Interface Sounds](https://kenney.nl/assets/interface-sounds)** under **CC0**. Soft instruction-page cues are edited from **laleksic's [Various Sound Effects](https://opengameart.org/content/various-sound-effects)**, also CC0. The original license and file mapping are in [`Assets/Study/Resources/UIAudio`](Assets/Study/Resources/UIAudio). Other assets retain their own licenses; this repository does not assign a blanket public-domain license to all content.

Content includes blood, distorted bodies, violence, loud sounds, and jump scares.
