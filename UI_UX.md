# UI/UX Design and AI Implementation Handoff

> Dedicated source of truth for the game's user interface and user experience. An AI coding/design agent should read this file before implementing UI. Requirements below are design direction, not claims of existing implementation.

**Project:** Ads Game: Overworldly Complicated  
**Engine:** Unity 6.7 LTS (6000.7.0f1) + URP  
**Platform:** Android first  
**Graphics:** Balanced  
**Runtime UI recommendation:** Unity uGUI (Canvas) with TextMeshPro and the Input System. UI Toolkit may be used for editor-only tools. Keep runtime UI presentation separate from gameplay/domain logic.

---

## 1. Product and UX promise

The real game is a persistent hero leading a squad across a futuristic bridge. The player chooses +, ×, and − gates, fights enemy waves, grows the squad, collects rewards, and fights bosses. The UI must support this real loop rather than disguise a menu-driven game as action gameplay.

### UX principles
- Gameplay first: get players into the real run quickly; no long setup wizard or mandatory tutorial wall.
- Hero first: keep the hero visually and informationally central. Companions support the hero rather than obscuring them.
- One obvious primary action per screen.
- Readable at phone distance, with large numbers and clear touch targets.
- Progressive disclosure: advanced RPG systems appear when unlocked or contextually relevant.
- Explain consequences before gate choices, upgrades, spending, resets, or irreversible actions.
- Give immediate feedback for taps, gate choices, hits, rewards, upgrades, and errors.
- No forced ads during a run, boss fight, or critical interaction.
- Consistent navigation and predictable Android Back behavior.
- Avoid expensive blur, excessive transparency, constant animation, and wasteful UI rebuilds.

## 2. Device and layout assumptions

- Android phones first; landscape-only for the first playable prototype because the bridge lane and left/right gate choices need horizontal space. Reassess final product orientation only after physical-device testing.
- Support varied aspect ratios, punch-hole cameras, rounded corners, and gesture navigation.
- Use Screen.safeArea, scalable anchors, and Canvas Scaler. Never assume one fixed pixel resolution.
- Keep hero, enemies, gate choices, hazards, and boss telegraphs visible on narrow and wide screens.
- On narrow screens, remove decorative and secondary information before shrinking primary text or touch targets.
- Test multiple aspect ratios in Unity Device Simulator and on physical Android devices.

## 3. Information architecture

### Top-level experience
1. Boot / Loading
2. Run (primary experience)
3. Run Result
4. Home / Hub
5. Character
6. Build
7. Companions
8. Equipment / Inventory (when implemented)
9. Research / Progression
10. World / Sectors
11. Habitat / Idle (when implemented)
12. Codex / Collection (when implemented)
13. Settings
14. Optional rewarded-ad offer at appropriate non-critical moments

Do not show placeholder destinations as working features. Keep hub navigation small and stable. Deeper systems belong in contextual pages or sub-pages; do not turn every future system into a permanent tab. Android Back closes the topmost modal or returns to the previous page; it must never silently abandon a run or confirm a destructive action.

## 4. Screen specifications

### 4.1 Boot and loading
- Show project identity and loading feedback only when loading is actually happening.
- Provide a recoverable error state if required data cannot load.
- Do not use fake progress bars or an unnecessarily long splash screen.

### 4.2 First launch
- Start the first run with minimal setup; avoid mandatory account creation before the first playable experience unless technically/platform-required.
- Teach through short contextual prompts over actual gameplay, not a large tutorial carousel.
- The first gate prompt explains the choice and expected consequence.
- Dismiss tips after the player demonstrates understanding; allow non-critical tips to be dismissed and reviewed later.

### 4.3 Run HUD — highest priority

Suggested layout regions:
- Top-left: pause/settings and compact run objective or sector label.
- Top-center: run progress, wave, or boss phase only when useful.
- Top-right: one or two high-priority run resources; move the rest to contextual details.
- Lower safe region: health/defense and a small set of active abilities if manual abilities exist.
- Center: hero, squad, enemies, bridge hazards, projectiles, and gate choices remain unobstructed.
- Gate-choice region: large readable values and effects visible before the decision point.
- Boss state: boss health and phase indicator appear during boss encounters; remove unrelated clutter.

