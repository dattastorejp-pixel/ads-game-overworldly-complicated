# Ads Game: Overworldly Complicated

> **The promise:** the game shown in the ads is the game the player actually gets. Start playing the real core loop immediately; let depth accumulate around it rather than hiding it behind menus, tutorials, or unrelated mechanics.

**Repository:** `dattastorejp-pixel/ads-game-overworldly-complicated`  
**Project status:** design, architecture, and source foundation  
**Implementation status:** reusable UI, first bridge-run gameplay C# source, and EditMode test source committed; Unity Editor project, scenes, compilation, test execution, and runtime/device validation pending  
**Working title:** Ads Game: Overworldly Complicated

---

## Project defaults

- [PROJECT_DECISIONS.md](PROJECT_DECISIONS.md) — pinned Unity 6.7 LTS and Android prototype settings.

## Unity project bootstrap

- **[UNITY_PROJECT_BOOTSTRAP.md](UNITY_PROJECT_BOOTSTRAP.md)** — create the pinned Unity 6.7 LTS URP Android project, install required packages, merge the existing source, and validate the first device build.
- **[CLOUD_BUILD_SETUP.md](CLOUD_BUILD_SETUP.md)** — no-PC cloud validation path, Unity Build Automation and GameCI setup, licensing prerequisites, and Android APK artifact flow.

## Dedicated UI/UX specification

UI/UX has its own implementation handoff document so design/build agents can work on the interface independently of the gameplay systems:

- **[UI_UX.md](UI_UX.md)** — screen-by-screen requirements, navigation, HUD, gate choices, visual direction, touch/accessibility, responsive Android layouts, Unity implementation structure, UI performance rules, acceptance criteria, and explicit instructions for AI Studio/AI coding agents.\n- **[Assets/_Project/UI/UI_PLAYGROUND_SETUP.md](Assets/_Project/UI/UI_PLAYGROUND_SETUP.md)** — generated UI Playground scene, sample layouts, and validation checklist.

- **[Assets/_Project/UI/UI_PLAYGROUND_SETUP.md](Assets/_Project/UI/UI_PLAYGROUND_SETUP.md)** — generated UI Playground scene, reusable components, and validation workflow.\n\nAny AI agent implementing UI/UX must read `UI_UX.md` and this README before changing project files. UI presentation must remain separate from gameplay/domain logic.

---

## First bridge-run gameplay source slice

A Unity Editor generator at [Assets/Editor/BridgeRunPrototypeBuilder.cs](Assets/Editor/BridgeRunPrototypeBuilder.cs) creates the temporary prototype scene, gate assets/materials, squad/enemy/boss/projectile prefabs, touch controls, HUD, boss encounter, and replay flow. A companion validator checks generated scene wiring and gate arithmetic. [Assets/Editor/BridgeRunCIBuilder.cs](Assets/Editor/BridgeRunCIBuilder.cs) provides a GameCI build entry point that generates the scene and packages an Android development APK; [Assets/Editor/BridgeRunCloudBuildHooks.cs](Assets/Editor/BridgeRunCloudBuildHooks.cs) provides the equivalent Unity Build Automation pre-export hook. EditMode tests cover gate math, run-session lifecycle, hero health, runner movement, touch steering, boss-spawner lifecycle, and reusable UI behavior under [Assets/Tests](Assets/Tests/README.md). See [Assets/Editor/README.md](Assets/Editor/README.md) and the [BRIDGE_RUN_PLAYTEST.md](BRIDGE_RUN_PLAYTEST.md) end-to-end checklist.

The first gameplay C# slice now lives under [Assets/_Project/Gameplay/BridgeRun](Assets/_Project/Gameplay/BridgeRun/README.md). It provides a transient run state machine, bounded `+` / `×` / `−` squad gates, a lead-hero auto-run motor, first-touch start and drag steering, a read-only run HUD/result binding, pooled squad followers, left/right gate choices, nearest-target auto-fire, lane-based enemy waves with aimed hostile shots, a two-phase boss encounter, hero health, temporary reward preview, and replay. EditMode source tests cover gate arithmetic, run lifecycle, hero health, runner movement, touch steering, and boss encounter lifecycle. The gameplay remains source-only: no generated Unity scene, compiled/runtime-validated build, executed test result, or persistent reward integration is claimed yet.

## Runtime UI source foundation

The first reusable Unity UI source slice now lives under [Assets/_Project/UI](Assets/_Project/UI/README.md). It includes shared button, Buy/Upgrade/Back, confirmation, cost/status, navigation, modal, Android Back, and safe-area components. These are source files and setup notes. See [UI_PLAYGROUND_SETUP.md](Assets/_Project/UI/UI_PLAYGROUND_SETUP.md) for the concrete scene hierarchy and validation checklist. Actual Unity prefabs, scenes, compilation, and device validation remain to be completed in the Unity project.

## 1. Product vision

A mobile action-incremental RPG built around one persistent hero leading a growing squad across a dangerous futuristic bridge.

The player runs forward through a combat lane, chooses `+`, `×`, and `−` gates that modify the squad or its power, shoots enemy waves while moving, collects rewards and upgrades, and eventually confronts a boss. The hero remains the central character throughout. The squad is a combat system that grows around the hero—not a replacement crowd that obscures the player.

