# Changelog

Details, how to undo each change and the test list: [Revision-DeltaTime-2026-12-19.md](Revision-DeltaTime-2026-12-19.md). Rollback tag: `pre-revision-2026-12-19` (local).

## 2026-12-30

- The phone work read again, line by line (#REVIEW-PHONE1): a real mouse after a finger is a mouse again (computers with a touch screen), fingers wait 0.6 s on the results as the keys do, and the list of what is known and left: [Changelog-2026-12-30.md](Changelog-2026-12-30.md).
- The copies in Project Files & Misc are named with version and date; old and new names in a table (#ARCHIVE-NAMES1): [Changelog-2026-12-30.md](Changelog-2026-12-30.md).
- v3.01 on itch.io (960x540, Mobile friendly, screenshots 01–09), devlog 02 posted (#ITCH-UP-301): [Changelog-2026-12-30.md](Changelog-2026-12-30.md).

## 2026-12-29

- What a phone needs goes into the Web build from inside the project (`#WEB-FOR-PHONES1`): [Changelog-2026-12-28.md](Changelog-2026-12-28.md).
- On a phone the loading bar gets to the end before it goes (#WEB-BAR2).
- Everything looked at once more: what was made for phones runs only on phones (#REVIEW-ALL1, #STUTTER-CAP2).
- One tap skips the logo on a phone (#OSAKA-ONETAP1, #OSAKA-FINGER1); an iPhone in silent mode no longer mutes the game (#WEB-RINGER1); the infotips up to date (#INFOTIPS2).

## 2026-12-28

- In detail: [Changelog-2026-12-28.md](Changelog-2026-12-28.md) (also what is dated 2026-12-29).
- On a phone, a stick to steer or the arrows, chosen in the pause; no Controls page there (#TOUCH-STICK1, #TOUCH-STICK2, #PHONE-NOCONTROLS1).
- A pressed button blinks, always, and the pause has its sounds (#MENU-PRESS1, #MENU-BLINK1, #MENU-BLINK2, #PAUSE-SOUND1).
- On an iPhone the songs do not wait for a tap and the short sounds are whole (#WEB-MUSIC1, #WEB-SHORTSFX1).

## 2026-12-27

- In detail: [Changelog-2026-12-27.md](Changelog-2026-12-27.md).
- Less work for the phone, bigger buttons at the edge, and the phone page in seven languages.

## 2026-12-26

The last full pass: [Changelog-2026-12-26.md](Changelog-2026-12-26.md). The fingers: [Changelog-2026-12-26-Fingers.md](Changelog-2026-12-26-Fingers.md). Both say what was checked, how to undo and what to test.

- #WEB-SOUND2 The game was silent on phones after TAP TO PLAY; now it sounds.
- #AUTO-PAUSE1 On a phone or tablet the race pauses by itself when the page is hidden (Settings > Touch Controls > Pause When Hidden).
- #CHEAT-CLOSE3 #CHEAT-HELD1 #CHEAT-HINT1 #DT-CHEATS3 F2: a click outside closes it anywhere on the screen; a key held while it closes is not a press; the hint goes away with its button; grey buttons where they do nothing.
- #DT-BESTLAP2 #DT-AIOFF1 A lap at another speed is not kept as the best lap; the computer car switched off leaves nothing on the road.
- #DT-MENUSTICK1 #DT-FREEZE1 A stick or key held as a menu opens does not move the choice; a pause during a scene change no longer freezes the next scene.
- #DT-LEFTOVERS1 Pieces of a Unity template with missing scripts out of `Assets/Settings`.

- #DT-TOUCH1 The race with fingers on a phone or tablet: arrows bottom left; Accelerate, Brake / Reverse and Handbrake bottom right; Pause, Camera, Reset Car, Next Song and AI top right. Only with fingers; a key or the gamepad hides them. While fingers play: the mouse buttons (Brake, Handbrake) do nothing, LAP 1/3 and the song name move out of the thumbs' way, the controls list shows the buttons, no black side bars. Settings > Touch Controls.
- #DT-TOUCH1 The HUD canvas on Expand: on a screen wider than 16:9 the whole pause fits (PAUSED and SFX were cut). 16:9 and narrower: as before.
- #DT-WEB-PHONE1 Web page: no zoom, TAP TO PLAY on a phone whose sound is asleep, full screen button where allowed, the game's icon instead of Unity's (old one in `Assets/Not Used`).

## 2026-12-25

- #DT-VSYNC1 Project Settings ▸ Quality: vertical sync on (VSync Count = Every V Blank) in the two levels, as in the other games. Without it the picture could tear and the graphics card worked at full speed for nothing. The race does not change: it runs on the fixed step. Not seen in a build. To test: a Windows build, turn fast: no horizontal cut in the picture. To undo: VSync Count = Don't Sync.

## 2026-12-24

Details, how to undo and the test list: [Changelog-2026-12-24.md](Changelog-2026-12-24.md). What was looked at: [Curation-2026-12-24.md](Curation-2026-12-24.md).

- #CHEAT-CLICK1 #CHEAT-INPUT1 #CHEAT-CLOSE2 While F2 is open the game gets no mouse, keys or gamepad; the press that closes it does nothing in the game.
- #DT-CHEATS2 Reset car and Next gate only during the race; Go to scene from the pause no longer leaves the next scene without engine sound.
- #DT-CAMKEY1 The gamepad's A on RESUME or RESTART no longer changes the camera.
- #DT-RESULTS1 Keys and gamepad wait 0.6 s on the results screen.
- #DT-SAVE1 The volumes are saved half a second after a change.
- #AUDIO-LOAD1 The six songs stream.
- #WEB-EXIT1 The unused `QuitGame` does the same as EXIT.
- #CURSOR-HIDE1 #EDIT-BLACK1 #SETTINGS-HIDE1 Mouse pointer hidden in builds, no black logo scene while editing, F2 key hidden in the settings while the panel is off.
- #DT-TIPS2 #DT-NAMES2 Infotips that were not true rewritten; `Cinemachine Camera (Follow)` spelled right.
- #TOOLS-FIX24 #BUILD-ALL12 #FONTS-EVEN1 #EDITOR-PACKAGES1 #GIT-EOL1 Nine shared tools, four fonts, Visual Studio Editor 2.0.31, `.gitattributes`.

## 2026-12-19

- #DT-ITCH2 Rebuilt v3.0 (zips 21:37 to 21:43, no code change since 1254d97) uploaded over the four itch.io files with the same names: 21642416 Windows, 21642449 Mac, 21642468 Linux, 21642525 Web (played in the browser, re-ticked; the public page embeds it). A duplicate Web upload (21642519) from a timed-out script was deleted. Build leftovers (Mobile_RPAsset, UnityConnectSettings) restored.
- #DT-ITCH1 v3.0 on itch.io (21640805 / 21640808 / 21640810 / 21640811, Web played in the browser), the four "Δt (DeltaTime) v2.0" rows deleted; the v3.0 description pasted (it was still the 2025 one); the nine new screenshots up (the five old ones saved as `Marketing/Itch.io Screenshots/Not Used/DeltaTime - Screenshot 0N (v2.0) (Not Used).png`); devlog posted (https://osakastudios.itch.io/deltatime/devlog/1883173/t-deltatime-v30-la-carrera-ahora-termina-con-pausa-nueva-y-joystick-the-race-now-ends-with-a-new-pause-and-gamepad-support).
- #DT-UNITY63 Unity 6000.3.29f1 (was 6000.2.9f1); packages updated; physics values unchanged (checked).
- #DT-SCENES1 Scenes `00 - Osaka Studios`, `01 - Stage 01`.
- #OSAKA-SKIP3 Logo: one load only, no double fade, the cheat key never skips it, skip mode in the settings.
- #OSAKA-INTRO2 Logo: half-second fade on skip, the intro sound fades with it, logo 1920x1080 with aspect kept, canvas Expand, logo picture 4096.
- #DT-SETTINGS1 Tools > DeltaTime Settings (cheat panel, key, screen shape, logo skip) with Restore Defaults and QA cheat rows.
- #DT-CHEATS1 F2 cheat panel: Reset car, Next gate, Clear best lap, speed x0.25-x6, Hide UI, Go to scene.
- #DT-AIKEY1 Key I still turns on the computer car (kept, it is on the itch.io page); the computer car follows its road points.
- #DT-SCREEN1 Always a 16:9 picture (black bars on other shapes); HUD canvas on Expand.
- #DT-WEB1 Default screen 1920x1080, Run In Background on, single instance, app id, web 960x540, Itch Embed template, Gzip with fallback; builds named DeltaTime.
- #DT-GATES1 The computer cars' checkpoints no longer count as the first lap gate (R no longer jumps ahead).
- #DT-RESET1 R puts the car facing the road, stopped.
- #DT-FALL1 A car that falls off the map comes back by itself.
- #DT-PAUSE1 The car does nothing while paused.
- #DT-MUSICVOL1 The music volume is kept on track changes; no stuck fade in the pause.
- #DT-RIVALS1 Position and rubber band only with rivals switched on.
- #DT-AWAKE1 Lap counter set in Start.
- #DT-MKT1 Marketing/ in this repo (itch.io page, covers, YouTube texts, Mac fix), copied from the all-games backup.
- #DT-TOOLS1 / #DT-DIAG1 Diagnostics (on), Build: All Platforms, Restore Defaults, screen shape, web template; second pass: the checkers, the tool windows, the audit scripts (and the 2D Sprite package they need).
- #DT-CHECKER1 Each car's checkpoint trigger tells its own car (the computer car no longer counts the player's laps).
- #DT-AILAP1 The computer car no longer resets the lap counter.
- #DT-UISFX3 Confirm Sound picker (Arcade Pulse), Hover default Soft Tick; the unused menu sounds in Not Used.
- #DT-PAUSE5 Gamepad: Menu / Options pauses; the computer car moved to Y / Triangle (Rewired maps, controls list, itch page). Replaces #DT-PAUSE3 (same day).
- #DT-CLOSE1 Closing: fonts and Not Used checked, itch.io description and v3.0 devlog draft (repo and backup).
- #DT-SHOTS1 Nine new itch.io screenshots (16:9, current HUD, pause, results) in Marketing/Itch.io Screenshots (repo and backup).
- #DT-LAP2 No clock until the car crosses the start line (lap 1 the same length as the others).
- #DT-PAUSE4 The pause silences the engine and the game sounds (music and menu sounds go on).
- #DT-MUSIC3 Track name shows during the pause.
- #DT-UISFX2 Hyper Drive is the win sound (others Not Used); five hover sounds to pick in Settings; Preview rows under their lists.
- #DT-WIN2 Engines really fade out at the finish; five win sounds to pick in Settings (Preview button).
- #DT-UISFX1 Menu sounds: hover, confirm, back on every button and slider.
- #DT-VER3 Version 3.0.
- #DT-PAUSE2 Pause: PAUSED no longer over RESUME, darker, drawn over GO!; CONTROLS with the gamepad.
- #DT-WIN1 Race end: win fanfare; the engines fade out.
- #DT-MUSIC2 Restart always plays another song.
- #DT-TIME1 Times shown 00:00.000 (no m / s); best lap --:--.--- until there is one.
- #DT-SOUND2 Pause: Music and SFX sliders (SFX through the mixer), remembered.
- #DT-KEYS2 Pause: CONTROLS shows the keys.
- #DT-CAMNAME1 F2: the Camera button says the camera in use (Follow / Top Down).
- #DT-AI3 Computer car: Easy / Normal / Hard (settings, pause, F2) and three rays that steer it away from walls.
- #DT-BAKE1 Values the scripts set at Start saved in the scene (checkpoint numbers, cars, Rigidbodies, music sources).
- #DT-V1RB1 The computer car's sphere leaves the car at start, as the code meant (its driving may feel different).
- #DT-FONTS1 The 112 shared fonts, all Not Used (the HUD uses TextMesh Pro's LiberationSans).
- #DT-NOTUSED1 Unused zips, logos and the template Readme renamed (Not Used) (nothing deleted).
- #DT-TIPS1 Tooltips on every field and summaries on every class of the game's scripts.
- #DT-REWIRED1 Rewired 1.1.59.1 to 1.1.65.4.
- #DT-HOVER1 Pause and results: one highlighted button at a time (the mouse selects the button it points at).
- #DT-FONT1 "GO", "PAUSED", "Next Track Unlocked": the missing font replaced by LiberationSans SDF (same look).
- #DT-KEYS1 F2 and Settings: Game keys (Computer car on/off, Camera, Next song, Volume - / +).
- #DT-AI2 Computer car: slows down before sharp corners, never circles a road point, back on the road when stuck 3 s or fallen.
- #DT-AIORDER1 Computer car: road points 04 and 05 were swapped (it turned back between them).
- #DT-PKG1 Package updates shown by the Package Manager: Cinemachine 3.1.8, Input System 1.20.2, Visual Studio Editor 2.0.30, Version Control 2.15.0, AI Navigation 2.0.17, Rider 3.1.3 (ProBuilder, Timeline, Visual Scripting already the newest for Unity 6.3).
- #DT-RACEEND1 The race ends after 3 laps (HUD 1/3): results with the total time and best lap, Restart and Exit; the pause screen has its buttons again (Resume, Restart, Exit; they were a missing prefab).