HUD rules:
- Never hide the hero behind panels.
- Gate values must be readable and must not overlap important combat action.
- Do not show all six RPG attributes during combat.
- Show temporary run effects as compact icons with tap/hold detail.
- Distinguish health, barrier, ward, and temporary shields with labels/icons as well as color.
- Do not rely on color alone for polarity, damage type, rarity, or warnings.
- Cap damage numbers and notifications; never flood the screen.
- Priority order: critical combat information, gate choice, run progress, optional detail.

### 4.4 Pause panel
- Resume is the primary action.
- Settings and help are secondary.
- Exit run is clearly separated and requires confirmation if progress is lost.
- Default recommendation: pause the local run simulation while the pause panel is open; if not, clearly communicate that behavior.

### 4.5 Gate choice

Every gate communicates its operation (+, ×, −), exact or clearly estimated effect, affected target (squad, damage, resource, defense, modifier), cost/risk/condition, and whether the effect is temporary or permanent.

- The first prototype uses auto-run with horizontal touch-drag lane steering; first contact in the lower gameplay zone starts the run.
- Use large forgiving gate lanes and forgiving drag response; do not require precise swipes between narrow gates.
- Preview the consequence where feasible and give immediate selection feedback.
- The actual effect must match the displayed label.
- Keep left/right meaning consistent when layouts adapt to aspect ratio.
- Explain locked or conditional gates before the player reaches them.

### 4.6 Run result
- Show clear success/failure, rewards, experience, notable events, and a concise run summary.
- Continue/replay is the primary action; return to hub is secondary.
- Base rewards are never held hostage behind an ad.
- An optional rewarded ad may offer a clearly described bonus, shown separately from the base reward.
- No fake scarcity, misleading countdown, or repeated pressure after declining.

### 4.7 Home / Hub
- Prominent Start Run action.
- Hero preview/status and compact account progression summary.
- Show only currently unlocked and implemented destinations.
- Notification markers are reserved for meaningful changes, not constant red-dot pressure.

### 4.8 Character
- Show character identity, job/class, Base Level/EXP, six attributes (STR, AGI, VIT, INT, DEX, LUK), and available stat points.
- Put derived-stat detail in a secondary inspector.
- Preview before/after values before allocation.
- Clearly show respec cost and require confirmation where applicable.
- Never silently spend stat points or premium resources.

### 4.9 Build
- Potential sections: Skills, Passive Tree, Skill/Support Gems, Neural Socket Grid, Equipment/Implants, Loadouts.
- Use a dedicated full-screen workspace for large trees/grids.
- Provide zoom, pan, selected-node focus, and reset-to-focus controls.
- Keep selected-node details readable without obscuring the node.
- Show prerequisites, costs, and effects before allocation.
- Make unsaved changes explicit and provide before/after stat comparison.
- Use progressive reveal and focused clusters; do not render a huge future tree as tiny unreadable content.

### 4.10 Companions
- Show identity, role, level, status, active roster slots, and reserve roster.
- Show formation choice and a clear effect summary.
- Show equipment, skills, and synergies when implemented.
- Distinguish owned, active, unavailable, and locked companions.
- The hero remains the central character, not an anonymous crowd.

### 4.11 Settings
Initial options: music volume, sound effects volume, haptics toggle, graphics quality (Balanced default, Compatibility, optional High), frame-rate preference (Auto, 60 FPS target, 30 FPS saver where supported), and legal/support entries when available.
- Explain that higher quality or frame rate may increase battery use and heat.

### 4.12 Optional rewarded-ad offer
- Never interrupt combat or a boss encounter.
- Never make an ad mandatory to continue progression.
- State the exact optional reward before the player chooses.
- Accept and decline actions are equally clear.
- Declining causes no penalty, shame message, or repeated immediate prompt.
- If an ad fails or is unavailable, preserve the base reward and do not block play.

## 5. Visual direction and design tokens

### Proposed visual direction
- Clean futuristic action interface.
- Restrained dark base surfaces that preserve contrast with the bright bridge environment.
- High-contrast accents for interactive elements.
- Crisp geometric panels, restrained outlines, and subtle depth.
- Strong typography hierarchy and clear iconography.
- Motion communicates state changes rather than decorating every element.