The game can become extraordinarily deep internally, but the first-minute experience must remain immediately legible and satisfying.

### Non-negotiable product pillars

1. **Advertised gameplay is real.** The bridge-running, gate-choice, squad-growth, shooting, reward, and boss loop must exist in the actual game.
2. **Immediate play.** The player reaches the core loop quickly. No tutorial wall or long setup sequence before the fun begins.
3. **One persistent hero.** The hero remains visible, identifiable, and meaningful. Squad members support and fight alongside the hero.
4. **Readable choices.** Gate effects and combat consequences should be understandable at a glance.
5. **Depth behind the loop.** RPG builds, companions, world simulation, idle production, and prestige systems enrich the same core loop rather than replacing it.
6. **Respectful monetization.** No forced mid-run ads. Rewarded ads are optional and clearly presented. The core game loop must remain playable without watching ads.
7. **Progressive disclosure.** Complexity unlocks as the player gains context. The first hour should not expose the entire design catalogue.
8. **Player trust.** Purchases, resets, resource spending, and irreversible actions need clear costs and consequences.

---

## 2. Core player loop

### Moment-to-moment loop

1. The hero and current squad enter a futuristic bridge.
2. Enemies approach in waves while the hero advances and attacks.
3. The player chooses gates marked with additive, multiplicative, or subtractive effects.
4. Gate choices change squad count, combat power, resources, or run modifiers.
5. The player collects drops, temporary upgrades, and run rewards.
6. Enemy formations and hazards create combat decisions during the run.
7. A boss encounter tests the current run build and squad.
8. Rewards feed persistent character, build, companion, research, and world progression.
9. The player starts another run with a stronger or meaningfully different configuration.

The core loop should be playable before advanced systems unlock. New mechanics should add decisions to this loop, not demand that the player abandon it.

### First-minute acceptance criteria

- The player controls or directly influences the hero quickly.
- The bridge and enemies are visible early.
- The player encounters a meaningful gate choice.
- Combat and squad contribution are visible.
- A reward or progression result is delivered quickly.
- No forced advertisement interrupts the run.
- The player can understand the immediate objective without reading a large manual.

These are product requirements to validate in prototypes, not claims about an existing build.

---

## 3. High-level architecture

The current design uses **six engines** coordinated by a shared **World Simulation Layer**. The shared layer is infrastructure and coordination—not a seventh gameplay engine.

### Six engines

| Engine | Responsibility |
|---|---|
| Combat Engine | Real-time combat, damage, defenses, enemies, weapons, status effects, bosses, and encounter resolution |
| Build Engine | Hero attributes, jobs/classes, skills, passive trees, equipment, implants, gems, sockets, and build configuration |
| Companion Engine | Squad members, drones, formations, companion AI, bonding, evolution, and summons |
| World Engine | Sectors, environments, factions, ecology, events, hazards, contracts, and persistent world state |
| Progression Engine | Character growth, unlocks, achievements, research, account progression, and prestige/reset layers |
| Idle Engine | Habitat production, workers, offline simulation, automated tasks, and return rewards |

### Shared World Simulation Layer

Coordinates cross-engine state and events, including:

- Event routing and trigger evaluation.
- World conditions and environmental modifiers.
- Enemy adaptation and memory.
- Cross-system interactions.
- Persistent consequences and simulation snapshots.
- Time and offline progression boundaries.
- Deterministic simulation inputs where reproducibility is required.

The layer should coordinate engines without absorbing their domain logic. Each engine remains the owner of its own rules and state.

---

## 4. Hero and character progression

The hero is a persistent RPG character. The initial stat model is inspired by classic six-stat RPGs.

### Core attributes

- **STR — Strength:** physical power and strength-oriented equipment or abilities.
- **AGI — Agility:** movement, evasion, attack handling, and speed-oriented effects.
- **VIT — Vitality:** survivability, health, endurance, and heat management.
- **INT — Intelligence:** spell power, energy systems, and bandwidth-related capacity.
- **DEX — Dexterity:** precision, accuracy, handling, and technical efficiency.
- **LUK — Luck:** critical opportunities, discovery, and luck-oriented effects.

Exact formulas, caps, scaling curves, and derived-stat ownership remain to be designed and tested.

### Character levels

- Base Level and Base EXP.
- Stat points earned through character progression.
- Derived combat and utility stats.
- Job/class selection.
- Job Level and Job EXP.
- Job Skill Points.
- Class-specific active and passive skills.
- Class advancement and specialization.

### Build progression

The design combines several complementary layers:

1. **Attribute allocation:** direct control over the six core stats.
2. **Job skills:** class identity and active combat tools.
3. **Interconnected passive tree:** a large, branching, Path-of-Exile-inspired network with attribute nodes, clusters, keystones, critical, elemental, defensive, and utility paths.
4. **Skill and support gems:** active abilities modified by support effects.
5. **Neural Socket Grid:** a spatial board for active chips and support shards.
6. **Equipment and implants:** gear, modules, calibration, and build-specific trade-offs.
7. **Research and account upgrades:** longer-term incremental improvements separate from the hero's immediate build.

The passive tree and Neural Grid are separate concepts unless a later design decision explicitly merges them.

---

## 5. Core mechanics catalogue

