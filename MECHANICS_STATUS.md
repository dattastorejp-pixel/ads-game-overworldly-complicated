# Mechanics Status — Overworldly Complicated

Branch: feature/full-mechanics-pass

This is the requested breadth-first implementation pass. The new mobile web game shell is an additional implementation surface; existing Unity source and both prototype files are untouched. A mechanic appearing in the catalogue does not mean it is fully implemented.

## Status meanings
- **Wired (prototype):** usable first-pass behaviour exists in the bridge runner or its panels.
- **Scaffolded:** definition, state hook, or UI surface exists; full rules, balance, persistence and tests remain.
- **Registered:** present in the data catalogue but not meaningfully simulated yet.
- **Deferred:** deliberately held back until the main game is stable.

## Six engines

| Engine | Coverage | First-pass runtime status |
|---|---|---|
| Combat Engine | All README 5.1 topics below | Bridge, gates, squad attacks, enemy waves, boss health, dash, pulse skill and basic rewards wired; advanced combat scaffolded |
| Build Engine | All README 5.2 topics below | Six attributes/jobs and three upgrade hooks wired; full build calculations scaffolded |
| Companion Engine | All README 5.3 topics below | Recruitable roster, visible squad and hero lead wired; AI/formation/evolution/bonding/capture scaffolded |
| World Engine | All README 5.4 topics below | Sector rotation, weather trigger, bounty hook and world-state field scaffolded; ecology/factions/Nemesis/bestiary registered |
| Progression Engine | All README 5.5 topics below | EXP/levels, credits, cores, sector clears, run history and prototype Rebirth wired; remaining progression scaffolded |
| Idle Engine | All README 5.6 topics below | Habitat collection hook wired; production/workers/queues/offline simulation registered and scaffolded |

## 5.1 Combat Engine — full catalogue
Momentum/Flow; action-chain variety; diminishing repeated actions; cooldown/reward bonuses; enemy aggression response; kill streaks/combo multipliers; positional combat (flanking, height, cover, knockback, facing, awareness); bleed rupture; freeze shatter; burn detonation; elemental reaction matrix; physical/fire/ice/lightning/corruption/true damage; armor/evasion/ward/barrier/dodge; resistances/penetration; reflect/thorns; active dodge/dash/parry/block/barrier; separate attack/cast/reload speed; cooldown recovery distinct from cooldown reduction; stun/slow/freeze/root/stagger/disarm with diminishing returns; threat/aggro; Safe/Overclock/Meltdown heat bands; wireless bandwidth; packet loss/latency keystone; encrypted gates; gate chaining/Firewall streaks; Swarm/Elite/Brute/Caster/Turret/Assassin/Commander; Patrol/Alert/Pursuit/Combat/Flee/Reinforce AI; Frenzied/Shielded/Corrupted/Vampiric affixes; threat targeting/adaptation/TTK; traps/energy fields/collapsing bridge/elevation drops; weather effects; SMG/Rifle/Shotgun/Launcher/Energy/Melee/Hybrid; ammo/charge/reload/heat; barrel/sight/magazine/module slots; projectile/attack/spell/area/DoT/channel tags; multishot/pierce/chain/echo; boss phases, arena/wave/duel/gimmick archetypes, counterplay, loot tables and historical-snapshot Paradox bosses.

**Status:** basic bridge combat wired. Advanced damage/status rules, positional tactics, weapon modding, AI state machine, enemy affixes, hazards, reactions and historical bosses registered/scaffolded.

## 5.2 Build Engine — full catalogue
Six attributes with soft/hard caps, thresholds, unlocks and equipment requirements; interconnected passive tree; keystones/tradeoffs; nested clusters; specialization/Ascendancy trees; job/class active/passive trees; skill mastery; five saved loadouts; passive respec currency/rules; class-change rules; build prestige; active skills/support gems; Multishot/Pierce/Chain/Echo supports; gem quality to 20; awakened/alternate-quality/meta gems; socket colours/enchantments; on-crit/kill/hit/block/death triggers; curses; bandwidth-consuming auras; stances; skill/equipment tags; candidate 5x5 Neural Socket Grid with irregular Active Chips and adjacent Support Shards; Cyan/Magenta/Amber polarity; match/mismatch effects; heatsinks and heat-to-damage; corruption topology changes; Order/Glitch/Balanced alignment; implant calibration/wear; Mutation/Corruption tradeoffs; Relics/Artifacts; one active relic/run candidate; fragments/corruption.

**Status:** attribute/job definitions and upgrade hooks wired; passive/job/gem/neural-grid/implant/relic rule execution scaffolded.

