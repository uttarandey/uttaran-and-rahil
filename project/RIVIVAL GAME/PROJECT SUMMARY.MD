RIVAL — Complete Game Summary and Production Design Document
> **Document status:** Proposed design specification, not evidence of an existing implementation.  
> **Version:** 1.0 planning baseline — 2026-12-03.  
> **Primary authority:** This document defines the intended product. `RIVAL PROJECT CHECKLIST.md` tracks verified implementation.  
> **Change policy:** Any change to a locked MVP rule requires a documented decision, an update to both files, and matching tests. Never silently reinterpret a rule.
---
1. Project Identity
Game name: RIVAL
Tagline: Every Victory Teaches Your Enemy.
Genre: Isometric 1v1 action-strategy with lightweight RTS unit deployment and adaptive AI.
Primary platform: Android, touch-first; PC is the initial development/test environment, not the initial public platform.
Future platforms: iOS; Steam/PC only after gameplay-market validation.
Orientation: Landscape, locked for Release 1.0 unless usability tests explicitly overturn this decision.
Technology: The current ARM64 Android prototype uses .NET 10 for Android with native Canvas drawing. Windows and Android share C# game logic. The Unity LTS and Universal Render Pipeline project remains available for future 3D work. Its license is unnecessary for the current Android build.
Connectivity: Offline-first; every core match, campaign encounter, rivalry memory update, and progress save works without network.
Target devices: Mid-range Android phones initially; performance on lower-end Android is a testing objective, not a verified guarantee.
Audience: Players who enjoy short tactical combat, AI opponents, strategy counterplay, and compact competitive sessions.
Target market: India first for soft launch; global audience later. This is a planning decision, not validated market demand.
Visual direction: Stylized 3D/isometric, strong cyan/blue player faction versus red/coral rival faction, readable silhouettes, restrained VFX.
Playtest 0.1.1 uses vector artwork for the raised arena, crystal cores and armored units. Team emblems and node indicators supplement the faction colors. Production 3D art and phone readability tests remain open.
Business model: Free-to-play with cosmetic-first optional purchases; monetization implementation is a release-scope gate, not permission for pay-to-win.
Project phase: Offline playtest 0.3.0 (6), 18 December 2026. The native .NET build passed an in-place OnePlus upgrade. A separate Android trial completed the guided duel, interruption checks and three matches with verified rewards and scouting. See [P09 evidence](docs/P09.md). The Unity project has passed reference compilation only.
Trial balance values for the first playtest were approved on 2026-12-18. They live in `Assets/_RIVAL/Scripts/Simulation/Rules.cs`. No locked release rule has changed.
The current rival uses a simple rule for the first deployment. Out of the last 12 observed openings, a lane needs at least two thirds of observations with a minimum of four samples. VEX then favors that lane on a 70% roll and otherwise draws a lane uniformly. The three full tactical policies, broader player profile and production art remain planned.
1.1 One-line concept
RIVAL is a three-minute arena strategy game where a persistent AI opponent tracks the player's actual tactical habits, changes its plans within fair information limits, and challenges the player to outsmart its predictions.
1.2 Core player fantasy
The opponent knows how you used to play; you have to develop new tactics to defeat it again.
1.3 Non-negotiable promise
The rival's adaptation derives from observed match evidence, not a hidden unfair advantage.
Players can recognize and understand meaningful adaptation through the match itself and post-match evidence.
The game remains enjoyable without cloud inference, multiplayer, account login, or internet connectivity.
The AI can make mistakes, have uncertainty, and lose legitimately.
Every claim that a rival "learned" something must be traceable to recorded player events.
---
2. Scope and Product Boundaries
2.1 Release 1.0 (production MVP, not a throwaway prototype)
Must ship as a cohesive, polished, testable, offline Android single-player game containing:
Five mirrored three-lane arenas unlock at pilot levels 1 through 5. Practice allows all five from the start.
One playable Commander, Vanguard, with movement, basic attack, one active skill, an ultimate, and a command pulse.
Six deployable units: Assault Drone, Titan Mech, Railgun Sniper, Repair Drone, Phantom Striker, EMP Engineer.
Five opponents share a local player profile. VEX-01 balances plans, Krait rushes, Bastion counters, Nyx flanks and Oracle favors node control. All use the same three tactical policies and identical combat rules.
Three-minute matches and a deterministic match outcome evaluator.
Player-specific adaptive behavior memory and fair counterstrategy selection.
A 10–15-encounter introductory campaign with tutorial and designed adaptation milestones.
Endless duels with auto rotation and manual rematches.
Battle loadout, profile, rival memory, match recap, settings, tutorial, and privacy/data screens.
Reliable local saves with schema versioning, backup, corruption recovery, and settings persistence.
An event contract for analytics and crash reporting; integrate approved providers for production when privacy/consent requirements are met.
Accessibility fundamentals, on-device performance QA, release signing, store materials, and publishing readiness checks.
2.2 Prototype prior to Release 1.0
The earlier engineering prototype may use placeholder art and omit progression and monetization. It proves three-minute combat, touch controls, persisted memory, and distinguishable adaptive counterplay. It is not called a completed public MVP.
2.3 Not in Release 1.0
Real-time PvP, cooperative multiplayer, guilds, chat, social feeds.
Large language models, remote prompts to decide every AI action, expensive model training or live cloud dependency.
Fully autonomous self-modifying code or unconstrained reinforcement learning on user devices.
Five-rival campaign, six narrative chapters, voice acting, elaborate cinematic cutscenes.
Cross-device account sync, cloud saves, online leaderboard, ghost rival sharing, tournaments.
Random paid loot boxes, paid competitive stat bonuses, forced ads during active matches.
More than five arenas, additional Commanders or a broader unit roster unless separately approved.
2.4 Post-1.0 roadmap (ideas only, not implementation promises)
Possible extensions include more Commanders, seasonal AI championships, further arenas, narrated chapters, replay sharing, ghost challenges, cloud saves and a PC release.
---
3. High-Level Game Loop
Boot game and load local profile and VEX memory safely.
Choose campaign encounter or endless rematch.
Review Vanguard, six-unit loadout, VEX's personality, and arena information.
Enter a 3:00 match with five starting energy.
Move Commander, capture energy nodes, spend energy to deploy units, use tactical skills, defend own core, and attack rival core.
VEX chooses legal actions based on the live visible battlefield, its strategic personality, and persisted player tendency estimates.
Match ends through core destruction or timer scoring.
Record and validate gameplay events and match outcome.
Update persistent rival memory using only legitimate observations; explain evidence-based adaptations.
Award safe, non-pay-to-win progression; show battle recap and next challenge.
Repeat with a rival whose policy is influenced by accumulated history.
3.1 Session targets
Core match length: 180 seconds, excluding loading, pause, or results.
Desired time from home screen to gameplay: a few taps, subject to testing.
Never force a waiting timer to start the next match.
---
4. Exact Match Rules (Release 1.0 initial balance)
These numbers are locked initial design constants, not playtested final balance. Store in data configuration and test with automated simulations before adjusting them.
4.1 Arena
The Nexus is the baseline arena. Sunforge widens the spacing between nodes. Frostline bends the outer routes. Riftworks and Nightfall rotate a disabled node every 18 and 12 seconds respectively. See docs/Rivals.md and Simulation/Circuit.cs for the rules.
Mirrored left/right bases; three horizontal lanes: north, center, south. UI should use north/center/south consistently; do not mix player-facing camera-relative left/right with map coordinates.
Each lane contains one capturable energy node at the central contested area.
Each faction owns one main core/base at opposite ends.
Terrain includes fixed non-traversable obstacles; no randomly generated layouts in Release 1.0.
Deployment zones must be visible, faction-bounded, and validated by simulation.
Core, nodes, terrain, and spawn points should use editor-authored map data; never embed map coordinates inside unrelated UI scripts.
4.2 Starting state
Match starts with timer 180 seconds.
Both cores start at 1000 HP (initial tuning value).
Both players start with 5 energy; energy storage cap 10.
Base regeneration 1 energy every 3 seconds.
Each controlled node boosts that faction's base energy regeneration by 15%, additive up to 45%; node bonuses apply from the next simulation tick.
Last 30 seconds: base regeneration multiplier 1.5x before applying node bonuses.
All simulation calculations use consistent monotonic simulation time; never use device wall-clock time to determine combat outcomes.
Both factions obey the same resource budget and deployment restrictions.
4.3 Victory, loss, and timer resolution
Destroy enemy core: immediate win for surviving faction.
If both cores reach zero on the same simulation tick: draw.
At 0:00 with intact cores, compute each faction's score: 50% remaining-core-health percentage + 35% node-control score + 15% combat score.
Node-control score = proportion of cumulative node-control time held by that faction across the 3 nodes; contested/neutral time awards neither faction.
Combat score = normalized enemy unit damage dealt, capped at the same configured reference target for both factions. Damage to cores is reflected through core health, not double-counted as combat score.
Higher score wins; exactly equal score is a draw. No unbounded overtime in Release 1.0.
Player disconnects from app or backgrounds without an explicit pause: pause local match, then restore if app survives; on process death load a valid checkpoint if supported, otherwise show an honest interrupted-match recovery flow without awarding a false result.
A manual quit is recorded as abandoned, not silently counted as a normal tactical defeat for VEX learning.
4.4 Capture rules
A node is captured by maintaining qualifying faction presence inside its capture radius while no opposing qualifying presence contests it.
Capture times are 5 continuous uncontested seconds on The Nexus and Sunforge, 6 on Frostline and Riftworks, and 7 on Nightfall.
A contest, empty zone or shutdown resets unfinished capture. The existing owner remains until a full takeover. Sleeping nodes grant neither energy nor score.
Commander and designated eligible units contribute presence; this must be explicitly listed in unit data.
Ownership changes must be deterministic and logged.
A tied/captured/neutral node never simultaneously belongs to two factions.
4.5 Deployment and loadout
Vanguard player equips exactly six permitted unit types for Release 1.0 (later loadout customization may offer alternative choices).
Three deployable cards visible at a time; using one cycles to next available card according to a deterministic deck order.
Units spawn only inside an authorized deployment zone and only when sufficient energy is available.
Failed deployment cannot deduct energy.
A single gameplay action must not spawn duplicate units or double-charge energy.
No unit upgrades obtained through purchase may increase ranked-like competitive power.
4.6 Energy costs and roles
Unit	Cost	Role	Intended counter	Intended weakness
Assault Drone	2	Fast early pressure/capture	Slow unsupported economy play	Area attacks, fortified defense
Titan Mech	6	Durable siege unit	Light frontline, exposed core	EMP and anti-armor
Railgun Sniper	4	Single-target ranged damage	Titan and isolated heavy units	Flanking fast units
Repair Drone	3	Support healing	Attrition attacks	Focus fire / burst
Phantom Striker	4	Fast flank	Exposed ranged backline	Detection / close defense
EMP Engineer	3	Disable mechanical abilities	Mechanized heavy tactics	Fragile front line
Actual health, damage, movement, attack ranges, cooldowns, targeting, and unit caps must be configured, simulated, and approved before being treated as final. Do not invent final values without documenting the balancing decision.
4.7 Match phases
0:00–0:20: opening; tutorial prompts only where necessary.
0:20–1:00: expansion and first node contests.
1:00–1:45: counterplay; rival has enough observations to alter tactics.
1:45–2:30: escalation through accrued resources; avoid unannounced stat buffs.
2:30–3:00: final clash with explicitly displayed 1.5x base regeneration.
Phases are presentation and design pacing targets, not rigid scripted action sequences.
---
5. Commander — Vanguard
5.1 Controls
Left virtual joystick: move Vanguard. Playtest 0.1.2 centers the stick at first touch, follows screen direction, supports fine positioning with short drags and stops on release. A short OnePlus Nord CE4 test verified straight movement and stopping. Sensitivity remains adjustable during playtesting.
Auto basic attack targets nearby valid enemies; manual priority target via tap where practical.
One prominent active-skill button.
Ultimate button appears charged and usable when enough charge accumulated.
Command Pulse button changes nearby allies' focus/retreat directive; exact command interface requires a usability test before locking.
Unit cards have large touch targets; selecting a card then tapping a legal zone deploys a unit.
No simultaneous three-finger gestures or precision pixel targeting required.
Every action must provide visual feedback and clear invalid-action reason.
5.2 Initial abilities
Basic Attack: close-range weapon hit with auto-target assistance; gameplay stats remain data-driven.
Active Skill — Dash Strike: short movement burst that deals damage at its destination.
Ultimate — Overdrive: temporary Vanguard combat boost charged through legitimate combat actions; avoid one-button guaranteed base destruction.
Command Pulse — Rally/Retreat: selected mode issues a brief order to allied units in radius, subject to cooldown.
Vanguard death: respawn after a configurable delay and no free energy/health resource advantage; ensure neither faction gains an impossible instant-win exploit.
5.3 Input and accessibility
Safe-area handling, scalable buttons, color-blind differentiation, optional haptics, and customizable SFX/music volume.
Aim assists may improve touch feel but must not see hidden enemies.
Show indicators for cooldown, missing energy, capture contest, skill unavailable, and invalid zone.
---
6. Unit Combat AI and Simulation
Units follow deterministic, readable lane objectives unless redirected by legal command pulses.
Prioritize nearby threats based on unit role; avoid oscillating targets every frame.
Separate navigation, target selection, attack resolution, and animation presentation.
Resolve simultaneous attacks consistently with defined tick ordering.
Enforce unit caps, cooldowns, energy costs, targeting legality, and no friendly-fire unless explicitly introduced.
Health is clamped to [0,max], healing cannot resurrect destroyed units, and object pooling must not retain stale combat state.
Navigation failures must recover (reroute or return to legal point) rather than stall matches forever.
Simulations and automated bots should run without graphical rendering for deterministic balance testing.
---
7. The Adaptive AI — Core Unique System
7.1 Design principle
Each opponent combines statistical estimates with utility scores. All share up to 12 recent completed regular duel summaries and 12 actual openings. Practice starts fresh. A half-second delayed public snapshot guides decisions. No opponent receives hidden inputs or a combat bonus. See docs/Rivals.md.
7.2 Required observed features
Opening attack lane distribution: north/center/south.
First deployed unit type and composition distribution.
Fraction of energy spent on heavy units.
Early attack tendency and timing of first meaningful attack.
Node capture prioritization.
Commander positioning / dives into enemy territory.
Defensive versus offensive army deployment proportions.
Use of Rally versus Retreat.
Other features may be added only with event availability, justified utility, tests, and player privacy review.
7.3 Four-stage pipeline
Event observation: combat simulation produces timestamped, validated events.
Profile update: feature extractor aggregates legitimate player actions; sample sizes, recency decay, and smoothing prevent overconfidence.
Plan selection: VEX scores rush, balanced control, or defensive counterattack using profile beliefs, visible state, uncertainty, and identity preferences.
Tactical execution: VEX spends legal energy, deploys units, and executes target/capture/defend decisions using the same rules as the player.
7.4 Exact fairness constraints
VEX may access its own game state, globally visible public game state, and observations that could legitimately be perceived with its units/vision.
VEX must not use player touch events, hidden queued moves, unrevealed hand order, RNG outcomes in advance, private save fields, or hidden unit positions.
Long-term player tendency features derived from completed past matches are permitted, and must be disclosed as part of the rival mechanic.
VEX cannot create units without energy, shorten cooldowns, or receive invisible resource multipliers.
It must remain capable of choosing a suboptimal response due to uncertainty, tactical tradeoffs, or bounded strategy exploration.
Adaptation can influence strategy between matches; in-match reactions must follow observed events and resource constraints.
It should never permanently hard-lock a strategy based on a small sample.
7.5 Learning update rules
Keep match event facts distinct from inferred tendencies.
Apply smoothed frequency estimates; persist counts/sample windows, not only a single percentage.
Put a configurable minimum effective sample threshold before a counter is described as high-confidence.
Give recent matches greater weight but preserve a bounded historic signal.
Log chosen counterstrategy, eligible observations, confidence, and alternative scores in a developer-only trace.
Update persistent learning after validated match completion; abandoned/corrupted sessions are excluded.
Profiles can be reset deliberately with double confirmation; a Fresh Rival training option should avoid altering primary VEX history.
7.6 Example adaptation
If the player attacks north in eight of ten completed matches, VEX should increase the weight of defending/scouting north without guaranteed certainty. If the player changes openings, its belief should adjust gradually. The post-match recap may say “VEX prepared for your frequent north opening” only when strategy-selection logs actually support it.
7.7 Adaptive AI acceptance standard
Repeated fixed opening causes a statistically measurable change in VEX's opening response distribution versus a clean-profile baseline.
Under a switch in player behavior, estimated tendencies move in the new direction within a test window.
Identical deterministic seed, config, profile, and event sequence reproduces the same decisions.
AI action logs contain no illegal ability, energy, visibility, or cooldown usage.
Human testers can identify adaptation without being told which AI variant they played against.
The game does not claim “machine learning” or “neural AI” beyond what is actually implemented.
---
8. Rival Personality and Campaign
8.1 Release 1.0 rival
VEX-01: calculated, adaptive nemesis. Three initial plans: early rush, center/resource control, defensive counterattack. Its identity is stable; plans vary based on evidence.
8.2 Introductory campaign structure (10–15 encounters)
Encounters 1–3: movement, deployment, energy, first win, first memory notification.
Encounters 4–6: explain lane choice, counters, unit composition; introduce readable adaptation.
Encounters 7–10: challenge changing strategy, protecting nodes, responding to defended opening.
Encounters 11–15 (if shipped): VEX mastery battles, clear closure, and unlock endless rematch.
Encounters must be authored with explicit learning goals; the same real rules apply unless the tutorial clearly signals handicaps.
No claim that VEX has learned a pattern before sufficient evidence exists.
8.3 Story seed
Year 2189. Humanity's combat intelligence network fractured. In the Arena Protocol, a human Commander meets VEX-01, which develops a tactical model through repeated encounters. Story is conveyed through short, non-blocking transmission lines and chapter cards, not costly cutscenes.
8.4 Post-1.0 narrative and rivals
Additional long-form campaign chapters — First Contact, Rival Network, Counterwar, Mirror Protocol, Final Rival, Endless Rivalry — are future vision only. Do not generate them as if they are approved Release 1.0 content.
---
9. Game Modes
Release 1.0
Campaign: sequential authored encounters, replayable, local progression.
Endless Rival: 3-minute rematches with persistent VEX profile.
Training: sandbox with fresh/disposable memory; does not corrupt main rival profile or award exploitable progression.
Planned later
Daily challenge and offline weekly tournament.
Server-verified ranked leaderboards and social sharing.
Ghost rival challenge using opt-in anonymized strategies.
PvP only if independent product validation supports it.
---
10. Player Profile, Progression and Economy
10.1 Player profile
Local opaque player ID, display name (optional), campaign progress, matches played, win/loss/draw/abandoned breakdown, preferred Commander, accessible settings.
Rival-specific wins/losses and observed adaptation, without displaying invented AI emotions.
10.2 Release 1.0 rewards
Mastery XP for completed matches and campaign encounters.
Tech Credits as one soft currency for non-competitive cosmetic unlocks and optional UI customization.
Playtest scope update, 2026-12-18. The requested offline shop and currencies introduce earned Prisms as a second currency alongside Tech Credits. Victory, draw and defeat award 120/90/60 credits, 3/2/1 Prisms and 100/75/50 Mastery XP respectively. Each 300 XP grants a level. These are trial values. Existing completed duels count. Practice and abandoned matches earn nothing. The catalog contains six Vanguard finishes and six emblems, including the two defaults. Cosmetic choices never alter combat. See `docs/Lobby.md` and `Economy.cs`. No paid currency, ads or transactions are enabled.
Cosmetic customization only; no paid combat upgrades.
Do not grant duplicate first-clear awards after replay.
No daily reward, shop economy, or in-app purchase is required to validate the first playable prototype; public release scope requires a separate approved monetization decision.
10.3 Sidegrades (future or carefully balanced)
Commander ability variants may be introduced after balancing, with fixed power budget and no premium advantage. Ranked/verified events should use the same competitive rules for all players.
10.4 Monetization policy
The 18 December 2026 [release audit](docs/PlayReadiness.md) defines the P09 acceptance tests. Save schema 4 reserves a pilot-specific duel ID. A complete result commits outcome, rewards and scouting together. An interrupted match without a completed result earns nothing. P10 prepares the Play build and owner declarations. P11 proposes testing one optional, permanent armor and emblem pack through Google Play Billing for the India-first launch. Existing cosmetics stay earnable and combat remains equal. No price, product, SDK, payment or publishing action has been approved or activated by this plan.
Cosmetic purchases, optional thematic bundles, or a separate premium version are potential approaches.
Rewarded advertising may only grant cosmetic/quality-of-life benefits and only on verified completion callback.
Interstitials, if approved, may appear only outside live combat with frequency caps and consent compliance.
Any ad/service outage must leave offline battles playable.
No gambling, cash-out, paid randomized loot boxes, or hidden pay-to-win.
Exact SKU prices and ad frequency are TBD pending testing and compliance review; do not fabricate a final product configuration.
---
11. Main Screens and UX
Boot/Splash: initialize config, safe local save recovery, optional services; show actionable errors.
Home: RIVAL branding; Battle VEX primary CTA; current VEX status; Campaign, Commanders, Rival Memory, Profile, Settings.
Playtest 0.3.0 offers Play, Practice, Guided Duel, Rivals & Maps, Shop, Profile, Armory, Rival Memory, How to Play, reward details and control settings. The skippable lesson uses a stationary target, real input and an untimed center capture. Neither practice mode updates history or pays rewards. The campaign remains planned.
Campaign: encounter list, progress, replay, unlock reasons.
Pre-Match: Vanguard, six-unit list, selected mode, arena, preview of key mechanics; Play.
Battle: clear arena view, timer, energy, own/rival core HP, 3 nodes, 3-card hand, Commander ability buttons, pause.
Pause: resume, settings, restart (with confirmation), abandon (clearly labeled); simulation stops.
Result: victory/defeat/draw/abandoned, elapsed time, key battle events, rewards, memory update explanation, Replay/Home.
Rival Memory: actual observed tendencies with sample count, confidence labels, and latest verified strategic adjustment.
Commander/Loadout: Vanguard abilities, unit details, locked future content only if meaningful (no dead buttons).
Profile: local display name, stats, progress, reset options.
Settings: music/SFX volume, vibration, control settings, graphics quality, accessibility, language if supported, privacy, contact, progress reset.
Privacy/About: distinguish offline data, optional analytics/crash/ad services, consent choices and their effect.
11.1 UI quality rules
No controls outside safe areas or over battle-critical content.
Minimum comfortable touch target around 44–48 logical px/dp-equivalent, adjusted for Unity's Canvas scaling and actual device testing.
Scalable UI for aspect ratios and text size; avoid tiny unreadable troop cards.
High-contrast faction markers beyond red-versus-blue alone.
Reduced motion / effects options if feasible; no required audio-only cues.
No placeholder screen or disabled mock control presented as production-ready.
---
12. Local Save and Data Contract
Save separate versioned records for profile, settings, campaign, VEX memory, active match checkpoint (if supported), and content/config version. Required fields:
```json
{
  "schemaVersion": 1,
  "playerId": "local-generated-opaque-id",
  "campaign": { "highestUnlockedEncounter": 1, "completedIds": [] },
  "record": { "wins": 0, "losses": 0, "draws": 0, "abandoned": 0 },
  "vexProfile": { "profileVersion": 1, "completedMatchesObserved": 0, "openingLaneCounts": { "north": 0, "center": 0, "south": 0 }, "strategyHistory": [] },
  "settings": { "musicVolume": 0.7, "sfxVolume": 0.8, "vibration": true },
  "lastSavedUtc": "2026-12-03T00:00:00Z"
}
```
This is a shape example, not a finalized serialization format. Replace timestamp and generated ID at runtime; never ship the sample as a real profile.
Save rules
Atomic writes where supported; verify checksum or validated schema and keep last known good backup.
Save after finalized match/memory update, settings changes, unlocked content, and app pause.
Older schemas migrate explicitly with tests, preserving valid player history.
Corrupted saves show recover/backup/new-profile choices rather than silent deletion.
Decline unsupported future versions safely; do not overwrite newer data with old clients.
All private behavior records stay on device unless user consent and a documented online feature expressly require otherwise.
Deleting local data removes local behavior profile, profile data, and backups, subject to clear confirmation.
---
13. Analytics, Crash Reporting, Privacy and Security
13.1 Event contract
Suggested events: `app_open`, `tutorial_start`, `tutorial_complete`, `match_start`, `match_end`, `match_abandon`, `unit_deployed`, `node_captured`, `commander_skill_used`, `rival_strategy_selected`, `rival_memory_updated`, `rival_counter_detected`, `campaign_encounter_completed`, `save_recovery`, `settings_changed`, `ad_requested`, `ad_reward_earned`, `app_error`.
High-frequency combat events are recorded locally for match logic; do not send every frame/action to remote analytics.
Telemetry must not include player names, raw touch traces, or full private strategy histories unnecessarily.
Analytics are optional for gameplay; device privacy choices and platform requirements take precedence.
Crash reporting removes personal data and credentials from payloads.
13.2 Backend boundary
Define replaceable interfaces for analytics, crash reporting, purchases, remote config, authentication, and cloud sync. Do not implement online dependencies solely because interfaces exist. If services fail or are disabled, core combat and local saving continue.
13.3 Security
Local progress is not inherently cheat-resistant; never trust client-only match results for future public leaderboards.
Never embed production secrets or private keys in the client/repository.
Remote-configured balance updates require versioning and compatibility checks.
Public reporting must not claim secure anti-cheat until validated.
---
14. Art, Animation and Sound
Use cohesive original or properly licensed assets; no unauthorized copies of other game IP.
Arena readability is more important than high poly count.
Faction silhouettes and unit classes identifiable on a small screen.
MVP visuals: one sci-fi arena, Vanguard, six unit families, VEX avatar, base/core, nodes, HUD, basic particle effects.
Animation states: idle, move, attack, hit, death, respawn, capture, deploy, ability, core destruction.
Sound: menu taps, energy gain/spend, capture start/complete/contested, deployment, unit hits, ability, victory/defeat, VEX adaptation reveal.
Music is optional during offline play and can be muted.
Rival dialogue is curated and triggered by verified states; no fabricated claims of psychological knowledge.
---
15. Determinism, Testing and Balance
15.1 Automated tests
Config validation: all units, loadouts, costs, abilities, spawn zones, match timer.
Simulation tests: energy conservation, unit targeting, collision, simultaneous deaths, capture contest, end-of-time scoring.
AI tests: private-data prohibition, probability smoothing, memory decay, no learning on abandoned games, legal actions.
Save tests: round-trip, backup recovery, schema migration, corruption, interrupted write, reset.
UI tests: fresh install, tutorial, settings, pause, app background/restore, replay, accessibility, device aspect ratios.
Build tests: Android debug/release, current supported SDK requirement verification, signing, install, smoke, crash-free gameplay.
15.2 Battle balance expectations
Baseline VEX should be beatable by a new player after tutorial.
Individual strategies and unit compositions must have meaningful counters.
No guaranteed counter for all openings; resource constraints always matter.
Use seeded automated simulations and human playtests; published percentages require real sample evidence.
Measure average match duration, core destruction versus timer decisions, win rate by Commander/strategy, exploits, and interaction readability.
15.3 Adaptation user study
Compare randomized fixed-policy AI versus player-profile-adaptive AI over repeated rematches. Ask players to identify actual opponent behavior changes. Measure perceived fairness, rematch intent, and strategy switching. A claim that adaptation increases engagement is hypothesis, not an established product outcome.
---
16. Production Phases and Release Gates
Gate A — Concept freeze: exact MVP scope, UX mockups, simulation specs, initial balancing tables approved.
Gate B — Prototype: one arena, Vanguard, basic 6-unit combat, timer, VEX baseline, Android input test. No claimed production readiness.
Gate C — Adaptive proof: persistent learning, changed strategic response demonstrable through logs and blind playtests, no illegal AI advantages.
Gate D — Vertical slice: polished match, main menu, results, rival memory, tutorial, first campaign encounters, stable saves.
Gate E — Production MVP: complete 10–15 encounter campaign, profile, settings, reliability, privacy, service integration only where approved.
Gate F — Store readiness: signed release, install/upgrade tests on devices, current Google Play compliance, privacy/store listing, analytics/ads verified if enabled, crash/performance acceptance, staged launch approval.
Completion must be evidenced in the checklist; never assume any gate has passed because code exists.
---
17. Performance, Accessibility and Quality Targets
Target 60 FPS on agreed reference mid-range devices; allow quality scaling. A target is not evidence of achieved frame rate.
No unbounded garbage allocation in hot simulation paths; prefer pooling and profiling.
Implement pause/return without simulation continuing unpredictably in the background.
Provide robust offline-first loading and graceful missing-service handling.
No gameplay-blocking tutorial text, unusable touch targets, severe UI clipping, or soft-lock navigation.
Crash/ANR, battery/thermal, frame-time, and memory observations must be gathered on real devices.
Accessibility: color-blind distinguishability, text readability, haptics/audio toggles, no essential audio-only information.
---
18. Release and Commercial Validation
MVP business model does not assume high returns or guaranteed virality.
Before expanding to more rivals, verify prototype rematch behavior and fairness.
Proposed playtest questions: Do players understand controls? Do they notice strategy changes? Do they feel AI cheats? Do they want another match?
Suggested experiment: 30–50 external testers, adaptive versus non-adaptive A/B protocol, honest quantitative evidence.
Validate Android listing assets, intellectual property, privacy/consent, age suitability, target SDK, 64-bit support where required, and current store rules at the time of publishing.
Real-money payments/ads require tested SDK callbacks, consent handling, purchase restoration where applicable, and accounting for offline failure.
---
19. Future Vision — Explicitly Out of Scope
Expanded story (Neural Wars, Arena Protocol, human/VEX relationship), three additional Commanders, multiplayer or ghost challenges, tournament leagues, maps beyond the current five, more unit types, shareable evolution replays, cloud save, and PC publishing are strategic possibilities, not instructions to implement during Release 1.0.
---
20. Anti-Hallucination Operating Rules for AI/Codex
Read both RIVAL documents fully before editing. Summary explains intended behavior; checklist reflects verified status.
Do not claim implementation from the design document. A design detail is a requirement, not proof the code exists.
Do not invent repositories, folders, filenames, APIs, tests, device IDs, SDK versions, credentials, prices, screenshots, or executed commands. Inspect the actual repo or say unknown.
Treat every unchecked checklist item as incomplete or unverified. Do not auto-check items based on wording or confidence.
Report unknowns explicitly. Mark unresolved parameters `TBD` and explain the dependency rather than fabricating values.
Preserve locked scope. New features require written scope change approval and changes to summary/checklist/tests.
Use configuration and interfaces. Do not hardcode combat numbers in UI or mix AI learning, rendering, and persistence.
Every completion claim needs evidence: relevant code path, test name/result, build output, device verification, and date where applicable.
When evidence conflicts: repo/runtime truth > verified tests > active checklist status > design specification > speculative feature ideas. Never overwrite real evidence with aspirational text.
Distinguish simulation, prototype, shipping. Unit tests alone never prove on-device quality or store readiness.
For AI claims, preserve provenance. The rival can only say it adapted when matching logged observations and selected strategies exist.
Never silently skip blockers. If environment credentials, store console access, device, or network are unavailable, leave the blocker unchecked and provide next manual step.
Do not copy facts from EchoLock or Pocket Empire into RIVAL. Those files are formatting references, not evidence of RIVAL implementation or shared mechanics.
Update documents together at each milestone, preserving archived decisions and identifying current blockers in the checklist's authoritative status section.
21. Final Product Vision
RIVAL should deliver a readable and satisfying three-minute action-strategy match, then make every rematch more personal through observable, fair, persistent AI adaptation. The game is successful only if players enjoy combat, recognize credible counterplay, and want to return—not merely because the interface says the opponent is intelligent.
