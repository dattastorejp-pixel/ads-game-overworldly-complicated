# Mechanics Status — Overworldly Complicated

Branch: feature/full-mechanics-pass

This is the requested breadth-first implementation pass. The new mobile web game shell is an additional implementation surface; existing Unity source and both prototype files are untouched. The six engines now have connected first-pass runtime rules. A mechanic appearing in the catalogue does not mean it is fully implemented.

## Milestone 1 — six engine pass
The six engines have been connected through a versioned registry and typed interaction list. Runtime systems now include combat damage/reactions/status ticks/weapon profiles/ammunition/reload/heat/momentum/enemy affixes and kills; derived build stats/job switching/neural chip placement/loadouts/research; recruitable companions with roles, AI modes and formations; sector/weather/world-state/faction/bounty/bestiary/Nemesis state; base and job EXP/levels/achievements/Chronicle/prestige actions; and habitat production/workers/crafting/offline rewards capped at eight hours. A browser smoke-test page is included at `web/tests.html`; it has not yet been executed in a browser.

## Status meanings
- **Wired (prototype):** usable first-pass behaviour exists in the bridge runner or its panels.
- **Scaffolded:** definition, state hook, or UI surface exists; full rules, balance, persistence and tests remain.
- **Registered:** present in the data catalogue but not meaningfully simulated yet.
- **Deferred:** deliberately held back until the main game is stable.

## Six engines

| Engine | Coverage | First-pass runtime status |
|---|---|---|
| Combat Engine | All README 5.1 topics below | Bridge, gates, squad attacks, enemy waves, boss phases, weapon profiles/ammo/reload, elemental reactions, status damage, heat bands, momentum, enemy affixes, armor/evasion, weather and kill rewards wired; advanced positional/AI/weapon-mod rules scaffolded |
| Build Engine | All README 5.2 topics below | Six derived attributes, three jobs, upgrades, five loadout slots, weapon selection, research, spatial neural-chip placement and skill unlocks wired; passive cluster depth, advanced gem triggers, full implant stress rules and relic variety scaffolded |
| Companion Engine | All README 5.3 topics below | Recruitable Tank/DPS/Support roles, companion attacks/healing, four AI modes, three formations, sync/morale and bandwidth tracking wired; evolution, bonding, weakened-Elite capture and leveling wired; full skill trees/equipment/synergies/Echo patrols scaffolded |
| World Engine | All README 5.4 topics below | Sector/biome rotation, weather combat effects, world states, faction reputation counters, Elite bounties, bestiary and Nemesis memory/adaptation wired; procedural ecology, economy and deep contracts scaffolded |
| Progression Engine | All README 5.5 topics below | Base/job EXP and levels, stat/job points, achievements, research, Chronicle, Rebirth, Sector Collapse and gated Simulation Override wired; Lineage/Paragon/seasonal fairness scaffolded |
| Idle Engine | All README 5.6 topics below | Worker assignment, raw/refined/crafted materials, refining, crafting, timed production, Echo patrol counter and capped offline rewards wired; full queues/idle combat/simulation scaffolded |

## 5.1 Combat Engine — full catalogue
Momentum/Flow; action-chain variety; diminishing repeated actions; cooldown/reward bonuses; enemy aggression response; kill streaks/combo multipliers; positional combat (flanking, height, cover, knockback, facing, awareness); bleed rupture; freeze shatter; burn detonation; elemental reaction matrix; physical/fire/ice/lightning/corruption/true damage; armor/evasion/ward/barrier/dodge; resistances/penetration; reflect/thorns; active dodge/dash/parry/block/barrier; separate attack/cast/reload speed; cooldown recovery distinct from cooldown reduction; stun/slow/freeze/root/stagger/disarm with diminishing returns; threat/aggro; Safe/Overclock/Meltdown heat bands; wireless bandwidth; packet loss/latency keystone; encrypted gates; gate chaining/Firewall streaks; Swarm/Elite/Brute/Caster/Turret/Assassin/Commander; Patrol/Alert/Pursuit/Combat/Flee/Reinforce AI; Frenzied/Shielded/Corrupted/Vampiric affixes; threat targeting/adaptation/TTK; traps/energy fields/collapsing bridge/elevation drops; weather effects; SMG/Rifle/Shotgun/Launcher/Energy/Melee/Hybrid; ammo/charge/reload/heat; barrel/sight/magazine/module slots; projectile/attack/spell/area/DoT/channel tags; multishot/pierce/chain/echo; boss phases, arena/wave/duel/gimmick archetypes, counterplay, loot tables and historical-snapshot Paradox bosses.

