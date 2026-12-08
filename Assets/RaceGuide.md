# Race setup guide

## First-time setup
1. Open `Assets/Scenes/JetSetGo.unity`.
2. Menu **Tools > Jet Set Go > Set Up Race Objects**.
3. Check the positions of the new objects, then save the scene.

This creates `HeightLimit`, `FloorBackstop`, `Checkpoint 1`, `FinishLine`, `SpeedGauge` and `WinPanel`
(both under `Jet`), and `EventSystem`.

## Sounds
1. Menu **Tools > Jet Set Go > Hook Up Sounds**, then save the scene.
2. Clips are found by name in `Assets/Sound`: `engineBase`, `engine25`, `engine50`, `crash1`, `crash2`, `finish`.
   Run the menu item again after adding or replacing one.

## Adding a checkpoint
1. Select `Checkpoint 1` and duplicate it (Ctrl+D).
2. Move and size it so it covers the whole corridor (yellow outline in the Scene view).

That is all. `JetRace` counts every active `RaceZone` of type **Checkpoint** when the game starts,
so there is no code or list to change. Any order counts. A disabled checkpoint is not required.

## Making a finish line from scratch
1. **GameObject > Create Empty**, name it `FinishLine`.
2. **Add Component > Race Zone**. A Box Collider is added with it.
3. Set **Type** to **Finish**.
4. On the Box Collider, check **Is Trigger** is on.
5. Set the Box Collider **Size** to cover the corridor, for example `1, 50, 90` across the second
   straight or `90, 50, 1` across the first.

The finish only wins once every checkpoint has been crossed in the current run.

## Obstacles and height limit
- Any collider **without** Is Trigger kills the jet on contact. Obstacles need no script.
- Move `HeightLimit` on Y to change the maximum height (its underside is half a unit below its position).
- The spawn point is wherever `Jet` is placed in the scene.
