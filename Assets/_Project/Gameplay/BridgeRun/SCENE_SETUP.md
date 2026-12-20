# Bridge Run — temporary scene setup

This guide creates a small test scene for the first bridge-run source slice. It uses Unity primitives and a Canvas touch surface; it is a prototype harness, not final art or production UI.

## Scene hierarchy

```text
BridgeRun_Prototype
├── Directional Light
├── Main Camera (BridgeRunCameraFollow)
├── BridgeRun_Root
│   ├── Session (BridgeRunSession)
│   ├── Hero (Capsule)
│   │   ├── CharacterController
│   │   ├── BridgeRunnerMotor
│   │   └── BridgeRunMotorBinding
│   ├── Bridge (Cube)
│   ├── Gate_Add (Cube trigger)
│   │   └── GateTrigger
│   ├── Gate_Multiply (Cube trigger)
│   │   └── GateTrigger
│   └── Gate_Subtract (Cube trigger)
│       └── GateTrigger
├── Canvas
│   ├── HUD
│   │   ├── SquadCount (TextMeshProUGUI)
│   │   ├── RunStatus (TextMeshProUGUI)
│   │   └── BridgeRunHudPresenter
│   └── TouchSteeringZone (transparent Image + BridgeRunTouchSteering)
└── EventSystem
```

## Build the temporary scene

1. Create a new scene at `Assets/_Project/Scenes/BridgeRun_Prototype.unity`.
2. Add a directional light and a perspective camera. Attach `BridgeRunCameraFollow`, assign the hero as its target, and tune its offset so the hero and upcoming gate remain readable.
3. Create a long, narrow Cube for the bridge. Set its top surface at Y=0 and its length along positive Z.
4. Create an empty `BridgeRun_Root` and add `BridgeRunSession`.
5. Add a Capsule hero at approximately (0, 1, 0). Add a CharacterController, `BridgeRunnerMotor`, and `BridgeRunMotorBinding`. Assign the session to the binding. Leave `moveOnStart` off. Tune forward speed and lane width to the bridge dimensions.
6. Create GateDefinition assets through **Assets → Create → Overworldly → Bridge Run → Gate Definition**:
   - `Add +5`
   - `Subtract −3`
   - `Multiply ×2`
   - `Add +2`
   - `Subtract −1`
   - `Add +10`
7. Build three gate rows at increasing Z positions. Each row has a left and right trigger lane at approximately X = −1.5 and X = +1.5. Assign the row pairs as: Row 1 (+5 / −3), Row 2 (×2 / +2), Row 3 (+10 / −1). Keep each trigger about 1.5–2 units wide so the hero can choose one lane without touching both. Add `GateTrigger`, assign its GateDefinition and the session, and ensure its collider is a trigger. The component configures a kinematic Rigidbody automatically.
8. Add a Screen Space - Overlay Canvas with a CanvasScaler and GraphicRaycaster. Use a landscape reference resolution of 1920 × 1080 for this temporary harness.
9. Add a transparent Image named `TouchSteeringZone` over the lower gameplay area. Keep its Image enabled with alpha 0 and Raycast Target enabled. Add `BridgeRunTouchSteering` and assign the session and hero motor. Keep HUD and pause controls outside or above this raycast surface.
10. Add one EventSystem and exactly one UI input module compatible with the project's Active Input Handling setting. Use InputSystemUIInputModule for the new Input System, or StandaloneInputModule when using the legacy backend/Both.
11. Add `BridgeRunHudPresenter` to the HUD, assign the session, SquadCount, and RunStatus TMP references. It subscribes to the session events and remains read-only.
12. Save the scene and test with mouse drag in Editor, then touch drag on Android.

## Expected first-play behavior

- Scene loads with the hero stationary and the session in Ready.
- First pointer contact on the steering zone starts the run.
- Drag left/right to steer; release to stop lateral input. The hero continues forward automatically.
- Each gate row presents a left/right choice; steering across the bridge selects one effect in each row.
- Crossing the +5, ×2, −3, +2, +10, or −1 gate updates the supporting squad count.
- Gate effects are one-shot per attempt, only apply during Running, and re-arm when the session resets to Ready.
- Pausing or reaching Won/Lost stops the hero through BridgeRunMotorBinding.
- The lead hero remains the movement authority and stays visually distinct from the squad count.

## Current limitations

This harness does not yet include enemy waves, hero attacks, squad visuals, pickups, boss encounters, reward calculation, persistent saves, camera follow, animation, or production pause/results screens. Add those as separate vertical slices after this loop is stable. Do not hide missing gameplay behind placeholder UI.
