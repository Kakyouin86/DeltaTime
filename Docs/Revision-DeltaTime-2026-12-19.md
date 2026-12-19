# Δt (DeltaTime): revision 2026-12-19 (Unity 6.3, intro, settings, F2, screen, web, race bugs)

Leo, 2026-12-19: "lo de siempre, el curado, settings, f2, la resolucion, webgl, cheats, el logo de Osaka Studios" and "embellecerlo pero sin volverse locos".

**Before touching anything:** two local git tags (not pushed): `v2.0-itch` and `pre-revision-2026-12-19`, both = `d434491` (the repo as it was). To see or take back any file as it was: `git show pre-revision-2026-12-19:<path>` (with the old name for a renamed scene, e.g. `"Assets/Scenes/Stage 01.unity"`).

## 1. Unity 6000.3.29f1 (#DT-UNITY63)

The project was on 6000.2.9f1, which is not installed on this computer. It now opens in **6000.3.29f1** (Windows, Mac, Linux and Web modules installed).

- Done first on a copy of the project, then the files Unity changed were brought here: `ProjectVersion.txt`, `Packages/manifest.json` + `packages-lock.json`, `GraphicsSettings.asset`, `ShaderGraphSettings.asset`, `UniversalRenderPipelineGlobalSettings.asset`, the ProBuilder settings, `EditorBuildSettings.asset`, the new `ProjectSettings/PackageManager.policy`, and about 70 picture `.meta` files that Unity rewrites in its newer format (the same pictures, same import; it would do it anyway on the first open).
- **Physics did not change.** `DynamicsManager.asset` and `TimeManager.asset` were not rewritten, and the values Unity reads are the ones in the file (read in batch mode): gravity -9.81, contact offset 0.01, bounce threshold 2, solver 6 / 1 iterations, sleep 0.005, max angular speed 50, physics step 0.02. The code already used the Unity 6 names (`linearVelocity`, `linearDamping`, `FindFirstObjectByType`).

## 2. Intro, scenes, settings, F2

| # | Done | If it fails |
|---|---|---|
| #DT-SCENES1 | Scenes `00 - Osaka Studios`, `01 - Stage 01` (same GUIDs; the `Stage 01` folder with the stage's lighting keeps its name, Unity links it by GUID). Build Settings follow. | Rename back and fix Next Scene on the logo's Osaka Studios Script. |
| #OSAKA-SKIP3 | Osaka Studios logo: one load only (the skip and the end of the wait could both load the stage); the fade out stops the fade in; the Cheat Panel Key and clicks on the open panel never skip it. Skip choice in the settings (Key Button Or Click, default, as before / Key Or Button Only / No Skip). | `git show pre-revision-2026-12-19:Assets/Scripts/OsakaStudios.cs` |
| #OSAKA-INTRO2 | A skip fades to black in half a second (it cut at once); the "Yooo" fades out with the picture; logo at 1920x1080, scale 1, aspect kept (it was a 25000x15000 picture at scale 0.08); canvas on Expand; the fade object is *Black Fade Screen Image*; the logo picture imported at 4096 (was 2048), no compression, WebGL 2048. | `git show` the scene / `.meta` back. |
| #DT-SETTINGS1 | `DeltaTimeSettings` (Tools > DeltaTime Settings, `Assets/Resources/DeltaTime Settings.asset`): Cheat panel (On / Off), Cheat Panel Key (F2), Screen Shape, Osaka Studios Skip, all with infotips; "Restore Defaults" on top; under the fields, **QA cheats (Play only)** = the panel's buttons. | Settings > Cheat panel = Off. |
| #DT-CHEATS1 | `DeltaTimeCheatPanel` (F2): the same panel, look and behaviour as the other games'. Esc with the panel open only closes the panel (it does not pause the race). See the table below. Leo OK'd this list of cheats (2026-12-19: "cheats si, en ambos"). | Settings > Cheat panel = Off. |
| #DT-AIKEY1 | Key I (Enable AI) switches on the computer car, as the itch.io page says ("una IA que maneja sola para ver la pista"). It was first taken out by mistake in this revision and is back. Fixed on the way: the computer car compared its next road point with the lap-gate number (a different count), so it could stop following the road; now it reads the road-point number (Checkpoint Number AI). Key I also logs a `[Race]` line. **Not checked with the eyes.** | `git show` CarController / CheckpointChecker back. |

**Cheat panel:**

| Section | Buttons |
|---|---|
| Car | Reset car (as R, without its 2 s wait), Next gate > (the car onto the next lap gate, which counts; on the finish line the lap ends), Clear best lap |
| Speed | x0.25 to x6 (it waits while the race is paused) |
| Screen | Hide UI (the HUD) |
| Go to scene | the two scenes |

## 3. Screen and web (#DT-SCREEN1, #DT-WEB1)

