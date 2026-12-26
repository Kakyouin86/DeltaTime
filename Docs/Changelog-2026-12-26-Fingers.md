# DeltaTime: changelog 2026-12-26, the race with fingers (#DT-TOUCH1, #DT-WEB-PHONE1)

Leo, 2026-12-26: "Ahora sí, hacelos Mobile ... hacelos y dejalos perfe". For the web build opened on a phone from itch.io. Nothing was published. Committed on 2026-12-26 with the page text and devlog 02.

## Before

On a phone the pause and results buttons answered to a finger, but the car could not be driven: there were no keys. The page said nothing about phones, but showed Unity's icon, could be zoomed with two fingers, and on an iPhone the first sounds came late. A phone is wider than 16:9, so the race had black bars at the sides, and the pause did not fit the height (the title and the SFX slider were cut).

## Now

### The buttons (#DT-TOUCH1)

| Where | Button | What it does (the same as its key) |
|---|---|---|
| Bottom left | Two blue arrows | Steer (A / D). The thumb slides from one to the other without lifting |
| Bottom right, big | Blue double arrow up | Accelerate (W) |
| Left of it | Red double arrow down | Brake / Reverse (S): brakes, and goes backwards once stopped |
| Above the red one | Yellow P | Handbrake (N) |
| Top right, one press each | Pause, Camera, Reset Car, Next Song, AI | Esc, C, R, T, I. AI hides once the computer car is on, as I does nothing then |