### Semantic color tokens (proposed, validate for accessibility)
- Primary action: one consistent accent token.
- Positive/gain: green semantic token plus a plus/gain icon or label.
- Negative/loss/danger: red/orange token plus explicit text/icon.
- Neutral/information: cool neutral token.
- Locked/unavailable: muted neutral plus lock indicator.
- Rare/exceptional: rarity accent plus text/icon; never color alone.
- Gate polarity colors remain consistent throughout the game. Final palette values and elemental mapping are not locked yet.

### Typography and icons
- Use a legible sans-serif family and TextMeshPro for dynamic runtime text.
- Use tabular numerals for currencies, health, timers, and stats where possible.
- Avoid thin weights over animated/high-detail backgrounds and avoid long all-caps labels.
- Define display, screen title, section title, body, caption, and numeric emphasis styles.
- Store text in localization tables, not images or hard-coded scripts.
- Pair unfamiliar icons with labels/tooltips; define default, selected, disabled, locked, and alert states.

## 6. Touch, input, and accessibility

- Aim for touch targets around 48 dp or larger; critical gate choices and primary buttons should be larger.
- Keep destructive actions separated from ordinary actions.
- Do not rely on hover states; show pressed/selected feedback immediately.
- Avoid flashing effects and high-frequency full-screen shake.
- Do not encode essential information by color alone.
- Keep contrast strong and icon buttons labeled for assistive technologies where supported.
- Support reduced motion, haptics toggle, and scalable text where practical.
- Keep keyboard/controller navigation usable during development and testing.
- For the first prototype, place the transparent steering zone behind HUD controls and respect the Android safe area.
- Respect Android safe areas and gesture-navigation edges.

## 7. Interaction and motion language

Every interactive control defines default, pressed, selected, disabled, locked, loading, and error/confirmation states as relevant.

- Gate selection: quick, directional, unmistakable feedback.
- Reward reveal: short and skippable.
- Panel transition: consistent, restrained slide/fade.
- Upgrade confirmation: immediate before/after response.
- Boss warning: prominent without obscuring the boss or attack telegraph.
- Damage feedback: brief; avoid excessive stacked screen shake.
- Respect reduced-motion settings if available.
- Avoid continuously animating idle UI elements.

## 8. Unity implementation guidance

### Runtime UI stack
- Unity uGUI Canvas for runtime HUD, menus, modals, and touch controls.
- TextMeshPro for dynamic text.
- Unity Input System for touch.
- ScriptableObjects or validated data assets for UI configuration, icons, labels, and unlock metadata.
- UI components call application/use-case interfaces; they do not own combat, economy, progression, or save rules.
- UI Toolkit may be used for editor-only developer tools. Avoid casually mixing runtime UI frameworks within a screen.

### Suggested folder structure

    Assets/_Project/UI/
      Art/Icons/
      Art/Fonts/
      Art/Sprites/
      Themes/Colors/
      Themes/Typography/
      Prefabs/Common/
      Prefabs/HUD/
      Prefabs/Menus/
      Prefabs/Modals/
      Prefabs/Screens/
      Scenes/UIPlayground.unity
      Scripts/Core/
      Scripts/Navigation/
      Scripts/Components/
      Scripts/Screens/Boot/
      Scripts/Screens/Run/
      Scripts/Screens/Results/
      Scripts/Screens/Hub/
      Scripts/Screens/Character/
      Scripts/Screens/Build/
      Scripts/Screens/Companions/
      Scripts/Screens/Settings/
      Scripts/ViewModels/
      Scripts/Accessibility/
      Scripts/SafeArea/
      Data/ScreenDefinitions/
      Data/Localization/
      Tests/EditMode/
      Tests/PlayMode/
      Tests/Performance/

