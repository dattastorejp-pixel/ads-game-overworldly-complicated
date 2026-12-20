# UI Playground — Unity Editor Setup

This guide describes a small, repeatable validation scene. It is intentionally a presentation test bed, not a production game scene. The generator creates the scene and wires the sample navigation, modal, and buttons; it does not connect authoritative player state and deliberately does not add the scene to player Build Settings.

## Scene and hierarchy

Run **Tools → Overworldly → Build UI Playground** to generate `Assets/_Project/Scenes/UI_Playground.unity`. Then run **Tools → Overworldly → Validate UI Playground**.

```text
UI_Playground
├── EventSystem
├── UI_Root
│   ├── Canvas
│   │   └── SafeArea
│   │       ├── Screen_Hub
│   │       │   ├── Header
│   │       │   ├── ResourceStrip
│   │       │   ├── PreviewPanel
│   │       │   └── PrimaryActions
│   │       ├── Screen_Character
│   │       │   ├── Header
│   │       │   ├── CharacterSummary
│   │       │   └── UpgradePanel
│   │       ├── Screen_Settings
│   │       │   ├── Header
│   │       │   └── SettingsContent
│   │       ├── ModalDimmer
│   │       └── ModalLayer
│   │           └── ConfirmationModal
│   │               ├── Panel
│   │               │   ├── Title
│   │               │   ├── Consequence
│   │               │   └── Actions
│   └── UI_Services
│       ├── NavigationCoordinator
│       ├── ModalCoordinator
│       ├── ConfirmationDialog
│       └── AndroidBackInput
└── UI_PlaygroundActions
```

## Canvas configuration

- Render Mode: Screen Space - Overlay.
- Canvas Scaler: Scale With Screen Size.
- Reference Resolution: 1920 × 1080 for landscape.
- Screen Match Mode: Match Width Or Height; start with Match = 0.5.
- Graphic Raycaster enabled.
- Add one EventSystem with the Input System UI Input Module. In Unity 6.7 the Input System is a core package; do not leave a second Standalone Input Module active.
- Keep the Canvas under a persistent UI root. Place `SafeAreaFitter` on the full-stretch `SafeArea` RectTransform.
- Set all four offsets on the SafeArea RectTransform to zero before testing.

Landscape is the current UI layout assumption, not a final product lock. Re-test all layouts if portrait support is later approved.

## Screen roots and navigation

1. Add the concrete `ScreenView` component directly to `Screen_Hub`, `Screen_Character`, and `Screen_Settings`. Its optional shown/hidden UnityEvents can drive lightweight presentation-only test feedback.
2. Register stable IDs `hub`, `character`, and `settings` in `NavigationCoordinator`.
3. Set `initialScreenId` to `hub`.
4. Assign each screen's root GameObject to its matching entry.
5. Add navigation test buttons that call `NavigateTo("character")` and `NavigateTo("settings")`. Back buttons call `GoBack()`.
6. Ensure the coordinator remains active while screen roots are hidden. The navigator only manages preloaded roots; it does not load scenes.

## Modal setup

1. Keep `ModalCoordinator` on the always-active `UI_Services` object.
2. Assign `ModalDimmer`; make it stretch across the Canvas and initially inactive.
3. Place the confirmation modal under `ModalLayer`, initially inactive.
4. Keep the `ConfirmationDialog` controller on an active object. Its serialized `panel` reference should point to the child panel that is shown/hidden.
5. Wire the test action to open the dialog, then call `ModalCoordinator.Open(ConfirmationModal)`. The confirm/cancel UnityEvents should update only visible test text or counters.
6. Verify Back closes the top modal before navigating to the previous screen.

Do not deactivate the objects hosting either coordinator or the confirmation controller. Modal entries close in last-in, first-out order. The coordinator tracks the panel GameObject, not the always-active controller.

## Shared control prefab checks

The generator creates these assets under `Assets/_Project/UI/Prefabs/`:

- `GameButton_Base.prefab`
- `BuyButton.prefab`
- `UpgradeButton.prefab`
- `BackButton.prefab`

The three action prefabs are variants of the shared base and compose the existing wrapper components around the same `GameButton` interaction logic. Inspect their serialized references after generation. Keep purchases, upgrades, and navigation commands in presenters/use cases rather than the prefabs.

Use a minimum interactive target of 48 × 48 dp where practical. Give destructive actions a distinct style and require a consequence dialog for irreversible or high-impact operations.

## Layout samples to build

### Hub screen
- Top resource strip: three to four compact resource values, each with icon, value, and optional change indicator.
- Main centre: large current progression/sector panel with a clear next action.
- Bottom action group: primary Continue/Run action, secondary Character and Build actions.
- Keep the main progression action visually dominant; avoid turning the hub into a grid of equally weighted buttons.

### Character screen
- Header with Back, character name, level, and job.
- Main summary with hero portrait placeholder and core derived combat values.
- Attribute allocation area with current value and a clearly labelled increment action.
- Upgrade preview showing before/after values and exact cost before confirmation.
- Do not encode authoritative stats in the view; bind values from a presenter.

### Run HUD preview
- Compact top row: stage/sector progress and current reward.
- Hero and squad remain visible in the gameplay camera; HUD must not obscure the lead hero.
- Pause control stays in a predictable corner with a 48 dp target.
- Avoid dense persistent panels during active combat.

## Validation checklist

- [ ] Safe area is correct on a notched Android device in both supported orientations.
- [ ] Safe area refreshes after orientation and resolution changes.
- [ ] No divide-by-zero or invalid anchors during startup/resolution transitions.
- [ ] Exactly one screen root is active after initial navigation.
- [ ] Navigate Hub → Character → Settings, then Back twice; expected order is Character, then Hub.
- [ ] Navigating to the current screen does not add a duplicate history entry.
- [ ] Open two test modals; Back closes only the top one.
- [ ] Close All hides every modal and the dimmer.
- [ ] Disabled and loading buttons cannot invoke click callbacks.
- [ ] Repeated taps during a simulated purchase/upgrade processing state do not invoke multiple commands.
- [ ] Buy and Upgrade controls display exact costs and unaffordable state.
- [ ] Confirm and Cancel each invoke only their own callback.
- [ ] Text remains legible at the smallest supported resolution and Android display scaling.
- [ ] Touch targets remain usable without relying on precise taps.
- [ ] Profile the scene on a physical Android device; do not use Editor-only performance as acceptance.

## Exit criteria

The Playground is ready to become the production UI foundation only after:
1. The project compiles in the selected Unity 6 editor version.
2. All checklist items pass on at least one physical Android reference device.
3. Safe-area, touch, and text scaling issues are resolved.
4. The team records the tested device model, OS version, resolution, and frame-time observations.

The generator and validator are committed source code only until they are executed in Unity. No generated scene, prefab, compilation, or runtime test result is claimed yet.
