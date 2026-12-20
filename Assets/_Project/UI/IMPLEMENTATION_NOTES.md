# UI Foundation — Implementation Notes

This folder contains reusable Unity 6.7 runtime UI source components. The code is a presentation foundation, not a complete UI implementation.

## Included source

### Controls and presentation
- `GameButton`: shared button style, state, label, optional loading indicator, and click event.
- `BuyButton` / `UpgradeButton`: cost, affordability, preview, unlock, and processing presentation.
- `BackButton`: consistent back-action presentation.
- `ConfirmationDialog`: reusable consequence dialog with Confirm and Cancel actions.
- `CostDisplay`: formatted resource cost and affordability state.
- `StateBadge`: compact ownership, lock, availability, and warning states.
- `PrimaryActionGroup`: consistent primary/secondary action hierarchy.

### Screen and platform infrastructure
- `ScreenView`: minimal shown/hidden lifecycle for preloaded screen roots.
- `NavigationCoordinator`: stack-based navigation among registered screen roots.
- `ModalCoordinator`: LIFO modal stack and shared dimmer.
- `AndroidBackInput`: closes the top modal before navigating backward; supports the new Input System when enabled and legacy input otherwise.
- `SafeAreaFitter`: maps the device safe area to a root RectTransform and guards against zero-sized display transitions.

## Unity setup

1. Use Unity Editor 6000.7.0f1 with **uGUI** and the Unity 6.7 core **Input System** available. TextMesh Pro is included with uGUI in Unity 6.7; Test Framework is also a core package.
2. Create one persistent UI root with a Screen Space - Overlay Canvas, CanvasScaler, GraphicRaycaster, and one EventSystem.
3. Create a full-stretch safe-area child under the Canvas and attach `SafeAreaFitter`.
4. Create the shared button prefab with a uGUI Button, target Image, TMP label, optional loading indicator, and `GameButton`.
5. Add Buy/Upgrade/Back wrapper components to prefab variants. Keep shared interaction logic in `GameButton`.
6. Build a modal panel with title/message TMP labels and two shared buttons. Put `ConfirmationDialog` on an always-active controller object, not on the panel object it hides.
7. Keep `NavigationCoordinator`, `ModalCoordinator`, and `AndroidBackInput` active while their managed screen/modal roots are hidden.
8. Follow [UI_PLAYGROUND_SETUP.md](UI_PLAYGROUND_SETUP.md) for the validation scene hierarchy, sample layouts, and acceptance checklist.

## Integration contract

These components are presentation only. A screen presenter supplies formatted labels, costs, affordability, unlock state, and processing state. The presenter/use case owns all purchase, upgrade, navigation, and save operations. Never let a button directly change currency, inventory, stats, equipment, or progression.

The confirmation dialog only reports the player's choice through UnityEvents. Assign its ModalCoordinator and modal panel so Confirm/Cancel close the top stack entry before invoking their events; this prevents a hidden panel from remaining as a stale modal entry. The caller binds the confirmed event to a validated use case. For high-impact actions, show the exact cost and loss/consequence before opening the dialog.

The navigator manages preloaded screen roots; it is not an asynchronous scene loader. Modal entries close in last-in, first-out order. The object hosting either coordinator must not be deactivated while it owns active entries.

## Recent hardening

- `GameButton.SetLoading(false)` now restores the state that existed before loading instead of unconditionally enabling a previously disabled button.
- `NavigationCoordinator` rejects blank/unknown routes, reports duplicate IDs, and does not discard valid history before confirming a back target.
- `ModalCoordinator` prunes destroyed or externally deactivated panels so Android Back cannot become trapped by stale entries.

## Known limitations and next validation

- Visual colours are configurable placeholders, not an approved final art direction.
- Text is passed in directly; connect localization keys through the project's localization service when one exists.
- Navigation and modal coordinators are intentionally small and do not implement scene loading, focus restoration, transition animation, or unsaved-change policy.
- The Input System path listens for Escape/Backspace keyboard events. Verify Android device Back mapping on the chosen device; if the platform delivers a different control, adapt this input bridge without changing the coordinators.
- Run the committed UI Playground generator and validator in the Unity Editor; create production prefabs after the visual system is approved.
- Add EditMode/PlayMode tests for disabled/loading states, repeated taps, navigation history, modal order, safe-area updates, and callback invocation.
- Verify compilation in the pinned Unity 6 project and validate touch behavior/performance on a physical Android device.

The UI Playground generator and validator are committed but not executed. No Unity Editor compilation, prefab authoring, automated tests, or Android device validation is claimed.