- **Screen shape** (`GameScreenShape.cs`, the shared file): the picture is always 16:9; other screens get black bars (Settings > Screen Shape: Exact 16x9 by default, Keep 16x9 Picture, Fill Screen = as v2.0). The stage's HUD canvas is on **Expand** (it matched the width).
- Player Settings: default screen **1920x1080** (was 1024x768, 4:3), **Run In Background on** (was off), **single instance** on, application id `com.OsakaStudios.DeltaTime` (was the template's).
- Web: template **Itch Embed** (was Default), default size **960x540** (was 960x600), **Gzip** with decompression fallback (was Brotli without fallback), memory 32 as before.
- Build: All Platforms names the files **DeltaTime** by default (the product name starts with the Greek letter Δ, which some zip tools and upload pages mangle); it can be changed in the Build window.

## 4. Bugs fixed

| # | What was wrong | Done |
|---|---|---|
| #DT-GATES1 | **The computer cars' 22 checkpoints counted as the first lap gate** (they share the tag and trigger, and their number was 0). Driving through one before gate 1 moved the lap on, so **R could send the car about 200 m ahead** and the lap order broke. | They are not lap gates any more (number -1, set at the start); the 4 lap gates, which are in both lists, keep 0-3. |
| #DT-RESET1 | R put the car on the gate with the heading it had (after a spin: facing a wall or the wrong way) and kept its spin. | The car is put on the gate stopped and **facing the road** (towards the next point of the road after the gate). |
| #DT-FALL1 | Off the edge of the map the car fell for ever (R was the only way back). | 30 m under the track it goes back to the last gate by itself (Fall Reset Depth on the car, 0 = never). |
| #DT-PAUSE1 | In the pause (Esc), R still moved the car under the pause screen. | Nothing of the car runs while paused. |
| #DT-MUSICVOL1 | The volume set with O / P went back to full on every track change (T, or the end of a song); a track change during the pause got stuck mid-fade. | The new track plays at the chosen volume; the fade runs on real time. |
| #DT-RIVALS1 | The race position and the "rubber band" ran every frame on the switched-off old player car and firetruck (the stage is a time trial; the position display is hidden). | They run only when there are rivals switched on. |
| #DT-AWAKE1 | The car wrote its lap counter in Awake, where the UI manager might not exist yet. | Done in Start. |
| #DT-CHECKER1 | Each car's checkpoint trigger told **the first car found in the scene**, not its own: with the computer car on (key I), its passes through the lap gates could count laps for the player, and the player's passes moved the computer car's road target. | Each trigger tells its own car (found in Awake, before the car takes its sphere out). |
| #DT-AILAP1 | The computer car (key I) set the HUD lap counter back to 1 when it started; at the end of a race the old car read the lap-gate list with a road-point number (out of range). | Only the player's car writes the lap counter; the road points are read. |
| #DT-V1RB1 | The old car controller (the computer car's) had its sphere check backwards (`== null`), so the sphere never left the car and the ground drag was never read (0). | `!= null`, as the code meant: the sphere leaves the car and the ground drag is the sphere's own. **This can change how the computer car drives: to see.** |

**The end of the race (#DT-RACEEND1).** Leo: "la carrera podria terminar y darte el tiempo, y dsps restart o exit". Before, the laps went on for ever (the "1/3" text was commented out, `FinishRace` / `ExitRace` were empty, the results panel was never shown), and **the pause screen had no buttons**: its Resume / Menu / Quit buttons, and the results panel's button, were instances of a prefab missing from the project (`Missing Prefab with guid f79b1eff...`), so nothing showed under "PAUSED".

- After `Race Manager > Total Laps` (3) the race ends: the controls let go (the car rolls to a stop), the clocks stop, Esc no longer pauses, and the results panel shows "RACE COMPLETED!", the total time and the best lap, with **Restart** (selected) and **Exit**. The HUD shows the lap as "1/3" (the counter is now as wide as the LAP label, lined up with it). `Total Laps` 0 = no end, as before.
- The pause screen has **Resume** (selected), **Restart** and **Exit**. The missing-prefab placeholders were taken out of the scene (4); the new buttons are in the scene (not made at Play), dark with the panel's own picture (`UI_Panel.png`), yellow when selected, LiberationSans; keyboard / gamepad can move between them.
- Restart loads the stage again (countdown first). Exit closes the game; the web build cannot close its page, so there it goes back to the Osaka Studios logo; in the Editor it stops Play.
- `[Diag]`: `[Race] Finished: 3 laps in X s, best lap Y s`, `[Race] Restart`, `[Race] Exit`.
- Code: `CarControllerV2` (`raceTime`, the end after the last lap, `ShowLap`), `RaceManager` (`raceFinished`, `FinishRace`, `ExitRace`), `UIManager` (`ShowResults`, `ResumeRace`, `RestartRace`, `FormatTime`, the two first-selected buttons). The scene was edited by a one-off batch script (deleted). To undo: `git checkout` of those three scripts and the scene.

## 5. Marketing (#DT-MKT1)

`Marketing/` is new in this repo: the itch.io page (description ES + EN, header, background, section headers, theme), the covers with the Osaka Studios logo (630x500 + 1260x1000 master, and the original), the YouTube texts (before / after) and the Mac fix text. Copied as they are from the all-games backup, where DeltaTime's material lived alone until now. From now on a change goes here first, then to the backup.

## 6. Shared tools and diagnostics (#DT-TOOLS1, #DT-DIAG1)

Copied as they are in the other games (byte-identical, same GUIDs, no clash in this project): `GameDiagnostics` + `GameDiagnosticsSettings` and `GameDiagnosticsMenu` (Tools > Diagnostics, on by default), `BuildAllPlatformsTools` (Tools > Build: All Platforms and one per platform, with the Build window), `SettingsResetDefaultsHeader`, `InspectorLiveRepaint`, `GameScreenShape`, the `Itch Embed` WebGL template. Second pass (Leo: "Revisa AMBOS PROYECTOS"): also the checkers (Tools > Checkers) and the tool windows (Asset Renamer, Create Animated Effect Object, Find Asset References, Missing Scripts Cleaner, Sorting Layer Checker, Sprite Sheet Slicer, Trailer Tools, Unused Asset Analyzer, Hierarchy Color) with their runtime helpers and a basic `DestroyThisGameObject` (the effect tool adds it), the 2D Sprite package they need (`com.unity.2d.sprite`), and the audit scripts in `Tools/`. The checkers skip TextMesh Pro, Rewired, the bought packs (Weather Maker, the sky, the snow mountain, Star Sparrow, the racer course pack) and anything Not Used. This game's own values: `Assets/Scripts/Editor/SharedToolsProject.cs` and `Assets/Scripts/SharedToolsProjectRuntime.cs`.

The game's own `[Diag]` lines: `[Logo] Skipped`, `[Race] Lap N in X s`, `[Race] Paused / Resumed`, `[Race] Computer car switched on (key I)`, `[Car] Fell off the track ...`, `[Screen] Shape ...`, `[Cheats] ...`.

After any build, `ProjectSettings/UnityConnectSettings.asset` turns `m_Enabled` to 1 by itself: put it back (`git checkout`) before a commit.

**Not done:** collision mode / interpolation of the car.

## 7. Fonts, Not Used, infotips, Rewired (second pass)

**Fonts (#DT-FONTS1).** The 112 fonts of the other games are here now, all in `Assets/Fonts/Not Used` as "<name> (Not Used)" with the shared GUIDs (fallback lists emptied), plus `Assets/Fonts/Licenses`. The game's HUD uses only TextMesh Pro's LiberationSans, so none of the 112 is in use.

**Not Used (#DT-NOTUSED1).** Nothing deleted. What Unity says the build does not use (both build scenes, `Resources`, the project settings), only in the game's own files (TextMesh Pro, Rewired and the bought packs untouched). At the top of `Assets`, renamed with " (Not Used)": `Kenney Car Kit.zip`, `Racer (Complete Project Files).zip`, `Readme.asset` (the URP template's), `Osaka Studios - 01 (Logo)` and `16 (Logo)` (15 is the intro), `Î”t (DeltaTime) - Logo 01` to `08` (09 is the icon). Everything else of the game's own (scripts, music, settings, scenes, the four loose materials, the mixer, the terrain) is used. Moves with their `.meta` (same GUIDs), Unity closed. Checked after: nothing the build uses has "Not Used" in its path, 0 duplicate GUIDs, 0 files without `.meta`.

**Infotips (#DT-TIPS1).** Every field of the game's 13 scripts has a tooltip now (167 added) and every class a summary saying what it does and on which Stage 01 object it is. Only added lines (the one exception: `UIManager`'s `resultsScreen, pauseScreen, trackUnlockedMessage` split into three lines to give each its tooltip); encodings and line endings kept.

**Rewired (#DT-REWIRED1).** 1.1.59.1 to 1.1.65.4 (the version of the newest games). Where a file's GUID was different (documentation pages, three folders, Rewired's own editor settings, none used by the game) the old `.meta` stays. The input setup lives in the stage's Rewired Input Manager and was not touched. Three files the new version no longer has stay (`SDL2.zip`, two TV-remote maps). Weather Maker (1.9.0, the bought weather pack) not updated: no newer copy in the other games.

**Packages (#DT-PKG1).** Leo: "esto si hay que actualizar, HACELO". Patch updates for Unity 6: Cinemachine 3.1.4 to 3.1.8, Input System 1.20.1 to 1.20.2, Visual Studio Editor 2.0.26 to 2.0.30, Version Control 2.14.0 to 2.15.0, AI Navigation 2.0.16 to 2.0.17, Rider 3.1.0 to 3.1.3 (`Packages/manifest.json`; Unity writes the lock file when it resolves them). ProBuilder 6.1.4, Timeline 1.8.13 and Visual Scripting 1.9.13 are already the newest for Unity 6.3.

**Console notes seen by Leo after opening:** "This project uses Input Manager, which is marked for deprecation" is Unity 6.3's notice (the old Input Manager is on, "Both", as the code reads keys with `Input`); "JobTempAlloc ... leak" lines are Unity's own; "Tree prefab at index 0 is missing" comes from the snow pack's own demo terrain (`Snow Mountain Tracks (Environment)/terrain.asset`: 1682 trees of one type with no prefab), used only by the pack's sample scene, which is not in the build. The stage's terrain (`Snow Terrain.asset`) has no trees and no missing layer. The pack is bought: left as it is.

**Found and not fixed (listed for Leo):** the hover tilt of `CarControllerV2` adds up every frame (only the ground-tilt correction holds it; hover is on for one of the two V2 cars); `MusicSwitcher`: T during a crossfade starts a second fade on top, and the song-name fade stops in the pause; `DisableOverTime` hides its object at once the second time; `CameraSwitcherV2` does not apply its start camera; `RaceManager`'s "Checkpoint References" header does not show (cosmetic); the "PAUSED" and "Next Track Unlocked" texts point at a font asset that is not in the project (TextMesh Pro draws them with its default font).

## 7b. Leo's test notes, 2026-12-19 afternoon

- **One highlighted button at a time (#DT-HOVER1).** Leo: "dos botones a la vez no" (the one picked with the keyboard stayed yellow while the mouse lit another). New `SelectOnHover` on the five pause / results buttons: pointing at a button selects it; the buttons' Highlighted colour is now their Normal colour, so only the selected one is yellow.
- **Fonts (#DT-FONT1).** "GO", "PAUSED" and "Next Track Unlocked" pointed at a font asset missing from the project (the MissingReferenceChecker warned at each Play; TextMesh Pro drew them with its default font). They use LiberationSans SDF now, the font TextMesh Pro was falling back to, so they look the same.
- **Game keys in F2 (#DT-KEYS1).** Leo: "en cheats falta habilitar la IA ... las teclas del juego en f2". New "Game keys" section in the panel and in Tools > DeltaTime Settings: Computer car (I) on / off (key I only switches it on), Camera (C), Next song (T), Volume - (O), Volume + (P); Reset car says (R). Each says and logs what it did. Code: `CarControllerV2.SetComputerCar`, `CameraSwitcherV2.NextCamera`, `MusicSwitcher.MusicVolume`.
- **Computer car, first fix (#DT-AIORDER1).** Leo: "empezar a revisar la IA porque anda media como el orto". Its road (`Race Manager > All Checkpoints AI`) had Snow Checkpoint - 05 before 04: past 04 it drove on to 05, turned back 150 degrees to 04 and turned again 152 degrees to 06. Swapped: 03, 04, 05, 06 now.
- **Computer car, better (#DT-AI2).** Leo: "si, la ia mejorala". In `CarController` (the computer car), new header "AI Corners And Recovery": (a) before a road point where the road turns more than `AI Corner Angle` (60 degrees), within `AI Corner Brake Distance` (35), it caps its speed (down to `AI Corner Speed`, 45% of Max Speed, at the 150-degree corners) and lets off the throttle above it: before, it only eased to 80% throttle and ran wide at points 10, 14, 15, 16, 22; (b) a road point close behind it (`AI Give Up Point Range` 14, more than 100 degrees off its nose) is given up for the next one: its turning circle is about 9.5 units wide whatever its speed, so it could circle a point for ever; (c) almost still for `AI Stuck Seconds` (3) or below the lowest road point by `AI Fall Reset Depth` (30): back on the last road point facing the next one (the player's car does this since #DT-FALL1). `[Diag]`: `[AI] Gave up road point N`, `[AI] Stuck for 3 s / Fell off the map: back on road point N`. Compiled; not yet watched in Play.

- **Times without m / s (#DT-TIME1).** Leo: "Se ve feo el m y s". Every time (lap, best lap, results) is now `00:00.000` (minutes:seconds.thousandths); the best lap shows `--:--.---` until the first full lap, and again after F2 > Clear best lap. Scene texts and the 7 places in the scripts.
- **Music and SFX sliders in the pause (#DT-SOUND2).** Leo: "Podrias poner volumen y sfx ? slider?". MUSIC: the same volume as O / P (the slider follows the keys). SFX: engine, tyres and crashes, through the `Main Mixer` SFX group (new exposed parameter `SFX Volume`, in dB). Both kept between sessions (PlayerPrefs `DeltaTime.MusicVolume`, `DeltaTime.SfxVolume`).
- **Controls list in the pause (#DT-KEYS2).** Leo: "podemos tambien poner en options mostrar los botones/comandos para jugar? las teclas". CONTROLS (second button): ACCELERATE W / UP, BRAKE / REVERSE S / DOWN, STEER A / D / LEFT / RIGHT, BRAKE SPACE, HANDBRAKE N, CAMERA C, RESET CAR R, COMPUTER CAR I, NEXT SONG T, MUSIC VOLUME O / P, PAUSE ESC (the Rewired keyboard map). BACK or Esc goes back. The pause now reads: RESUME, CONTROLS, RESTART, EXIT, AI, MUSIC, SFX.
- **Camera name in F2 (#DT-CAMNAME1).** Leo: "ponele nombre a la camara que tengo usada". The button reads `Camera (C): Follow` / `Camera (C): Top Down` (the camera object's name without "Main Camera").
- **Computer car: difficulty and walls (#DT-AI3).** Leo: "a la IA estaria bueno ponerle dificultad. Ojo que choca mucho". DeltaTime Settings > Computer car > AI Difficulty (Easy / Normal / Hard, Normal by default), also in the pause (AI: NORMAL button) and F2 (Game keys); the player's pick is remembered (PlayerPrefs `DeltaTime.AIDifficulty`) and wins over the setting. Easy: 80% speed, slower into corners; Normal 93%; Hard 108% (its top speed too), braver in corners. Walls: three rays ahead (straight and 30 degrees to each side, about 6 units plus 0.7 per m/s) see walls, rocks and cars (not the floor); a side hit steers it away, a straight-ahead hit slows it (to 80% .. 20% throttle) and steers it to the freer side. New fields under "AI Walls".
- **Values saved in the scene (#DT-BAKE1).** Leo: "todo bakeado?". The values the scripts set at Start are now saved in `01 - Stage 01` with the same lookups: the checkpoint numbers (4 lap gates 0-3, the 26 road points -1 and 0-25), every CheckpointChecker's car, the camera's cars, the Race Manager's player car, the cars' Rigidbodies, the music AudioSources. The scripts still set them at Start (same values), so Play does not change.

- **Leo's notes on the pause and the race end (#DT-PAUSE2, #DT-WIN1, #DT-MUSIC2).** Leo: "Pause esta ENCIMA de Resume", "El alpha del fondo un poco mas oscuro", "Te falta poner en joystick las teclas", "Al ganar la carrera no hay sfx de ganar y queda sonando fuerte el motor", "Restart DEBERIA SIEMPRE cambiar de musica".
  - PAUSED: its box 1000x170 at y 425 (it was 1300x303 at 400, over RESUME). Pause background alpha 0.42 to 0.82.
  - The pause and the results now have their own canvas drawn on top (order 100, with a raycaster): "GO!" and the countdown were drawn over them.
  - CONTROLS: three columns, ACTION / KEYBOARD / GAMEPAD (XBOX / PLAYSTATION), from the Rewired joystick maps (Xbox 360 / One, DualShock 3 / 4, DualSense; the same buttons on all): accelerate RT / R2 or D-pad up, brake / reverse D-pad down, steer left stick or D-pad, brake LT / L2, handbrake X / Square, camera A / Cross, reset View / Share, computer car Menu / Options. Next song, volume and pause have no pad button in the map.
  - Race end: a win fanfare (new `Assets/Racer Assets/Audio/SFX/Win/SFX Race Win (Fanfare) - 01.wav`, 2.2 s, made for the game: a rising C major run to a held chord with an echo; on `Race Manager/Race Win Sound`, SFX group, so the SFX slider sets it) and both cars' engines fade out in `Engine Fade Seconds` (1.5).
  - Restart (and Go to scene) always plays another song than the one that was on (`MusicSwitcher`, kept in a static for the session).
  - The results "BEST LAP 00:00.657" in Leo's shot: laps made with F2 > Next gate count with their real (very short) time; that is the cheat, not a bug (F2 > Clear best lap).

- **Leo's notes on the race end, the win sound and the menus (#DT-WIN2, #DT-UISFX1, #DT-VER3).** Leo: "el sfx del motor sigue rugiendo al llegar a la meta", "El SFX no esta tan bueno. Poneme alternativas asi las veo en Settings", "Le falta boton de confirm y hover a todos los botones", "bumpear todo ... Se sube un punto completo".
  - Engine at the finish: the fade added in #DT-WIN1 sat in the player car's `Update`, which stops once the race is over, so it never ran. `RaceManager.FadeEngines` now fades every car's engine and skid to silence in `Engine Fade Seconds` (real time) and stops them; it runs after the cars' `Update`, so a car that still sets its skid volume is held down. The two dead fades are gone from the car scripts.
  - Win sound: Settings > Race end > Win Sound picks one of five (`Win Sound Clips`, same order), with a Preview / Stop button under the fields (the editor's own audio preview, Edit mode or Play): Retro Chip (01, the first one), **Neon Fanfare** (02, default: synth chord stabs rising to a held chord), Synthwave Arp (03: fast arpeggio into a wide pad), Hyper Drive (04: a riser into one big hit), Crystal Finish (05: bell arpeggio over a soft pad). 02-05 are made for the game (synthesized: band-limited saws, filters, delay, reverb), in `Assets/Racer Assets/Audio/SFX/Win`. `Race Win Sound` volume 0.75 (the new ones are louder).
  - Menu sounds: `UISounds` on a new "UI Sounds" object (SFX group, so the SFX slider sets them): Hover when a control gets selected (mouse over it, keyboard or pad moving to it), Confirm when a button is pressed, Back on the controls list's BACK and on Esc leaving it. `SelectOnHover` (on all ten pause / results controls) plays them; a menu opening picks its first button with `UISounds.SelectQuietly`, so that one is silent. Each sound plays on its own short object kept across scene loads (Restart's Confirm is not cut). New `Assets/Racer Assets/Audio/UI/UI Hover - 01.wav`, `UI Confirm - 01.wav`, `UI Back - 01.wav`, made for the game in the same style.
  - Version 3.0 (Project Settings; itch has 2.0, a release goes up one whole number).

- **Leo's picks (#DT-WIN2, #DT-UISFX2).** Leo: "Hyperdrive final para ganar", "SFX hover no me termina de convencer", "Eso deberia estar inmediatamente ABAJO del array", "Resto pone Not Used. Con esto cerramos Delta".
  - Win sound: Hyper Drive is the default and the live file, last on the ladder: `SFX Race Win (Hyper Drive) - 05.wav`. The other four moved (GUIDs kept) to `Win/Not Used/` as `SFX Race Win (Fanfare) - 01 (Not Used).wav`, `(Neon Fanfare) - 02 (Not Used)`, `(Synthwave Arp) - 03 (Not Used)`, `(Crystal Finish) - 04 (Not Used)`; they stay in Win Sound Clips to compare. The scene's Race Win Sound holds Hyper Drive too (Edit mode = Play).
  - Hover: Settings > Menu sounds > Hover Sound picks one of five (Hover Sound Clips): Chirp (01, the first one, default), Soft Tick (02), Glass Ping (03), Arcade Pulse (04), Air Swish (05), all `Assets/Racer Assets/Audio/UI/UI Hover - NN.wav`, made for the game. `UISounds.Hover` plays the pick. Once Leo picks one, the others go to Not Used.
  - Each Preview row now sits right under its list (the inspector draws the fields one by one, as DrawDefaultInspector, and adds the row after Win Sound Clips and after Hover Sound Clips).

- **Confirm sound, Not Used (#DT-UISFX3).** Leo: "no tiene sentido que SOLO dejes un SFX, falta el otro, el de confirm. Por defecto quiero el tick para hover y arcade pulse para confirm", "acordate a Delta Not Used a lo que no se usa".
  - Settings > Menu sounds > Confirm Sound (new, with its Confirm Sound Clips list and a Preview row under it): Original (the first Confirm sound), Chirp, Soft Tick, Glass Ping, Arcade Pulse (default), Air Swish. `UISounds.Confirm` plays the pick. Hover Sound default is Soft Tick. Back keeps its own sound.
  - Files (GUIDs kept, moved with their .meta): live `UI Hover (Soft Tick) - 04.wav` and `UI Confirm (Arcade Pulse) - 02.wav`; in `Audio/UI/Not Used/`: `UI Hover (Chirp) - 01 (Not Used)`, `UI Hover (Glass Ping) - 02 (Not Used)`, `UI Hover (Air Swish) - 03 (Not Used)`, `UI Confirm - 01 (Not Used)`. They stay in the lists to compare. The scene's UI Sounds holds Soft Tick / Arcade Pulse (Edit mode = Play).
- **Gameplay and code review (#DT-PAUSE3, #DT-LAP1, #DT-MUSIC3).** Leo: "para Delta ves algo mal? En gameplay y codigo?", then "arreglate esos bugs".
  - The gamepad could not pause: only Esc did. (#DT-PAUSE3 first put the pause on JoystickButton7 / 9, which is Menu / Options: the button of the Computer car, so a pad pause could also switch it on. Wrong reading of the controls list on my side; replaced the same day by #DT-PAUSE5.)
  - **#DT-PAUSE5** (Leo picked "Pausa en Menu/Options, IA a Y/Triangulo"): the Rewired action Enable AI moved from Start / Menu / Options to Y / Triangle in the six joystick maps of `01 - Stage 01` (Gamepad template Center 2 to Action Top Row 2; Xbox 360, Xbox One, DualSense, DualShock 4: element 13 to 9; DualShock 3: 13 to 7; Y was free in all six). The pad pause reads the gamepad template's Start (`UIManager.PadPausePressed`, any pad Rewired knows as a gamepad; `padPause` on); Esc stays (`pauseKey`). The controls list: COMPUTER CAR = Y / TRIANGLE, PAUSE = MENU / OPTIONS; the itch.io page the same.
  - Lap 1 was about 37 m longer than the others: the car starts behind the finish line (Snow Checkpoint - 01), and the run-up counted in lap 1, so the best lap nearly always came from lap 2 or 3. Now no clock runs until the car first crosses the line (#DT-LAP2, Leo: "Mepa que es mejor que no corra el tiempo HASTA QUE CRUZO!"): lap time and race time stay at 00:00.000 from GO until the line, then both start (`CarControllerV2.beforeFirstLine`). Logged as "Crossed the start line: the clocks start".
  - The track name popup used game time: switching track in the pause showed it only after resuming. Now real time (`MusicSwitcher.FadeTrackName`).
  - The engine went on under the pause (Leo: "en pausa sigue clavado el sfx del motor"): the pause stopped game time, not the sound (#DT-PAUSE4). It now also sets `AudioListener.pause`; the music tracks and the menu sounds ignore it (`ignoreListenerPause`), so they keep playing. Restart, Exit and leaving the scene turn it off.
  - Shortcuts: a probe drove straight lines between every two road points (ground under every 1.5 m, nothing solid at car height) looking for a cut that saves 40 m or more: none forward (only backward lines, which the lap gates do not count). Not checked by driving.
  - Checked and fine: finish and results, reset (R) and falling off the map, pause and restart, the computer car (key I), the camera, the music.

- **Closing (#DT-CLOSE1).** Leo, 2026-12-19: "listo delta time. Acordate not used, fonts, documentar, marketing. Cuando este buildeo y publicas en Itch". Fonts: checked again, no live font marked (Not Used), no (Not Used) font in use. Not Used: the sounds left over from the picks are in their Not Used folders (#DT-WIN2, #DT-UISFX3). Marketing: the itch.io description (ES / EN) has the 3-lap race with results, the pause, the AI difficulty, the gamepad column in the controls table and "Última actualización / Last update: 19 de diciembre de 2026 / December 19, 2026"; the v3.0 devlog draft is in `Marketing/Itch.io Devlogs/`; both copied to the all-games backup.
- **Screenshots (#DT-SHOTS1).** The five on itch.io showed the old HUD (minutes and seconds, no "/3"), so Leo took new ones (2026-12-19, Game view, Windows screenshots in Pictures). Nine picked and cropped to 16:9 (letterbox bands off, no rescale): `Marketing/Itch.io Screenshots/DeltaTime - Screenshot 01-09.png` (GO!, mountains, moon road, tunnel, gate, jump, top camera, the pause with the controls list, Race Completed). Backup copy in NoirStorm2026 `Marketing/Itch.io Pages/DeltaTime/Screenshots/`. The Race Completed shot shows a cheat time (00:00.647). To upload with the build: the old five removed from the page, these nine in their order.

## 8. Checks

- **Compile and import** in Unity 6000.3.29f1 batch mode: 0 errors. Both scenes: 0 missing scripts (7 and 457 objects). The logo: Next Scene `01 - Stage 01`, Fade Screen and Intro Sound set. Stage: 4 lap gates, 26 road points, all at height 0.8 (the fall line is at -29.2). The settings asset loads with its defaults.
- **Windows build** (batch, before key I came back): succeeded, 0 errors. Run headless for 60 s: `[Diag] STARTED ... release build`, the screen shape set, at 15 s the logo loads `01 - Stage 01` once, no error or exception in the log.
- After key I came back: compiled again in batch, 0 errors.
- **Second pass (after the tools, the 2D Sprite package, fonts, Not Used, infotips, Rewired and #DT-CHECKER1 / AILAP1 / V1RB1):** compile in batch 0 errors and 0 warnings in the game's scripts; both scenes 0 missing scripts; no file the build uses has "Not Used" in its path (390 dependencies); 0 duplicate GUIDs, 0 files without `.meta`. Windows build succeeded (274 MB), run headless 60 s: logo, then `01 - Stage 01` once, 0 exceptions. Tools menu read in batch: Diagnostics, Checkers, DeltaTime Settings (60), the package's ProBuilder submenu, the tool windows A-Z (125-135), Build (2000) last.
- A web build was started and stopped half way (Leo: the builds are his, after he has seen and played the changes). The project was put back on Windows.
- **Not checked:** played with the eyes (driving, R, Next gate, the pause, O / P, the logo skip, the computer car after #DT-V1RB1 / #DT-CHECKER1), the web build.

## 9. To test (Leo)

- [ ] Open the project in Unity **6000.3.29f1**: no red in the Console.
- [ ] Play from `00 - Osaka Studios`: the logo sharp and not stretched; skip it with a key: half-second fade, the "Yooo" fades with it. F2 on the logo opens the panel and does not skip.
- [ ] Drive a lap: the lap counter goes up only after the 4 gates in order; the best lap shows.
- [ ] Spin the car and press R: it comes back on the last gate, facing the road, stopped.
- [ ] Drive off the edge of the map (if there is one): it comes back by itself.
- [ ] I switches on the computer car: it drives the road by itself (lap after lap, not stuck in a circle). Esc pauses; R does nothing while paused; Esc again goes on.
- [ ] O / P change the music volume; T changes the track and the new one keeps that volume.
- [ ] F2: Reset car, Next gate > (four times = one lap; the finish line ends the lap), Clear best lap, the speeds, Hide UI, Go to scene. Esc with the panel open only closes it.
- [ ] Tools > DeltaTime Settings in Play: the QA cheats rows do the same.
- [ ] Game view at 16:10 or 4:3: black bars, the HUD inside the picture.
- [ ] Drive the 3 laps: the HUD says 1/3, 2/3, 3/3; after the third, "RACE COMPLETED!" with the total time and the best lap, the car rolls to a stop, Esc does nothing; Restart starts again from the countdown; Exit closes the game (in the Editor it stops Play). F2 > Next gate twelve times is a quick way to the end.
- [ ] Esc: the pause has Resume, Restart, Exit; arrows / gamepad move between them, Enter / A presses; Resume goes on where you were.
- [ ] Pause / results: point at a button with the mouse: only that one is yellow; then arrows: only the selected one is yellow.
- [ ] "GO" at the start and "PAUSED": same look as before, and no MissingReferenceChecker warning at Play.
- [ ] F2 > Game keys: Computer car on and off, Camera changes view, Next song, Volume - / + (the status line says the volume); same rows in Tools > DeltaTime Settings.
- [ ] Computer car on the first corners (after the start): it no longer turns back between gates 04 and 05.
- [ ] Computer car, a few laps: it slows before the sharp corners and runs wide less; it never circles one point; if it gets stuck on something it is put back on the road after 3 s (see `[AI]` lines in the Console).
- [ ] I (computer car): it drives the road (its handling may differ a little, #DT-V1RB1); while it runs, the player's lap counter changes only with the player's own laps (#DT-CHECKER1, #DT-AILAP1).
- [ ] Tools menu: Diagnostics, Checkers, DeltaTime Settings, ProBuilder, the windows A-Z, Build last; hover a few fields of the car: every field has its tooltip.
- [ ] Project window: `Fonts/Not Used` with the 112 fonts; the (Not Used) logos and zips at the top of Assets; the stage looks as before.
- [ ] HUD: lap time 00:00.000, best lap --:--.--- until the first lap, then its time; results TIME / BEST LAP the same way (#DT-TIME1).
- [ ] Esc: RESUME, CONTROLS, RESTART, EXIT, AI: NORMAL, MUSIC and SFX sliders; arrows go down through all of them, left / right move a slider.
- [ ] MUSIC slider changes the music; O / P move the slider; SFX slider changes the engine and tyres (0 = silent); Stop, Play: both kept (#DT-SOUND2).
- [ ] CONTROLS: the list of keys; BACK and Esc go back to the buttons (#DT-KEYS2).
- [ ] F2: Camera (C): Follow; press it or C: Top Down (#DT-CAMNAME1).
- [ ] I, then AI: EASY / NORMAL / HARD (pause or F2): Easy clearly slower, Hard faster; it crashes into the walls less than before and slows when it heads into one (#DT-AI3). Same in DeltaTime Settings > AI Difficulty.
- [ ] A race with the computer car: laps, R, lap gates as before (#DT-BAKE1).
- [ ] Esc: PAUSED clear of RESUME; darker background; "GO!" (Esc right at the start) is under the pause, not over it (#DT-PAUSE2).
- [ ] CONTROLS: three columns, keyboard and gamepad, readable (#DT-PAUSE2).
- [ ] Win the 3 laps: the fanfare plays and the engine fades out under the results (#DT-WIN1); the SFX slider also sets the fanfare.
- [ ] Restart a few times (pause or results): each time another song (#DT-MUSIC2).
- [ ] Win the race: the engine (and skid) fades out in about 1.5 s and stays silent under the results (#DT-WIN2).
- [ ] Settings > Race end > Win Sound: Preview each of the five; pick one, win a race, that one plays (#DT-WIN2).
- [ ] Menus: hover sound moving over / to each button and slider, confirm on pressing, back on BACK and on Esc in the list; no hover sound when the pause or the results open (#DT-UISFX1). The SFX slider sets them.
- [ ] Build window / Diagnostics line shows version 3.0 (#DT-VER3).
- [ ] Settings: each Preview right under its list; Win Sound = Hyper Drive; Hover Sound: Preview the five, pick one (the rest go to Not Used) (#DT-UISFX2).
- [ ] Settings: Hover Sound = Soft Tick, Confirm Sound = Arcade Pulse, each Preview under its list; in the pause the tick on hover and Arcade Pulse on press (#DT-UISFX3).
- [ ] Gamepad: Menu / Options pauses and resumes, and does not switch on the computer car; Y / Triangle switches on the computer car; CONTROLS shows both (#DT-PAUSE5).
- [ ] After GO the clocks stay at 00:00.000 until the line, then start; lap times similar; TIME = the three laps (#DT-LAP2).
- [ ] Pause during the race: engine and skid silent, music and menu sounds go on; on Resume the engine is back (#DT-PAUSE4).
- [ ] Switch track (its key) in the pause: the name shows at once (#DT-MUSIC3).
- [ ] Tools > Build: All Platforms: the four zips named DeltaTime; the Web one plays in a browser.
