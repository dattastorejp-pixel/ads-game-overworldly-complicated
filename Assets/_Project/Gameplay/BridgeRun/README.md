# Bridge Run — first gameplay source slice

This folder is the first small runtime gameplay slice for the advertised bridge loop. It includes run lifecycle, hero auto-movement, left/right gate choices, allocation-free forward-cone auto-targeting and auto-fire, lane-based enemy waves, a temporary result summary, and replay.

## Included

- `RunPhase`: Ready, Running, Paused, Won, Lost.
- `GateDefinition` / `GateMath`: designer-authored + / × / − effects with bounded squad arithmetic.
- `BridgeRunSession`: transient attempt state, enemy defeats, prototype reward summary, and lifecycle events.
- `BridgeRunnerMotor`: CharacterController-based forward auto-run and clamped lateral steering.
- `BridgeRunMotorBinding`: synchronizes hero movement with the run phase.
- `BridgeSquadVisuals`: shows a capped, fixed pool of supporting units following behind the hero.
- `BridgeRunTouchSteering`: first touch starts the run; horizontal drag steers the hero.
- `BridgeRunHudPresenter`: read-only squad, phase, kill, reward, and result presentation.
- `BridgeRunCameraFollow`: lightweight camera follow without a Cinemachine dependency.
- `BridgeRunPauseCommands` / `BridgeRunReplayCommands`: UI-callable pause, resume, and retry adapters.
- `BridgeRunOutcomeTrigger`: finish/fail trigger that closes the current attempt; clear can require boss defeat.
- `BridgeHeroHealth`: transient hero health; zero health fails the attempt.
- `Combat/BridgeBossSpawner` / `BridgeBossSpawnTrigger`: spawn and track the final encounter.
- `Combat/BridgeBossController`: stationary two-phase boss with single-shot and fan attacks.
- `Combat/BridgeBossProjectile`: pause-aware projectile that damages the lead hero.
- `GateTrigger`: applies one gate when the lead hero crosses its trigger; re-arms between attempts.
- `Combat/BridgeEnemyHealth`: minimal enemy health and death event.
- `Combat/BridgeEnemyRangedAttack`: basic aimed projectile attacks while the run is active; uses the shared pause-aware hostile projectile.
- `Combat/BridgeProjectile`: kinematic forward projectile with one-target damage.
- `Combat/BridgeAutoWeapon`: nearest valid enemy/boss targeting inside a forward cone using a fixed non-allocating physics query buffer; automatic fire while the run is active.
- `Combat/BridgeEnemyWaveSpawner`: lane-based enemy group spawning, hostile projectile setup, and kill tracking.
- `Combat/BridgeEnemyWaveTrigger`: re-armable wave marker trigger.

## Scene setup

Follow [SCENE_SETUP.md](SCENE_SETUP.md) or use the Editor builder to create the temporary Unity scene, squad/enemy/boss/projectile prefabs, gate lanes, waves, touch controls, HUD, boss-gated finish, and replay flow.

## Prototype rules

- The lead hero is the movement/collision authority; supporting units follow behind and never replace or obscure the hero.
- The generated bridge uses dark slate geometry, side rails, and cyan edge trim to keep the playable lane readable without adding collision clutter.
- Up to 18 supporting units are rendered from a fixed pool; the HUD continues to show the exact count above that cap.
- Each gate row places two effects in separate lanes so steering creates a left/right choice; trigger depth and steering sensitivity are tuned for forgiving short drags on phone screens.
- Gate arithmetic affects supporting squad count only in this first slice; squad count is clamped to 0–999.
- A run begins in Ready and only accepts gates, wave triggers, and combat while Running.
- Gates and wave markers are consumed once per attempt and re-arm when the session returns to Ready.
- Auto-fire targets the nearest enemy or boss in a forward cone, falling back to straight-ahead fire when no target is found; each projectile damages at most one enemy.
- Replay restores the hero to the authored start transform, not merely the session counters.
- Finish/fail triggers transition only from Running; Won/Lost are terminal until Retry.
- Prototype rewards are 10 credits per defeat plus 25 for a clear, or 5 per defeat on failure. These are tuning placeholders and are not persistent currency.
- Retry restores hero health and starting squad count, clears run statistics/reward preview, removes remaining enemies/boss/projectiles, and re-arms gates/waves/boss/finish triggers.
- Remaining regular enemies and an undefeated boss are despawned when a run ends in either victory or failure.
- Crossing the boss marker starts the encounter and blocks forward progress while preserving lateral steering; defeating the boss releases the runner.
- The finish trigger requires boss defeat. If the dedicated boss marker was missed, the finish trigger spawns the boss ahead and holds the runner there as a recovery path until boss defeat, even if the hero steers outside the finish volume.
- The boss health threshold switches its attack from a single shot to a three-projectile fan.
- Hero health resets on Retry; regular enemy and boss projectiles stop during pause and are cleared on terminal/replay states.
- The session reports temporary results but does not write persistent currency or saves.

## Quick rule checks

- Starting squad 3 with Add 5 produces 8.
- Starting squad 3 with Multiply 2 produces 6.
- Starting squad 3 with Subtract 5 produces 0 (never a negative count).
- Any result above 999 clamps to 999; large multiplication must not overflow.
- Gates reject input while Ready, Paused, Won, or Lost.
- Wave markers reject input outside Running.
- A consumed gate/wave/boss/finish marker re-arms after ResetForNextRun.
- A drag remains active when the pointer leaves the touch zone and releases only on pointer-up or zone disable.
- Each hero projectile damages no more than one enemy.
- Hostile projectiles damage only the lead hero and pause with the run.
- The finish trigger cannot clear a run before the required boss is defeated.
- Hero health reaching zero transitions the run to Lost.
- Rewards are bounded to a non-negative Int32 result.

## Known limitations and validation

This is Unity C# source plus an Editor scene generator, not a compiled or device-validated build. Regular enemies hold their spawn lanes and fire simple aimed projectiles; the boss is stationary and uses a more demanding two-phase projectile pattern. The slice does not include autonomous squad attacks, regular enemy movement/pathfinding, pickups, persistent reward saving, account progression, animation/audio, or production pause/results screens. Combat entities still use Instantiate/Destroy rather than production pooling.

Run the EditMode tests under `Assets/Tests/EditMode` for gate arithmetic, phase transitions, gate application, reward calculations, and replay reset. Compile in the selected Unity 6 Editor, then test gate arithmetic boundaries, trigger filtering, enemy damage/death, wave re-arming, pause/resume, terminal transitions, reward calculations, replay cleanup, and touch steering. Replace temporary spawning with pooling before increasing entity counts.