**Status:** bridge combat, weapon archetypes with distinct damage/cadence/ammo/reload, elemental reactions (Plasma/Melt/Shatter), bleed/burn/freeze ticks, armor/evasion, dash, active pulse, heat bands, momentum, combo/streak rewards, enemy archetypes/affixes and two-phase sector boss are wired. Positional cover/flanking, full AI state machine, full hazard suite, weapon attachments, curses/auras, full crowd-control DR and historical Paradox boss generation remain scaffolded.

## 5.2 Build Engine — full catalogue
Six attributes with soft/hard caps, thresholds, unlocks and equipment requirements; interconnected passive tree; keystones/tradeoffs; nested clusters; specialization/Ascendancy trees; job/class active/passive trees; skill mastery; five saved loadouts; passive respec currency/rules; class-change rules; build prestige; active skills/support gems; Multishot/Pierce/Chain/Echo supports; gem quality to 20; awakened/alternate-quality/meta gems; socket colours/enchantments; on-crit/kill/hit/block/death triggers; curses; bandwidth-consuming auras; stances; skill/equipment tags; candidate 5x5 Neural Socket Grid with irregular Active Chips and adjacent Support Shards; Cyan/Magenta/Amber polarity; match/mismatch effects; heatsinks and heat-to-damage; corruption topology changes; Order/Glitch/Balanced alignment; implant calibration/wear; Mutation/Corruption tradeoffs; Relics/Artifacts; one active relic/run candidate; fragments/corruption.

**Status:** six attributes feed damage/crit/armor/evasion/bandwidth; jobs can be switched; weapon archetypes selected; five loadout slots are supported; research grants build power; spatial 5x5 chip placement checks orthogonal adjacency and matching polarity; implant calibration/wear, relic damage bonus, passive respec and job-point Barrier/Parry unlocks are wired. Full connected passive clusters, support-gem interactions, enchantments, implant wear consequences, respec economy and relic effects remain scaffolded.

## 5.3 Companion Engine — full catalogue
Tank/DPS/Support/Utility/Hybrid roles; owned roster; one-to-three active companions candidate; hero remains lead; Aggressive/Defensive/Passive/Manual AI; companion skill trees; candidate equipment slots; bonding/affinity/pair synergies/loyalty/sacrifice safeguards; V-Wedge/Broadside Line/Orbit Shield formations and mastery; Drone Sync Rate/morale/Reboot Pulse; Scout→Striker/Hunter/Sniper evolution; Attacker/Healer/Buffer/Recon/Siege/Shield drone types; weapons/modules/cores; nested evolution/merge branches; summon caps/bandwidth tiers; orbital laser platforms; spectral summons/Ghost Echo allies; enemy taming into cards/pilots/companions; historical-build Echo summons.

**Status:** recruitable Tank/DPS/Support companions attack/heal; Aggressive/Defensive/Passive/Manual modes change attack behaviour; V-Wedge/Broadside Line/Orbit Shield alter companion combat/support; sync, morale and bandwidth are tracked. Evolution trees, capture of weakened Elites, companion XP/levels, bonding and evolution are wired; companion equipment, affinity pair synergies, loyalty loss, sacrifice and Echo patrol combat remain scaffolded.

## 5.4 World Engine — full catalogue
Industrial/Alien/Orbital/Ruins/Biotech/City sectors; biome themes; Acid Rain/EMP Fog/Blackout Surge; day/night; resource nodes; hidden areas; procedural sectors; difficulty tiers I–III; sector evolution; world events; trading posts/inter-sector economy; lore codex; adaptive Sector Ecology; Sector Collapse; named tactic-learning Nemesis; Monster Cards/Bestiary fusion and permanent collection bonuses; tiers/hybrids/corruption/polarity; factions/reputation/recipes/cards/modules/services/conflicting interests; bounties/contracts; rival betrayal/Double-Cross Gates with delayed costs; corruption/map modifiers and danger/reward budgets; boss archetypes/phases/loot; dynamic weather/hazards; sector laws/time-dilated variants.

**Status:** sectors rotate biomes; Acid Rain/EMP Fog/Blackout Surge affect encounter conditions; world-state modifiers influence encounters/rewards; faction reputation counters, scrap trading, Elite bounties with kill progress/completion, bestiary discovery and Nemesis memory/adaptation update. Procedural sector layouts, ecology-driven spawn tables, Nemesis counter-build logic, faction services/trading and multi-step contracts remain scaffolded.

