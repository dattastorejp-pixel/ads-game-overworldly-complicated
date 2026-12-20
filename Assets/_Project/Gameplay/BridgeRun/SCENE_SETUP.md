# Bridge Run — temporary scene setup

This guide documents the generated scene and provides a manual fallback. After the project compiles, run **Tools → Overworldly → Build Bridge Run Prototype** to generate the scene, prefabs, gate assets, and UI. If building manually, follow the steps below. This is a prototype harness, not final art or production UI.

## Scene hierarchy

```text
BridgeRun_Prototype
├── Directional Light
├── Main Camera (BridgeRunCameraFollow)
├── BridgeRun_Root
│   ├── Session (BridgeRunSession)
│   ├── EnemyWaveSpawner (BridgeEnemyWaveSpawner)
│   ├── BossSpawner (BridgeBossSpawner)
│   ├── PauseCommands (BridgeRunPauseCommands)
│   ├── ReplayCommands (BridgeRunReplayCommands)
│   ├── Hero (Capsule)
│   │   ├── CharacterController
│   │   ├── BridgeRunnerMotor
│   │   ├── BridgeHeroHealth
│   │   ├── BridgeRunMotorBinding
│   │   ├── BridgeSquadVisuals
│   │   ├── BridgeAutoWeapon
│   │   └── Muzzle (Transform)
│   ├── Bridge (Cube)
│   ├── GateRow_01 (+5 / −3)
│   ├── GateRow_02 (×2 / +2)
│   ├── GateRow_03 (+10 / −1)
│   ├── WaveMarker_01 (trigger)
│   ├── WaveMarker_02 (trigger)
│   ├── BossMarker (trigger + BridgeBossSpawnTrigger)
│   └── FinishMarker (trigger + BridgeRunOutcomeTrigger)
├── Canvas
│   ├── TouchSteeringZone (transparent Image + BridgeRunTouchSteering)
│   └── HUD (SafeAreaFitter + BridgeRunHudPresenter)
│       ├── SquadCount (TextMeshProUGUI)
│       ├── BossStatus (TextMeshProUGUI)
│       ├── RunStatus (TextMeshProUGUI)
│       ├── Kills (TextMeshProUGUI)
│       ├── HeroHealth (TextMeshProUGUI)
│       ├── Reward (TextMeshProUGUI)
│       ├── SteerHint (TextMeshProUGUI)
│       ├── PausePanel
│       │   └── ResumeButton
│       ├── ResultPanel
│       │   ├── ResultTitle (TextMeshProUGUI)
│       │   └── RetryButton
│       └── PauseButton
└── EventSystem (InputSystemUIInputModule)
```

Prefab assets (not scene children):
- `Assets/_Project/Prefabs/BridgeRun/Projectile.prefab`: SphereCollider (trigger), kinematic Rigidbody, BridgeProjectile.
- `Assets/_Project/Prefabs/BridgeRun/Enemy.prefab`: CapsuleCollider, BridgeEnemyHealth (3 health), and BridgeEnemyRangedAttack.
- `Assets/_Project/Prefabs/BridgeRun/SquadUnit.prefab`: collider-free cyan sphere used by the hero's fixed follower pool.
- `Assets/_Project/Prefabs/BridgeRun/Boss.prefab`: scaled Capsule with BridgeEnemyHealth (12 health) and BridgeBossController.
- `Assets/_Project/Prefabs/BridgeRun/BossProjectile.prefab`: trigger SphereCollider, kinematic Rigidbody, BridgeBossProjectile.

## Build the temporary scene manually

