# Dungeon Echoes — v0.4 Depth & Dungeon Identity

Branch dev/v0.4, based on validated v0.3.1. Open the existing generated scene and Play. No packages, scene or model changes.

## Eight workstreams
1. Foot-anchored actor billboards, contact shadows, inset logical wall bounds per room, swept projectile clipping, foreground fade, sliding gates. Collision is mathematical in XY, not Rigidbody/3D physics.
2. Six textured faces per volumetric box, layered wall blocks, raised pillars and throne, projected shading, shadows under actors/orbs. Foreground is lower and fades near the player. View Tilt defaults to 45 for new settings, range 0–55; an existing saved value is retained.
3. Twelve deterministic 64x64 procedural stone variations, mortar, chipped edges, cracks, debris, runes and palettes.
4. Flickering torch halos, animated embers/dust, themed rooms, boss rings/throne. Lighting is a sprite-based approximation, not URP real-time light or shadow casting.
5. Compact HUD, room-title transition, corner minimap with current/cleared/altar/upgrade/boss indicators.
6. More hit sparks, elemental flash, animated impact rings, special combo trails, projectile cores/halos, energy afterimages, refined loot orbs. Damage and cooldown formulas unchanged.
7. Five rooms of different dimensions and palettes, decorative perimeter props, a physical widened, walkable respite antechamber between upgrade and boss (no enemies, no automatic heal). Same route and encounter counts. The boss is further north to make space for the antechamber, which is marked on the minimap.
8. Volumetric props built from six planar faces, animated gate leaves, smooth camera transition, boss-specific arena. Nonblocking decorative props are intentionally confined to margins.

## Local testing
- [ ] Compiles, no missing shaders/materials. View Tilt 45 and 0.
- [ ] Player and enemies stand on floor, not walls; test each side and doorway.
- [ ] No wall-crossing enemy shots or energy blades. Verify hit before wall and no duplicate direct damage.
- [ ] Doors animate before traversal is enabled; passages work right/up/left/up; camera tracks, new rooms spawn once.
- [ ] Room sizes differ, respite shoulders block movement, no holes at corridor joins, no hidden actor at foreground wall.
- [ ] Pillars, wall faces, shadows, animated torches, dust and boss throne visible.
- [ ] Orbs, elemental effects, combo, upgrades, damage, XP, cooldowns unchanged.
- [ ] Minimap, room titles, victory/defeat, restart. Restart removes old geometry and effects.
- [ ] Test performance and different aspect ratios.

Static source review only. Unity rendering, compile, gameplay and performance still need local testing.