## 5.5 Progression Engine — full catalogue
Base Level/EXP/stat points; Job Level/Job EXP/Job Skill Points; job advancement/specialization; passive tree; incremental research; account-wide meta upgrades; achievements/milestones with 1/2/3-star tiers; challenges; discovery/codex; account unlock tree; Rebirth (Base/Job reset, Rebirth Essence, Echo snapshot); Sector Collapse (sector/research/outer progression reset, Chrono-Cores, ecology reset/transform, time-dilated runs/laws); Simulation Override (selective broad reset, Root Access Keys, rule rewrites); Ascension/Exaltation fourth-layer rule rewrites; Lineage/Legacy traits and points/caps/nodes/fusion odds; Paragon surviving Simulation Override; Paradox bosses from historical builds; Lineage Perks; build prestige; Hardcore permadeath; Ironman/Solo Self-Found; seasonal ladders/leaderboards.

**Status:** Base and Job XP/levels, stat/job points, achievement milestones, research, run Chronicle, Rebirth, Sector Collapse and gated Simulation Override are wired. Lineage nodes, simulation-mode selection, Ascension token exchange and Paragon/Root Key gates have first-pass actions; full Echo snapshots, rule rewrite selection, Lineage fusion, persistent Paragon tree and seasonal/Hardcore fairness remain scaffolded.

## 5.6 Idle Engine — full catalogue
Habitat/base modules; Raw→Refined→Crafted production; worker assignment/morale/tracks; Workshop/Refinery/Foundry specializations; idle research trees; crafting queues; automated implant calibration/stress tests; offline build simulation; idle combat/exploration/skill training; Ghost Echo patrols in cleared sectors (candidate cap three); Cross-Timeline Reactions; offline event log; capped return rewards; idle prestige; explainable anti-clock-manipulation reward bounds.

**Status:** workers generate raw/refined materials over time; manual refining/crafting and capped eight-hour offline return rewards are wired; up to three Echo patrol slots are tracked. Persistent multi-step production queues, specialization effects, idle combat/exploration, offline build simulation and anti-clock-tamper validation remain scaffolded.

## Sections 6–7 — Meta-systems and infrastructure
Chaos modifiers declared before a run; readable Anomalies with warnings/counterplay; Prophecy/Omen forecasts; Dynamic Modifier Engine (trigger, condition, target, effect, cost, duration, stack policy, priority, visibility); World State Matrix (peace/war/plague/prosperity/ruin/festival); Chaos Patrons/Greater Powers with obligations; Chronicle/Account Timeline; Dreamworld/Mirrorverse parallel rules/currency/save boundaries (**deferred until main game stable**); System Fusion after contracts mature; Ascension/Exaltation integration; Entropy/Decay with investment protection; Standard/Hardcore/Ironman/Chaos/Dream/Ascended modes.

Infrastructure: data-driven definitions; stable-ID/version System Registry; schemas/migrations; resources/dependencies/capabilities/producers/consumers; typed sparse Interaction Matrix; deterministic stacking/order/cost/power budgets; seeded RNG; automated build/encounter/economy/pacing/regression/save-load/migration/performance tests; Progressive Disclosure Master Tree; Combo Codex; compatibility validation; developer inspectors/reports.

**Status:** catalogue, deterministic PRNG, local save, basic unlock tracking, declared Chaos selection with encounter/reward effects, Omen, Patron boon/obligation record, versioned registry, interaction contracts and Chronicle are present. Save migrations, fully typed interaction resolution, compatibility validation, developer inspectors, seeded batch simulation and comprehensive automated tests remain scaffolded.

## Design boundaries
- Hero remains visible lead; companions support the hero.
- Forward bridge-running gate/combat loop remains primary, not a menu-first idle game.
- Optional rewarded ads only; no forced mid-run ads.
- No accidental premium spending or destructive consumption.
- Dreamworld/Mirrorverse and system fusion deferred until the primary game is stable.
- Hardcore/leaderboard fairness requires review before activation.
- Do not import Tertistopia-only rules (including edge-only board adjacency) without an Ads Game decision.
- Prototype numbers, capacities and formulas are placeholders, not balance approvals.

## Verification
This pass has not been Unity-built, Android-packaged or device-tested. `web/tests.html` and `web/js/engine-tests.js` contain 32 smoke checks across the six engine APIs. They have not yet been executed in a browser or CI run. The game and tests must be run on browser and Android before they can be called verified. Status labels are intentionally conservative.