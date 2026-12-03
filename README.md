# Dungeon Echoes — v0.3 (Connected Dungeon)

Development branch based on v0.2.1. Open Assets/MiniMyHeroes/Generated/DungeonEchoes.unity and press Play; scene regeneration is not required.

## Changes
- Five physical rooms, four corridors, closed gates during combat, a green passage marker when cleared.
- Walk east through the doorway to enter the next room; no teleportation or automatic wave advance.
- Room 2: elemental choice before opening the gate. Room 4: attack evolution before opening the gate. Room 5: boss.
- Camera moves horizontally during traversal; HUD includes a five-room map.
- Existing balance, health, buffs, cooldowns, XP, attack upgrades and Blender model reference are preserved.
- Remaining drops can be collected until crossing into the next room; crossing removes old drops and projectiles. Cleared rooms cannot be revisited after entering the next encounter.
- The layout is linear, generated from script, with cosmetic floor markings and wall sconces. No procedural branching or physics colliders yet; movement uses the existing mathematical bounds with doorway constraints.

## Local test checklist
- [ ] Open existing scene and compile without errors.
- [ ] Gates block movement during combat; all other walls remain solid.
- [ ] Clearing room 1 opens the east gate after the collection interval.
- [ ] Walk through corridor; wall limits hold, camera follows, entry spawns room 2 exactly once.
- [ ] Elemental choice in room 2 displays Blender artifact and opens gate only after choosing.
- [ ] Room 3 and 4 enemies spawn inside their own rooms; XP reaches target.
- [ ] Upgrade choice in room 4 opens gate; both upgrades and elements work against boss.
- [ ] Health, buffs, XP and cooldowns persist when walking between rooms.
- [ ] Orbs remain collectible until entering the next room; old shots/drops are cleared on entry.
- [ ] Boss bullets and player energy blades respect translated room bounds.
- [ ] Defeat/victory and R restart work, resetting gates, room, camera, choices and XP.
- [ ] No duplicate dungeon objects after restarting.

Static source review only: Unity runtime/URP has not been executed in the authoring environment. Test before merging.