This catalogue combines established design direction with candidate mechanics. It is deliberately broad. **Listing a mechanic does not mean it is approved, balanced, implemented, or required for the first playable build.** The first implementation should select a small vertical slice.

### 5.1 Combat Engine — foundational and advanced candidates

#### Combat feel and flow

- **Momentum / Flow:** varied action chains build flow; repeated actions can lose effectiveness. Flow may improve cooldowns or rewards while encouraging enemies to respond more aggressively.
- **Kill streaks and combo multipliers:** reward consecutive kills or varied combat actions.
- **Positional combat:** flanking, height, cover, knockback, facing, and enemy awareness.
- **Status ailment stacking:** combinations such as bleed rupture, freeze shatter, and burn detonation.
- **Elemental reaction matrix:** interactions between elements; examples include fire plus lightning producing plasma. The reaction table must be explicitly designed and tested.
- **Edge-only board adjacency rule:** where a grid-based reaction or socket mechanic uses adjacency, only orthogonal neighbors connect; diagonal contact does not count. This is a confirmed Tertistopia design rule and should only be reused here if this project adopts that same grid rule explicitly.

#### Damage and defense model

Candidate damage types:
- Physical
- Fire
- Ice
- Lightning
- Corruption
- True damage

Candidate defensive layers:
- Armor
- Evasion
- Ward
- Barrier
- Dodge

Potential extensions:
- Resistance and penetration.
- Reflect and thorns.
- Active dodge, dash, parry, block, and barrier skills.
- Separate attack speed, cast speed, reload speed, and cooldown recovery rate.
- Cooldown reduction versus cooldown recovery rate as distinct stat concepts.
- Crowd-control escalation and diminishing returns, with possible stun, slow, freeze, root, stagger, and disarm effects.
- Threat and aggro based on accumulated threat.

Exact damage order, defense order, immunity rules, and stacking behavior require a formal combat specification.

#### Heat, bandwidth, and network combat

- **Heat / Overload:** Safe, Overclock, and Meltdown operating bands; heat generation, venting, and overload risk.
- **Wireless Bandwidth budget:** drones, auto-casts, and auras consume capacity; INT/DEX may influence capacity or efficiency.
- **Packet Loss / Latency Weaponization:** delayed or missed attacks can become a build resource through a suitable keystone or module.
- **Encrypted gates:** shooting or interacting with a gate decrypts a hidden modifier; outcomes should be communicated fairly.
- **Gate chaining / Firewall streaks:** consecutive gate choices of a matching polarity may transform or amplify later effects.

#### Enemies and encounter AI

Candidate enemy archetypes:
- Swarm
- Elite
- Brute
- Caster
- Turret
- Assassin
- Commander

Candidate AI state machine:
- Patrol
- Alert
- Pursuit
- Combat
- Flee
- Reinforce

Additional candidates:
- Elite affixes such as Frenzied, Shielded, Corrupted, and Vampiric.
- Threat-based targeting and aggro.
- Enemy adaptation to repeated player strategies.
- Enemy TTK scaling over run duration, carefully controlled to avoid making progress feel invalidated.
- Environmental hazards such as traps, energy fields, collapsing bridge sections, and elevation drops.
- Weather-driven combat changes to visibility, targeting, range, defenses, and elemental behavior.

#### Weapons and attack delivery

Candidate weapon archetypes:
- SMG
- Rifle
- Shotgun
- Launcher
- Energy weapon
- Melee
- Hybrid

Potential systems:
- Ammo, charge, reload, and heat models.
- Weapon mod slots such as barrel, sight, magazine, and general module.
- Projectile, attack, spell, area, damage-over-time, and channel tags.
- Multishot, pierce, chain, echo, and other skill support behaviors.

These are candidates, not a commitment to a traditional shooter inventory in the first prototype.

#### Bosses

- Boss phases and phase transitions.
- Arena, wave, duel, and gimmick boss archetypes.
- Boss-specific mechanics and counterplay.
- Boss loot tables.
- Paradox bosses derived from a historical player build or run snapshot.

Boss mechanics must remain readable on mobile screens and should not depend on tiny visual cues.

### 5.2 Build Engine — foundational and advanced candidates

#### Build construction

- Six core attributes and possible soft/hard caps.
- Attribute thresholds that unlock bonuses or equipment requirements.
- Large interconnected passive tree.
- Keystones with powerful trade-offs.
- Nested passive-tree clusters.
- Secondary specialization or Ascendancy trees.
- Job/class-specific active and passive skill trees.
- Skill mastery trees.
- Five candidate saved loadout slots.
- Passive respec currency and respec rules.
- Class change rules.
- Build prestige as a possible permanent progression layer.

#### Skill and modifier systems

- Active skills and support gems.
- Support effects such as Multishot, Pierce, Chain, and Echo.
- Gem quality tiers, potentially up to 20 levels.
- Awakened or alternate-quality gems.
- Meta gems that trigger or coordinate other gems.
- Socket colors.
- Skill enchantments.
- Trigger conditions such as on crit, kill, hit, block, or death.
- Curse systems.
- Aura systems that consume Wireless Bandwidth.
- Stance systems.
- Skill and equipment tags for interaction matching.

#### Neural Socket Grid

