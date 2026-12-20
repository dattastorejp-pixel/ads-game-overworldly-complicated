# Unity EditMode tests

The EditMode test assemblies are intentionally small and test deterministic rules without requiring a generated scene or device.

## Run

1. Open the project in the pinned Unity Editor.
2. Verify the Unity 6.7 Test Framework core package and Test Runner are available.
3. Open **Window → General → Test Runner**.
4. Select **EditMode** and run all tests in both `Overworldly.Tests.EditMode` and `Overworldly.Tests.UI`.

## Coverage

- `GateMathTests`: additive, multiplicative, subtractive, clamping, negative inputs, non-positive operands, overflow-safe intermediates, and invalid operations.
- `BridgeRunSessionTests`: initial state, valid/invalid phase transitions, gate application, clear/failure reward calculations, and replay reset.
- `BridgeHeroHealthTests`: damage gating, zero-health failure, and health restoration on Retry.
- `BridgeRunMotorTests`: boss-gated forward blocking preserves lateral steering and clears on replay reset.
- `BridgeBossSpawnerTests`: boss spawning is phase-gated and single-instance; pause preserves the encounter, terminal failure despawns it, defeat registers once even if its event is raised twice, same-attempt respawn is rejected, and replay resets encounter state.
- `BridgeRunTouchSteeringTests`: first pointer contact starts the run, drag steers within bounds, and pointer release or pause clears steering.

These tests have been committed as source but have not been executed in Unity in this environment. Passing them is necessary but not sufficient for the full Bridge Run Playtest checklist.


## UI foundation EditMode tests

The separate `Overworldly.Tests.UI` assembly covers reusable UI behavior:

- `GameButton_LoadingRestoresDisabledState`: loading restores the exact pre-loading disabled state.
- `GameButton_DisabledAndLoadingStatesRejectClicks`: disabled and loading states reject interaction while normal state invokes the click event.
- `NavigationCoordinator_NavigatesAndReturnsWithoutDuplicatingCurrentScreen`: initial route, current-screen no-op, history push, and Back restoration.
- `ModalCoordinator_ClosesInLastInFirstOutOrder`: top modal closes first and the shared dimmer remains active until the stack is empty.

These tests are committed but have not been executed in Unity.
