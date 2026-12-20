# Bridge Run prototype — playtest checklist

Use this after the Unity project compiles and the Editor scene generator has completed. This checklist distinguishes source-level expectations from results that still require Unity Editor and physical-device execution.

## 1. Generate and validate

- [ ] Open the project in the pinned Unity Editor and wait for imports to finish.
- [ ] Verify uGUI's bundled TMP resources if the Console reports a missing default font. Unity 6.7 uGUI ships the default font and settings; do not install the retired standalone TMP package.
- [ ] Run **Tools → Overworldly → Build Bridge Run Prototype**.
- [ ] Confirm the builder creates `Assets/_Project/Scenes/BridgeRun_Prototype.unity`.
- [ ] Confirm gate data, materials, and all five prototype prefabs exist.
- [ ] Confirm the scene is enabled in Build Settings.
- [ ] Run **Tools → Overworldly → Validate Bridge Run Prototype**.
- [ ] Resolve every validation error before entering Play Mode.
- [ ] Confirm the Console has no compile errors, missing scripts, or missing serialized references.
- [ ] Run all `Overworldly.Tests.EditMode` tests from **Window → General → Test Runner**; record the test result and resolve failures.

## 2. First run and controls

- [ ] Enter Play Mode. The hero starts at the bridge entrance and remains stationary in Ready.
- [ ] The HUD shows squad 003, hero health 100, and Ready.
- [ ] Supporting units are visible behind the hero; the hero remains clearly identifiable in front.
- [ ] Touch/click in the lower gameplay area starts the run immediately.
- [ ] The hero auto-runs forward; the camera follows smoothly.
- [ ] Dragging left/right steers the hero without requiring the pointer to remain inside the steering zone.
- [ ] Releasing the pointer stops lateral steering without stopping forward movement.
- [ ] Pause stops the hero, player fire, and boss projectiles. Resume continues the run.
- [ ] Pausing while a pointer is held releases the steering capture; a fresh drag works after resume.

## 3. Gate choices

- [ ] Gate row 1 is reached and the two gates are visually distinct and readable.
- [ ] Choosing Add +5 changes squad count from 3 to 8.
- [ ] Choosing Subtract −3 changes squad count from 3 to 0.
- [ ] Gate row 2 applies ×2 or +2 correctly.
- [ ] Gate row 3 applies +10 or −1 correctly.
- [ ] The hero can choose either lane using a short drag on a phone-sized display.
- [ ] Crossing a gate does not block or bounce the CharacterController.
- [ ] Each gate applies once per attempt, even if the hero remains inside its trigger volume.

## 4. Waves and combat

- [ ] Each wave marker spawns exactly three enemies once.
- [ ] The auto weapon selects the nearest valid target in front of the hero.
- [ ] Side-lane enemies can be targeted; fire does not remain locked to the center lane.
- [ ] A projectile damages only one target.
- [ ] Defeated enemies increment the kill count and temporary reward preview.
- [ ] Pause stops projectile movement and fire cadence.
- [ ] Replay clears all enemies and removes remaining player/boss projectiles.

## 5. Boss and outcomes

- [ ] Crossing the boss marker spawns one boss ahead of the hero and holds forward movement while preserving lateral steering.
- [ ] The boss HUD shows its current and starting health.
- [ ] The boss fires a single shot in its first phase.
- [ ] At half health, the boss switches to a three-shot fan.
- [ ] Boss projectiles damage only the lead hero and stop during pause.
- [ ] Hero health reaching zero ends the run as Failed.
- [ ] The finish marker does not clear the run while the boss remains alive.
- [ ] If the dedicated boss marker was missed, reaching the finish spawns the boss ahead and holds forward movement until it is defeated, even if the hero steers outside the finish volume.
- [ ] Defeating the boss updates the HUD to BOSS DEFEATED.
- [ ] Crossing the finish after boss defeat ends the run as Cleared.

## 6. Replay regression

- [ ] Retry from a clear restores the hero's authored start position and rotation.
- [ ] Retry from a failure restores the same start position and rotation.
- [ ] Hero health returns to maximum.
- [ ] Squad count returns to the prototype starting value.
- [ ] Kill count and reward preview reset to zero.
- [ ] All gates, wave markers, boss marker, and finish marker re-arm.
- [ ] A new run can be completed without reloading the scene.
- [ ] Repeated retry cycles do not duplicate event listeners, follower units, enemies, or bosses.

## 7. Android device checks

- [ ] Test on the selected reference device class and minimum performance class.
- [ ] Verify safe-area layout with a display cutout and gesture navigation.
- [ ] Verify touch steering and gate choice in landscape on both device classes.
- [ ] Verify Android Back behavior; confirm the platform mapping and ensure the custom handler produces exactly one modal-close or navigation action.
- [ ] Run a sustained 10-minute loop and record average/1% low frame rate, frame time, temperature, and throttling.
- [ ] Check that the 60 FPS target is stable on the reference device and 30 FPS fallback is stable on the minimum device.
- [ ] Check for garbage-collection spikes and profile projectile/enemy Instantiate/Destroy costs before increasing wave sizes.

## Known prototype limitations

- The scene uses primitive placeholder geometry and simple materials.
- Regular enemies hold their spawn lanes and fire simple aimed shots.
- The boss is stationary and uses a simple two-phase projectile pattern.
- Squad followers are presentation-only; they do not yet attack independently.
- Rewards are temporary run summaries and are not saved to persistent progression.
- Combat objects use Instantiate/Destroy; production pooling is required before scaling.
- No final animation, audio, VFX, onboarding, hub, or upgrade economy is included in this vertical slice.

Do not mark the prototype as playable or Android-ready until the Editor checks and physical-device checks above have actually passed.
