# Runtime UI source foundation

This is the first code foundation for the Unity 6 runtime UI. It is presentation-only. The scripts are grouped by the Overworldly.UI assembly definition, which references uGUI (which includes TextMesh Pro in Unity 6.7) and the Unity Input System.

## Components

- GameButton — common button styling and visual state.
- BuyButton / UpgradeButton — cost, availability, and progression presentation.
- BackButton — shared back-button styling.
- ConfirmationDialog — shared confirm/cancel consequence dialog.
- CostDisplay / StateBadge — reusable economy and status presentation.
- PrimaryActionGroup — consistent primary/secondary hierarchy.
- ScreenView / NavigationCoordinator — preloaded-screen lifecycle and navigation stack.
- ModalCoordinator — prevents modal overlap, manages a dimmer, and prunes stale modal entries.
- AndroidBackInput — routes device Back to modal dismissal before screen history; supports the new Input System and legacy input backend.
- SafeAreaFitter — fits full-screen UI inside the device safe area.

## UI Playground

Run **Tools → Overworldly → Build UI Playground**, then **Tools → Overworldly → Validate UI Playground**. The generated scene demonstrates Hub, Character, Settings, navigation, modal confirmation, Buy/Upgrade wrappers, and status badges. All values and actions are preview-only; no player state is modified. See [UI_PLAYGROUND_SETUP.md](UI_PLAYGROUND_SETUP.md).

## Scene setup order

Run the UI Playground generator and follow [UI_PLAYGROUND_SETUP.md](UI_PLAYGROUND_SETUP.md) to validate the sample scene and acceptance checklist.

1. Create a persistent UI root with Canvas, CanvasScaler, GraphicRaycaster, and EventSystem.
2. Add a safe-area container under the Canvas and attach SafeAreaFitter.
3. Register preloaded screen roots in NavigationCoordinator, assign stable IDs, and set an initial screen.
4. Put ModalCoordinator and AndroidBackInput on a persistent active object.
5. Run the UI Playground generator to create the shared base button prefab and Buy/Upgrade/Back variants under `Assets/_Project/UI/Prefabs/`.
6. Inspect the generated prefab references; keep interaction logic in `GameButton` and domain actions in presenters.
7. Add the shared confirmation modal. Keep its controller active while it hides/shows the panel child.
8. Wire button click events to screen presenters/use cases. Wire confirmation events to validated commands.
9. Run the generated UI Playground and verify safe areas, back handling, modal stacking, and touch targets.

## Integration notes

- The navigator operates on preloaded screen roots; it is not an asynchronous scene loader.
- Modal stack entries close in LIFO order. Do not deactivate the object hosting ModalCoordinator.
- SafeAreaFitter belongs on the root RectTransform intended to fill the safe area.
- AndroidBackInput uses the new Input System when `ENABLE_INPUT_SYSTEM` is defined; otherwise it falls back to the legacy Input Manager. Verify Android device Back mapping on the chosen device.
- Purchases, upgrades, inventory changes, and saves belong to application/domain use cases, never UI components.
- `GameButton` restores its pre-loading state when loading ends; presenters should still provide the authoritative state after an action completes.
- The UI Playground generator and validator are committed source code but have not yet been executed in Unity. No Editor compilation, generated scene validation, automated test, or Android device result is claimed.