- A spatial grid (a 5×5 layout is one candidate).
- Irregular Active Chips and adjacent Support Shards.
- Polarity types such as Cyan, Magenta, and Amber.
- Matching or mismatching polarity interactions.
- Thermal management and heatsink modules.
- Heat conversion or heat-to-damage effects.
- Grid topology changes caused by mutations or corruption.

Grid size, placement rules, and adjacency are not finalized for this project.

#### Alignment, implants, and relics

- **Order / Glitch alignment:** Order may emphasize consistency, shields, and attack speed; Glitch may emphasize chaotic effects, spell power, and risk. A balanced range could unlock a special hybrid state.
- **Cybernetic implant calibration and wear:** different implants may perform best at different calibration or wear states.
- **Mutation / Corruption:** double-edged permanent or semi-permanent changes that may alter grid topology or raise limits.
- **Relics / Artifacts:** unusual, powerful effects; one active relic per run is a candidate constraint. Fragments and corruption interactions may extend the system.

### 5.3 Companion Engine — foundational and advanced candidates

#### Squad roles and roster

Candidate companion classes:
- Tank
- DPS
- Support
- Utility
- Hybrid

Candidate roster model:
- A collection of owned companions.
- One to three active companions selected from the roster as an initial candidate.
- The hero remains the central playable character.
- Squad size, visual density, and combat readability must be tested on mobile.

#### Companion behavior

- AI modes: Aggressive, Defensive, Passive, and Manual.
- Companion-specific skill trees.
- Companion equipment, potentially three to five slots.
- Bonding affinity between the hero and companions.
- Pair synergies between selected companions.
- Loyalty and possible sacrifice mechanics.
- Formation choices:
  - V-Wedge for boss damage.
  - Broadside Line for wave clearing.
  - Orbit Shield for defense.
- Formation sub-modes and formation mastery.
- Drone Sync Rate or morale, influenced by combat and gate choices.
- Reboot Pulse as a recovery or synchronization effect.

#### Drone evolution and bandwidth

- Scout evolution into Striker, Hunter, Sniper, or other branches.
- Drone subtypes: Attacker, Healer, Buffer, Recon, Siege, and Shield.
- Drone equipment: weapons, modules, and cores.
- Nested evolution tiers and possible four-to-five-tier merge branches.
- Drone summon caps.
- Bandwidth tiers and capacity constraints.
- Orbital laser platforms as a possible high-tier evolution.
- Spectral summons and Ghost Echo allies.

#### Enemy conversion and echoes

- Enemy taming pipeline: captured enemies may become cards, drone pilots, or companions.
- Ghost Echo summons: historical builds or snapshots briefly fight beside the current player.
- Companion loyalty and sacrifice must avoid making players feel that invested companions are disposable without warning.

### 5.4 World Engine — foundational and advanced candidates

#### Sectors and environments

Candidate sector types:
- Industrial
- Alien
- Orbital
- Ruins
- Biotech
- City

Additional world concepts:
- Biomes and environmental themes.
- Dynamic bridge weather: Acid Rain, EMP Fog, Blackout Surge.
- Day/night cycles.
- Resource nodes.
- Hidden areas.
- Procedural sector generation.
- Sector difficulty tiers I, II, and III.
- Sector evolution.
- World events.
- Trading posts and inter-sector economy.
- Lore codex and discovery records.

#### Ecology and persistent enemies

- **Sector Ecology:** enemies adapt to repeated player strategies. Sector Collapse may reset or transform ecology.
- **Named Nemesis:** an enemy that meaningfully damages the player, survives, or penetrates defenses may become a named rival. It can remember player tactics, damage patterns, or companion losses and return with adaptations.
- **Monster Cards / Bestiary fusion:** sector collections grant permanent bonuses; cards may have tiers and hybrid/corrupted forms. Polarity interactions are a candidate extension.
- **Factions and reputation:** faction favor unlocks recipes, cards, modules, and services. Factions may have conflicting interests.
- **Bounties and contracts:** optional objectives and targeted rewards.
- **Contract betrayal / Double-Cross Gates:** a rival may offer an immediate reward with a future contract or reputation cost.

#### Boss and sector modifiers

- Sector corruption and map-style modifiers.
- Stacking corruptions with explicit danger/reward budgets.
- Boss archetypes, phases, and loot tables.
- Dynamic weather and environmental hazards.
- Sector laws and time-dilated run variants.

### 5.5 Progression Engine — foundational and advanced candidates

#### Character and account progression

- Base Level, EXP, and stat points.
- Job Level, Job EXP, and Job Skill Points.
- Job advancement and specialization.
- Passive tree progression.
- Incremental research tree.
- Account-wide meta upgrades.
- Achievements and milestones.
- Layered achievements with one-, two-, and three-star completion.
- Challenge systems.
- Discovery and codex unlocks.
- Account unlocks and unlock trees.

#### Reset and prestige hierarchy

The following hierarchy is a proposed long-term structure. Names, reset scope, currencies, and order need validation before implementation.

1. **Rebirth:** resets selected character progression such as Base/Job Levels and may award Rebirth Essence. A snapshot may be preserved for Ghost Echo.
2. **Sector Collapse:** resets selected sector, research, or outer progression and may award Chrono-Cores. Could clear or alter sector ecology and unlock time-dilated runs or sector laws.
3. **Simulation Override:** a selective broad reset that may award Root Access Keys and permanently rewrite selected fundamental rules.
4. **Ascension / Exaltation:** a possible fourth layer that rewrites or extends rules of individual systems, including prestige rules themselves.

