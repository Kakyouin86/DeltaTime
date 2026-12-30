# Δt (DeltaTime): changelog 2026-12-24, F2 panel, menus with the gamepad, music, smooth motion, countdown after the pause, best lap, shared tools, fonts

### Summary
```
The F2 panel keeps its clicks, keys and gamepad; the gamepad's A in the menus no longer changes the camera; nothing pressed at the finish line restarts the race; volumes saved at once; the car and the camera move smoothly at any frame rate; a one-second countdown after the pause; the best lap is kept; songs go on to the next one and stream; the mouse pointer hides in builds; no black screen while editing; shared tools fixed; four new fonts; infotips corrected (#CHEAT-CLICK1 #CHEAT-INPUT1 #CHEAT-CLOSE2 #DT-CHEATS2 #DT-CAMKEY1 #DT-RESULTS1 #DT-SAVE1 #DT-SMOOTH1 #RESUME-CD1 #DT-BESTLAP1 #DT-SONGS1 #AUDIO-LOAD1 #WEB-EXIT1 #CURSOR-HIDE1 #EDIT-BLACK1 #SETTINGS-HIDE1 #TOOLS-FIX24 #BUILD-ALL12 #FONTS-EVEN1 #EDITOR-PACKAGES1 #GIT-EOL1 #DT-TIPS2 #DT-NAMES2)
```

### Description

What was done before in this game and what applies or not: [Curation-2026-12-24.md](Curation-2026-12-24.md).

**F2 panel.** While it is open the race goes on, but the game gets no mouse, keys or gamepad.

