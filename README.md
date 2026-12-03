# Dungeon Echoes — v0.3.1 (Combat and visual polish)

This update continues dev/v0.3. Open the existing DungeonEchoes scene and Play.

- Layout: right, north, west, north. Five physical rooms, no backtracking. Gates, bounds, spawning, aiming and camera travel now work on both axes.
- Minimap at upper right displays the actual zigzag route.
- Adjustable 32-degree orthographic camera tilt (2.5D/dimetric-like, not true isometric). Set View Tilt to 0 in Balance.asset for original view. Aim uses ray/plane intersection. Player and enemy sprites face camera.
- Generated beveled stone textures, masonry, wall sconces and seals. Original character sprites are retained.
- Holding basic attack cycles quick cut, wide sweep and thrust. Sequence resets after inactivity; stage damage multipliers 0.85, 0.95, 1.20 (average 1.0), cadence 0.89, 0.89, 1.22 (average 1.0). E/RMB uses the same three motions with its existing fixed + max-HP damage formula.
- Elemental effects now apply to basic and E/RMB. Both level-2 upgrades also apply to E/RMB: wide increases angle, energy launches three successive piercing waves. Q healing unchanged.
- References: https://myheroesofficial.fandom.com/wiki/Kusanagi-no-Tsurugi and https://myheroesofficial.fandom.com/wiki/Fighter_(Class). Weapon/build identity verified; exact animation not verified. The three-hit sequence is original, not a recreation of Andromalius animation.

## Test
- [ ] Compile; camera tilt and cursor aim match attacks in every direction; test tilt=0 too.
- [ ] Right/up/left/up traversal, closed doors, wall constraints, spawns and minimap.
- [ ] Basic cycles cut/sweep/thrust and resets; E performs three strikes. Check all element/upgrade combinations, especially energy E against boss.
- [ ] XP, orbs, healing, buffs, victory, defeat and restart.
- [ ] Compare new textures and camera readability at different aspect ratios.

Static review only; no Unity execution. No scene, FBX or existing Balance.asset changes.