### Architecture rules
- Keep UI presentation separate from domain state and gameplay simulation.
- Use screen presenters/view models to map application state into UI.
- Buttons invoke explicit commands/use cases; they do not directly mutate arbitrary game data.
- Subscribe to state/events and unsubscribe on disable/destroy.
- Avoid per-frame polling for values that change only on events.
- Use recycled/virtualized lists for large inventories or codex collections.
- Avoid nested layout groups and ContentSizeFitters in high-frequency HUD elements.
- Pool repeated damage numbers and transient notifications.
- Avoid per-frame string concatenation; update text only when values change or at a controlled cadence.
- Use one modal/navigation coordinator to prevent conflicting overlays.
- Consider loading, empty, error, disabled, and locked states for each applicable screen.
- Add automated UI tests for critical navigation and destructive confirmation flows.

### Suggested interface responsibilities (names are illustrative)
- IScreenController: screen lifecycle and presentation.
- INavigationService: push, pop, replace, and modal navigation.
- IHUDPresenter: maps run state to HUD view state.
- IPlayerProgressPresenter: maps progression state to character/build UI.
- IConfirmationService: standardized confirmation for spending, respec, reset, and exit.
- ILocalizationService: localized strings.
- IAccessibilitySettings: reduced motion, haptics, text scale, and contrast options.

## 9. UI performance budget

- Avoid more than one full-screen Canvas rebuild per frame.
- Split canvases by update frequency: static background, dynamic HUD, transient effects.
- Avoid layout rebuilds on every combat tick.
- Avoid expensive blur/backdrop effects and stacked transparencies.
- Use sprite atlases and shared materials to reduce draw calls.
- Pool floating text and transient indicators.
- Limit simultaneous damage numbers, hit markers, and toasts.
- Profile overdraw and Canvas rebuilds on a physical reference Android device.
- Large lists must not instantiate every row at once.

Acceptance targets:
- No recurring managed allocations from ordinary HUD refresh.
- No noticeable input delay opening/closing major screens.
- No large frame-time spike when gate choice, reward, or boss warning appears.
- UI remains responsive during maximum planned combat load.

## 10. Localization and content rules

- Store player-facing text in localization tables with stable keys.
- Allow text expansion and use locale-aware number/currency/date formatting.
- Avoid concatenating sentence fragments in code.
- Provide short contextual tutorial prompts and descriptions for complex modifiers/stats.
- Define fallback behavior when a translation is missing.

## 11. Screen acceptance checklist

A screen is ready for review only when:
- Purpose and primary action are clear.
- It respects safe areas and supported aspect ratios.
- Text and controls are readable on a physical phone.
- Touch targets are sufficiently large and separated.
- Back/close behavior is correct.
- Loading, empty, error, disabled, and locked states are considered.
- It does not obscure critical gameplay.
- It has no unbounded animation or unnecessary per-frame work.
- It has been tested in a device build, not only in the Editor.
- It does not introduce forced ads or deceptive prompts.

### First UI/UX vertical slice
Build these first:
1. Run HUD.
2. Gate choice presentation and feedback.
3. Pause panel.
4. Run result screen.
5. Minimal hub with Start Run.
6. Basic settings panel.
7. First-run contextual hints.

Do not build the entire passive tree, inventory, codex, habitat, or every future system UI before the core loop is playable.

## 12. AI Studio / AI implementation handoff

When an AI agent implements UI/UX from this repository, it must:
1. Read this entire UI_UX.md before creating UI.
2. Read README.md for the product promise, six-engine architecture, Android target, and performance requirements.
3. Inspect the actual Unity project and existing code before creating or replacing files.
4. Preserve existing architecture and naming where practical; do not create duplicate gameplay systems inside UI scripts.
5. Implement only screens and systems that exist or are explicitly in the current milestone.
6. Use mock/sample view models only when isolated from production game state.
7. Keep UI presentation separate from combat, progression, economy, and save logic.
8. Build reusable components and consistent design tokens rather than one-off styling.
9. Use safe-area-aware responsive layouts and test multiple Android aspect ratios.
10. Keep UI performant under the stated combat load.
11. Add tests for navigation, gate-choice feedback, and confirmation flows.
12. Report created/modified files, assumptions, unfinished screens, and device tests performed.
13. Never claim Android testing unless an Android build was actually run on a device or emulator.
14. Document assumptions and ask before high-impact irreversible architectural choices.

