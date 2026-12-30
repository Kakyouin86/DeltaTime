# Changelog 2026-12-28: the phone upright, the loading bar, no hover sound with fingers, less snow to work out, and more speed; the F2 panel without capitals

The version is the same. Nothing was published.

## Music on an iPhone without waiting for a tap (#WEB-MUSIC1)

- **Why:** this Unity plays long songs through a player of the browser, and an iPhone starts one only within a few seconds of a tap. A song asked for later, after a logo, a story or a loading, was refused, and the game said nothing.
- **Now:** every tap allows the players of the songs to come, and a song that was refused starts at the next tap.
- **Where:** `Assets/WebGLTemplates/Itch Embed/index.html`.
- **Checked:** a browser made to refuse songs as an iPhone does: the song asked for without a tap sounds. **To be heard:** on a real iPhone; the start at the next tap after a refusal was not tried.

## The hand brake says what it is (#TOUCH-HANDBRAKE1)

- **Before:** the button had a P in a circle, the sign of the hand brake on a dashboard. Leo did not know what it was.
- **Now:** a hand brake lever, with "HAND BRAKE" beside it, as Brake / Reverse has.
- **Where:** `Touch Handbrake - 02.png` and the text in "01 - Stage 01". The old picture stays as `Touch Handbrake - 01 (Not Used).png`.
- **Checked:** the web build at phone size, lying down, with simulated fingers: the picture and the words are seen in the race. Not on a real phone.

## A mouse that does not move does not choose (#MENU-STILL1)

- **Before:** coming back from a page, the menu opened under the mouse, and the button that was there lit up instead of the one the player came from. With a finger it was the same.
- **Now:** a menu that opens under a still mouse or finger keeps its own button. The mouse chooses again when it moves 4 pixels or presses.
- **Where:** `SelectOnHover.cs`.
- **Checked:** by a script in a copy, with a mouse of the Input System and the page's Back over another button. Not on a real phone.

## Button sounds as clear as the music (#MENU-LOUD1)

- **Why:** measured in the web build, the press of a button came out about 18 dB under the music: it was not heard.
- **Now:** menu sounds at full volume (they were at 0.8) and the press sounds twice at once, about 8 dB louder. The music is the same.
- **Where:** `UISounds.cs`, `Confirm`, and Volume of UI Sounds in scene 01.
- **Checked:** measured in the web build: two copies at once of -21 dB each, where there was one of -23. **To be seen:** the phone.

## The pause, one column (#DT-PAUSECOLUMN1)

- **Seen by Leo on his PC:** the pause was ugly: a column of four, under it a row of three much wider over the lap times, two loose bars, and the title cut at the top.
- **Now:** one column, every row as wide and with letters as big as the others: Resume, Restart, Controls; AI, Vibration, VSync, Music, SFX; Exit. Music and SFX have the same dark box as the buttons. The title is smaller and whole.
- **A row that is not offered** (VSync on the web, Vibration on an iPhone, Controls on a phone) leaves no hole.
- **Where:** `01 - Stage 01`, Pause Screen; `UIManager.cs`, `StackPauseRows`.
- **Checked:** the web build on a computer (1280x720) and at phone size: one column, even, nothing outside it.

## The pause of a phone: Vibration only where it works, and in the column (#VIBRATE3)

