# Δt (DeltaTime): changelog 2026-12-26, the last full pass before the 3.01 builds, sound on phones, the pause by itself

Every script of the game read again, every scene, texture, sound, material, setting, page text and picture checked. The version stays 3.01. Nothing was published. The finger controls of the same day are in [Changelog-2026-12-26-Fingers.md](Changelog-2026-12-26-Fingers.md). (#WEB-SOUND2 #AUTO-PAUSE1 #CHEAT-CLOSE3 #CHEAT-HELD1 #CHEAT-HINT1 #DT-MENUSTICK1 #DT-FREEZE1 #DT-CHEATS3 #DT-BESTLAP2 #DT-AIOFF1 #DT-LEFTOVERS1)

## 1. The game was silent on phones (#WEB-SOUND2)

- **What:** after TAP TO PLAY the whole game had no sound: no music, no engine. Now it sounds.
- **Why:** Unity 6 plays nothing in a browser until the sound output says "I woke up". On a phone the tap wakes it before the game loads, so it was already awake and never said it again. Computers were never affected.
- **How:** the page tells Unity once more. (`Assets/WebGLTemplates/Itch Embed/index.html`)
- **Checked:** the same build, a pretend phone with the sound asleep until the tap. Before: 0 sounds started, silence. After: the engine and the music, measured at the sound output. On a pretend computer: the same as before.
- **It also saved memory:** the songs that waited in silence were never let go (459 MB after four songs). Now one song at a time is unpacked (58 to 130 MB).

## 2. The pause by itself on phones (#AUTO-PAUSE1)

- **What:** on a phone or tablet, when the page is hidden (a call, another app or tab, a locked screen), the pause is open when the player comes back. A click outside the game does not pause. Computers never do it, not even one with a touch screen.
- **Why:** the car went on. Coming back, the first frame alone drove it 10 to 15 m.
- **Also:** in the countdown before GO the pause opens too; in the one second after RESUME the menu comes back; on the results and in the logo nothing happens; with F2 open the pause waits behind it. A finger that was down when the page was hidden counts again only when it touches again.
- **Setting:** DeltaTime Settings > Touch Controls > Pause When Hidden, On (default) / Off. (`UIManager.cs`, `DeltaTimeTouchControls.cs`, `DeltaTimeSettings.cs`, `Assets/Plugins/WebGL/GamePageHidden.jslib`)

## 3. The F2 panel

- **A click outside closes it anywhere (#CHEAT-CLOSE3).** At the right part of the screen, and at the very left edge, a click did nothing. (`DeltaTimeCheatPanel.cs`)
- **A key held while it closes is not a press (#CHEAT-HELD1).** R held threw the car back to the last gate, I switched the computer car on, Start opened the pause. The same with the Start that skips the logo: the race began paused. (also `CarControllerV2.cs`, `CameraSwitcherV2.cs`, `MusicSwitcher.cs`, `UIManager.cs`)
- **Grey buttons where they do nothing (#DT-CHEATS3):** in the logo, and Reset car and Next gate before GO and after the finish.
- **The hint goes away with the button (#CHEAT-HINT1).** The last hint stayed beside the mouse all over the screen.
- **A lap at another speed is not kept as the best lap (#DT-BESTLAP2),** as with Next gate: a lap in slow motion could stay as the record.
- **Computer car off means off (#DT-AIOFF1).** The unseen sphere that drives it stayed on the road, and the player could crash into it. (`CarController.cs`)

## 4. The menus

- **A stick or a key held as the pause opens (#DT-MENUSTICK1)** ran down the menu from RESUME to SFX. Now the keys and the gamepad wait until they are let go; the mouse and the fingers do not wait. The same on the results. (`UIManager.cs`)
- **Never a frozen race (#DT-FREEZE1).** A pause in the very moment of a scene change left the next scene with the time stopped. And after EXIT or RESTART is pressed, Esc and Start do nothing until it leaves. (`UIManager.cs`)

## 5. Leftovers (#DT-LEFTOVERS1)

- Eleven pieces of a Unity template with missing scripts out of `Assets/Settings/DefaultVolumeProfile.asset`, `PC_Renderer.asset` and `Mobile_Renderer.asset`. Nobody used them; the picture is the same.
- The settings file now holds every option written down, with the values they already had. (`Assets/Resources/DeltaTime Settings.asset`)
- Two empty methods out of `PlaySoundOnCollision.cs`.

## 6. Silence while the page is hidden (#WEB-SOUND3)

- **What:** with another tab or app in front, or a locked screen, the engine and the music go silent, and they sound again on coming back. On computers too, where the game does not pause. Leo said yes on 2026-12-26.
- **How:** the page itself stops and wakes the sound output. (`Assets/WebGLTemplates/Itch Embed/index.html`)
- **The song:** on a computer it comes back further ahead, as if it had played in silence (hidden for 10 s, 10 s ahead). Unity 6 does it on purpose, so that the song and the game agree on when it ends. On a phone, with the pause, it goes on from the same second.
- **Checked:** In Chrome, with another tab really in front, as a computer and as a phone. After four quick changes of tab it still sounds.

## 7. No name twice (#NAMES-ORDER1)

- Leo: a file must not exist twice, once marked (Not Used) and once not. The stored copy of the mist's material had the name of the one in use: it is now `WeatherMakerSnowMistMaterial - 01 (Not Used).mat`. Same file, same id; the game does not use it.

## Checked

In a separate copy of the project (never in the repo), web builds with 0 errors and no warning from the game's scripts, before and after the changes, opened in headless Chrome:

- **Pause by itself:** 30 checks each on a pretend Android phone (812 x 375 and 667 x 375) and a pretend iPad; 10 each on a pretend computer with and without a touch screen (they never pause). The page was really hidden, with another tab in front.
- **F2:** 48 checks at 960 x 540, 35 at 1920 x 1080 and at 960 x 540 for the clicks outside and the held keys, 9 with fingers on the phone.
- **Accelerator, steering, brake and handbrake** held into the pause and let go there, with keys, stick and buttons: nothing acts after it. Held all through: the car drives on.
- **RESTART and EXIT** from the pause and from the results, with keys and fingers.
- **Kept after closing the page:** best lap, both volumes, vibration, the computer car's level.
- **Six restarts in a row:** the memory stays the same (113.7 MB, plus one song).
- **The project:** no missing script or reference in the scenes, no repeated or missing `.meta`, every button calls something that exists.

## Not tested

A real phone (sound, a call, a locked screen, the vibration in the hand), Safari, a real gamepad, and the Windows, Mac and Linux builds.

## To test (Leo)

1. Make a Web build and open it on the phone. TAP TO PLAY: the engine and the music sound.
2. Race with a thumb on Accelerate, go to another app, come back: PAUSED is open and the lap time did not move. RESUME: 1 second, and it goes on.
3. The same during 3, 2, 1, and locking the screen.
4. On the computer change tab during the race and come back: it does not pause.
5. F2, then a click at the far right of the screen: the panel closes and the car does not brake.
6. With the gamepad: hold the stick down and press Start. RESUME stays chosen; let the stick go and it moves again.

## To undo

- **The pause by itself:** DeltaTime Settings > Touch Controls > Pause When Hidden = Off.
- **Anything else:** look for its tag in the files named above, or restore those files from git.

## No sound on an iPhone: a line under TAP TO PLAY (#WEB-SILENT1)

- **Why:** Leo heard nothing on his iPhone. It was in silent mode, which mutes web games without saying so. With it off, the game sounds.
- **Now:** on an iPhone or iPad, under TAP TO PLAY: "No sound? Turn off silent mode.", "¿No suena? Quita el modo silencio." in Spanish. On Android and on a computer it does not show.
- **Why not force the sound:** it could stop the player's own music, or play aloud where it should not.
- **File:** `Assets/WebGLTemplates/Itch Embed/index.html`. Nothing inside the game changed.
- **Checked:** the page opened as a pretend iPhone: the line is there. As a pretend Android phone in two of the games: it is not. Not seen on an iPad.
