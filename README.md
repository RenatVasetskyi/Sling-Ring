# Sling Ring

A mobile 3D arena brawler in Unity 6 where the weapon is a rope: lasso an enemy, spin it around you, and throw it into other enemies, a wall or a pit.

![The player holds an enemy on the rope](docs/lasso.jpg)

Unity 6000.4.0f1, URP, Zenject. 231 EditMode tests cover the pure logic, and 6 PlayMode tests cover physics and a real match.

```mermaid
flowchart RL
    Core["Core: services, app states"] --> Data["Data: configs"]
    Game["Game: combat, enemies, arena"] --> Core
    UI["UI: presenters, views"] --> Game
    Bootstrap["Bootstrap: composition root"] --> UI
```

Each layer is its own assembly, so a reference in the wrong direction does not compile. An arrow means "depends on"; every layer may also use the ones below its neighbour.

## Where to look first

- [LassoOrbit.cs](Sling%20Ring/Assets/Scripts/Game/Combat/LassoOrbit.cs) and [RopeTension.cs](Sling%20Ring/Assets/Scripts/Game/Combat/RopeTension.cs): charge, spin speed, launch velocity and rope tension as plain C#, so the feel of the main mechanic is under unit tests.
- [EnemyStates.cs](Sling%20Ring/Assets/Scripts/Game/Enemy/EnemyStates.cs): every enemy transition goes through one class, and the rule "a dead enemy ignores everything except its death" is written once.
- [PauseService.cs](Sling%20Ring/Assets/Scripts/Architecture/Services/PauseService.cs): a pause that leaves `Time.timeScale` alone. Each object freezes and restores its own animation, physics and sound.
- [ServiceInstaller.cs](Sling%20Ring/Assets/Scripts/Bootstrap/ServiceInstaller.cs) and [GameInstaller.cs](Sling%20Ring/Assets/Scripts/Bootstrap/GameInstaller.cs): what lives for the whole app and what is rebuilt for every match.
- [MatchTests.cs](Sling%20Ring/Assets/Tests/PlayMode/MatchTests.cs): boots the real game, then grabs, throws, kills and pauses.

## How it works

`Boot` loads the main menu, and the menu loads a match. App-wide services (input, audio, score, pause) are bound in the `ProjectContext`. Factories, spawners and the world builder are bound in the match's `SceneContext`, so they are created and disposed with the scene.

The enemy is the largest actor. [EnemyController](Sling%20Ring/Assets/Scripts/Game/Enemy/EnemyController.cs) owns the Unity lifecycle, the public API and pooling. Movement, impact damage, ring-out and timers are separate classes, and per-frame behaviour is in the state classes.

Pits, pickups and turrets share one spawn cadence, [CappedSpawnLoop](Sling%20Ring/Assets/Scripts/Game/Spawning/CappedSpawnLoop.cs), which stops and resumes with the pause.

Balance and game feel are ScriptableObjects behind [GameSettings](Sling%20Ring/Assets/Scripts/Data/GameSettings.cs). A few tween timings and safety limits are still in code.

## Tests

The EditMode tests cover combat math, scoring, progression, pause, spawn rules and services. The PlayMode tests load the `Game` scene and check that the lasso grabs, spins and launches, that a killed or ringed-out enemy returns to the pool, that a knocked-back enemy hunts again, and that a pause holds an enemy in place.

Presenters, views and visual effects have no automated tests. To run the suites, open `Window > General > Test Runner`.

## AI assistance

The architecture, the decisions and the review are mine. The code was written with AI assistance (Claude Code).

## Run it

Open the `Sling Ring` folder in Unity 6000.4.0f1, open `Assets/Scenes/Boot.unity` and press Play.

| Action | Keyboard and mouse | Touch |
| --- | --- | --- |
| Move | WASD or arrows | stick |
| Grab and wind up | hold E or right mouse button | lasso button |
| Throw | release, or Space or left mouse button | lasso button |
| Dash | Left Shift | dash button |
| Shockwave | Q | ultimate button |
