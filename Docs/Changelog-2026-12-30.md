# Changelog 2026-12-30: the phone work read again, line by line

The version is the same. Nothing was published. Asked by Leo: "revisa todo lo que hicimos en mobile... sin bugs, ni escapes, todo bien documentado".

## What was read (#REVIEW-PHONE1)

Every line of the finger buttons, the stick, the vibration, the pause, the results, the page of the web build and its browser files, and every note about them. No crash, no button that stays pressed and no screen without a way out for a player with only fingers was found. What was found is below.

## A real mouse after a finger is a mouse again

- **Before:** on a computer with a touch screen, one touch was enough: from then on every click of the real mouse counted as a finger. The finger buttons came back, the mouse lost its Brake and Handbrake, and it stayed so until a key was pressed.
- **Now:** the mouse counts as a finger always on a phone or tablet, and on a computer only in the 0.3 s after a finger (the browser reports each finger as a click). A click made later is the mouse.
- **On a phone:** the same as before.
- **Where:** `DeltaTimeTouchControls.cs` (`FingersNow`).
- **Checked:** by reading and by compiling. **Not tried** on a computer with a touch screen: there is none here.

## Fingers wait on the results, as the keys do

- **Before:** the keys and the gamepad waited 0.6 s on the results screen (#DT-RESULTS1); fingers did not. Restart is under the left thumb, where the stick is: a thumb that came down as the last lap ended restarted the race.
- **Now:** with fingers the results take no touch for the same 0.6 s. The mouse does not wait, as before.
- **Where:** `UIManager.cs` (`SelectResultsButton`).
- **Checked:** by reading and by compiling. Not played.

## Small things

- An empty entry in Buttons (Inspector) no longer gives an error every frame: three loops lacked the check the others had. The scene has no empty entry.
- `Editor/DeltaTimeTouchControlsBuilder.cs` now says DO NOT RUN IT AGAIN: it holds the places of 2026-12-26 and would undo the scene work made after.
- Notes corrected: the class header (stick or arrows; the finger list is seen only on a computer with a touch screen) and `Changelog-2026-12-28.md` (the Controls button is taken out in `StackPauseRows`).

## A browser that refuses the sound still loads the game

- **Before:** the page made its sound when TAP TO PLAY was pressed; a browser that refused it stopped the script there and the game never loaded.
- **Now:** the refusal is caught and the game loads, without sound if the browser gives none.
- **Where:** `Assets/WebGLTemplates/Itch Embed/index.html`.
- **Checked:** the script parses. Not on a phone.

## The finger buttons are back as the count after the pause starts (#RESUME-TOUCH1)

Leo, 2026-12-30: in the count after the pause "no saben dónde apretar".

- **Before:** the finger buttons stayed hidden until the count reached zero, and came back as the game moved again.
- **Now:** they are on the screen from the first moment of the count. The game is still stopped; the pause button, during the count, opens the menu again as before.
- **Where:** ``DeltaTimeTouchControls.cs` (`Wanted`), `UIManager.cs` (`IsCounting`)`.
- **Checked:** by reading and by compiling. Not on a phone.

## A phone that says it is a computer is still a phone (#DESKTOP-SITE1)

Leo, 2026-12-30: Chrome on Android with "Desktop site" ticked. "Arreglá si hay que arreglar", the same in every game.

- **Before:** with "Desktop site" ticked, Chrome on Android says it is a computer (an iPad says so always). The page had two answers: the tap to play and the full screen button asked the touch screen and came; the phone picture, the loading bar and the sound care asked the browser's name and did not. The game (`Application.isMobilePlatform`) only heard the browser's name: no buttons on the screen until a finger touched the game, and everything else for phones (pause when the page hides, the phone pace, the texts for fingers) stayed off, on an iPad only half on.
- **Now:** one answer, asked once in the page (`fingerDevice`): the browser says phone or tablet, or it is an iPad, or it has a touch screen and its main pointer is a finger (`pointer: coarse`). Every part of the page reads it, and before the game starts it is handed to Unity, so `Application.isMobilePlatform` says the same in every script: such a phone or tablet plays as the same one without the tick. A computer with mouse and keys sees no change, a laptop with a touch screen and a mouse is still a computer. The rules for the iPhone alone (no full screen button, the silent mode line) are as they were.
- **Where:** `Assets/WebGLTemplates/Itch Embed/index.html` (`fingerDevice`, `window.gameFingerDevice`), `Assets/Plugins/WebGL/GamePageHidden.jslib` (`GamePageWasHidden__postset`, `phone`). No C# changed.
- **Checked:** by reading (the page's script parses; Unity's own `SystemInfo.js` and loader of this version read to see where `isMobilePlatform` comes from). Not built, not on a phone: to try on Android with "Desktop site" ticked and on an iPad.

## The page says it plays on a phone (#MOBILE-FRIENDLY1)

- **Asked by Leo (2026-12-30):** every game is mobile friendly now, and the heavy ones ask for Wi-Fi. The page text and the devlog already said "on your phone"; only the Wi-Fi line was missing.
- **Now:** "En el celular, mejor con Wi-Fi: la descarga es de unos 100 MB." / "On a phone, use Wi-Fi: the download is about 100 MB.", after the iPhone line, in `Marketing/Itch.io Page/Description (next build).html` and in `Marketing/Itch.io Devlogs/DeltaTime - Devlog 02 (2026-12-25, ES-EN).md`.
- **Measured:** the files of the web build, 101 MB. The web page already announces 100 MB on a phone (#WEB-HEAVY1). The texts that record what is on the page today were not touched.

## Known, left as it is (for Leo to decide)

1. **Phone upright, outside full screen:** the page's full-screen button sits over Next Song / Computer Car. Inside itch on Android the game opens in full screen and the button is hidden; an iPhone never has it. Seen only on an Android or iPad that opens the page upright and windowed.
2. **Music and SFX sliders of the pause are thin for a finger** (about 11 px high on a phone lying down). They work, but are hard to hit.
3. **A call that comes in the 0.35 s blink of RESUME:** on return the race goes on without the pause. Very unlikely.
4. **Settings ▸ Vibration = Gamepad Only on an Android phone** still shows the VIBRATION row. Only with a setting changed by hand; the default is not affected.
5. `GameVibrationStop` (browser file) and `MouseIsAFinger` are not used by anything. Harmless: the longest vibration is half a second.

## The touch stick no longer flips when another finger comes down (#STICK-JUMP1)

Found in a phone play test (with a log of every finger): holding the stick to the right while tapping a button with the other thumb, the player sometimes walked the other way.

- **Why:** when the other finger comes down or lifts, the phone's browser can give the stick's finger, for one frame, the other finger's place (far to the side). The ring followed it there; when the finger was read back in its place, the ring was dragged back past it, so the stick pushed the opposite way until the thumb moved one more ring width.
- **Now:** a reading more than 2.5 ring radii from the last one is skipped, unless the finger stays there 3 frames (a real fast slide is still taken).
- **Where:** `Assets/Scripts/GameTouchStick.cs` (`Follow`), the same file in every game with the touch stick.
- **Checked:** by reading; to be seen on the phone.

## The itch page says today as its last update (#ITCH-LASTUPDATE-1230)

Leo: "Hoy vamos a actualizar todos los itch asi que documenta hoy como last update en todos". In `Marketing/Itch.io Page/Description (next build).html`, the text to paste on itch: "Última actualización: 30 de diciembre de 2026." and "Last update: December 30, 2026." (both languages). The copy/paste page for the upload was made again with it.

## Build window: the version always comes from Project Settings (#BUILD-VER1)

Leo: "no esta reflejando la NUEVA VERSION que vamos a buildear. Deberia tomar siempre la de Project Settings."

- **Before:** Tools ▸ Build opened with the last version typed in that window (kept in EditorPrefs); Project Settings ▸ Version was used only the first time. After the .01 bump of 2026-12-25 the window still offered the old number, so the zips came out with the old version in their names.
- **Now:** the window (and the batch build without `-buildVersion`) always starts from Project Settings ▸ Version, and the typed version is no longer remembered. Name, folder, platforms and zip are still remembered as before.
- File: `BuildAllPlatformsTools.cs` (the same file in every game).


## Archive copies outside the repo: names with version and date (#ARCHIVE-NAMES1)

Leo: "Todos con fecha. Mantengamos UN formato para repo y ejecutable". The copies kept in `C:\Leo\Coding\Projects & Assets\Project Files & Misc\Δt (DeltaTime)` now follow one format: `Δt (DeltaTime) - Build [Label] vX (Platform, YYYY-MM-DD).zip` and `Δt (DeltaTime) - Project [Label] vX (GitHub, YYYY-MM-DD).zip`. A project zip carries the date of the last commit inside it; a version is read from the zip itself (ProjectSettings or the game settings), never guessed. Old copies replaced by a newer one went to the Recycle Bin.

| Now | Before 2026-12-30 |
|---|---|
| `Δt (DeltaTime) - Project v3.0 (GitHub, 2026-12-19).zip` | `Δt (DeltaTime) - Project v3.0 (GitHub).zip` |
| `Δt (DeltaTime) - Build v3.0 (Windows, 2026-12-19).zip` | unchanged |

## itch.io: v3.01 up, devlog 02 posted (#ITCH-UP-301)

Done after midnight, on 2026-12-31, so the page says that date.

- **Files:** the four `DeltaTime v3.01` zips (Windows 150135464, Mac 159828938, Linux 153408169, Web 105422939 bytes); sizes on itch equal `Builds/`. Built 21:30–00:13; the only commit after them (00:44) is Unity's version bookkeeping in `Mobile_RPAsset.asset`, nothing the build uses. Windows, Mac and Linux visible with their platform; Web played in the browser at **960x540** (it was 1024x768), **Mobile friendly** on, fullscreen button on. The four v3.0 rows deleted.
- **Description:** the new one, Last update: December 31, 2026 / 31 de diciembre de 2026. Cover, banner, background and the eight section headers on itch were already the current files (checked by md5), left as they were.
- **Screenshots:** the nine on itch were `Not Used` 15–23 (same md5), deleted; 01–09 uploaded one by one, in order.
- **Devlog 02** posted: https://osakastudios.itch.io/deltatime/devlog/1942628/t-deltatime-v301-tu-mejor-vuelta-queda-guardada-y-ahora-en-el-celular-your-best-lap-is-now-saved-and-now-on-your-phone (Update; tags racing, timetrial, update).
- **Project Files & Misc/Δt (DeltaTime):** `Δt (DeltaTime) - Build v3.01 (Windows, 2026-12-30).zip` (copy of the Windows zip that went to itch) and `Δt (DeltaTime) - Project v3.01 (GitHub, 2026-12-31).zip` (`git archive` of HEAD after the commit above); both open without errors. The old Build v3.0 / Project v3.0 (2026-12-19) went to the Recycle Bin.

## Screenshot names: `<Game> - Screenshot - NN` (#SHOT-NAMES1, 2026-12-31)

- **What:** Leo's rule for every repository: the screenshots are named `<Game> - Screenshot - 01`, `- 02`, `- 03`... (a dash before the number, as every other numbered file). The old names were `<Game> - Screenshot 01` or `<Game> - Itch Screenshot - 01`. 26 files renamed with `git mv` in `Marketing/Itch.io Screenshots` and its `Not Used` folder; the pictures did not change.
- **Order:** 01 to 09 are the ones on itch.io, in the order of the page; the Not Used ones go on from 10 with no gaps and keep their `(Detail) (Not Used)` ending.
- **References:** every script and current note that named a screenshot was changed to the new name; dated changelogs keep the names of their day.
- **How to undo:** `git revert` of this commit (renames only).

## The line under the title on itch.io, saved in the repository (#PROFILE-ORDER1, 2026-12-31)

- **What:** `Marketing/Itch.io Page/Itch Short Description.txt`: the short description (the line under the title on the studio profile and in itch's search), the genre, the release status, the page and the itch id, copied from Edit project. It was saved nowhere before. The same file is in the studio's folder (`Osaka Studios (All Games)/Marketing/Itch.io Pages/<game>/`).
- **How to undo:** delete the file.

## The page text here is byte-for-byte the one on itch.io (#ITCH-EQUAL1, 2026-12-31)

- **Checked:** the description stored on itch (Edit project) against every HTML file of `Marketing/Itch.io Page`, by SHA-256. One file must be identical.
- **Found and fixed:** `Description (next build).html` said "Last update: December 30" / "30 de diciembre"; itch says 31. Fixed here and in the studio's folder.
- **Now:** `Description (next build).html` is identical to the live page.
- **How to undo:** `git revert` of this commit.

## The commit history cleaned and the GitHub "About" saved (#HISTORY-CLEAN1, #GITHUB-ABOUT1, 2026-12-31)

- **What (Leo, 2026-12-31):** old commit messages ended with an extra trailer line, so GitHub listed a second contributor on this repository. That line was taken out of every commit message (`git filter-branch --msg-filter`, branches and tags) and the history was pushed again with force. Files, authors and dates did not change; only the commit numbers did.
- **Commit numbers:** `Docs/Commit-Hash-Map-2026-12-31.txt` has the old number, the new number and the title of all 75 commits. Notes written before today quote the old numbers: look them up there.
- **GitHub About:** `Marketing/GitHub About.txt` keeps the text under the repository name on GitHub, which was saved nowhere before. On 2026-12-31: not changed; checked against GitHub on 2026-12-31. The studio's folder has every repository in `Osaka Studios (All Games)/Marketing/GitHub/GitHub Repos - 01.md`.
- **GitHub About, read again later on 2026-12-31:** the website (https://osakastudios.itch.io/deltatime) and the topics are on GitHub, and `Marketing/GitHub About.txt` has them now. The description did not change.
- **How to undo:** the history before today was kept in a `git bundle` of the repository (made before the rewrite); the old commits are also kept in the local `refs/original/`.

## Notes reworded: no tool names (#NOTES-CLEAN1, 2026-12-31)

- **What (Leo, 2026-12-31):** the notes name the people who make the game, not the programs used to write them. Every text file of the repository was searched and reworded where needed; work-folder paths were made neutral.
- **Commit messages (second pass, 2026-12-31):** the messages of today's commits were reworded the same way, and old trailer lines that only repeated the author or named an editor were taken out. Files, authors and dates did not change; `Docs/Commit-Hash-Map-2026-12-31.txt` has the new numbers. Pushed again with force.
- **How to undo:** `git revert` of this commit (text only).
## The YouTube video texts are the new ones (#YT-UPDATE1, 2026-12-31)

- **What (Leo, 2026-12-31):** the descriptions of this game's videos on YouTube still said the game did not work on phones. The text of `Marketing/YouTube/Next Build` was put in every video of this game (YouTube Studio, one by one; each one read back after saving).
- **Same as itch:** the text says the same as the itch.io page: plays on the phone, the "Last update" date of the page, no comma before "y" / "and".
- **Files:** the text that is live now is `Marketing/YouTube/After`; the one live before it is `Before`; the oldest is `Not Used/<game> - 01 (Before 2026-12-01) (Not Used).txt`. The `Next Build` folder is gone (its text is `After`).
- **How to undo:** paste `Before` again in YouTube Studio; `git revert` of this commit for the files.

## No "next build" text left: the itch.io page text is the live one (#ITCH-OLD-OUT1, 2026-12-31)

- **What (Leo, 2026-12-31):** nothing "old" may stay next to the new builds. The page text that went live with the new builds was still called `(next build)`.
- **Now:** in `Marketing/Itch.io Page`, the text live on itch.io has the plain name (`Description (itch).html`, or `Racer X - Itch Description.html`) and is byte-for-byte the one on itch. The texts before it moved to `Not Used`, with the next ladder number and " (Not Used)" (`- 01 (Older Text)`, `- 02 (Live Until 2026-12-30)`). Devlog notes that named the `(next build)` file now name the live one.
- **Checked on itch.io, the same day:** only the three new zips, the nine pictures 01-09 in order, the new devlog first, the "Last update" date, Mobile friendly on, 960 x 540.
- **How to undo:** `git revert` of this commit (renames only).

## Devlog notes put right (#ITCH-FIX1, 2026-12-31)

- **What (Leo, 2026-12-31: "Sí, corregilos"):** itch.io answers 404 to a devlog link without the title at the end. The devlog links of these notes are complete now.
- **The note of the last devlog** still read as a list of things to do before posting: it says it is done.
- **How to undo:** `git revert` of this commit (text only; nothing of the game changed).

## Archive copy outside the repo brought up to date (#ARCHIVE-UPDATE1, 2026-12-31)

- **What (Leo, 2026-12-31: "Ultimo build, ultimo Github"):** in `Project Files & Misc/Δt (DeltaTime)`, `Δt (DeltaTime) - Project v3.01 (GitHub, 2026-12-31).zip` is this repository as it is on GitHub with this note (`git archive` of the last commit). The project zip before it went to the Recycle Bin.
- **Build:** the Windows zip there is byte for byte the one of `Builds/`, the same that is on itch.io.
- **Texts and pictures there:** the page text, the devlogs, the nine screenshots, the covers and the YouTube text are the ones of `Marketing/` today. What they replaced went to the Recycle Bin; what had no other copy went to a `Not Used` folder.
- **How to undo:** restore the old files from the Recycle Bin. Nothing of the game changed.
