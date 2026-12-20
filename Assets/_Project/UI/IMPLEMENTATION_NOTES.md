# UI Foundation — First Implementation Slice

This folder contains the first reusable runtime UI source components for the Unity 6 / URP project.

## Included

- `GameButton`: shared button visual state, style, label, and click event.
- `BuyButton`: cost/affordability presentation wrapper.
- `UpgradeButton`: cost and before/after presentation wrapper.
- `BackButton`: consistent back-action presentation.
- `ConfirmationDialog`: reusable consequence dialog with Confirm and Cancel actions.

## Unity setup

1. Ensure the project has **Unity UI (uGUI)** and **TextMeshPro** installed.
2. Create a Canvas and EventSystem in a test scene.
3. Create a button prefab with a Unity UI Button, background Image, TMP label, and optional loading indicator.
4. Add `GameButton`, assign its references, and configure its style colours.
5. Add `BuyButton` or `UpgradeButton` to wrapper objects and assign the shared `GameButton` plus cost/preview TMP labels.
6. Build a modal panel with title/message TMP labels and two shared buttons; place `ConfirmationDialog` on an always-active controller object (not on the panel object it disables), then wire its serialized UnityEvents to the owning screen/presenter.
7. Add `BackButton` to a wrapper and bind its shared button click event to the navigation presenter. Back navigation must not silently discard unsaved changes.
8. Create prefab variants for the common roles; do not fork the underlying button implementation.

## Integration contract

These components are presentation only. A screen presenter supplies formatted labels, costs, affordability, unlock state, and processing state. The presenter/use case owns all purchase, upgrade, navigation, and save operations. Never let a button directly change currency, inventory, stats, equipment, or progression.

The confirmation dialog only reports the player's choice through UnityEvents. The caller must bind the confirmed event to a validated use case. For high-impact actions, show the exact cost and loss/consequence before opening the dialog.

## Current limitations / next work

- Visual colours are configurable placeholders, not an approved final art direction.
- Text is passed in directly; connect localization keys through the project's localization service when one exists.
- Create actual prefabs and a UI Playground scene in the Unity Editor.
- Add EditMode/PlayMode tests for disabled/loading states, repeated taps, dialog dismissal, and callback invocation.
- Verify compilation in the target Unity 6 project; no Unity Editor or Android device validation has been performed by this commit.
