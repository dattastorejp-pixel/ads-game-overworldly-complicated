# Bridge Run — first gameplay source slice

This folder is the first small runtime gameplay slice for the advertised bridge loop. It includes run lifecycle, hero auto-movement, left/right gate choices, a basic auto-fire weapon, and simple enemy waves.

## Included

- `RunPhase`: Ready, Running, Paused, Won, Lost.
- `GateDefinition`: ScriptableObject data for additive, multiplicative, and subtractive gates.
- `GateMath`: pure, bounded arithmetic with a squad range of 0–999.
- `BridgeRunSession`: transient run state and UnityEvents for phase/squad changes.
- `BridgeRunnerMotor`: forward auto-run and clamped lateral steering.
- `BridgeRunMotorBinding`: starts/stops the motor from the run lifecycle.
- `BridgeRunTouchSteering`: first touch starts the run; horizontal drag steers the hero.
- `BridgeRunHudPresenter`: read-only phase and squad-count HUD binding.
- `BridgeRunCameraFollow`: lightweight camera follow without a Cinemachine dependency.
- `BridgeRunPauseCommands`: UI-callable pause/resume adapter.
- `BridgeRunOutcomeTrigger`: finish/fail trigger that closes the current attempt.
- `BridgeRunReplayCommands`: UI-callable retry command.
- `Combat/BridgeEnemyHealth`: minimal enemy health and death event.
- `Combat/BridgeProjectile`: kinematic forward projectile with one-target damage.
- `Combat/BridgeAutoWeapon`: automatic forward fire while the run is active.
- `Combat/BridgeEnemyWaveSpawner`: lane-based enemy group spawning and kill tracking.
- `Combat/BridgeEnemyWaveTrigger`: re-armable wave marker trigger.
- `GateTrigger`: applies one gate when the lead hero crosses its trigger; configures a kinematic trigger Rigidbody and re-arms between attempts.
- `Combat/BridgeEnemyHealth`: minimal enemy health and death handling.
- `Combat/BridgeProjectile`: forward projectile trigger and damage application.
- `Combat/BridgeAutoWeapon`: automatic forward fire while the run is active.
- `Combat/BridgeEnemyWaveSpawner`: lane-based enemy group spawning.
- `Combat/BridgeEnemyWaveTrigger`: re-armable wave marker trigger.

## Prototype integration

1. Create a scene root named `BridgeRun` and add `BridgeRunSession`.
2. Add a Capsule (or the temporary hero placeholder) with a CharacterController, `BridgeRunnerMotor`, and `BridgeRunMotorBinding`; assign the session on the binding.
3. Set the hero collider to interact with gate trigger colliders.
4. Create GateDefinition assets from **Assets → Create → Overworldly → Bridge Run → Gate Definition**.
5. Add `GateTrigger` to gate volumes, assign a GateDefinition and the active session. Its Reset/OnValidate methods configure the trigger Collider and kinematic Rigidbody.
6. Add a transparent UI Image as the touch zone, attach `BridgeRunTouchSteering`, and assign the session and motor. The first touch starts the run; horizontal drag steers the hero.
7. Use the session's Pause/Resume methods from the run presenter; `BridgeRunMotorBinding` automatically starts and stops the motor.
8. Add `BridgeRunHudPresenter` to a HUD object, assign the session and TMP labels, and keep presentation read-only. Do not store persistent player progress in this component.

## Locked prototype rules

- The lead hero is the movement/collision authority; squad count represents supporting units and never replaces the hero.
- Gate arithmetic affects supporting squad count only in this first slice. Each row places two effects in separate lanes so steering creates an actual left/right choice.
- Squad count is clamped to 0–999 to protect performance and readability.
- A run begins in Ready and only accepts gates while Running.
- A gate trigger is consumed once per attempt after a successful application and re-arms when the session returns to Ready.
- Wave markers spawn lane-distributed groups only while Running and re-arm on Ready.
- Auto-fire creates projectiles only while Running; each projectile damages at most one enemy.
- Prototype rewards are 10 credits per defeat plus 25 for a clear, or 5 per defeat on failure. These values are tuning placeholders and are not persistent currency.
- Wave markers spawn a lane-distributed group only while Running and re-arm on Ready.
- Auto-fire creates projectiles only while Running; a projectile damages at most one enemy.
- Won/Lost are terminal for the attempt. ResetForNextRun returns to Ready and restores the prototype starting squad count.
- Finish/fail triggers transition only from Running; pause/resume is exposed through void-returning UI command methods.
- The session reports a temporary reward summary but does not write persistent currency or saves. Combat helpers are prototype-only and use Instantiate/Destroy rather than production pooling; boss logic is not implemented. Those belong to the owning gameplay/progression services and later slices.

## Quick rule checks

- Starting squad 3 with Add 5 produces 8.
- Starting squad 3 with Multiply 2 produces 6.
- Starting squad 3 with Subtract 5 produces 0 (never a negative count).
- Any result above 999 clamps to 999; large multiplication must not overflow.
- Gates reject input while Ready, Paused, Won, or Lost.
- A consumed gate remains inactive for that attempt and re-arms after ResetForNextRun.

## Validation still required

This is Unity C# source, not a compiled or playable scene. Compile in the selected Unity 6 Editor, then test gate arithmetic boundaries, trigger filtering, pause/resume, terminal transitions, and steering bounds. Use pooled visuals and a performance budget before scaling squad/enemy counts.