### Definition of done for an AI-generated UI pass
- Screens compile and open in the actual Unity project.
- Navigation and Android Back behavior work.
- HUD does not obscure hero, enemies, gates, or boss telegraphs.
- Gate effects are legible and accurately represented.
- Safe areas and aspect ratios are handled.
- No placeholder destination is presented as a working feature.
- Critical actions have clear feedback and confirmation.
- UI updates are event-driven or throttled, not wastefully polled.
- Tests and validation notes are included.
- Unresolved assumptions are listed honestly.

## 13. Open UI/UX decisions

- Final product orientation beyond the landscape-only first prototype.
- Final color palette and typography family.
- Exact HUD placement after the first combat prototype.
- Final control tuning after touch tests (the first prototype uses auto-run with horizontal drag steering, generous gate trigger depth, and forgiving lateral response).
- Which combat abilities require on-screen buttons.
- Hub navigation destinations.
- First-release accessibility and localization scope.
- Minimum Android resolution/aspect-ratio support.

**North star:** make a very complicated game feel immediately understandable, while giving advanced players deep information when they ask for it.

## 14. Reusable UI component library

Build a shared component library before creating lots of individual screens. Common actions must look, feel, and behave consistently everywhere. Do not create a separate one-off Buy button, Upgrade button, Back button, Confirm button, or Cancel button for every screen.

### 14.1 Button foundations

Create a reusable button prefab/component (working name: `GameButton`) with configurable:
- **Action style:** Primary, Secondary, Tertiary/Ghost, Destructive, IconOnly, and Economy/Reward.
- **Size:** Large, Medium, Small, and Compact; use Large for critical mobile actions.
- **Content:** localized label, optional leading/trailing icon, optional cost/reward value, optional notification marker.
- **State:** Normal, Pressed, Selected, Disabled, Loading, Success (brief feedback), and Error (brief feedback where appropriate).
- **Layout:** label-only, icon + label, icon-only, or label + resource cost.
- **Accessibility:** accessible label, readable contrast, and touch target sizing.

Use shared theme tokens for color, typography, corner radius, border, spacing, icon size, and pressed feedback. Button variants should be skins/configurations of the same reusable foundation, not unrelated implementations.

### 14.2 Standard button roles

| Role | Default style | Expected use |
|---|---|---|
| Primary action | Primary | Main positive action on a screen, such as Start Run or Continue |
| Secondary action | Secondary | Supporting, non-destructive action |
| Back | Tertiary/Ghost or icon button | Navigate to the previous screen; never silently discard unsaved changes |
| Confirm | Primary | Explicitly accept the action described in the confirmation panel |
| Cancel | Secondary | Close the confirmation panel without performing the action |
| Destructive | Destructive | Reset, delete, abandon, or other high-impact action; always requires a clear explanation and confirmation |
| Buy | Economy/Reward or Primary | Purchase an item after showing its price and affordability |
| Upgrade | Primary or Economy/Reward | Apply an upgrade after showing cost and resulting effect |
| Claim | Primary or Reward | Claim an earned reward; distinguish free claim from optional ad bonus |
| Equip / Select | Secondary or Primary | Apply a selection and clearly show the selected state |
| Info / Details | IconOnly or Tertiary | Open an explanation panel; never make an essential action depend on an unexplained icon |

A screen should normally have one visually dominant primary action. Do not style every button as Primary.

### 14.3 Required shared components

Create reusable prefabs/components for:
- `GameButton` — common button foundation and visual states.
- `IconButton` — compact icon action with accessible label and tooltip/help text where appropriate.
- `BuyButton` — displays item/action label and exact cost with resource icon; supports affordable, insufficient-funds, locked, and loading states.
- `UpgradeButton` — displays upgrade action, cost, and optionally current → next value; supports max-level and insufficient-resource states.
- `BackButton` — consistent navigation action integrated with the navigation service.
- `ConfirmButton` and `CancelButton` — standard actions used inside confirmation dialogs.
- `ButtonGroup` — consistent spacing and hierarchy for paired or grouped actions.
- `ConfirmationDialog` — title, concise consequence summary, optional cost/preview, Confirm, and Cancel.
- `CostDisplay` — resource icon, formatted amount, and affordability indicator.
- `StateBadge` — labels such as Owned, Equipped, Locked, Max Level, New, or Available.