- They show only when the game is played with fingers: on a phone or tablet, or once a finger touches the screen. A key or a gamepad hides them; the next finger brings them back. With a mouse nothing changes.
- They hide in the pause and on the results screen, and while F2 is open.
- **The mouse while fingers play.** The browser also reports every finger as a left click, and here the left click is the Brake (the right one the Handbrake): a thumb on Accelerate braked at the same time. While fingers play, the mouse buttons do nothing; a key or the gamepad gives them back.
- **Room for the thumbs.** While the buttons show, LAP 1/3 moves up under BEST LAP, and the song name goes under the top row of buttons. They go back when the buttons hide.
- **The controls list** (Pause > CONTROLS) shows the finger buttons instead of the keys while fingers play.
- **Vibration** (#VIBRATE1, already there): the phone vibrates when fingers play (Android). The pause hides VIBRATION on an iPhone played with fingers: an iPhone does not let a web page vibrate it.
- **Where:** Stage 01, object `Touch Controls` (its own canvas, above the HUD). Places, sizes and the two colours (rest, pressed) are changed there. The object `Buttons` is off in the scene, as in Play with keys: it switches on with the first finger. Pictures: `Assets/Touch Controls` (ten, drawn for this game: no compression, no mipmaps). Made once by `Scripts/Editor/DeltaTimeTouchControlsBuilder.cs` (no menu; run from the command line).
- **DeltaTime Settings > Touch Controls:** On (default) / Off.
- Code: `DeltaTimeTouchControls.cs` (new); the car, the camera, the music and the pause ask it as well as the input (`CarControllerV2.cs`, `CameraSwitcherV2.cs`, `MusicSwitcher.cs`, `UIManager.cs`).
- The diagnostics log now writes each song name as it shows ("[Music] Song: ..."), and when the fingers take over or give back ("[Touch] ...").

### The screen of a phone

- **No side bars with fingers.** A phone is wider than 16:9 (812 x 375 is 2.17 to 1). With fingers, Settings > Screen = Exact 16x9 works as Keep 16x9 Picture: that fifth of the screen shows more of the track, under the buttons. With keys or a gamepad, nothing changes. (`SharedToolsProjectRuntime.cs`)
- **The HUD canvas on Expand** (was: match the width). On a screen wider than 16:9 the HUD was drawn by the width, so it was taller than the screen: the pause lost PAUSED at the top and the SFX slider at the bottom, and the BACK of the controls list. Now it keeps the 1080 height and grows sideways. On a 16:9 screen and on a narrower one (the 960 x 600 web frame) it is exactly as before. (`01 - Stage 01`, UI > Canvas Scaler)

### The web page (#DT-WEB-PHONE1, `Itch Embed/index.html`)

- No zoom with two fingers, no selecting with a long press.
- **TAP TO PLAY** (TOCA PARA JUGAR in Spanish browsers) on a phone whose sound is still asleep: an iPhone lets a page sound only after a tap. The game's sound is woken in every tap, click and key.
- A **full screen** button on phones and tablets that allow it (Android, iPad); not on an iPhone, which allows it only for videos. Hidden when the game already fills the screen. It sits at the left of the AI button, in the same row as the finger buttons, at any screen size.
- The picture is drawn at 2 pixels per point at most (a phone has 3: 9 times the work for nothing).
- The tab icon is the game's logo (`TemplateData/favicon.ico`, `apple-touch-icon.png`) instead of Unity's; the old one is `Assets/Not Used/Web Page Icon Of Unity (Not Used) - 01.ico`. Inside itch.io the tab shows itch.io's icon.

## Checked

In a separate copy of the project (`C:/Leo/Probe/DeltaTime`, never in the repo), web builds with no errors, opened in headless Chrome acting as an Android phone (real touch events), at 812 x 375, 667 x 375 and 1024 x 768 (tablet), and as a PC at 960 x 540 with keys:

- From the logo to the race with fingers only: the logo skips with a tap; the buttons are there from the countdown.
- Accelerate held (the car goes), Accelerate and the left arrow together (it turns), the thumb slid from the left arrow to the right one without lifting (it turns the other way, the right arrow lit), Brake / Reverse (it stops and goes back), Handbrake.
- Camera (the view changes), Next Song (twice: the log shows two new songs, and the name shows under the top row), Reset Car (back on the track), AI (the computer car comes on and the AI button goes).
- Pause with its button: the whole pause fits on the phone; VSYNC not there (web), VIBRATION there (Android). CONTROLS shows the finger list, one line each, BACK below it; BACK and RESUME by finger; the resume countdown.
- The W key hides the buttons and gives the mouse back; the next finger brings them back (the log says both).
- LAP 1/3 under BEST LAP while the buttons show; the song name under the top row.
- Tablet 4:3: bars above and below as before; the buttons sit on them.
- PC with keys: no buttons, LAP at the bottom, the song name at the bottom right, the pause and the key list as before.
- First build found two faults, fixed and seen again: the buttons did not show during the countdown (a phone before its first finger), and the finger list had empty lines and ran under BACK.

## Not checked

Nothing was played on a real phone, and no sound was heard (the test browser has no sound card). Nobody felt the vibration of a real phone. The results screen with fingers was not reached (three laps at 3 frames a second): the buttons hide there by the same rule as in the pause. TAP TO PLAY is the same page as the other games that have it. The full screen button was not pressed; it was seen (forced on) at 812 x 375, 667 x 375 and 1024 x 768, at the left of AI with no overlap.

## To test (Leo)

1. Make a Web build and open it on the phone, held sideways: on an iPhone, TAP TO PLAY first, then the game with sound.
2. During the countdown the buttons are there: arrows bottom left, blue (accelerate), red (brake / reverse) and yellow P bottom right, five small ones top right.
3. A whole race with the thumbs: accelerate and steer at the same time; slide the thumb from one arrow to the other without lifting. Do the thumbs reach everything without looking?
4. The red button: brakes, and held when stopped goes backwards. The yellow P: handbrake.
5. Top right, one press each: Pause, Camera, Reset Car, Next Song (the song name shows under those buttons), AI (the computer car comes, the AI button goes).
6. LAP 1/3 shows under BEST LAP while the buttons are there; no black bars at the sides on the phone.
7. Pause > CONTROLS: the list of the finger buttons, all of it above BACK.
8. On an Android phone: crashes vibrate. On an iPhone: no VIBRATION in the pause.
9. On the PC with keys and with the gamepad: everything as before, no buttons; the pause fits also on a very wide screen.
10. DeltaTime Settings > Touch Controls exists (On).

## To undo

- **The buttons are in the way:** DeltaTime Settings > Touch Controls = Off.
- **The HUD canvas:** UI > Canvas Scaler > Screen Match Mode = Match Width Or Height, Match 0.
- **Everything:** restore the scene, the six scripts and the page from git; delete `DeltaTimeTouchControls.cs`, `Editor/DeltaTimeTouchControlsBuilder.cs`, `Assets/Touch Controls` and the two new icons, and move the Unity icon back to `TemplateData/favicon.ico`.
