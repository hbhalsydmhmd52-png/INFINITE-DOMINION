# INFINITE DOMINION — Architecture

## 1. Current technical direction

- Engine: Unity 6 LTS (exact editor version to be pinned when the project is created).
- Rendering: Universal Render Pipeline (URP).
- Language: C#.
- Initial platform: Android.
- Input: Unity Input System, with touch UI planned for the first mobile build.
- Architecture style: small, modular gameplay components; avoid premature framework complexity.

This repository currently contains a source-code and documentation scaffold, not a complete Unity project. Unity-generated project settings and package lock files should be committed only after creating the project with the chosen editor version.

## 2. Runtime layers

### Core
Owns startup, shared configuration, and application-level lifetime.

### Player
Owns player runtime data and, later, movement, camera, interaction, and combat components. Keep persistent player data separate from scene-specific view/controller components.

### World
Will own planet/region definitions, spawn points, and biome content. The first milestone uses one hand-authored ELYSIUM-7 area.

### Systems
Owns cross-cutting systems such as saving, inventory, quests, and settings. Systems should expose small APIs and avoid depending directly on UI objects.

### UI
Will contain mobile HUD, menus, settings, and touch controls. UI displays state and sends player intent; it should not own authoritative gameplay rules.

## 3. Initial data flow

1. A bootstrap component loads player data.
2. Scene components receive or access the runtime services they need.
3. Gameplay systems update state.
4. Save requests serialize a versioned save-data object.
5. UI reads state and invokes explicit gameplay actions.

## 4. Save-data rules

- Store saves under Unity's `Application.persistentDataPath`.
- Include a schema version so future updates can migrate older saves.
- Handle missing, malformed, or inaccessible files without crashing the game.
- Never store passwords, access tokens, or other secrets in save files.

## 5. Mobile constraints

- Start with a small scene and limited active objects.
- Use URP and profile on a real Android device early.
- Prefer object pooling for frequently reused effects and objects.
- Keep texture sizes, shader complexity, draw calls, and memory use controlled.
- Design touch controls and UI for different screen sizes and aspect ratios.

## 6. Multiplayer boundary

Multiplayer is explicitly out of scope for the first playable milestone. Do not add networking until local movement, interactions, saving, and core gameplay have been validated. A later network design must define server authority, persistence, security, and moderation before implementation.

## 7. Proposed folder ownership

- `Assets/Scripts/Core`
- `Assets/Scripts/Player`
- `Assets/Scripts/World`
- `Assets/Scripts/Systems`
- `Assets/Scripts/UI`
- `Documentation`
- `Tests`

## 8. Engineering quality

- Keep classes focused and namespaced under `InfiniteDominion`.
- Prefer serialized configuration over scattered magic numbers.
- Validate external data at load boundaries.
- Add tests for progression and save-data behavior.
- Record Unity editor and package versions once the Unity project is generated.