Other candidates:
- Lineage / Legacy: traits passed between generations, with Legacy Points affecting caps, starting nodes, or fusion odds.
- Paragon: account-wide progression that may survive Simulation Override.
- Paradox Bosses: bosses generated from historical high-damage or otherwise notable builds; rewards may include permanent Lineage Perks.
- Build prestige: retain a small permanent build benefit through a reset.
- Hardcore permadeath.
- Ironman / Solo Self-Found modes.
- Seasonal ladders and leaderboards.

Hardcore, Ironman, PvP, and competitive modes are not first-release requirements. They require separate fairness and retention analysis.

### 5.6 Idle Engine — foundational and advanced candidates

#### Habitat and production

- Habitat/base with upgrade modules.
- Production chains: Raw → Refined → Crafted.
- Worker assignment.
- Worker morale.
- Assignment tracks.
- Habitat specialization:
  - Workshop
  - Refinery
  - Foundry
- Idle research trees.
- Idle crafting queues.
- Automated implant calibration.
- Implant stress testing.
- Offline build simulation.

#### Offline activity

- Idle combat resolution.
- Idle exploration.
- Idle skill training.
- Ghost Echo patrols in cleared sectors.
- Up to three Echo patrols is one candidate limit.
- Cross-Timeline Reactions between active and Echo builds.
- Offline event log.
- Capped return rewards.
- Idle prestige.

Offline rewards must be bounded, explainable, and resistant to clock manipulation or exploitative catch-up pressure.

---

## 6. Meta-systems that generate complexity

These systems are intended to create combinations and evolving situations from reusable rules rather than requiring every variation to be hand-authored.

1. **Chaos System:** global run modifiers, declared before a run so players can prepare.
2. **Anomaly System:** surprise mid-run events that temporarily bend normal rules. Anomalies still need readable warnings and counterplay.
3. **Prophecy / Omen:** declares a possible future event before it occurs, allowing preparation and strategic response.
4. **Dynamic Modifier Engine:** composes modifiers from structured components such as trigger, effect, cost, target system, duration, and stacking policy.
5. **World State Matrix:** relationships among states such as peace, war, plague, prosperity, ruin, and festival; changes can propagate to neighboring sectors or factions.
6. **Chaos Patrons / Greater Powers:** build-defining boons paired with lasting costs or obligations.
7. **Chronicle / Account Timeline:** records notable deaths, clears, prestiges, prophecies, patrons, and world events.
8. **Dreamworld / Mirrorverse:** a parallel ruleset, currency, and progression space. This is effectively a second game and should be deferred until the main game is stable.
9. **System Fusion:** combines two existing systems into a hybrid. Consider only after the underlying systems and their interaction contracts are mature.
10. **Ascension / Exaltation:** permanently rewrites or extends fundamental rules of individual systems. Unify this with the fourth prestige layer rather than implementing two competing Ascension concepts.
11. **Entropy / Decay:** selected gear, sectors, cards, or faction relationships may decay; decay may also be weaponized. Avoid punitive decay that invalidates long-term investment.
12. **Simulation Variants:** Standard, Hardcore, Ironman, Chaos, Dream, and Ascended universes. These should be modes with explicit rule and save boundaries, not accidental forks of the whole codebase.

### Meta-system design constraints

- Every generated event must have a defined source, target, duration, cost, and resolution rule.
- Randomness should be seeded or recorded where reproducibility matters.
- Surprise does not mean arbitrary punishment.
- Modifier combinations must be bounded by compatibility rules and power budgets.
- Players need a way to inspect active rules and understand why an outcome occurred.
- Parallel worlds and simulation variants must not corrupt or ambiguously share progression.

---

## 7. Scaling infrastructure

The project aims to support a large number of interacting mechanics without turning every new feature into a bespoke rewrite.

### 7.1 Data-driven definitions

System content should be described in structured data wherever practical: enemies, skills, modifiers, items, encounters, events, unlocks, and balance parameters.

Data-driven does **not** mean all behavior can be authored without code. Reusable behavior modules still need implementation, validation, and versioning. Data should select and configure known capabilities, not execute arbitrary untrusted logic.

### 7.2 System Registry

A registry should describe each system and its integration contract, including:

- Stable system identifier and version.
- Owning engine.
- State schema and migration policy.
- Currencies and resource ownership.
- Dependencies and capabilities.
- Producers and consumers.
- Interaction declarations.
- Unlock and disclosure conditions.
- HUD visibility policy.
- Reset and persistence policy.
- Test coverage and simulation hooks.

The registry can support developer tools such as system inspectors, dependency views, unlock diagnostics, and interaction reports. It must not blindly generate authoritative save schemas without explicit schema contracts.

### 7.3 Typed, sparse Interaction Matrix

Record meaningful interactions between systems, but do not assume every system affects every other system.

Each interaction should declare:
- Source and target system.
- Event or data contract.
- Effect type and permitted parameters.
- Stacking and ordering policy.
- Cost, limit, or power budget.
- Whether the interaction is deterministic.
- Tests and telemetry needed to validate it.

