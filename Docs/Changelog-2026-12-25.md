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
