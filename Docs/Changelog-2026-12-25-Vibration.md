# DeltaTime: changelog 2026-12-25, vibration and version 3.01

### Summary
```
The gamepad and the phone vibrate with crashes, landings and the finish; version 3.01 (#VIBRATE1, #VERSION-01)
```

### Description

**Vibration (#VIBRATE1).** Leo: "todos deberian vibrar joystick en pc y obviamente celular". A crash of your car (0.2 to 1 by its speed, 0.2 s), landing after more than 0.35 s in the air (0.4, 0.12 s), the end of the race (0.5, 0.3 s). Only what is being played with: the gamepad used last, or the phone if a finger is on it; with the keyboard nothing. The game has no buttons for fingers yet, so on a phone it is felt only when it gets them. An iPhone does not let any web page vibrate it: only Android phones do. (`GameVibration.cs`, `PlaySoundOnCollision.cs`, `CarControllerV2.cs`, `RaceManager.cs`, `GameVibration.jslib`)

**Settings > Vibration.** Vibration (Off, Gamepad Only, Phone Only, Gamepad And Phone = default) and Vibration Strength (0 to 1), which hides with Off. The player's own switch is in the pause (next).

**New in the pause menu: VIBRATION and VSYNC (#VIBRATE2, #VSYNC1).** Leo: "Quisiera que veas eso del screen shake, y vibration dentro de Options. Ah y el VSync." Two buttons at the sides of the AI one, made like it: they say ON / OFF and change at once. Both start ON and are kept between sessions. Turning Vibration on gives a short buzz. VSync (no cuts in the picture) is not shown on the web, where the page always follows the screen. Vibration is not shown while Settings > Vibration is Off. No screen shake option: the game does not shake the screen. (`UIManager.cs`, `GameVSync.cs`, `GameVibration.cs`, `01 - Stage 01`)

**The old name is gone (#OLD-NAME1).** "WipeOut" was still inside Project Settings: the name and the description for the Windows Store, and the Unity Cloud name. The three say DeltaTime now. No player saw it.

**Version (#VERSION-01).** 3.0 is **3.01** now, in Project Settings > Player > Version; the game shows no version on its screens. Leo: "A TODOS los juegos les ponemos xx.01 en su version. Project settings y main menu. Porque todos salen con novedades." The builds on itch.io still say 3.0 until the next upload.

### Checked

- In a web build, with a simulated gamepad: a crash at full speed shakes it 1.00 for 200 ms, a landing 0.40 for 120 ms, the end of the race 0.50 for 300 ms. With a simulated finger: the crash 138 ms and the end 150 ms (the landing was not seen with a finger). No errors.
- The scripts compile. The pause was looked at in a picture: nothing overlaps. In Play, in a copy, both buttons were pressed twice: they change, say it and are kept.

**Not checked:** a real gamepad and a real phone.

### To test (Leo)

1. Edit > Project Settings > Player: Version **3.01**.
2. With a gamepad: touch a wall slowly (light), crash at full speed (strong), land from a jump, finish the race.
3. When the computer's car crashes, nothing. With the keyboard, nothing.
4. DeltaTime Settings > Vibration = Off: nothing, and Vibration Strength hides.

5. Pause: at the sides of AI there are **VIBRATION: ON** and **VSYNC: ON**. Press each one with the mouse and with the gamepad: it says OFF. Turning Vibration on with the gamepad gives a short buzz.
6. With Vibration OFF, crash: nothing. Close the game and open it: it is still OFF.
7. In a web build: VIBRATION is there and VSYNC is not.

### To undo

Settings > Vibration = Off. For good: restore the three scripts, `DeltaTimeSettings.cs` and its editor, and delete `GameVibration.cs` and `Assets/Plugins/WebGL`.