- Before, W, A, S, D, R, I, C, T, O and P went on working behind the panel. Now Rewired's controllers are off while it is open. (#CHEAT-INPUT1, `DeltaTimeCheatPanel.cs`)
- The pause and results buttons get no click or key either. In the stage the menus use the Input System, so its actions stop; the logo scene uses the old input and reads one that does nothing. (#CHEAT-CLICK1)
- The click or key that closes the panel does nothing in the game: no pause with Esc, no button under the mouse, no skipped logo. The input comes back when it is let go. (#CHEAT-CLOSE2, `UIManager.cs`, `OsakaStudios.cs`)
- **Reset car and Next gate (#DT-CHEATS2)** say "Wait for GO." before the start and "The race is over: Restart first." after the end. After the end, Next gate could go on completing laps, and leave a best lap of 00:00.000.
- **Go to scene from the pause (#DT-CHEATS2)** left the next scene with no engine, skid or crash sounds until the next pause.

**Gamepad's A in the menus (#DT-CAMKEY1).** A is the button of the menus and also changes the camera. RESUME, a pause button or RESTART pressed with A changed the camera too. Now the camera button waits while the pause or the results are up, and until the press that closed them is let go. Key C does nothing there either. (`CameraSwitcherV2.cs`)

**Results screen (#DT-RESULTS1).** RESTART was selected at once: an A or Enter pressed as the last lap ended restarted the race before the time could be read. Now the keys and the gamepad wait 0.6 s; the mouse does not. (`UIManager.cs`)

**Volumes (#DT-SAVE1).** The music and effects volumes were kept in memory and written when the game closed: a crash or a closed web tab lost them. Now they are written half a second after the last change. (`UIManager.cs`, `MusicSwitcher.cs`)

**Smooth motion (#DT-SMOOTH1, 2026-12-25).** Leo: "Sí, ponelo". The physics moves the cars 50 times a second and the camera moved with it, so at 144 Hz the picture stood still in 65% of the frames. Now the car, the computer car and the camera are drawn in between, in every frame. The driving is the same: the same keys end in the same place, to the centimetre.

- Settings > Smooth Motion: On (default) / Off = as before. Live in Play.
- The dust goes by the physics position, so its amount does not depend on it.
- The computer car's place is smooth; its turn is still 50 times a second.
- `CarControllerV2.cs`, `CarController.cs`, `CameraSwitcherV2.cs`. The scene did not change: the scripts set it at the start.

**Countdown after the pause (#RESUME-CD1, 2026-12-25).** RESUME, Esc and the gamepad's Start count down 1 second with the big numbers of the start, with the race, the clock and the sounds still stopped. Esc during the count opens the pause again. F2 holds it. RESTART and EXIT do not count, and there is no count if the start's own countdown is still running. Settings > Pause > Resume Countdown: 0 to 5 seconds, 0 = at once, as before. (`UIManager.cs`)

**Best lap (#DT-BESTLAP1, 2026-12-25).** It was forgotten at every restart. Now it is kept between races and sessions, in PlayerPrefs `DeltaTime.BestLap`, and it is on the screen from the start. A lap with Next gate (F2) is not kept. F2 > Clear best lap forgets it. The results screen shows this best lap of all times, not the best of the race. (`CarControllerV2.cs`)

**Songs (#DT-SONGS1, 2026-12-25).** When a song ends the next one of the list comes in, with the crossfade of T. Before, each one looped until T. Settings > Music > When A Song Ends: Next Song (default) / Repeat = as before. The AudioSources of the scene did not change: the script sets their Loop. (`MusicSwitcher.cs`)

**Music in memory (#AUDIO-LOAD1).** The six songs of `Assets/Music` were unpacked whole into memory (Load Type "Decompress On Load"). Now they are read while they play ("Streaming"). They sound the same. The logo's sound and the effects stay as they were.

**Quit on the web (#WEB-EXIT1).** The EXIT buttons already went back to the logo on the web. `UIManager.QuitGame`, which no button uses, did not: now it does the same as EXIT.

**Mouse pointer (#CURSOR-HIDE1).** In a build it hides when a key is used and comes back when the mouse moves or clicks. The pause, the results and F2 always show it. In the editor it always shows. Settings > Mouse > Mouse Pointer: Always Visible / Hidden With Keys / Hidden In Builds Only (default). (`MousePointer.cs`, new)

**Black screen while you edit (#EDIT-BLACK1).** `00 - Osaka Studios` was all black in the Scene and Game views, because of its fade picture. Now it is not drawn while you edit, and a click goes through it. In Play and in builds it is there as always; the scene did not change. Settings > Editor > Edit Mode Black Screens = Shown draws it again. (`Editor/EditModeBlackScreens.cs`, new)

**Settings (#SETTINGS-HIDE1).** Cheat Panel Key is hidden while the panel is off. Its value stays.

**Infotips that were not true (#DT-TIPS2).** All 261 fields have one. These said something wrong and were rewritten:

- Computer car difficulty: spoke of a "Forget AI pick" button that does not exist.
- Cheat Panel and its key: left out the Game keys section and the keys I and keypad + / -.
- Song name: "waits during the pause". It does not.
- Race time: "since GO". It starts at the start line.
- Menu sounds: Space presses no button; the pause open / close sounds are not played by anything.
- `MusicSwitcher`: "when a song ends, the next". Each song looped until T; since December 25 it is true (#DT-SONGS1).

**Tools (#TOOLS-FIX24, #BUILD-ALL12).** Nine shared files brought up to date. This game's copies had nothing of their own.

- **Build:** Cancel stops the whole run. A zip that could not be finished is deleted. If the preparation fails half way, the project is put back. When it ends, Unity goes to Windows. (`BuildAllPlatformsTools.cs`)
- **Missing Reference checker:** says how many prefabs it could not open. (`MissingReferenceCheckerTools.cs`)
- **Prefab Defaults checker:** a cancelled run no longer ends in green. (`SceneDefaultsCheckerTools.cs`)
- **Find Asset References:** a cancelled search says so; Project Settings are searched too. (`AssetUsageFinderWindow.cs`)
- **Unused Asset Analyzer:** "safe to delete" is now "check before deleting". (`UnusedAssetAnalyzerWindow.cs`)
- **Asset Renamer:** a clip dropped alone is renamed. It does not run in Play. (`AssetRenamerWindow.cs`)
- **Sprite Settings checker:** lists the pictures marked Not Used. (`SpriteSettingsCheckerTools.cs`)
- **Hierarchy colours** and **Trailer Tools:** a small case and a comment.

**Fonts (#FONTS-EVEN1).** Four new ones in `Assets/Fonts/Not Used`, with their shared GUIDs: Nintendo NES Font v2, display font Arcade, display font Big v2, display font Upright. The game does not use them: it looks the same.

**Names (#DT-NAMES2).** In `01 - Stage 01`, `Cinamechine Camera (Follow)` is now `Cinemachine Camera (Follow)`. Nothing looks for it by name.

**Unity package (#EDITOR-PACKAGES1).** Visual Studio Editor 2.0.30 > 2.0.31. Only the editor uses it.

**Git (#GIT-EOL1).** `.gitattributes`: git keeps the line endings of text files even. No file changes because of it.

### Values before

| What | Before | Now |
|---|---|---|
| Load Type of the six songs | Decompress On Load (0) | Streaming (2) |
| RESTART selected on the results | at once | after 0.6 s |
| Player car, Interpolate (in Play) | None | Interpolate (Smooth Motion) |
| Cinemachine Brain, Update Method (in Play) | Fixed Update | Late Update (Smooth Motion) |
| RESUME | at once | after 1 s |
| Best lap after a restart | --:--.--- | the kept one |
| A song that ends | starts again | the next one |
| Visual Studio Editor package | 2.0.30 | 2.0.31 |

### Smooth motion, measured

Frames in which it stands still although it is moving, at full speed:

| Screen | Before: car, camera, computer car | Now |
|---|---|---|
| 30 Hz | 0% | 0% |
| 60 Hz | 17% | 0% |
| 144 Hz | 65% | 0% |

The distance from the camera to the car is the same or up to 0.5 m different (14.8 > 14.3 m at 30 Hz, 14.1 > 14.0 at 60, 13.4 > 13.8 at 144).

### Checked

In a separate copy of the project, Unity 6000.3.29f1:

- It compiles with no errors and no warnings.
- **Play, from the logo to the results, with simulated keys, mouse and gamepad: all right.** F2 opens, blocks, closes and gives the input back in the logo, the race and the pause, with F2, Esc and a click, also when the scene is loaded again with it open and when Cheat Panel is turned off. Every cheat runs. A on RESUME and on RESTART leaves the camera alone and the next A changes it. Enter, A and down at the finish do nothing, then RESTART is selected; the mouse does not wait. The volumes are saved in the pause. The pointer hides with a key and shows in the pause.
- **Music:** the songs stream, start after four restarts, loop at their end, change with T and go on in the pause.
- **December 25, at 30, 60 and 144 frames a second:** smooth motion on and off, changed in Play, in the pause and after Reset car. Countdown: with A and with Esc, Esc during it, F2 during it, x2 speed after it, RESTART during it, 0, 1 and 3 seconds. Best lap: a faster one, a slower one, after a restart, with Next gate, Clear best lap. Songs: all six in a row, in the pause, with T, and Repeat.
- No errors from the game. One exception came from Unity's own search window index in the new copy.
- Every item of the Tools menu that is not a build, nor of Rewired or ProBuilder, opens or runs with no errors, in the right order.
- Both scenes: 0 missing scripts, 0 missing references. No duplicate GUIDs, no asset without its `.meta`.

**Not checked:** a real keyboard, mouse or gamepad (Rewired's own reading of a real gamepad was replaced by a simulated one), OnGUI clicks on the panel's buttons, a build of any platform, the web (songs and EXIT there), and Unity going back to Windows after a build.

### If it fails

- **Keys or gamepad dead after F2:** open and close F2 again. If not, Settings > Cheat Panel = Off, and tell me.
- **A song cuts or is late:** select it in `Assets/Music`, Load Type = Decompress On Load, Apply.
- **The pointer stays hidden:** Settings > Mouse Pointer = Always Visible.
- **The logo scene looks wrong while editing:** Settings > Edit Mode Black Screens = Shown.
- **The car or the camera shakes:** Settings > Smooth Motion = Off.
- **Anything else:** everything is in this one change, restore the files from git. The new files (four fonts, `MousePointer.cs`, `EditModeBlackScreens.cs`, `.gitattributes`) can be deleted with their `.meta`.

### To test (Leo)

1. Open the project: no red in the Console, and `00 - Osaka Studios` is not black.
2. Play from the logo. Open F2 and close it with F2, Esc and a click outside: the logo is not skipped.
3. In the race, hold W and press F2: the car coasts. C, T, O, P, R and I do nothing. Close with Esc: the race is not paused and the keys work.
4. Pause, F2, click on the panel over a pause button: nothing is pressed. Close it with a click over RESUME: nothing either. The next click works.
5. With the gamepad: Start, then A on RESUME. The camera does not change. A again: it does.
6. Finish three laps (F2 > Next gate is enough) pressing A or Enter at the line: the results stay. A moment later RESTART is yellow and works.
7. Move both volume sliders, stop Play, Play again: they are where you left them.
8. Press T through the six songs. Let one reach its end: the next one comes in by itself.
9. Pause, F2 > Go to scene > `01 - Stage 01`: the engine is heard.
10. Settings > Cheat Panel = Off hides its key. Back to On.
11. Drive: the road and the car move without jumps. With Play on, Settings > Smooth Motion = Off and On: the car must drive the same.
12. Pause at full speed and RESUME: 1 second with the big number, everything stopped, and it goes on. Esc during the number opens the pause again.
13. Do a full lap, RESTART: the best lap is still there. Stop Play and Play again: there too. F2 > Clear best lap: it goes.
14. Tools > Build: All Platforms: when it ends, Unity is on Windows. In the web build the music plays and EXIT goes back to the logo. In the Windows one the pointer hides with the keys.
