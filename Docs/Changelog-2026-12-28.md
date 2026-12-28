# Changelog 2026-12-28: the phone upright, the loading bar, no hover sound with fingers, and more speed; the F2 panel without capitals

The version is the same. Nothing was published.

## The phone held upright: the buttons no longer pile up (#TOUCH-UPRIGHT1)

- **Seen by Leo on his iPhone:** with the phone upright the finger buttons were on top of each other.
- **Why:** they kept the size of a phone lying down, on a screen half as wide.
- **Now:** they grow to the size of a thumb, on the black under the picture.
- **Where:** `GameTouchFit.cs` (new here, the same file in every game that has it) and `DeltaTimeTouchControls.cs`.
- **Lying down:** the same as before.
- **Checked:** the web build at 402 x 700 (upright) and 750 x 292 (lying down), the race, the pause and the controls page.

## The lap clock with fingers (#HUD-RATE1)

- **Now:** with fingers the text of the lap clock changes ten times a second and not on every frame: each change draws the HUD again. The time that counts is the same.
- **Where:** `CarControllerV2.cs`.

## The loading bar only goes forward (#WEB-BAR1)

- **Seen by Leo in every game:** under the Unity logo the bar loaded twice, or loaded and then went back.
- **Why:** Unity's own number counts files, not their size: it jumped, waited a long time near 60 %, and could go back when another file started.
- **Now:** the bar follows the bytes that arrive (85 % of it) and goes on, slower and slower, while the game starts. It never goes back.
- **Where:** `Assets/WebGLTemplates/Itch Embed/index.html`. Nothing inside the game changed.
- **Checked:** the bar recorded frame by frame in one game of each kind of page: never one step back.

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
