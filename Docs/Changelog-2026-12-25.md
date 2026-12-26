# Delta Time: changelog 2026-12-25, pause buttons after a click on nothing, braking dust (#DT-DESELECT1 #DT-DUST2)

Found while comparing this game with bugs fixed elsewhere this week.

- **Pause and results (#DT-DESELECT1):** a click on the background left no button lit, and the arrows and the gamepad did nothing until the mouse touched a button. Now the lit button stays lit. (`01 - Stage 01`, Event System > Deselect On Background Click off)
- **Braking dust (#DT-DUST2):** it was worked out frame by frame, and on a fast screen the car's body stands still between physics steps, so from about 100 frames a second the car never seemed to slow down and the dust did not show. Now it goes by physics step: the same on any screen. (`CarControllerV2.cs`)

**Asset Store updates, checked and left alone.** The Package Manager offers new versions of Star Sparrow Modular Spaceship and Ultimate Spaceships Creator (here both at 4.2; the store is at 6.0 and 7.2).

- The game uses 6 of their 812 files, those of the red ship: a model, a material and four textures.
- The new versions move the standard materials to a Legacy folder, remove the bonus items and change the default materials and shaders. Star Sparrow's own release notes say so; the ones of the other were not read.
- Risk: the red ship can lose its look or its parts. Gain for this game: none. If one is ever wanted, import it first in a copy of the project.

**Checked** in a copy, Unity 6000.3.29f1, 0 errors: the dust at 30, 60, 144 and 240 frames a second shows in the same share of the frames while slowing down (53 to 54%); in the pause, a click on the background leaves RESUME lit and the down arrow goes to the next button.

**To undo:** `git checkout` of the two files.

**To test (Leo)**

1. Pause, click on nothing, then use the arrows: the buttons still answer. The same in the results.
2. Drive fast and let go of W: dust comes out behind the car.

## EXIT lets its sound end (#DT-EXITSFX1)

- **Before:** EXIT closed the game (on the web, went back to the start) in the same frame, and the Confirm sound was cut.
- **Now:** the game waits for the sound, 0.3 s, still paused, and then leaves. A second press does nothing. (`RaceManager.cs`, `UIManager.cs`, `UISounds.cs`)
- **Checked:** in Play, in a copy: two presses, one exit, after 0.32 s.
- **To test (Leo):** pause, EXIT: the sound is heard whole. The same in the results.
- **To undo:** `git checkout` of the three files.

## New lettering and softer mist (#DT-FONT1 #DT-MIST1)

Leo chose number 2 of three pictures, and "suaviza" for the mist.

- **Lettering (#DT-FONT1).** The 28 texts of `01 - Stage 01` were in LiberationSans, TextMesh Pro's default. Now they are in Conthrax SemiBold, with the same black outline.
  - `Assets/Fonts/Conthrax SB Regular Font.ttf` came out of Not Used. New: `Conthrax SB Regular Font SDF.asset`, one 1024 texture, all of ASCII and the accents. LiberationSans stays as its fallback.
  - It is wider, so the sizes are smaller: buttons 64 to 52, VIBRATION and VSYNC 58 to 42, the controls table 38.4 to 30, MUSIC and SFX 44.8 to 38. The others fit by themselves.
  - **Licence. Leo knows this and keeps Conthrax (2026-12-25):** by the listings of the free download, its licence covers pictures and print, not a font inside a game; that needs Typodermic's permission or a paid licence. The licence text itself was not found in the project.
- **Mist (#DT-MIST1).** Each cloud hid the ones behind it and was cut in steps and straight lines against the road and the walls. `WeatherMakerSnowMistMaterial` now uses URP's Particles Unlit: transparent, writes no depth, fades over the last 8 units. A little more mist shows, because the clouds no longer hide one another. The old one stays as `WeatherMakerSnowMistMaterial - 01 (Not Used).mat`.
  - The fade needs the depth picture of the camera. PC had it; the web did not: `Mobile_RPAsset`, Depth Texture on. It costs the web one more small pass.
- **Left as they are (Leo):** the snow on the road is on purpose; the camera inside the hill; the computer car; the two spaceship packs.
- **Checked:** in Play, in a copy, 0 errors: count, GO!, HUD, the longest song name, pause, controls and results; the mist with the PC and the web quality.
- **Not checked:** a real web build.
- **To test (Leo):** steps 20 to 22 of the test list.
- **To undo:** git, the scene, `Mobile_RPAsset`, the mist material and the two font files.

## The snowflakes no longer cut the mist (#DT-SNOW1, 2026-12-26)

Since the mist got softer (#DT-MIST1), each big snowflake in front of it showed a square with no mist around it: the flakes hid whatever was drawn behind them, even with their transparent corners. `WeatherMakerSnowMaterial`: ZWrite off. The flakes themselves look the same.

- **Checked:** two laps of photos in a Windows test build of a copy, before and after, at the same 10 places with both cameras: squares before, none after; no errors.
- **To test (Leo):** a lap looking at the snow over the mist: flakes, no squares.
- **To undo:** `_ZWrite: 1` in that material.

## Nine pictures for the itch.io page (#SHOTS-NEW1, 2026-12-26)

The old nine showed the old lettering and the old mist, and two of them were menus. The nine new ones are all of the race: GO!, the mountains, the straight, the tunnel, the curves from above. 1920 x 1080, from the test build of a copy. Leo said yes to the nine.

- `Marketing/Itch.io Screenshots`, 01 to 09. The old ones are in `Not Used`, numbered 01, 02, 03... with no gaps (never "08 - 02"), here and in the all-games backup.
- **Not on itch.io yet:** they go up with the 3.01 build.

## The page text and the devlog for the next build (#ITCH-NEXT1, 2026-12-26)

- New `Marketing/Itch.io Page/Description (next build).html`, Spanish and English: the best lap that is kept, the vibration, and the two new options of the pause.
- Devlog: `Marketing/Itch.io Devlogs/DeltaTime - Devlog 02 (2026-12-25, ES-EN).md`, up to date with everything of these days. **NOT POSTED.**
- `Description (itch).html` was compared word by word with the live page: the same.
- Nothing went up to itch.io. The day of the build: that text, the "Last update" date in both languages, the nine screenshots and the devlog.
