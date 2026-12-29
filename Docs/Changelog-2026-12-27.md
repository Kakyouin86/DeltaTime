# Changelog 2026-12-27: brake and reverse on the button, the buttons at the edge, the snow on phones and the page in seven languages, and speed on phones

From the first try on a real iPhone. The version is the same. Nothing was published.

## The finger buttons (#TOUCH-EDGES1, #TOUCH-REVERSE1)

- They sit closer to the edges of the screen: 16 units instead of 40.
- The red button had only its two arrows. Now it also says BRAKE / REVERSE: it does both. The words are beside the button: on it they covered the arrows.
- **Where:** `01 - Stage 01.unity`, Touch Controls.
- **Checked:** the web build of 2026-12-27 at 750 x 338: whole, at the edge, with BRAKE / REVERSE beside the red button.

## The snow asks less of the phone (#SNOW-REST1)

- **Now:** the 15,000 flakes no longer cast a shadow nor are put in order of distance in every frame. Same amount, same look.
- **Where:** `01 - Stage 01.unity`, Snow Fall Particle System > Renderer: Cast Shadows Off, Sort Mode None (they were On and By Distance).
- **Checked:** measured on the computer, three times each way: a frame went from 8.0 to 4.6 ms. In 54 photos before and after the snow looks the same. Still to be felt on the phone.
- **To undo:** the two values above.

## The snow in parts and the still scenery together (#SNOW-PARTS1, #STATIC-WEB1)

- **Snow:** the 15,000 flakes covered the whole track and all of them were moved in every frame. Now they come down in squares of 200 m with the same density, and the squares out of the picture rest.
- **Scenery:** the 204 pieces that never move (track, decorations, mountains, gym) are marked static, and the web build draws them in groups. The Moon is left out: the sky makes its ball.
- **Where:** `SnowInParts.cs` (new, on Snow Fall Particle System); Batching Static in `01 - Stage 01.unity`; Player Settings > Web > Static Batching.
- **Checked:** before and after at the same time on the computer: the snow and the newer web mode took a frame from 6.2 to 4.0 ms; the scenery, from 9.2 to 8.0 ms with the computer busy, and 14% fewer orders to the graphics card. The snow looks the same in the photos. Seen again in the finished web build, beside the one before: the same track, mountains and gym.
- **To undo:** remove the Snow In Parts component; untick Static Batching.

## The list of finger controls, bigger (#CONTROLS-BIG1)

- **Why:** on a phone the letters of pause > CONTROLS were tiny, with half the screen empty under them.
- **Now:** with fingers they are 40 % bigger. The list of keys and gamepad is the same.
- **Where:** `Touch Controls` > Finger List in `01 - Stage 01` (it starts with size=140%).

## Less work for the phone, the same in every game (#DIAG-PHONE1, #STUTTER-CAP1)

- **Diagnostics:** the [Diag] lines are no longer written in the browser of a phone, where nobody can read them and each one costs time. The Editor, the PC, the Mac and the web page on a computer keep them all. Errors are written everywhere.
- **After a stutter:** the game catches up 0.1 s at most (it was 0.33 s). One long frame no longer brings a second one behind it, with up to 16 steps of physics in it. **Since 2026-12-29 only on a phone (#STUTTER-CAP2):** `GamePhonePace.cs`; the Project Settings are the ones of always.
- **Where:** `GameDiagnosticsSettings.cs` (the same file in every project) and Project Settings > Time > Maximum Allowed Timestep.

## The newer web mode (#WASM2023)

- **Now:** the web build uses WebAssembly 2023, which runs the game's code faster. It needs Safari 16.4, Chrome 91 or newer.
- **Where:** Player Settings > Web > Publishing Settings > Target WebAssembly 2023.
- **To undo:** untick it.

## The texts of the tap screen, in the phone's language (#WEB-DESKTOP1, #WEB-LANG1)

- **Now:** under TAP TO PLAY a line says the game was designed for desktop first and plays best on a computer. That line, TAP TO PLAY and the silent mode line come in the language of the phone: Spanish, Portuguese, French, German, Italian or Japanese. Any other language: English.
- **Where:** `Assets/WebGLTemplates/Itch Embed/index.html`. Nothing inside the game changed.
- **Checked:** the page opened as a pretend phone of 750 x 292 (the size Leo's iPhone gives). The seven languages, one in each of the eight games that play on phones, and a phone in Chinese, which shows English.