A sparse, typed interaction graph is safer and easier to reason about than a dense all-pairs matrix of unexplained multipliers.

### 7.4 Automated testing and simulation

Planned capabilities:
- Build and encounter simulation.
- Large batches of seeded runs.
- Regression testing for existing combinations.
- Detection of dominant, useless, or degenerate builds.
- Economy and progression pacing simulations.
- Save/load and migration testing.
- Performance and memory testing on target mobile devices.

The proposed ambition of simulating thousands of builds across thousands of runs is a future scale target, not a first milestone. Begin with reproducible representative scenarios and grow the test corpus.

### 7.5 Progressive Disclosure Master Tree

A master unlock structure controls when systems become available. It should unlock complexity in response to player progress and understanding, while preserving the same recognizable first-hour loop.

Unlocks should be paced by player comprehension, not by a desire to show off the number of systems.

### 7.6 Combo Codex

A discovery record for combinations the player has encountered:
- New elemental reactions.
- Build interactions.
- Companion formations and synergies.
- World modifiers.
- Rare event outcomes.
- System-fusion discoveries, if that feature is ever implemented.

The Codex should explain discovered interactions without requiring players to memorize hidden rules.

### 7.7 Dynamic Modifier Engine

A modifier should be assembled from validated components, for example:

- Trigger
- Condition
- Target
- Effect
- Cost
- Duration
- Stack policy
- Priority
- Visibility and explanation text

The engine needs compatibility validation, bounded values, deterministic ordering, and tests. Avoid unrestricted combinatorial generation.

---

## 8. Android technical target and performance plan

### Locked project decisions

- **Engine:** Unity 6.
- **Render pipeline:** Universal Render Pipeline (URP).
- **First platform:** Android.
- **Graphics target:** Balanced.
- **Primary implementation language:** C#.
- **Input:** Unity Input System.
- **Orientation:** Landscape is the current recommendation for the bridge combat layout; confirm during the first playable prototype.
- **Frame-rate policy:** target 60 FPS on the reference device, with a stable 30 FPS fallback tier for supported lower-capability devices.

These are project direction decisions. Exact Unity editor patch, Android minimum OS/API level, graphics API compatibility, and reference-device model must be pinned before release builds.

### Initial frame-time budgets

| Target | Frame time | Engineering policy |
|---|---:|---|
| 60 FPS | 16.67 ms | Aim for approximately 11–13 ms of game work on the reference device, leaving headroom for pacing and platform overhead |
| 30 FPS fallback | 33.33 ms | Aim for approximately 21–22 ms of game work to preserve thermal and scheduling headroom |