1. Create a new scene at `Assets/_Project/Scenes/BridgeRun_Prototype.unity`.
2. Add a directional light and a perspective camera. Attach `BridgeRunCameraFollow`, assign the hero as its target and the run session, use an offset near (0, 7, −10), and set look-ahead distance near 8. The camera snaps back to the hero when Retry resets the run.
3. Create a long Cube bridge at position (0, −0.25, 52) with scale about (8, 0.5, 110). Its top surface is Y=0 and its length runs along positive Z. Add non-colliding side rails at X = ±3.9 and thin cyan edge trim just inside them; keep the hero's steering clamp within ±3.0.
4. Create an empty `BridgeRun_Root` and add `BridgeRunSession`.
5. Add a Capsule hero at approximately (0, 1, 0). Add a CharacterController, `BridgeRunnerMotor`, `BridgeHeroHealth`, `BridgeRunMotorBinding`, and `BridgeSquadVisuals`. Assign the session to the health, motor binding, and squad visuals; assign the collider-free SquadUnit prefab to BridgeSquadVisuals. Use laneHalfWidth near 3, forwardSpeed near 6, and lateralSpeed near 10.
6. Create GateDefinition assets through **Assets → Create → Overworldly → Bridge Run → Gate Definition**: Add +5, Subtract −3, Multiply ×2, Add +2, Add +10, and Subtract −1.
7. Build gate rows at Z = 12, 28, and 44. Each row has left/right trigger lanes at X = −1.7 and X = +1.7. Assign Row 1 (+5 / −3), Row 2 (×2 / +2), Row 3 (+10 / −1). Use trigger volumes about 2 × 2.2 × 2.8 units for forgiving touch selection; add a kinematic Rigidbody and GateTrigger to each, then assign the GateDefinition and session.
8. Create the collider-free cyan SquadUnit sphere prefab. Create an Enemy Capsule prefab with CapsuleCollider, BridgeEnemyHealth (3 health), and BridgeEnemyRangedAttack. Create the player Projectile Sphere prefab with trigger SphereCollider, kinematic Rigidbody, and BridgeProjectile.
9. Add an `EnemyWaveSpawner` object with BridgeEnemyWaveSpawner. Assign session, hero, enemy prefab, and the BossProjectile prefab as the hostile projectile prefab. Use three enemies, lane offsets −2 / 0 / +2, spawn distance 18.
10. Add wave trigger volumes at Z = 18 and Z = 38. Add BridgeEnemyWaveTrigger and assign session/spawner.
11. Create a Boss Capsule prefab scaled to 2, with BridgeEnemyHealth set to 12 and BridgeBossController. Create a BossProjectile Sphere prefab with trigger SphereCollider, kinematic Rigidbody, and BridgeBossProjectile.
12. Add a `BossSpawner` object with BridgeBossSpawner. Assign session, hero, boss prefab, and boss projectile prefab; set spawn distance to 24. Add a full-width trigger at Z = 60 with BridgeBossSpawnTrigger and assign session/spawner.
13. Add a child Transform named `Muzzle` just ahead of the hero capsule. Add BridgeAutoWeapon to the hero and assign session, muzzle, and projectile prefab. Use fire interval near 0.35 seconds, damage 2, projectile speed 24, and target range near 55. The weapon selects the nearest valid enemy/boss in a forward cone without allocating a new query array per shot.
14. Add BridgeRunPauseCommands and BridgeRunReplayCommands to the persistent scene root and assign the session. Wire PauseButton to Pause(), ResumeButton to Resume(), and RetryButton to Replay().
15. Add a finish-volume Cube near Z = 94 with BridgeRunOutcomeTrigger. Assign session, set Outcome to Clear, and assign BossSpawner as the required boss spawner. Optional hazard volumes can use Outcome = Fail.
16. Add a Screen Space - Overlay Canvas with CanvasScaler and GraphicRaycaster. Use landscape reference resolution 1920 × 1080. Add SafeAreaFitter to the full-screen HUD root and keep PauseButton inside that root.
17. Add a transparent Image named TouchSteeringZone as the first Canvas child, covering the lower gameplay area. Keep alpha 0 and Raycast Target enabled. Add BridgeRunTouchSteering and assign session/motor; use steering sensitivity near 6 so a short horizontal drag can reach either gate. Keep HUD controls above it.
18. Add one EventSystem with InputSystemUIInputModule.
19. Add BridgeRunHudPresenter to HUD and assign session, hero health, boss spawner, SquadCount, BossStatus, RunStatus, Kills, HeroHealth, Reward, SteerHint, ResultTitle, PausePanel, and ResultPanel.
20. Save the scene and test with mouse drag in Editor, then touch drag on Android.

## Expected first-play behavior

- Scene loads with hero and supporting squad visible, the session in Ready, and a “TOUCH & DRAG TO STEER” hint.
- First pointer contact on the steering zone starts the run. Drag left/right to steer; release to stop lateral input. The hero continues forward automatically.
- Gate rows present left/right choices; steering across the bridge selects one effect per row and changes supporting squad count.
- Supporting followers grow behind the lead hero from a fixed 18-unit pool; the HUD shows the exact squad count.
- Wave markers spawn enemies ahead of the hero; enemies fire simple aimed shots while Running, and the hero automatically targets and fires at the nearest enemy/boss.
- Projectiles damage one enemy each; defeated enemies add to the run kill count.
- The BossMarker spawns a large boss ahead of the hero and holds forward progress while preserving lateral steering. It fires a single projectile volley, then a three-shot fan pattern after dropping below half health. Steer to dodge.
- Defeating the boss releases forward movement. If the BossMarker was missed, the finish marker spawns the boss ahead as a recovery path and holds the runner until it is defeated.
- Boss projectiles reduce hero health. At zero health the attempt transitions to Lost.
- The finish marker only clears the run after the boss has been defeated. If the hero reaches it early, forward movement remains held while steering and combat remain active; the hold persists even if the hero steers outside the finish volume and releases only after boss defeat.
- The result panel shows kills and prototype credits (10 per defeat plus 25 for a clear; 5 per defeat on failure). These are temporary run results, not persistent currency.
- Retry resets hero health, squad count, run stats, spawned enemies/boss/projectiles, and re-arms all gate/wave/boss/finish triggers.
- Pause/resume freezes hero movement, player/enemy/boss fire, and all projectiles. Triggers remain safe to resume if the hero is overlapping them.
- The lead hero remains the movement authority and stays visually distinct from the squad.

## Current limitations

The prototype uses primitive geometry, stationary regular enemies, and a stationary two-phase boss with simple projectile attacks. It does not yet include enemy pathfinding, boss movement, squad autonomous attacks, pickups, persistent reward saving, account progression, animations, audio, or production pause/results screens. Regular enemies, bosses, and projectiles still use Instantiate/Destroy; replace these with pooling before increasing entity counts. This is source and Editor-generation code, not a compiled or device-validated build.