## 5.3 Companion Engine — full catalogue
Tank/DPS/Support/Utility/Hybrid roles; owned roster; one-to-three active companions candidate; hero remains lead; Aggressive/Defensive/Passive/Manual AI; companion skill trees; candidate equipment slots; bonding/affinity/pair synergies/loyalty/sacrifice safeguards; V-Wedge/Broadside Line/Orbit Shield formations and mastery; Drone Sync Rate/morale/Reboot Pulse; Scout→Striker/Hunter/Sniper evolution; Attacker/Healer/Buffer/Recon/Siege/Shield drone types; weapons/modules/cores; nested evolution/merge branches; summon caps/bandwidth tiers; orbital laser platforms; spectral summons/Ghost Echo allies; enemy taming into cards/pilots/companions; historical-build Echo summons.

**Status:** roster recruitment, visible squad and hero lead wired; tactical AI, formation bonuses, evolution, capture, bonding and Echo mechanics scaffolded.

## 5.4 World Engine — full catalogue
Industrial/Alien/Orbital/Ruins/Biotech/City sectors; biome themes; Acid Rain/EMP Fog/Blackout Surge; day/night; resource nodes; hidden areas; procedural sectors; difficulty tiers I–III; sector evolution; world events; trading posts/inter-sector economy; lore codex; adaptive Sector Ecology; Sector Collapse; named tactic-learning Nemesis; Monster Cards/Bestiary fusion and permanent collection bonuses; tiers/hybrids/corruption/polarity; factions/reputation/recipes/cards/modules/services/conflicting interests; bounties/contracts; rival betrayal/Double-Cross Gates with delayed costs; corruption/map modifiers and danger/reward budgets; boss archetypes/phases/loot; dynamic weather/hazards; sector laws/time-dilated variants.

**Status:** sector progression, weather trigger, bounty reward and world-state field scaffolded; procedural generation, ecology, Nemesis memory, faction economy, bestiary and contract depth registered.

## 5.5 Progression Engine — full catalogue
Base Level/EXP/stat points; Job Level/Job EXP/Job Skill Points; job advancement/specialization; passive tree; incremental research; account-wide meta upgrades; achievements/milestones with 1/2/3-star tiers; challenges; discovery/codex; account unlock tree; Rebirth (Base/Job reset, Rebirth Essence, Echo snapshot); Sector Collapse (sector/research/outer progression reset, Chrono-Cores, ecology reset/transform, time-dilated runs/laws); Simulation Override (selective broad reset, Root Access Keys, rule rewrites); Ascension/Exaltation fourth-layer rule rewrites; Lineage/Legacy traits and points/caps/nodes/fusion odds; Paragon surviving Simulation Override; Paradox bosses from historical builds; Lineage Perks; build prestige; Hardcore permadeath; Ironman/Solo Self-Found; seasonal ladders/leaderboards.

**Status:** Base XP/level, run rewards, sector clear, run history and prototype Rebirth wired; Job progression, research, layered prestige, Lineage/Paragon, seasonal modes and fairness safeguards scaffolded.

## 5.6 Idle Engine — full catalogue
Habitat/base modules; Raw→Refined→Crafted production; worker assignment/morale/tracks; Workshop/Refinery/Foundry specializations; idle research trees; crafting queues; automated implant calibration/stress tests; offline build simulation; idle combat/exploration/skill training; Ghost Echo patrols in cleared sectors (candidate cap three); Cross-Timeline Reactions; offline event log; capped return rewards; idle prestige; explainable anti-clock-manipulation reward bounds.

**Status:** manual habitat collection and resource fields wired; persistent production timers, worker assignment, queues and offline reward calculation scaffolded.

## Sections 6–7 — Meta-systems and infrastructure
Chaos modifiers declared before a run; readable Anomalies with warnings/counterplay; Prophecy/Omen forecasts; Dynamic Modifier Engine (trigger, condition, target, effect, cost, duration, stack policy, priority, visibility); World State Matrix (peace/war/plague/prosperity/ruin/festival); Chaos Patrons/Greater Powers with obligations; Chronicle/Account Timeline; Dreamworld/Mirrorverse parallel rules/currency/save boundaries (**deferred until main game stable**); System Fusion after contracts mature; Ascension/Exaltation integration; Entropy/Decay with investment protection; Standard/Hardcore/Ironman/Chaos/Dream/Ascended modes.

Infrastructure: data-driven definitions; stable-ID/version System Registry; schemas/migrations; resources/dependencies/capabilities/producers/consumers; typed sparse Interaction Matrix; deterministic stacking/order/cost/power budgets; seeded RNG; automated build/encounter/economy/pacing/regression/save-load/migration/performance tests; Progressive Disclosure Master Tree; Combo Codex; compatibility validation; developer inspectors/reports.

**Status:** catalogue, deterministic PRNG, local save, basic unlock tracking, declared Chaos selection, Omen and registry UI present. Full typed contracts, migrations, simulation harness, compatibility validation, inspectors and comprehensive automated tests remain scaffolded.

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
This pass has not been Unity-built, Android-packaged or device-tested. The browser implementation must be run and tested before it can be called verified. Status labels are intentionally conservative.