The 60 FPS target is not a promise that every Android phone will sustain 60 FPS. Validate long sessions, not only short benchmark runs. Android guidance recommends keeping average core-game frame time below 21 ms to help avoid overheating; Unity also emphasizes thermal headroom and profiling on actual devices. See [Android game development with Unity](https://developer.android.com/games/engines/unity/start-in-unity) and [Unity profiling best practices](https://unity.com/how-to/best-practices-for-profiling-game-performance).

### Prototype guardrails

These are initial profiling limits to test and revise, not universal hardware guarantees:

- Start stress tests with **30–50 visible active enemies** plus the hero, companions, projectiles, and effects.
- Use **one gameplay camera** wherever possible.
- Use URP Forward rendering as the baseline.
- Use one main directional light; avoid real-time shadow casting from additional lights.
- Start with main-light shadows at a modest mobile resolution and short distance.
- Keep HDR, Opaque Texture, Depth Texture, SSAO, decals, and other costly renderer features off unless a measured visual requirement justifies them.
- Enable SRP Batcher and use GPU instancing for repeated meshes/materials where compatible.
- Use LODs, frustum/distance culling, and pooled objects.
- Start with a 0.9–1.0 render scale; allow a lower dynamic-resolution tier if profiling proves it necessary.
- Start with 2× MSAA only if the reference device has sufficient GPU headroom; otherwise use no MSAA.
- Prefer baked lighting for static environments and simple lit shaders for dynamic mobile objects.
- Use platform texture compression, mipmaps, and sensible texture sizes. Reserve high-resolution textures for assets where they are visibly needed.
- Avoid recurring managed allocations in combat hot paths; use reusable buffers and pools.
- Do not simulate distant or inactive entities at full frequency.

Unity's URP guidance identifies render passes, render scale, depth/opaque textures, shadow settings, additional lights, and draw calls as important mobile performance levers. See [URP performance configuration](https://docs.unity.com/en-us/engine/6000.7/manual/render-pipelines/universal-render-pipeline/introduction/configure-for-better-performance) and [URP performance overview](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/graphics-performance-profiling/in-urp/understand-performance).

### Runtime architecture for performance

- **Simulation/render separation:** authoritative combat and progression state must not depend on frame rate or presentation objects.
- **Fixed-step combat simulation:** use a deliberate simulation tick for gameplay where deterministic behavior is useful; render interpolation can smooth presentation between ticks.
- **Tiered AI updates:** nearby threats update frequently; distant, off-screen, or low-priority agents update less often.
- **Object pooling:** reuse enemies, projectiles, damage numbers, hit effects, pickups, and temporary UI elements.
- **Data-oriented hot paths:** keep large repeated combat calculations allocation-free; evaluate Unity Jobs/Burst or Entities only after profiling identifies a real bottleneck.
- **Event-driven progression:** stats, unlocks, and idle systems update when their inputs change or on scheduled ticks, not every rendered frame.
- **Bounded effects:** cap simultaneous particles, trails, decals, audio voices, and damage-number instances.
- **Save isolation:** saving and serialization happen outside latency-sensitive combat operations; use versioned schemas and migration tests.

### Quality tiers and thermal behavior

- **Balanced default:** 60 FPS target on the reference device, moderate effects, controlled shadows, and automatic fallback when sustained performance or thermal state requires it.
- **Compatibility tier:** stable 30 FPS target, reduced render scale/effects/shadow quality, lower active entity and particle budgets where needed.
- **High-capability option:** higher visual quality only when profiling confirms sufficient sustained headroom; do not make it the default.

Evaluate Unity Adaptive Performance on supported Android devices. Its automatic control can respond to frame-rate and thermal feedback; keep a simple, tested fallback path for devices/providers without the required support. See [Unity CPU/GPU performance control](https://docs.unity.com/en-us/engine/6000.3/manual/analysis/runtime-performance-scaling/adaptive-performance/performance-optimization-strategies/cpu-gpu-performance-control).

### Performance acceptance tests

Run on physical Android devices, including the reference device and at least one lower-capability device:

1. 20–30 minute continuous combat session to expose thermal throttling.
2. Maximum planned enemy, companion, projectile, and particle load.
3. Boss encounter with peak effects and multiple simultaneous abilities.
4. Sector transitions, loading, and return-to-hub flow.
5. Background/resume and low-memory recovery.
6. Battery/temperature and frame-time capture, not FPS alone.
7. Memory and allocation tracking over repeated runs.
8. Compare development and release builds; Editor performance is not the acceptance benchmark.

Record CPU main-thread, render-thread, GPU, memory, frame-time percentiles, device temperature/thermal state, and dropped-frame behavior. A feature is not performance-approved until it passes on-device tests.

---

## 9. UI, readability, and mobile constraints

A complex simulation must not become a complex-looking screen at all times.

- Keep the hero visually central.
- Keep squad silhouettes and attack effects readable.
- Use contextual HUD elements: show advanced information when relevant.
- Limit simultaneous high-priority combat resources; the proposal of two primary visible resources is a useful starting constraint, not an absolute law.
- Put deeper stat breakdowns in inspectors and detail panels.
- Clearly distinguish permanent progression from temporary run effects.
- Make gate consequences legible before the player commits.
- Provide an explanation trail for unusual damage, modifiers, and enemy adaptations.
- Respect safe areas, touch target sizes, screen aspect ratios, and device performance.
- Do not let visual effects obscure enemies, hazards, gates, or the hero.

---

## 10. Monetization and player protections

### Advertising

- No forced ads during a run.
- Rewarded ads are optional and clearly labeled.
- Never make ad viewing mandatory to continue the core progression loop.
- Do not disguise ads as gameplay choices.
- Do not interrupt a boss fight or a meaningful player action with an ad.

### Resource spending and irreversible actions

- Paid or premium resources need a clear preview of cost and outcome.
- Resets must show exactly what is lost, retained, and gained.
- Destructive or irreversible actions require explicit confirmation.
- Avoid automatic spending of premium currency.
- Do not make offline rewards or timers depend on manipulative urgency.
- Monetization must not undermine the advertised combat loop or create an unavoidable paywall in the first hour.

---

## 11. Risks and countermeasures

| Risk | Countermeasure |
|---|---|
| Onboarding collapse | Progressive disclosure; keep the first-minute loop intact |
| HUD illegibility | Contextual UI and a strict priority hierarchy |
| Save bloat | Versioned schemas, snapshot compression where useful, bounded logs, and migrations |
| Balance impossibility | Power budgets, automated simulations, and regression tests |
| Bug surface grows too quickly | Registry contracts, typed interactions, and integration tests |
| One combo dominates | Identify dominance through simulation; tune costs, limits, and encounter context rather than adding randomness as a blanket fix |
| Player overwhelm | Unlock systems gradually and explain discovered combinations |
| Development velocity collapses | Reusable behavior modules and data-driven content; treat “new system in under two days” as an aspiration, not a guarantee |
| Cross-engine coupling | Clear ownership, event contracts, and sparse interaction edges |
| Save corruption across resets | Separate authoritative progression from run snapshots, simulation logs, and derived data |
| Generated modifier exploits | Compatibility rules, bounded values, deterministic resolution, and fuzz/regression tests |
| Mobile performance collapse | Profile early on representative devices; budget entities, effects, memory, and simulation work |

Chaos and Anomaly systems are not substitutes for balance. They can add variety, but they cannot reliably fix a dominant build or an invalid interaction.

---

## 12. Proposed development roadmap

This is a planning sequence, not a commitment to implement every listed feature.

### Phase 0 — Project foundation

- Pin the Unity 6 editor patch and URP package version.
- Install Android Build Support (SDK/NDK and OpenJDK) and verify a reproducible device build.
- Create the URP Android project template, quality tiers, and baseline profiling scene.
- Select and document the reference Android device and minimum supported device class.
- Establish repository conventions and contribution workflow.
- Define architecture boundaries and coding standards.
- Set up automated formatting, linting, and tests.
- Create a minimal playable scene and a repeatable build process.

### Phase 1 — Playable core loop

- Persistent hero controller.
- Forward bridge/run environment.
- Basic enemy waves and combat.
- Additive, multiplicative, and subtractive gate choices.
- Squad growth and visible squad combat contribution.
- Rewards and a basic boss encounter.
- A short progression result and immediate replay path.

**Exit criterion:** a new player can experience the advertised loop quickly without needing advanced systems.

### Phase 2 — Core RPG foundations

- Six-stat character model.
- Base Level and Job progression.
- Small initial skill set.
- Basic equipment or upgrade model.
- First companion roles and simple formation behavior.
- Save/load for authoritative player progression.

### Phase 3 — Data and system infrastructure

- Structured data definitions.
- System Registry and versioned contracts.
- Event routing and shared simulation boundaries.
- Typed sparse interaction declarations.
- Developer stat inspector.
- Deterministic combat test scenarios and a first build simulator.

### Phase 4 — Build depth

- Passive tree slice.
- Job specialization.
- Skill/support gem prototype.
- Neural Grid prototype if it proves distinct and useful.
- Loadout and respec rules.
- Build comparison and balance telemetry.

### Phase 5 — World and run variety

- Sector themes and boss archetypes.
- A small set of environmental modifiers.
- Chaos and Prophecy prototypes.
- Factions, contracts, and ecology only after the base run is stable.

### Phase 6 — Companion and idle depth

- Companion roster and AI modes.
- Drone evolution and bandwidth.
- Habitat production chain.
- Bounded offline progress and event log.
- Ghost Echo patrol prototype.

### Phase 7 — Meta-progression and meta-systems

- Rebirth, then carefully scoped additional reset layers.
- Chronicle and Combo Codex.
- Dynamic Modifier Engine.
- Anomaly and Chaos Patrons.
- Progressive Disclosure Master Tree.
- More extensive simulation and interaction regression.

### Phase 8 — Long-horizon candidates

Only after the main game is stable:
- Sector Collapse and Simulation Override.
- Ascension / Exaltation.
- System Fusion.
- Dreamworld / Mirrorverse.
- Hardcore, Ironman, seasonal ladders, and other simulation variants.

---

## 13. Initial vertical-slice scope

The first playable build should be deliberately small. Suggested scope:

- One hero.
- One bridge environment.
- One basic weapon.
- A small set of enemy types.
- A few gate effects covering `+`, `×`, and `−`.
- A simple squad growth rule.
- One companion behavior or squad combat behavior.
- One boss.
- A compact reward screen.
- A minimal persistent progression upgrade.
- Optional rewarded-ad integration only after the core loop is proven; no forced ads.

This slice tests the most important product promise before the project commits to dozens of interconnected systems.

---

## 14. Design governance

To keep the project understandable as it grows, every proposed system should have a short design record containing:

- **Purpose:** what player problem or fantasy does it serve?
- **Owner:** which engine owns the rules and state?
- **Player-facing loop:** when does the player encounter it?
- **Inputs and outputs:** what does it consume and produce?
- **Interactions:** which other systems can affect it?
- **Costs and limits:** what prevents runaway scaling?
- **Persistence:** what survives a run, reset, or simulation variant?
- **Disclosure:** when and how is it introduced?
- **Failure modes:** how can it be exploited, misunderstood, or become frustrating?
- **Validation:** what tests or metrics prove it works?

Use explicit status labels:
- **Locked:** approved design rule.
- **Candidate:** proposed idea awaiting review.
- **Prototype:** implemented experimentally, not yet accepted.
- **Implemented:** shipped in the current development branch.
- **Deferred:** intentionally postponed.
- **Rejected:** reviewed and not proceeding.

No catalogue entry should be described as implemented unless the repository contains working code and tests.

---

## 15. Open decisions

The following decisions remain open unless recorded in a later design decision:

- Exact reference Android device and minimum supported Android hardware/OS baseline.
- Portrait or landscape orientation (landscape recommended; confirm in prototype).
- Exact Unity 6 editor patch, URP package version, Android API level, and graphics API policy.
- Exact combat control scheme and degree of auto-fire.
- Exact gate math, limits, and edge cases.
- Squad size and on-screen entity budget.
- Initial job/class roster.
- Exact passive tree and Neural Grid relationship.
- Damage calculation and defensive-layer order.
- Save format, cloud-save policy, and account model.
- Ad implementation and rewarded-ad provider.
- Economy currencies and resource sinks.
- Reset layer details and retention rules.
- Multiplayer, PvP, trading, and social features (not required for the first release).

---

## 16. Current project status

At the time this README is created, this repository is being used to establish the design and technical direction. The catalogue contains both prior concepts and newly proposed expansion ideas. Most systems are **candidates**, not implemented features.

The immediate priority is not to build all the complexity. It is to prove the core bridge-run action loop, then create architecture that allows deeper systems to be added without compromising that loop.

**North star:** make the first minute honest, the next hour compelling, and the long-term systems deep enough that players can keep discovering new ways to become stronger.