Specialized components should compose or configure the shared foundation rather than duplicate its rendering, input, and state logic.

### 14.4 Buy and Upgrade behaviour

**Buy**
- Show the exact price and resource type before the player commits.
- If affordable, enable the action and show immediate pressed/loading feedback.
- If unaffordable, disable the action or present a clearly explained way to obtain the missing resource; show the shortfall where useful.
- If locked, explain the unlock requirement instead of pretending it is a currency problem.
- Prevent double purchases from repeated taps while a transaction is processing.
- On success, refresh the displayed ownership, balance, and relevant progression state from authoritative game state.
- Never silently spend premium currency or hide a cost.

**Upgrade**
- Show current level and next level, plus the meaningful before → after effect.
- Show exact cost and resource type.
- Clearly distinguish available, insufficient resources, locked prerequisite, and maximum level.
- Prevent repeated submissions while processing.
- Refresh from authoritative progression state after success; do not locally invent a successful upgrade.
- If an upgrade has a permanent, rare, or irreversible consequence, show a confirmation preview before committing.

### 14.5 Confirmation and cancellation rules

- Confirmation text must name the action and its consequence. Avoid vague prompts such as “Are you sure?”
- For spending, show what is being purchased and the exact cost.
- For destructive actions, explain what will be lost and whether it can be recovered.
- Confirm is the primary action; Cancel is the secondary action.
- For destructive confirmations, the destructive Confirm button uses the Destructive style.
- Cancel, close, and Android Back dismiss the dialog without performing the action.
- Do not treat tapping outside a dialog as confirmation. For high-impact dialogs, outside-tap dismissal may be disabled.
- Never preselect or default-focus a destructive confirmation.
- Do not show confirmation for harmless, reversible navigation; avoid needless friction.

### 14.6 Reusable component implementation contract

Each button component must:
- Receive a presentation model/configuration and an explicit command/callback from its presenter or owning screen.
- Never directly modify currency, inventory, player stats, equipment, save data, or progression state.
- Have a single clear action; do not attach multiple conflicting actions to one button.
- Support localization without clipping or breaking layout.
- Support safe-area/responsive layouts and minimum touch target requirements.
- Expose state changes to UI automation tests.
- Handle rapid repeated taps safely and provide visible feedback for disabled/loading states.
- Unsubscribe from events and release listeners correctly when disabled or destroyed.

Suggested conceptual API (adapt names to the existing project conventions):

```csharp
public enum ButtonVisualStyle
{
    Primary, Secondary, Tertiary, Destructive, Economy, IconOnly
}

public enum ButtonVisualState
{
    Normal, Pressed, Selected, Disabled, Loading, Success, Error
}

public sealed class ButtonViewData
{
    public string LabelKey;
    public string IconKey;
    public ButtonVisualStyle Style;
    public bool IsInteractable;
    public bool IsLoading;
    public string AccessibilityLabelKey;
}

// The view raises an intent/event. The presenter/use case validates
// and executes it; the view does not mutate game state.
```

This is an illustrative contract, not a requirement to introduce these exact classes if the project already has an equivalent architecture.

### 14.7 UI playground and acceptance tests

Create a UI component showcase scene (for example, `UIPlayground.unity`) containing every shared button role and state. It should make it easy to review visual consistency and test touch behaviour without launching a full run.

Acceptance checks:
- All screens use the shared components unless a documented exception is approved.
- Buy and Upgrade show cost, affordability, locked, loading, and success states correctly.
- Confirm and Cancel are visually and behaviourally consistent across dialogs.
- Back navigation never accidentally confirms or discards changes.
- Repeated taps cannot trigger duplicate purchases/upgrades.
- Long localized labels and different aspect ratios do not clip critical controls.
- Buttons remain readable and tappable during gameplay and on physical Android devices.

**AI implementation instruction:** build and validate the shared button foundation and confirmation dialog first, then implement specialized Buy/Upgrade/Back/Confirm/Cancel variants using that foundation. Do not scatter hard-coded button styles across individual screens.
