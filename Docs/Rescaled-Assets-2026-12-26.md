# Re-scaled assets (2026-12-26)

**None.** The 12 pictures that the game shows are drawn at Scale 1, or are one flat colour.

One line for each picture, or for each group of pictures with the same scale. The scale is the final one: the object and all its parents. A flip (-1) does not count, nor a difference under 0.002.

- **Read:** the scenes of the build and the prefabs they use, objects switched off included, and the pictures that an animation puts on a re-scaled object.
- **Final PPU:** the PPU of the file divided by the scale. Two pictures of one game with a different final PPU have pixels of a different size. It does not apply to the interface.
- **Not in the list:** 3D models, particles, text, the scale of the outermost Canvas, scales and pictures set by code while the game runs, and interface pictures whose size is changed with Width and Height and not with `Scale`.
- **To fix one:** export the picture at the size it is shown, or change its Pixels Per Unit, and put the `Scale` back to 1.
- **State:** a list only. Nothing in the game was changed.