- **Seen by Leo on his iPhone:** once, VIBRATION: ON / OFF was in the pause, outside the column, and then never again.
- **Why:** an iPhone's browser cannot vibrate, and the button hides there. But it was decided once, when the race started, by what was used last: sometimes that was not a finger yet.
- **Now:** a phone or a tablet shows it only if it can vibrate, asked each time the pause opens, and it goes in the column, under AI (#DT-PAUSECOLUMN1).
- **Where:** `DeltaTimeTouchControls.cs`, `UIManager.cs`.
- **Checked:** the web build at phone size, lying down, with simulated fingers: Vibration is a row of the column, under Steer. **To be seen:** the phone.

## The count after the pause is seen to run (#RESUME-CD3)

- **Seen by Leo on his iPhone:** leaving the pause, a "1" stayed there.
- **Why:** the count is one second long and only the whole number was written: "1" until the end.
- **Now:** it runs with thousandths, 1.000 to 0.000, as in the other games. The 3, 2, 1 of the start is the same as before.
- **Later the same day:** the digits were one over another. Each had 0.70 of the size of the letter and the digits of this font are 0.84 wide; now 0.94, with the size at 112 so the whole count fits.
- **Where:** `UIManager.cs`, `ShowCount`.
- **Checked:** the web build at phone size, lying down, with simulated fingers: the count runs with thousandths ("0.598") and the race goes on. With the new width: "0.607", every digit apart.

## A button that changes the arrows for a stick (#TOUCH-STICK1, #TOUCH-SWAP1)

- **Asked by Leo:** to choose, on a phone, between arrows and a stick.
- **Now:** on a phone or a tablet, in the pause, under AI, the button "STEER: D-PAD" or "STEER: STICK". A tap changes one for the other at once and the game remembers it. The game starts with the stick (#TOUCH-STICK2); who already chose keeps the choice.
- **Before that button** there were two small pictures at the bottom left of the pause. They had no words and nobody could tell what they were for.
- **The stick:** it steers left and right, more the farther it is pushed. A thumb that lands far from it brings the ring under it, and the ring follows a thumb that goes past it.
- **On a computer:** nothing changes, the button is not there.
- **Where:** `GameTouchStick.cs` (the same file in every game that has it), `DeltaTimeTouchControls.cs`, `UIManager.cs`.
- **Checked:** the web build at phone size, lying down, with simulated fingers: the row changes D-Pad for Stick; the stick shows where the arrows were and turns the ship with the engine on. **To be seen:** the phone.

## The phone held upright: the buttons no longer pile up (#TOUCH-UPRIGHT1)

- **Seen by Leo on his iPhone:** with the phone upright the finger buttons were on top of each other.
- **Why:** they kept the size of a phone lying down, on a screen half as wide.
- **Now:** they grow to the size of a thumb, on the black under the picture.
- **Where:** `GameTouchFit.cs` (new here, the same file in every game that has it) and `DeltaTimeTouchControls.cs`.
- **Lying down:** the same as before.
- **Checked:** the web build at 402 x 700 (upright) and 750 x 292 (lying down), the race, the pause and the controls page.

## No Controls page on a phone (#PHONE-NOCONTROLS1)

- **Asked by Leo:** on a phone that page is of no use: the buttons on the screen already say what they do.
- **Now:** the pause has no Controls button on a phone or a tablet; what is below it goes up.
- **On a computer:** the same as before.
- **Where:** `UIManager.cs` (`TakeControlsOffPhones`).

## On a phone, only the snow near the camera (#SNOW-NEAR1)

- **Seen by Leo on his iPhone:** the race is choppy. Measured there: 13 to 24 frames per second.
- **Why, in part:** moving the flakes, looking for the ground for each one and sending them to the graphics card was about a third of the work of a frame.
- **Now, only on a phone:** the parts of the snow are of 100 m and the ones farther than 220 m rest; a flake there is two or three points. The mist no longer looks for the ground: it comes out right over it.
- **On a computer:** the same as before.
- **Where:** `SnowInParts.cs`, on Snow Fall Particle System (Phone Part Size, Phone Distance, Mist, Phone Mist Height).
- **Checked:** the snow looks the same in a picture at phone size. **To be seen:** the mist, and the speed on the phone.

## The lap clock with fingers (#HUD-RATE1)

- **Now:** with fingers the text of the lap clock changes ten times a second and not on every frame: each change draws the HUD again. The time that counts is the same.
- **Where:** `CarControllerV2.cs`.

## The loading bar only goes forward (#WEB-BAR1)

- **Seen by Leo in every game:** under the Unity logo the bar loaded twice, or loaded and then went back.
- **Why:** Unity's own number counts files, not their size: it jumped, waited a long time near 60 %, and could go back when another file started.
- **Now:** the bar follows the bytes that arrive (85 % of it) and goes on, slower and slower, while the game starts. It never goes back.
- **Where:** `Assets/WebGLTemplates/Itch Embed/index.html`. Nothing inside the game changed.
- **Checked:** the bar recorded frame by frame in one game of each kind of page: never one step back.

## The loading bar gets to the end (#WEB-BAR2, 2026-12-29)

- **Seen by Leo:** on the phone the bar went away before the end, and the loading looked cut. The game started well.
- **Why:** the last part of the bar is the start of the game, which nobody can measure. When the game was ready the bar went away at once, wherever it was.
- **Now:** when the game is ready the bar is seen full for a quarter of a second, and then it goes. Only on phones and tablets: on a computer it goes at once, as before.
- **Where:** `Assets/WebGLTemplates/Itch Embed/index.html`.
- **Checked:** in the web page, in a computer's browser with the size of a phone: the bar gets to 100 % and goes. Not on a real phone.

## With fingers the menus no longer make the hover sound (#FINGER-HOVER1)

- **Seen by Leo on his iPhone:** the hover sound played several times under a finger.
- **Why:** a finger that slides or taps enters every button it passes, as a mouse does.
- **Now:** with fingers the hover sound is silent; the press sound stays. With a mouse, keys or a gamepad nothing changed.
- **Where:** `GameFingerHover.cs` (new, the same file in every game that has it), used by `UISounds.cs`.

## The closed cheat panel costs nothing (#GUI-OPEN1)

- **Why:** Unity prepares a panel of this kind twice a frame, also when it is closed. On a phone that time counts.
- **Now:** the panel is drawn by a small component that is on only while it is open.
- **Where:** `GameOpenPanel.cs` (new, the same file in every game that has it) and `DeltaTimeCheatPanel.cs`.

## The F2 panel without shouting (#F2-CAPS1)

- **Before:** the titles were turned into capitals by the code, and some switches were typed in capitals to stand out.
- **Now:** titles and switches are written like the rest of the game: "No damage: On".
- **Checked:** only the texts changed in the code. The names of the keys stay as they are.

## A pressed button is seen, and a button that changes the scene waits for its sound (#MENU-PRESS1, #MENU-BLINK1, #PAUSE-SOUND1)

- **Before:** the action came in the same frame as the press. The menu went away before the press was seen, and the sound was lost under the change of scene.
- **A press:** the button looks pressed for 0.12 seconds and then does its action (since #MENU-BLINK2, below, it blinks for 0.35). The sound is heard at once.
- **A button that goes to another scene, or closes the game** (Restart and Exit, in the pause and the results): it blinks while its sound is heard, between 0.35 and 0.66 seconds, and then it goes. Closing the menu in that moment stops it.
- **Meanwhile** the other buttons take no press. The switches (VSync, Vibration, AI) still change at once.
- **The pause:** it opened and closed in silence. It has a sound for each now. Settings > Menu sounds: Pause Open Sound and Pause Close Sound. Empty = silent. The button Resume keeps its own sound.
- **To change it:** the times are at the top of `GameButtonPress.cs`.
- **Where:** `GameButtonPress.cs` (new), `UIManager.cs`, `UISounds.cs`, `RaceManager.cs`, `DeltaTimeSettings.cs`.
- **Checked:** by a script in a copy, every button of the pause: the sound at the press, the look, the time and the scene it goes to. Not on a real phone. The results use the same code and were not run.

## Every button of the menus blinks, always (#MENU-BLINK2)

- **Asked by Leo:** some buttons blinked and others only looked pressed. If it blinks, it always blinks.
- **Now:** every button of the pause. The switches (VSync, Vibration, AI, Steer) change at once, and blink too. The ones that stay in the menu blink for 0.35 seconds and then act. The ones that leave go on while their sound lasts, as before.
- **To change it:** the times are at the top of `GameButtonPress.cs`.
- **Where:** `GameButtonPress.cs`, `UIManager.cs`.
- **Checked:** by a script in a copy, with the keys and with a click held for 1 second: every button and switch of the pause. Steer, which is only on phones, was not. Not on a real phone.

## The public texts, up to date (#DEVLOG-UPDATE1)

- **What:** Devlog 02, the page text and the YouTube text of the next build, in Spanish and English. Not posted.
- **Now they tell:** the stick on a phone, the pause in one column with its sound, and the buttons that blink.
- **Where:** `Marketing/`.
- **Checked:** each line against the sections of this file. The texts wait for the next builds.

## A big download is announced on phones (#WEB-HEAVY1)

- **Asked by Leo:** the heavy games have to say so, and ask for Wi-Fi, on the same screen that says the game was made for a computer.
- **Now:** under "Tap to play": "Heavy game: it downloads about 100 MB. Connect to Wi-Fi." In the language of the phone (Spanish, Portuguese, French, German, Italian, Japanese; English for any other).
- **The number** is written in the page (`megabytes`), rounded, from the web build of today. If the game grows a lot, change it there.
- **On a computer** nothing changes.
- **Where:** `Assets/WebGLTemplates/Itch Embed/index.html`.
- **Checked** in a computer's browser with the size of a phone. Not on a real phone.

## A tap made while the game loads does not skip the studio's logo (#OSAKA-EARLYTAP1)

- **Reported by Leo,** in every game: touching the screen while the game loads skips "Osaka Studios".
- **Why:** the taps made during the load wait, and arrive all together when the game starts. The logo took them as a press.
- **Now:** on a phone or tablet the taps that arrive in the first 5 frames of the logo, or in its first 0.2 seconds, do nothing. On a computer nothing changes.
- **Later the same day** (#OSAKA-ONETAP1): at first the wait was 1.5 seconds, and Leo had to tap two or three times. Now one tap on the logo is enough.
- **One day later** (2026-12-29, #OSAKA-FINGER1), two more things. A web build could still use the 1.5 seconds kept with the scene by an older build, so the field has a new name, Tap Ready Seconds. And a quick tap could also press the button of the menu under the finger: on a phone or tablet the next scene now waits for the finger to go up, one second at most.
- **To change it:** the logo's scene, the object with OsakaStudios: Tap Ready Seconds. 0 = as soon as the taps made while the game loaded are over.
- **Where:** `OsakaStudios.cs`.
- **Checked:** in the web build, in a computer's browser with the size of a phone: the taps of the load do not skip it, one tap as soon as it is seen does, and nothing behind it is pressed. Not on a real phone.

## The notes of the first screen, all of one size (#WEB-TEXTSIZE1)

- **Reported by Leo:** on his iPhone "No sound? Turn off silent mode" was smaller than the other lines.
- **Why:** Safari makes long lines of text bigger by itself, and leaves the short ones.
- **Now:** Safari leaves them alone, and all of them are a little bigger (17, they were 15). Only on phones: a computer has no such screen.
- **Where:** `Assets/WebGLTemplates/Itch Embed/index.html`.
- **Checked** in a computer's browser with the size of a phone. Not on a real phone.

## The short sounds, whole on an iPhone (#WEB-SHORTSFX1)

- **Reported by Leo** on his iPhone: the confirm sound of the menus is hardly heard, as if a second of it came out in a tenth; the effects in general are weak.
- **Why:** Unity's sound files do not say how much silence was put before each sound. Safari takes the usual number of Apple and cuts the first 0.05 seconds. A short sound has almost everything there. Chrome cuts nothing, so it was never heard on a computer.
- **Now:** on an iPhone or iPad the page measures the cut with a test click, opens every sound of up to 20 seconds with some silence before it, and takes that silence off. Songs are left alone. If nothing is cut, nothing is done. A computer and the other phones do not enter here.
- **Where:** `Assets/WebGLTemplates/Itch Embed/index.html`.
- **Checked:** in a Chrome made to cut the sounds in the same way: five sounds of two web builds of the studio come out as in the file, in time and in loudness. The sounds of this game were not listened to one by one. **To be heard:** a real iPhone.

## An iPhone in silent mode muted the game (#WEB-RINGER1, 2026-12-29)

- **Reported by Leo, on his iPhone:** some games had no sound at all, or none until the first song.
- **Why:** Safari mutes the sound of a page while the phone is in silent mode, unless the page says that it plays, as a video does. A long song said it by itself when it started; short sounds never do.
- **Now:** the page says it from the start, so the game sounds in silent mode too. The line "No sound? Turn off silent mode" shows only on an iPhone too old to be told (before iOS 17). Music of another app may stop while the game is open.
- **Only on an iPhone or iPad:** nothing changes on a computer, nor on Android.
- **Where:** `Assets/WebGLTemplates/Itch Embed/index.html`. Nothing inside the game changed. The test build got the same page.
- **Checked:** in a computer's browser that says it is an iPhone, the page asks for it and the line is gone; as a computer, it asks for nothing. Not heard on a real iPhone yet.

## The infotips, up to date (#INFOTIPS2, 2026-12-29)

- **Asked by Leo:** every field of the Inspector with its infotip, in every game.
- **Now:** the Settings speak of the stick, not only of the arrows, and of the tap that skips the logo. No field was without one.
- **Only texts:** the game plays the same.
- **Checked:** every field that the Inspector shows, in the scripts of the game (not in the packages it uses).

## Everything looked at once more (#REVIEW-ALL1, 2026-12-29)

- **Asked by Leo:** look again at everything done in these days, and nothing for phones may touch the game on a computer.
- **After a stutter (#STUTTER-CAP2):** the limit of 0.1 s is only for phones now (`GamePhonePace.cs`). Project Settings > Time > Maximum Allowed Timestep is 0.33 s again, so a computer plays as always.
- **The tap that skips the logo:** an iPad that says it is a Mac is known by its first finger. A Mac never gets the times of a phone.
- **The songs of the web page (#WEB-MUSIC1):** the spare players are only for phones and tablets; on a computer the browser keeps its own. A song that was paused before the browser refused it does not start at the next tap.
- **The full screen button of the web page** never shows on an iPhone, where it cannot work.
- **The keys after a press:** if the menu gave the keys back while a button blinked, they stayed off. They come back with the end of the blink (`GameButtonPress.cs`).
- **The F2 panel:** it made a little garbage in every frame, also closed. No more.
- **A sound over the pause after a call (#PAUSE-ASLEEP1):** on a phone the game pauses by itself when its page is hidden, but the sounds that were playing came back over the pause when the browser woke the sound up. The pause takes them out of that list now (`GamePageHidden.jslib`). Only on phones and tablets.
- **Infotips and notes** that no longer said the truth: corrected.
- **Checked:** in the final web build, at the size of a phone and of a computer: the logo, the count, the race, the pause and Resume: no errors of the game (the page's log names three of Unity's own shaders, such as HDRDebugView, that a browser cannot run; the game does not use them). A page hidden during the race, on the phone: before, the engine sounded over the pause; now only the song does, and the engine comes back with Resume (measured in what the page plays). Not on a real phone.

## What a phone needs is in the project (#WEB-FOR-PHONES1, 2026-12-29)

- **Asked by Leo:** everything inside each project, the same in every game.
- **What:** when Web is built (Tools > Build, or File > Build), the files named in `Web Build For Phones.txt` go in lighter, for the memory of a phone. When the build ends every file is put back as it was.
- **Windows, Mac and Linux** never pass through it: those builds are as always.
- **To know:** there is one Web build, so a browser on a computer gets the same lighter files.
- **If Unity closes in the middle of a Web build,** the files are put back when the project is opened again.
- **Where:** `WebBuildForPhones.cs` and `Web Build For Phones.txt`, beside `BuildAllPlatformsTools.cs`.
- **In this game:** the list is empty: it fits as it is.

## The first Play after a change is faster (2026-12-30, #PLAY-FAST1)

- **Asked by Leo:** Play took too long.
- **Why:** on the first Play after any change, the Missing Reference Checker opened every prefab of the project, one by one.
- **Now:** on Play it only looks at the open scene, and so does the Missing Script Checker.
- **To check the prefabs:** Tools > Checkers > Run Missing Reference Check Now. Good to do before a release.
- **Only in the editor:** the game does not change and no build has to be made again.
- **Where:** `MissingReferenceCheckerTools.cs`, `MissingScriptCheckerTools.cs`, `PlayModeRunSettings.cs`. The same change in every project.
- **Checked:** on copies, in Unity 2019, 2020, 2022 and 6: it compiles, and a broken reference in the scene is still found. Not checked: pressing Play by hand.

## Only this game in its notes (#ONLY-THIS-GAME1, 2026-12-30)

- Leo: "cada juego TIENE y DEBE tener solo lo suyo" and "Ningun juego debe nombrar a otro en notas. Son INDEPENDIENTES".
- The notes and the Marketing of this repository name no other game. Where an older note did, it says "the other project"; a shared font that has a game's name is a "display font".
- Only notes were changed: no code, no scene, no picture, no sound. The game is the same.
- To undo: `git revert` of this commit.
