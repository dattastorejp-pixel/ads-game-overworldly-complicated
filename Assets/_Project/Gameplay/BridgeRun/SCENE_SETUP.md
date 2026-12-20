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
│   ├── PauseCommands (BridgeRunPauseCommands)
│   ├── ReplayCommands (BridgeRunReplayCommands)
│   ├── Hero (Capsule)
│   │   ├── CharacterController
│   │   ├── BridgeRunnerMotor
│   │   ├── BridgeRunMotorBinding
│   │   ├── BridgeSquadVisuals
│   │   ├── BridgeAutoWeapon
│   │   └── Muzzle (Transform)
│   ├── Bridge (Cube)
│   ├── GateRow_01
│   │   ├── Gate_Left_Add (Cube trigger + GateTrigger)
│   │   └── Gate_Right_Subtract (Cube trigger + GateTrigger)
│   ├── GateRow_02
│   │   ├── Gate_Left_Multiply (Cube trigger + GateTrigger)
│   │   └── Gate_Right_Add (Cube trigger + GateTrigger)
│   ├── GateRow_03
│   │   ├── Gate_Left_Add (Cube trigger + GateTrigger)
│   │   └── Gate_Right_Subtract (Cube trigger + GateTrigger)
│   ├── WaveMarker_01 (Cube trigger + BridgeEnemyWaveTrigger)
│   ├── WaveMarker_02 (Cube trigger + BridgeEnemyWaveTrigger)
│   └── FinishMarker (Cube trigger + BridgeRunOutcomeTrigger)
├── Canvas
│   ├── TouchSteeringZone (transparent Image + BridgeRunTouchSteering)
│   ├── HUD (SafeAreaFitter)
│   │   ├── SquadCount (TextMeshProUGUI)
│   │   ├── RunStatus (TextMeshProUGUI)
│   │   ├── Kills (TextMeshProUGUI)
│   │   ├── Reward (TextMeshProUGUI)
│   │   ├── SteerHint (TextMeshProUGUI)
│   │   ├── BridgeRunHudPresenter
│   │   ├── PausePanel
│   │   │   └── ResumeButton
│   │   ├── ResultPanel
│   │   │   ├── ResultTitle (TextMeshProUGUI)
│   │   │   └── RetryButton
│   │   └── PauseButton
└── EventSystem
```

Prefab assets (not scene children):
- `Assets/_Project/Prefabs/BridgeRun/Projectile.prefab`: SphereCollider (trigger), kinematic Rigidbody, BridgeProjectile.
- `Assets/_Project/Prefabs/BridgeRun/Enemy.prefab`: CapsuleCollider and BridgeEnemyHealth.
- `Assets/_Project/Prefabs/BridgeRun/SquadUnit.prefab`: collider-free cyan sphere used by the hero's fixed follower pool.

## Build the temporary scene

1. Create a new scene at `Assets/_Project/Scenes/BridgeRun_Prototype.unity`.
2. Add a directional light and a perspective camera. Attach `BridgeRunCameraFollow`, assign the hero as its target, use an offset near (0, 7, −10), and set look-ahead distance near 8 so the camera shows the bridge ahead.
3. Create a long, narrow Cube for the bridge at position (0, −0.25, 40) with scale about (8, 0.5, 90). Its top surface is Y=0 and its length runs along positive Z.
4. Create an empty `BridgeRun_Root` and add `BridgeRunSession`.
5. Add a Capsule hero at approximately (0, 1, 0). Add a CharacterController, `BridgeRunnerMotor`, `BridgeRunMotorBinding`, and `BridgeSquadVisuals`. Assign the session to `BridgeRunMotorBinding` and `BridgeSquadVisuals`, and the collider-free SquadUnit prefab to `BridgeSquadVisuals`. Leave `moveOnStart` off; use laneHalfWidth near 3 and forwardSpeed near 6.
6. Create GateDefinition assets through **Assets → Create → Overworldly → Bridge Run → Gate Definition**:
   - `Add +5`
   - `Subtract −3`
   - `Multiply ×2`
   - `Add +2`
   - `Subtract −1`
   - `Add +10`
7. Build three gate rows at Z = 12, 28, and 44. Each row has a left and right trigger lane at approximately X = −1.5 and X = +1.5. Assign the row pairs as: Row 1 (+5 / −3), Row 2 (×2 / +2), Row 3 (+10 / −1). Keep each trigger about 1.5–2 units wide so the hero can choose one lane without touching both. Add `GateTrigger`, assign its GateDefinition and the session, and ensure its collider is a trigger. The component configures a kinematic Rigidbody automatically.
8. Create a collider-free cyan Sphere prefab for `BridgeSquadVisuals`. Create a simple enemy Capsule prefab with a CapsuleCollider and `BridgeEnemyHealth`; set starting health to 3. Create a small Sphere projectile prefab with a trigger SphereCollider, kinematic Rigidbody, and `BridgeProjectile`.
9. Add an empty `EnemyWaveSpawner` object with `BridgeEnemyWaveSpawner`. Assign the session, hero Transform, and enemy prefab. Start with three enemies and lane offsets −2, 0, +2.
10. Add wave marker volumes at Z = 18 and Z = 38. Add `BridgeEnemyWaveTrigger` and assign the session and spawner. Set spawnDistance near 18 so each marker creates a group ahead of the hero without overlapping the next gate row.
11. Add a child Transform named `Muzzle` just ahead of the hero capsule. Add `BridgeAutoWeapon` to the hero and assign the session, muzzle, and projectile prefab. Set fire interval near 0.45 seconds and projectile speed near 24.
12. Add `BridgeRunPauseCommands` to the persistent scene root, assign the session, and wire PauseButton to `Pause()` and ResumeButton to `Resume()`.
13. Add `BridgeRunReplayCommands` to the persistent scene root, assign the session, and wire the result-panel Retry button to `Replay()`.
14. Add a finish-volume Cube near Z = 76 with `BridgeRunOutcomeTrigger`, assign the session, and set Outcome to Clear. Optional hazard volumes can use the same component with Outcome set to Fail.
15. Add a Screen Space - Overlay Canvas with a CanvasScaler and GraphicRaycaster. Add `SafeAreaFitter` to the full-screen HUD root and keep the PauseButton inside that root. Use a landscape reference resolution of 1920 × 1080 for this temporary harness.
16. Add a transparent Image named `TouchSteeringZone` over the lower gameplay area. Keep its Image enabled with alpha 0 and Raycast Target enabled. Add `BridgeRunTouchSteering` and assign the session and hero motor. Keep HUD and pause controls outside or above this raycast surface.
17. Add one EventSystem and exactly one UI input module compatible with the project's Active Input Handling setting. Use InputSystemUIInputModule for the new Input System, or StandaloneInputModule when using the legacy backend/Both.
18. Add `BridgeRunHudPresenter` to the HUD, assign the session, SquadCount, RunStatus, Kills, Reward, SteerHint, ResultTitle, PausePanel, and ResultPanel references. It subscribes to session events and only controls overlay visibility/text.
19. Save the scene and test with mouse drag in Editor, then touch drag on Android.

## Expected first-play behavior

- Scene loads with the hero stationary, the session in Ready, and a visible “TOUCH & DRAG TO STEER” hint.
- First pointer contact on the steering zone starts the run.
- Drag left/right to steer; release to stop lateral input. The hero continues forward automatically.
- Each gate row presents a left/right choice; steering across the bridge selects one effect in each row.
- Crossing the +5, ×2, −3, +2, +10, or −1 gate updates the supporting squad count.
- Wave markers spawn enemies ahead of the hero; the hero automatically fires forward while the run is active.
- Projectiles damage enemy health and destroy defeated targets.
- Crossing the finish marker transitions the attempt to Won and stops movement/fire; a Fail marker transitions it to Lost.
- The result panel shows kills and prototype credits (10 per kill plus 25 for a clear; 5 per kill on failure); Retry resets the run, squad baseline, waves, and gate triggers. These credits are a temporary run result, not yet persistent currency.
- Gate effects are one-shot per attempt, only apply during Running, and re-arm when the session resets to Ready.
- Pausing or reaching Won/Lost stops the hero through BridgeRunMotorBinding.
- Supporting unit visuals grow behind the lead hero from a fixed 18-unit pool; the hero remains the movement authority and stays visually distinct.

## Current limitations

This harness includes a deliberately simple enemy wave, forward auto-fire, target health, a basic result/reward preview, and replay. It still does not include squad visuals or autonomous squad attacks, enemy attacks, pickups, a boss encounter, persistent reward saving, animation, or production pause/results screens. Projectile and enemy spawning currently use Instantiate/Destroy; replace them with pooling before increasing entity counts. Add the remaining systems as separate vertical slices after this loop is stable. Do not hide missing gameplay behind placeholder UI.
