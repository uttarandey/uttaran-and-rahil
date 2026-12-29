RIVAL — Full Production Development Checklist for AI/Codex
Main Instruction for AI / Developer
You are building RIVAL, a production-ready, Android-first, offline-first 1v1 action-strategy game with a persistent adaptive AI rival. The authoritative intended design is `PROJECT SUMMARY.MD`.
Do not treat public Release 1.0 as a rough prototype. Build and verify each system incrementally. The development prototype is a separate quality gate, not a substitute for a complete playable release.
Non-negotiable: The rival must respond to evidence-based player habits, remain fair, function offline, and never fake what it learned.
Before implementing each feature, explicitly define: (1) behavior, (2) required data, (3) affected screens/scenes, (4) failure behavior, (5) persistence, (6) tests, and (7) evidence of completion.
Do not silently expand scope into online PvP, cloud LLM inference, extra characters, or additional arenas.
---
0. Authoritative Current Project Status — 2026-12-18
This register distinguishes local engineering evidence from Unity, Android and production acceptance. Windows and native Android prototypes share C# game logic and drawing commands. Production acceptance remains open.
0.1 Verified Completed Work
[x] Concept and initial scope specified in `PROJECT SUMMARY.MD`.
[x] Production development checklist drafted in this document.
[x] Local Git repository initialized on main. Unity project files and scene references inspected.
[x] Shared C# simulation compiled and tested on Windows.
[x] Local preview exercised through deployment, match resolution, memory and rematch.
[x] Native .NET Android ARM64 build, APK signature, install, launch and short gameplay test verified on OnePlus Nord CE4.
[ ] Optional Unity Editor import and Unity Android build verified.
0.2 Foundation decisions and remaining work
[x] Editor pinned to installed 6000.3.11f1 with AndroidPlayer and URP 17.3.0.
[x] Installed free .NET Android tools and built the signed APK with Android SDK 36, build tools 35.0.0 and JDK 21.
[ ] Optional Unity route only. Activate the Editor license and verify SDK, NDK and JDK in the Editor if returning to Unity.
[ ] Establish repository, branch strategy, source license/asset ownership, and CI.
[x] User approved adjustable trial stats for testing. Release tuning remains open.
[x] Author first The Nexus arena layout with legal spawn zones and node locations.
[ ] Define target Android reference devices and minimum OS based on current tools/store constraints.
[ ] Assign developer/owner for gameplay, AI, art, QA, and publishing access.
0.3 Project Evidence Index
Design spec: `PROJECT SUMMARY.MD`.
Implementation tracker: `CHECKLIST.MD`.
Code repository: local main. Playtest 0.3.0 for Windows in Builds/RIVAL.exe and Android in Builds/RIVAL-dev.apk. Standalone playtest copies are Builds/RIVAL-Trial.exe and Builds/RIVAL-Trial.apk. Previous 0.2.0 artifacts are archived under Builds/v0.2.0. Older versions cannot write a v4 save.
Test reports: `docs/Verification.txt` and `Builds/Smoke.txt`. Reproduction steps in `README.md`. See also `docs/ChecklistAudit.cs` and `docs/ChecklistAudit.txt` for the P03 audit.
Device smoke tests: OnePlus Nord CE4, Android 16. P09 covers the in-place upgrade, a guided duel, interruptions, three recorded trial duels, rewards, scouting and restart. See [the device report](docs/P09.md).
Store distribution: Inspected 0.3.0 APK matches the installed OnePlus file. It targets API 36, uses the Android Debug certificate and has a development package ID. No AAB was found. Production signing and Play distribution remain open.
Play Console setup: unverified. See [release evidence and Google sources](docs/PlayReadiness.md).
0.4 Status Rules
`[ ]` means planned, missing, or unverified. Never interpret it as finished.
`[x]` requires reproducible evidence; record code commit, test command/output, and device proof where applicable.
A parent milestone stays unchecked until all required children are verified.
A blocked item remains unchecked with explicit blocker and owner.
Prototype evidence is not equivalent to production evidence.
Keep current work in section 0; move superseded plans to a clearly titled archive and never count them as current blockers.

### 0.5 Checklist audit · 18 December 2026

**230 of 455 boxes checked, 225 open.** P09 closed six batch checks and eleven existing requirements. Optional Unity work, scope exclusions and repeated milestones are included. This tally does not measure Play Store readiness.

| Area | Evidence and limits |
|---|---|
| Project and identity · §§1–2 | The lobby carries the RIVAL name. The tagline remains in the design brief. The APK label is RIVAL Dev. The shared simulation has no engine dependency. The eight exclusions in §2.3 were checked against the source and APK. |
| Screens and input · §§3, 6, 12 | P09 verified the new tutorial and results, Android pause and an interruption screen after process loss. Incoming calls and a wider range of phone sizes still require testing. |
| Combat · §§4–7 | See `Rules.cs`, `Battle.cs`, `Arena.cs` and the P03 checks. Spawns mirror at ±34, cores at ±48 and three nodes sit at lane centers. The six unit names and prices are verified. Obstacles, flanking and detection, Overdrive and Command Pulse remain open. |
| Capture · §5.2 | Holds take 100, 100, 120, 120 and 140 consecutive active ticks at 20 Hz. Both sides were tested with one tick remaining before departure or contest. Shutdown and reopening passed on both rotating maps. Explicit per-unit eligibility configuration remains open. |
| Deck and EMP · §7 | On deployment the first reserve replaces the selected card. The other two reserves advance and the spent card goes to the back. EMP disables non-Commander targets for 12 ticks. Reapplication refreshes the duration without adding time. |
| Rivals and records · §§8–11 | Save v4 adds a pilot-specific serial, pending reservation and last paid result to the existing 12 openings and 12 scouting summaries. The results screen cites the actual rival action. Developer trace completeness and blind playtests remain open. |
| Local saves and privacy · §§11–13 | The current record passed replace, migration, backup, corrupt-file fallback and future-version tests on Windows. The phone APK requests no network permission. P07 verifies the basic settings panel, local profile and restart. Interrupted writes on a phone, campaign saves, a full privacy policy and optional SDKs remain open. |
| Testing and release · §§14–17 | P09 proves three full trial matches and restart on one Android phone. The Release configuration uses Android Debug signing. Play Console acceptance, production signing and publishing remain open. |

### 0.6 Chat requests verified in the playable build

These checks cover work that the earlier checklist described only in broad terms. See P04–P08 and [the release audit](docs/PlayReadiness.md) for test names and limits. The five maps and rivals are listed in §2.2. The fairness and learning rules remain in §8.

**Graphics and controls · P04–P06**
[x] Draw a raised arena, crystal cores, armored troops, lane markers and capture indicators in the playable battle.
[x] Start the stick at the thumb position, filter small movements, stop on release and keep other touches from taking control.
[x] Align movement and Dash with the screen and interpolate local movement between combat ticks.
[x] Check consistent travel with simulated 30, 60, 90, 120 and 144 Hz input.
[x] Save Precise, Balanced or Quick steering, the aim arrow and reduced motion settings.

**Home, profile and shop · P07**
[x] Open Play, Practice, Shop, Profile, Armory, Rival Memory, How to Play and Settings from Home.
[x] Show the saved callsign, equipped emblem, level, XP progress and duel record on the pilot profile.
[x] Show Tech Credits and Prisms in the wallet with the three result payouts. Practice and abandonment pay nothing.
[x] Preview six armor finishes and six emblems including defaults. Confirm a purchase with earned currency and re-equip owned items for free.
[x] Handle cancellation, insufficient funds and a failed save without losing earned currency.

**Rivals, maps and equal rules · P08**
[x] Select any opponent, preview map layouts and practice on locked maps without reading or changing regular scouting history.
[x] Rotate opponents on Next Duel, advance automatically to the highest unlocked arena and retain a manually selected pairing for rematches.
[x] Vary spacing, routes, capture radius and hold time. Rotate the inactive node every 18 seconds on Riftworks and 12 on Nightfall.
[x] Share the last 12 regular duel summaries across the five rivals. Preserve older openings without inventing older scouting data.
[x] Record first and second deployment timing, rapid same-lane reinforcement, first capture, time deep in enemy territory and forward Dash counts.
[x] Show Scouting Report with missing-data states and a minimum of four relevant samples for inferred trends.
[x] Use a half-second delayed public view. Changing hidden cards and energy leaves tested decisions unchanged in all 25 pairings.
[x] Compare mirrored movement, combat, cooldowns, energy and control in 90 unit and lane pairs. Check Dash parity on each map.
[x] Demonstrate a measured change in opening choices for each rival and show that recent evidence can reverse an earlier prediction.
[x] Verify the OnePlus upgrade to 0.2.0, restart and practice isolation. Match the installed APK hash to the inspected local file.

### 0.7 P09 · First duel and reliable progress

**Six of seven checks verified.** [Engineering and OnePlus evidence](docs/P09.md) covers P09.1–6. P09.7 needs observations from the two first-time players. The scripted runs are separate. Trial input scripts won 12 of 3,600 VEX scenarios after the capture change, compared with 13 previously.

[x] P09.1 Add a skippable guided practice duel with live movement, Dash, deployment, node capture and core attack prompts. Keep it replayable, unrecorded and free of rewards.
[x] P09.2 Fix continuous capture on all five maps. Test contest, departure and shutdown at one tick before completion and match the HUD to the rules.
[x] P09.3 Persist a unique duel ID with outcome, rewards and scouting in one recoverable update. Replaying the result after relaunch must apply it only once.
[x] P09.4 Restore a paused duel when the process survives. On process loss, show a clear interrupted result, preserve earlier progress and grant nothing for unfinished play.
[x] P09.5 Add a readable results breakdown with elapsed time, captures, both cores, rewards and an evidence-backed rival choice. Show uncertainty when history is limited.
[x] P09.6 On a separate Android test profile, finish the guided duel and three regular games, test offline replay, interruptions and restart, and reconcile balances and scouting against the recorded results.
[ ] P09.7 Observe first-time players on at least two screen sizes. Record completion, control mistakes, fairness feedback and voluntary rematches. Repeat after any tuning and retain both sets of results.

See [the release plan](docs/PlayReadiness.md) for the acceptance tests and owners. Prepare Play Console access in parallel. §15.1 covers the distribution and revenue checks that follow P09.
---
1. Project Foundation Checklist
1.1 Engine and Android setup
[ ] Create clean Unity LTS project with supported C# toolchain.
[ ] Record actual Unity editor version, Android SDK, NDK, JDK, and Gradle versions; verify supported combination.
[ ] Configure URP with low/mid/high quality profiles.
[x] Set Android as initial shipping platform.
[ ] Use landscape orientation with safe area support.
[ ] Set target frame rate 60 FPS; verify achievable performance on hardware.
[ ] Set Android minimum SDK from tested device/engine support.
[ ] Set current Play target SDK based on official requirement at publication time.
[ ] Define unique package ID and product/version scheme; no assumption of available namespace.
[ ] Enable ARM64 or current required Android architectures; check bundle compatibility.
[ ] Setup debug/dev and production configurations.
[ ] Setup Git, `.gitignore`, README, CHANGELOG, and main documentation.
[ ] Set app label to `RIVAL` in production and identifiable dev label for development.
[ ] Keep API keys, signing keys, and machine paths out of source control.
1.2 Suggested repository structure
[x] `Assets/_RIVAL/Scenes/`
[ ] `Assets/_RIVAL/Scripts/Core/`
[x] `Assets/_RIVAL/Scripts/Simulation/`
[ ] `Assets/_RIVAL/Scripts/Combat/`
[ ] `Assets/_RIVAL/Scripts/Commanders/`
[ ] `Assets/_RIVAL/Scripts/Units/`
[ ] `Assets/_RIVAL/Scripts/Energy/`
[ ] `Assets/_RIVAL/Scripts/Arena/`
[ ] `Assets/_RIVAL/Scripts/AI/Observation/`
[ ] `Assets/_RIVAL/Scripts/AI/Memory/`
[ ] `Assets/_RIVAL/Scripts/AI/Strategy/`
[ ] `Assets/_RIVAL/Scripts/AI/Tactics/`
[ ] `Assets/_RIVAL/Scripts/Progression/`
[ ] `Assets/_RIVAL/Scripts/Save/`
[ ] `Assets/_RIVAL/Scripts/UI/`
[ ] `Assets/_RIVAL/Scripts/Audio/`
[ ] `Assets/_RIVAL/Scripts/Analytics/`
[ ] `Assets/_RIVAL/Scripts/Ads/`
[ ] `Assets/_RIVAL/Scripts/CrashReporting/`
[ ] `Assets/_RIVAL/Scripts/BackendInterfaces/`
[ ] `Assets/_RIVAL/ScriptableObjects/`
[ ] `Assets/_RIVAL/Prefabs/`
[ ] `Assets/_RIVAL/Art/`
[ ] `Assets/_RIVAL/Audio/`
[x] `Assets/_RIVAL/Tests/EditMode/`
[ ] `Assets/_RIVAL/Tests/PlayMode/`
[ ] `docs/design/`, `docs/quality/`, `docs/release/`, `artifacts/qa/`.
1.3 Coding standards
[x] Separate pure simulation rules from rendering, animation, input, and networking.
[ ] Make all combat stats and AI policy parameters data-driven; no magic numbers in UI scripts.
[ ] Use stable IDs for rival, match, commander, unit, lane, node, and campaign encounter.
[x] Define simulation timestep and strict tick ordering.
[ ] Use dependency injection/interfaces for storage, time, RNG, services, and analytics.
[x] Avoid singleton global mutable state as the gameplay source of truth.
[ ] Use bounded event logs rather than unbounded per-frame storage.
[ ] Handle null/missing config, disabled services, and invalid assets cleanly.
[ ] Add development-only diagnostics and remove or gate verbose production logs.
[x] No fake placeholder button or unfinished path presented as completed.
[ ] Implement at least one unit test per important invariant, not only happy-path tests.
---
2. Product Identity and Scope Checklist
2.1 Identity
[x] Production name `RIVAL`.
[x] Tagline `Every Victory Teaches Your Enemy.`
[x] 3-minute single-player combat with player-controlled Commander and deployable units.
[ ] Offline-first, Android-first, landscape isometric readability.
[x] VEX-01 visibly adapts to player habits through legal actions.
[ ] Combat remains rewarding even when memory is disabled/fresh.
2.2 Release 1.0 locked scope
[x] The Nexus and four mirrored arena variants unlocked at pilot levels 2–5.
[x] One Commander: Vanguard.
[x] Six units: Assault Drone, Titan Mech, Railgun Sniper, Repair Drone, Phantom Striker, EMP Engineer.
[x] VEX-01, Krait, Bastion, Nyx and Oracle share one local scouting profile.
[x] Three VEX strategy plans: rush, balanced control, defensive counterattack.
[ ] One 10–15 encounter introductory campaign.
[x] Endless Rival rematches.
[x] Training mode with disposable memory.
[x] Local player profile and rival memory.
[x] Real tactical AI adaptation and evidence-based post-match recap.
[ ] Local saving, backup, corruption recovery, settings, tutorial, privacy.
[ ] Production QA, Android store-ready build, and release readiness.
2.3 Explicitly excluded from Release 1.0
[x] Do not add real-time PvP or online co-op.
[x] Do not add cloud LLM action control.
[x] Keep the five opponents in offline duels and exclude a five-rival story campaign.
[x] Do not add Commanders beyond Vanguard or arenas beyond the five authorized in P08.
[x] Do not add a seven-chapter cinematic campaign.
[x] Do not add online leaderboards, ghost profiles, or cloud save.
[x] Do not add paid combat power or random paid loot boxes.
[x] Do not add unrelated idle economy, base building, crafting, or open-world exploration.
This is a scope-protection checklist: checked means verified absent or actively prevented in Release 1.0, not a feature to implement.
---
3. Scene and Navigation Checklist
3.1 Required scenes/panels
[ ] Boot / Splash.
[x] Home.
[ ] Campaign Select.
[ ] Pre-Match Loadout.
[x] The Nexus Combat Arena.
[x] Pause Overlay.
[x] Result + Rival Learning Report.
[x] Rival Memory.
[x] Commander/Unit Info.
[x] Local Profile.
[x] Settings.
[ ] Privacy/About.
[ ] Error/Recovery overlay.
3.2 Boot and failure states
[ ] Initialize app and validate content config before showing Home.
[x] Recover local profile safely with backup fallback.
[x] Load last valid VEX memory or warn/reset only after confirmation.
[ ] Initialize noncritical services without blocking offline gameplay.
[ ] Distinguish first launch from returning player.
[ ] Show loading status, avoid endless loading loop.
[ ] Show clear actionable messages on missing/corrupted saves.
[x] Handle cold launch, warm launch, Android background/foreground, and process recreation.
3.3 Home / pre-match
[x] The Play button starts a regular duel against the selected opponent or the next rival in Auto Rotation.
[ ] Campaign and endless mode entry works according to unlock rules.
[x] Show real rivalry record only; never invented stats.
[ ] View VEX's current inferred style using actual profile data.
[x] Display Vanguard and exactly six Release 1.0 unit options.
[x] Start match from fresh or correctly recovered state; no stale scene data.
[ ] All back/navigation actions function and do not lose unsaved progress.
3.4 HUD and pause/result
[x] Timer, energy, core HP, captures, unit cards and ability availability visible.
[x] Player and rival visually distinguishable beyond color alone.
[x] Buttons correctly disabled during pause and results.
[x] Pause freezes simulation, timer, cooldowns, and AI.
[x] Resume returns exactly to paused state.
[x] Restart resets match resources/events but does not corrupt completed historical profile.
[x] Quit confirms abandonment and avoids false victory/reward.
[ ] Result distinguishes victory, defeat, draw, abandoned and interrupted match.
[x] Replay and Home actions work after every result.
---
4. Simulation and Game State Checklist
4.1 State machine
[ ] Define `Booting`, `Menu`, `Preparing`, `Playing`, `Paused`, `Resolving`, `Results`, `Interrupted`, `Recovery`.
[ ] Guard all invalid transitions and double button submissions.
[x] Keep authoritative simulation state outside view components.
[x] Fix tick rate and event resolution order.
[x] Use seeded RNG where simulation/replay requires reproducibility.
[ ] Make all match events timestamped in simulation time.
4.2 Arena / navigation
[x] Create The Nexus with exactly 3 named lanes north/center/south.
[ ] Place and validate both cores, 3 energy nodes, spawn zones and obstacles.
[x] Ensure symmetry unless deliberate asymmetry is documented and balanced.
[ ] Verify pathfinding for all unit sizes and lanes.
[ ] Reject invalid spawns outside legal area or inside obstacles.
[ ] Detect stuck units and recover without soft-lock.
[ ] Avoid camera clipping, occlusion of nodes, and UI overlap on phones.
4.3 Match timer and outcome
[x] Default timer is 180 seconds of unpaused simulation time.
[x] Immediate win if rival core reaches 0 first.
[x] Immediate loss if player core reaches 0 first.
[x] Simultaneous core death within same tick resolves draw.
[x] At timer, weighted scoring uses 50% core health, 35% control time, 15% normalized unit damage.
[x] Neutral/contested node time does not grant control points.
[x] Normalize combat score identically for factions; do not double-count core damage.
[x] Equal timer score returns draw.
[x] Rewards and AI memory consume each reserved duel ID only once, including after a retry or relaunch.
[x] Abandoned/interrupted matches cannot award victory or contaminate memory.
---
5. Energy and Capture System Checklist
5.1 Energy invariants
[x] Initial energy 5 for both factions.
[x] Maximum stored energy 10.
[x] Base regeneration 1 energy / 3 seconds.
[x] Node boost +15% per controlled node; cap 3 nodes / +45%.
[x] Last 30 seconds applies displayed base regeneration 1.5x.
[x] Energy regeneration uses simulation time, not wall clock.
[x] Values clamped to [0, 10].
[x] Spending is atomic and exactly once per deployment.
[x] Insufficient energy blocks spawn and shows feedback, no negative balances.
[x] VEX gets no hidden energy bonuses.
5.2 Node capture
[ ] Eligible presence defined for each unit class and Commander.
[x] Require continuous uncontested control for 5, 5, 6, 6 and 7 seconds respectively on the five arenas. See P09.2.
[x] Enemy presence contests capture, with no simultaneous double ownership.
[ ] Capture decay/retention rule specified in config and tests.
[x] Ownership grants regeneration starting next tick.
[x] Capture start, contest, progress and completion have readable feedback.
[x] Control durations tracked for timer scoring without overflow.
[x] Neutral starts and ownership transitions tested.
---
6. Vanguard Commander Checklist
6.1 Controller and attacks
[x] Responsive left virtual joystick.
[ ] Collision, movement speed and valid path handling.
[x] Automatic basic attack uses only valid visible targets.
[ ] Optional tap target priority remains functional with touch.
[x] Dash Strike active skill has data-driven cooldown/range/damage.
[ ] Overdrive ultimate charges from documented legitimate combat events.
[ ] Rally/Retreat Command Pulse issues bounded local unit order.
[x] Respawn policy data-driven and tested.
[x] Disabled skills give clear resource/cooldown feedback.
[ ] Commander animations, hit feedback and audio match simulation.
6.2 Mobile quality
[x] No action demands simultaneous 3-finger gestures.
[x] Ability buttons and cards reachable on phone without covering arena.
[ ] Supports multiple common landscape aspect ratios.
[ ] Supports color-blind differentiation and readable text/icon size.
[ ] Haptic feedback optional and follows player setting.
[ ] Confirm touch responsiveness under load on real Android hardware.
---
7. Six-Unit System Checklist
7.1 Unit definitions
[x] Assault Drone cost 2: lightweight pressure/capture.
[x] Titan Mech cost 6: durable siege / vulnerable to EMP/anti-armor.
[ ] Railgun Sniper cost 4: long-range anti-heavy / vulnerable to flanking.
[x] Repair Drone cost 3: heal/support / vulnerable to focused damage.
[ ] Phantom Striker cost 4: flank / countered by detection/close defense.
[x] EMP Engineer cost 3: temporarily disables mechanical abilities / fragile.
[ ] Specify each unit's HP, damage, attacks/sec, attack range, move speed, AI role, deployment cooldown, visual, audio, target classes and node eligibility.
[ ] Validate all definitions at boot; missing content cannot crash silently.
[ ] Unit relationships have viable counterplay in automated match simulations.
7.2 Deployment, combat and lifecycle
[x] Exactly three cards visible in deck hand.
[x] Deterministic card rotation is documented.
[x] Spawn requires legal zone, sufficient energy, cap available and card eligibility.
[x] No double-charge, double-spawn, or stale selection after state transition.
[ ] Units navigate lanes and change targets without oscillation.
[ ] Damage, armor, healing, disable and death resolve deterministically.
[x] Healing clamps at max; destroyed units do not revive accidentally.
[x] EMP duration and stacking rules specified and tested.
[ ] Unit pooling resets buffs, health, targets, allegiance and event subscriptions.
[ ] Each unit produces valid hit/death/deploy effects and performance remains acceptable.
---
8. Adaptive AI System Checklist — Highest Priority
8.1 Observation and data boundaries
[ ] Define typed events `MatchStarted`, `UnitDeployed`, `NodeCaptured`, `CommanderAdvanced`, `UnitDamaged`, `SkillUsed`, `MatchEnded`, etc.
[ ] Events have match ID, simulation timestamp, actor ID, visible/public classification and validated payload.
[x] Player history captures north/center/south opening distribution.
[x] Track favorite units, unit-mix frequency and heavy-unit preference.
[x] Track early aggression and first meaningful attack time.
[ ] Track node control, Commander dives, defense versus offense, Rally/Retreat usage.
[x] Exclude unknown/invalid actions rather than inventing missing observations.
[x] Event extractor has tests with known synthetic matches.
[x] Do not expose touch input/hidden hand/queued orders as real-time VEX observations.
8.2 Persistent memory
[x] Define versioned `RivalMemoryProfile` with sample counts, observations, uncertainty, recent-history decay.
[x] Store factual observations separately from inferred probabilities.
[x] Use smoothing with prior assumptions to avoid 100% confidence from tiny samples.
[x] Discount old evidence without abruptly deleting all history.
[x] Reject duplicate `matchId` memory applications.
[x] Update learning only after verified completed outcomes; skip abandoned/corrupted sessions.
[x] Save after memory update atomically and preserve backup.
[x] Validate memory fields and reject NaN, negative counts, impossible probability sums.
[x] Implement controlled Fresh Rival/disposable training memory separately.
[ ] Reset main rival memory only with clear confirmation and backup/data-deletion policy.
8.3 Strategic planning
[x] Implement rush policy with lawful deployment and capture priorities.
[x] Implement balanced/resource-control policy.
[x] Implement defensive counterattack policy.
[x] Strategy scoring uses memory estimates, current public/visible state, uncertainty and VEX personality.
[x] Score alternative plans and select with bounded exploration; avoid hard certainty.
[x] Reconsider high-level strategy at reasonable planned intervals, not every frame.
[x] Switch tactics based on legal observations, not secret player plans.
[x] AI cannot bypass energy, HP, vision, unit caps, cooldowns or spawn zones.
[ ] Record developer decision trace: observations, confidence, plan score, chosen action, result.
[x] Fallback to safe legal policy if profile unavailable or corrupted.
8.4 Tests proving real adaptation
[x] Run identical-scenario seeded baseline with empty VEX history.
[x] Feed 10 known matches containing 8 north-lane player openings; measure VEX defense/scout policy shift.
[x] Feed changed player behavior; verify profile responds to recent evidence.
[x] Confirm identical seed + config + profile + event sequence produces identical VEX plan decisions.
[x] Confirm no hidden-data access in AI dependency graph or runtime trace.
[x] Compare learned AI versus randomized non-learning AI in repeatable scenarios.
[ ] Blind playtests evaluate whether humans notice concrete, legitimate adaptation.
[x] Verify post-match “learned X” messages correspond to real supported inferences.
[x] Never claim a neural network was trained unless one actually was and training evidence exists.
8.5 Personality and fairness
[x] VEX-01 identity stable across matches.
[x] Personality biases decisions but does not override game rules.
[x] No invisible stat or energy multipliers disguised as intelligence.
[x] Bounded opponent competence allows learning and mistakes.
[x] Difficulty and long-term adaptation tracked separately.
[ ] Skill difficulty settings must not erase learned player profile silently.
[x] AI fairness test suite fails build on tested rule violations or decisions influenced by the hidden hand or energy.
---
9. Campaign, Training and Endless Rival Checklist
9.1 Intro campaign
[ ] Author 10–15 explicit encounter IDs, objectives, tutorials, progression locks and rewards.
[ ] Encounters 1–3 teach movement, energy, unit deployment, win/loss.
[ ] Encounters 4–6 introduce observed habit, lane strategy and readable counterplay.
[ ] Encounters 7–10 require adapting to defense and changing player strategy.
[ ] Optional 11–15 conclude introductory VEX arc and unlock endless challenge.
[ ] Each encounter can be completed, retried and resumed through valid save state.
[x] Any scripted tutorial handicap is clearly labeled, isolated and tested.
[x] No tutorial is dependent on AI claiming knowledge it does not yet possess.
[ ] Campaign completion does not delete VEX memory or force endless mode.
9.2 Endless and Training
[x] Endless Rival uses the real persistent VEX history.
[x] New match starts clean while retaining allowed long-term memory.
[x] Training uses disposable/isolated memory and no exploitable reward path.
[ ] Replays do not duplicate one-time milestone rewards.
[x] No network dependency for mode selection or repeated matches.
---
10. Results, Rival Memory and Progression Checklist
10.1 Post-match report
[ ] Show real victory/defeat/draw/abandon state and elapsed time.
[x] Show nodes captured, units deployed, core health and available relevant combat summary.
[x] Explain one or more actual VEX behaviors only when matching decision trace exists.
[ ] Distinguish observed behavior from inferred probability using wording and confidence.
[ ] Show which tendency estimate changed after match when justified.
[x] Do not invent dialogue, numerical predictions or "successful deception" not found in logs.
[x] Reward logic is idempotent and fair on retry/crash recovery.
[x] Replay and return home work after all outcomes.
10.2 Rival memory UI
[x] Show matches observed and proper win/loss/draw record.
[x] Show opening-lane distribution and sample count.
[ ] Show unit preference and aggression estimates with uncertainty labels.
[ ] Show latest verified plan change with event provenance.
[x] Do not expose private VEX future RNG or guarantee its next move.
[x] Handle fresh profile (zero observations) without fabricated percentages.
[x] Refresh correctly after reload and save migration.
10.3 Profile/progression
[x] Local profile ID and optional display name.
[ ] Campaign unlock state and completed encounter IDs.
[ ] Wins, losses, draws, abandonment counts.
[x] Mastery XP and Tech Credits only after verified match completion.
[x] Rewards configured centrally; prevent negative balances and duplicates.
[x] Cosmetic ownership/equip semantics only when a real cosmetic catalog exists.
[x] No stat advantage purchased or obtained via ads.
---
11. Persistence, Recovery and Offline Checklist
11.1 Data contract
[ ] Versioned save schema and content version.
[ ] Player profile, campaign progress, stats and settings.
[ ] VEX counts, recency history, strategy performance and profile version.
[ ] Reward/achievement claim IDs for idempotency.
[x] Last completed match identifiers to prevent duplicate profile training.
[ ] UTC timestamp only for save metadata; not combat timer.
[x] No personal secrets or raw touch traces stored.
11.2 Save correctness
[x] Atomic save/write and backup fallback tested.
[x] Restore valid backup if primary corrupt; show user-facing recovery notice.
[x] Explicit migration tests from previous known version(s).
[x] Reject unsupported newer schema safely without overwriting it.
[ ] Test app kill during save and after result but before UI transition.
[x] Test double result callback; no duplicate rewards or learning update.
[ ] Two-stage progress reset with clear explanation.
[ ] Save and reload gameplay settings, VEX memory and campaign state on real device.
[ ] Play, save, and replay with airplane mode enabled.
[x] No login, internet, database, or cloud provider required for offline play.
---
12. Audio, Visual Identity and Accessibility Checklist
12.1 Art
[x] Cohesive original/licensed RIVAL logo, app icon and title design.
[x] Readable The Nexus with visible north/center/south and energy nodes.
[ ] Vanguard silhouette clear on small phone display.
[ ] All six units recognizable even in crowded situations.
[x] VEX appearance unique and not copied from another IP.
[ ] Legible cyan/blue versus red/coral faction indication plus shapes/icons.
[ ] Damage, heal, capture, EMP and energy visual effects distinct and not overwhelming.
[ ] No temporary placeholder assets or watermarks in release builds.
12.2 Audio and feedback
[ ] Music and SFX independent volume controls persist.
[ ] Unit deployment, attack, shield/skill, energy spent, capture, win/loss, UI events have audio feedback.
[x] Important cues accessible through visuals when muted.
[ ] Optional vibration follows user setting and device support.
[ ] Correct audio pause/resume and cleanup; no overlapping runaway sound loops.
12.3 Device UI and accessibility
[ ] No clipping across agreed Android aspect ratios/resolutions.
[ ] Controls have large reachable hit areas and no overlapping tap blockers.
[ ] Text remains legible with display scaling.
[ ] Core gameplay does not require distinguishing red and blue solely by hue.
[ ] Reduced effects or quality profile mitigates low-end clutter/thermal load.
[x] No mandatory audio-only tutorial or critical gameplay information.
---
13. Analytics, Crash Reporting, Ads and Privacy Checklist
13.1 Analytics and crash boundaries
[ ] Define analytics provider interface, null/offline implementation and typed event contract.
[ ] Track app open, tutorial, match start/end/abandon, rival memory update, strategy selection, progression, and errors.
[ ] Aggregate high-frequency combat events locally; do not emit thousands of network events per match.
[ ] Define non-identifying sanitized metadata for error and crash logs.
[ ] Integrate approved production provider only after config, privacy review, and explicit scope decision.
[ ] Confirm actual event delivery in console/device logs before checking complete.
[ ] Remote service initialization failures cannot block offline play.
13.2 Ads/purchases — approval dependent
[ ] Document monetization decision before integrating SDKs.
[ ] If rewarded ads enabled, grant only after confirmed reward callback and once per completed ad.
[ ] If rewarded ads fail/offline/no fill, no phantom reward or progress loss.
[ ] If interstitials enabled, never display during gameplay, tutorial, or immediate critical rival reveal.
[ ] Apply explicit frequency caps, consent, age suitability and data disclosure.
[ ] If purchases enabled, verify receipt handling, ownership, and restore path on supported stores.
[x] Cosmetics never alter unit/Commander power.
[ ] Ad IDs and production secrets come from protected config, not hardcoded script strings.
13.3 Privacy/security
[ ] Prepare factual privacy policy based on actually integrated SDKs and stored data.
[ ] Consent flow exists if required by actual regions/providers.
[x] Do not transmit private rival profiles without explicit user consent and feature need.
[ ] Reset/delete local data handles backups as disclosed.
[x] Do not present local match results as cheat-proof online leaderboard evidence.
[x] Never log credentials, tokens, personal data, or full player behavioral history by default.
---
14. Testing, Simulation and Quality Assurance Checklist
14.1 Unit and integration testing
[x] State-machine transition tests.
[x] Timer pause/restore and deterministic win rules tests.
[x] Energy limits, refill, node buffs and spending tests.
[x] Node capture and contested/neutral transitions tests.
[x] Unit cost, spawn legality and target selection tests.
[ ] Damage, healing, EMP, death, object pooling tests.
[x] AI profile smoothing, decay, duplicate match exclusion tests for repeated callbacks on the same battle.
[x] AI legality, no omniscience and memory-change proofs.
[ ] Save corruption, migration, reset and rollback tests.
[ ] Tutorial and campaign unlock/replay/idempotency tests.
[ ] Analytics event contract and ad callbacks if integrated.
14.2 Balance tests
[x] Simulate thousands of seeded matches using multiple strategies, with actual result logs.
[ ] Check win-rate asymmetry of mirrored factions and starting positions.
[ ] Analyze opening rush, node control, heavy unit spam and EMP spam counters.
[x] Check average duration, stall frequency and timer outcomes.
[x] Check AI response to repeated and changing player behavior.
[ ] Review ability readability and skill floor with external human testers.
[ ] No tuning decision claimed successful without before/after measurement.
14.3 Android device QA
[x] Record reference device model, OS, resolution and build version for each test.
[x] Fresh install and launch test.
[x] Complete tutorial + 3 consecutive full matches.
[ ] Resume after app background, call/notification interruptions.
[x] Kill and relaunch, verify save/profile/memory integrity.
[ ] Airplane mode from first launch through completed rematch.
[ ] Stress test 6-unit compositions, many active units, heavy VFX.
[ ] Profile FPS/frame times, memory, battery and overheating.
[ ] Collect device logs and investigate all fatal exceptions and ANRs.
[ ] Test touch interactions on small and large landscape phone screens.
14.4 Player validation
[ ] Conduct internal usability sessions before external testing.
[ ] Define and run A/B test: adaptive versus non-adaptive VEX.
[ ] Record objective player recognition of actual adaptation.
[ ] Measure fairness, repeat play, control frustration and strategy exploration.
[ ] Revise design if adaptation only produces higher difficulty rather than interesting counterplay.
[ ] Document observed metrics; do not assert retention or popularity from theory.
---
15. Production Milestones and Evidence Gates
Milestone 1 — Foundation
[ ] Project opens cleanly in pinned Unity version.
[ ] Android debug build installs and launches.
[ ] Folder structure, CI, edit-mode tests and local save scaffolds verified.
[ ] Evidence: commit ID, build log, installation/screenshot, test results.
Milestone 2 — First playable combat prototype
[x] One Nexus arena, one Commander, six units, energy/nodes, timer, baseline VEX.
[ ] Complete 3-minute match from start to result, restart, and home.
[x] Valid Android touchscreen controls.
[ ] Evidence: device video/log and deterministic combat test suite.
Milestone 3 — Demonstrable learning
[x] Behavior observation, persistent memory and changed counterstrategy.
[x] Real evidence-based Rival Memory and match recap.
[ ] No AI cheating or fabricated adaptation statements.
[ ] Evidence: seeded profiles, before/after action traces, on-device rematches.
Milestone 4 — Vertical slice
[ ] Cohesive HUD, home, tutorial, first 3 campaign encounters, VEX character art/audio.
[ ] Reliable save recovery and pause/app interruption behavior.
[ ] Evidence: user walkthrough, device screenshots, performance logs.
Milestone 5 — Production MVP content
[ ] All 10–15 campaign encounters, endless, training, profile, settings, privacy.
[ ] Finished content validation, no broken buttons, acceptable balancing.
[ ] Analytics/crash/ad/purchases integrated only if approved and verified.
[ ] Evidence: full test suite, end-to-end device QA, release checklist.
Milestone 6 — Publishing readiness
[ ] Production package ID, version code/name, manifest, icons, store assets.
[ ] Current Google Play target SDK, privacy policy and App content compliance reviewed.
[ ] Protected release signing keystore, Play App Signing, signed AAB.
[ ] Internal testing release uploaded and installed from store distribution.
[ ] Ads/purchases/analytics console-delivery verified where included.
[ ] Pre-launch report reviewed; critical crashes, ANRs, security and policy blockers fixed.
[ ] Staged rollout approved with monitored crash, performance and retention metrics.
[ ] Never say "published" until store console and real production availability confirm it.

### 15.1 Additional Google Play and revenue checks

**P10 · Internal Play build** — The existing production gates above still apply. Start owner setup while P09 is in progress.
[ ] Confirm the Play Console account type and verification status, intended markets, audience, developer contact and eligibility for production access.
[ ] Validate a permanent application ID before first upload. Keep the development installation separate and document whether test progress can transfer.
[ ] Inspect the release bundle and Play-generated APKs for target API, ARM64, native library alignment and 16 KB support. Launch and play on both 4 KB and 16 KB Android environments.
[ ] Publish the privacy policy and surface it in the app. Reconcile the final manifest, local scouting, SDKs, data deletion, Data safety, app access, ads, age group and content rating.
[ ] Record the required testing track for this account. Where applicable, complete the qualifying closed test, document feedback and obtain production access.

**P11 · Optional cosmetic purchase pilot** — Proposed for approval. The current wallet uses earned currency only.
[ ] Confirm merchant eligibility, payments profile, payout setup, product ownership and markets before enabling paid offers.
[ ] Configure one non-consumable cosmetic bundle with Play-supplied localized pricing and an exact preview. Keep free rewards and combat unchanged.
[ ] Verify each purchase token, grant once only after confirmed payment, acknowledge it and reconcile restored, refunded or revoked ownership independently of the local wallet.
[ ] Run license tests for approval, decline, pending, cancel, lost connection, repeat delivery, reinstall and refund. Verify identical combat and working offline play without billing.
[ ] Reconcile store orders, refunds and actual net proceeds with Play reports after launch. Keep forecasts and test orders out of earned revenue.
---
16. Evidence and Documentation Protocol for Codex
For each completed batch, add a short record under an appended `Verified Batch Log` section with:
Date/time, branch and commit hash.
Scope and files changed (actual paths).
Test commands run and exact pass/fail counts.
Build artifacts produced (actual paths; no guessing).
Device model/OS and observed on-device behavior (if tested).
Screenshots/videos/log paths, if present.
Known limitations, blocked items, next priority.
Required checkpoint format:
```text
Batch ID:
Feature/bug:
Implementation evidence:
Tests executed + results:
Android device evidence:
Known issues / blockers:
Checklist items marked complete:
Next smallest verified step:
```
Never mark a feature complete on the basis of generated code alone if its definition of done requires gameplay, integration, device checks, or external console evidence.
---
17. Hallucination and Scope Drift Prevention Rules
[ ] Read both RIVAL documents before every substantial Codex work session.
[ ] Inspect actual repository contents before asserting a file/class/API exists.
[ ] If a file is missing, say so and create it only as part of approved task.
[ ] No copied EchoLock/Pocket Empire mechanics or completion evidence.
[ ] No invented implementation status, unit tests, hardware results or store approvals.
[ ] No automatic checking off whole sections after partial implementation.
[ ] No production claim with test-only ads, mock analytics, fake backend or placeholder AI.
[ ] Preserve release scope unless user explicitly authorizes a change.
[ ] For missing numbers not specified in design, label `TBD` and implement configurable values only after review.
[ ] For any proposed change, update summary, checklist, tests and release notes coherently.
[ ] Keep simulation truth distinct from text/UI representation.
[ ] Explain uncertainty and stop at inaccessible credentials/devices rather than pretending tasks are complete.
[ ] Report exactly what has been verified and exactly what remains.
---
18. Work order
Current priority is first-time player feedback in §0.7. The Play build and proposed cosmetic pilot are tracked in §15.1. Campaign, audio, accessibility and store gates remain open.

Original development sequence for reference
Establish Unity project/toolchain and tests.
Implement deterministic match state, timer and scoring.
Build Nexus arena, navigation, cores and capture nodes.
Implement energy economy and six data-driven units.
Implement Vanguard touch controls/skills and baseline VEX tactics.
Complete 3-minute battle-to-result loop on an Android device.
Build typed observation events and explainable persistent rival memory.
Implement fair strategy selection and validate learned counterplay.
Build Rival Memory UI and truthful post-match reports.
Implement safe local save, tutorial and introductory campaign.
Finish profile, settings, privacy, accessibility and content polish.
Test across devices, balance, assess user interest, and complete release integrations.
Prepare signed store-distributed release only after evidence gates pass.
Current workflow: `Tools/FreeAndroid.ps1` runs standalone simulation tests and builds the development APK. Continue device testing through this route. Keep Unity acceptance criteria separate.
---
Verified Batch Log
Batch ID: P01, 2026-12-18 00:32 IST. Local branch main, no commit created.
Feature: First Windows playtest and Unity Android project scaffold.
Implementation evidence: `Assets/_RIVAL/Scripts/Simulation`, `Assets/_RIVAL/Scripts/View`, `Assets/_RIVAL/Scenes/Nexus.unity`, `Assets/_RIVAL/Runtime/NexusHost.cs`, `Assets/_RIVAL/Editor/BuildRival.cs`, `Tools/Desktop.cs`, `ProjectSettings` and `Packages/manifest.json`.
Tests executed: `Tools/Test.ps1` 11 passed, 0 failed. Includes 36 simulated battles and 300 paired seeds. North openings changed from 100 to 234 with 8 of 10 previous openings north. `Tools/CheckUnity.ps1` compiled the C# sources against the Editor assemblies. `Tools/Preview.ps1 -Smoke` passed a scripted desktop match, rematch and memory view. Screens in `Builds/Home.png`, `Builds/Nexus.png`, `Builds/Guide.png`, `Builds/Paused.png`, `Builds/Results.png` and `Builds/Memory.png`.
Android device evidence: None for RIVAL. No APK produced. Unity returned 198, no valid Editor license, in `Logs/license-recheck.log`.
Known limitations: Prototype vector presentation, trial stats, fixed lanes, no obstacles, no ultimate or command pulse, only opening-lane adaptation. No production balance, Android performance, or human playtest evidence.
Checklist items marked complete: Only the specific local evidence in section 0. No production milestone has passed.
Next smallest verified step: Validate import and play mode in the licensed Editor before signing off on a phone build.

Batch ID: P02, 2026-12-18 00:52 IST. Local branch main, no commit created.
Feature: Free .NET 10 Android prototype with native Canvas, landscape touch controls and pause handling. The original Unity route still returns 198 during activation.
Implementation evidence: `Android/MainActivity.cs`, `Android/Rival.Android.csproj`, `Android/Properties/AndroidManifest.xml`, `Android/Resources/drawable/rival.xml`, `Tools/Standalone/Rival.Tests.csproj`, `Tools/FreeAndroid.ps1`. Uses the same simulation and view files as P01.
Tests executed: `Tools/FreeAndroid.ps1` ran 11 standalone tests, all passed. Build finished with 0 warnings and 0 errors. APK v2 and v3 signatures verified. Development APK `Builds/RIVAL-dev.apk`, 3,069,238 bytes, SHA-256 `612A8AFEA2AB41105B5615C79530422CE7778CE152BB58BCE72BE69A7026180E`.
Android device evidence: OnePlus CPH2613, Android 16, 2412 × 1080 landscape, package `com.rivalgame.nexus.dev`, version 0.1.0 (1). Installation succeeded. The app opened, a north Assault Drone was deployed, Vanguard moved and dashed, and pause, resume and confirmed abandonment returned to the unchanged home record. Captures in `Builds/OnePlus-Home.png`, `Builds/OnePlus-Battle.png`, `Builds/OnePlus-Pause.png` and `Builds/OnePlus-Return.png`. Build log in `Logs/FreeRelease.log`.
Known limitations: The Android check was a short, automated touch session. No complete phone match, save migration, long-term performance, multi-device test or store approval is claimed.
Checklist items marked complete: Native Android prototype build and initial phone check only.
Next smallest verified step: Complete a full match and rematch on a test profile, then verify local memory after process restart.

Batch ID: P03, 2026-12-18 00:59 IST. Local branch main, no commit exists.  
Feature: Evidence audit of all 418 original checklist items. No game logic, balance values or phone data were changed.  
Implementation evidence: `CHECKLIST.MD`, reproducible audit in `docs/ChecklistAudit.cs`, output in `docs/ChecklistAudit.txt` and per-match data in `Logs/ChecklistMatches.csv` (regenerated locally). The game and build files remain as recorded in P01 and P02.  
Tests executed: From the project root with the .NET 10 SDK, run `dotnet run --project Tools/Standalone/Rival.Tests.csproj -c Release` and `dotnet run --file docs/ChecklistAudit.cs -c Release`. The original suite passed 11/11. All 7 additional audit groups passed, including replay comparisons. The Android APK hash matched P02 and both v2 and v3 signature verification passed. No new build was needed.  
Simulation evidence: Six input scripts × two history conditions × seeds 1–300 produced 3,600 scenarios, each replayed once. The same seeds yielded 100 north openings per 300 fresh runs and 234 per 300 runs with eight north openings in ten completed matches. All 600 checked recap messages agreed with the recorded decisions, including 208 explicit north-history explanations.  
Balance observations: The scripts won 11 and lost 3,589. Only the advance-and-dash script won any matches. Mean duration was 54.11 seconds, range 35.3–131 seconds. No run reached the timer or went 20 consecutive seconds without damage. This inactivity measure cannot rule out individual stuck units. Timer outcomes were checked with controlled fixtures. Scripted outcomes do not estimate human win rates.  
Android device evidence: Reused P02 screenshots and installation evidence. No new live device session in P03.  
Known issues and blockers: See §0.5. Balance and player comprehension still need human testing. No store or production approval is inferred.  
Checklist items marked complete: 142 newly verified boxes in §§0–15. The original wording and order of requirements are preserved apart from correcting the design document filename.  
Next smallest verified step: Check full-match persistence on a separate phone test profile.

Batch ID: P04, 2026-12-18 01:21 IST. Local branch main, no commit created.
Feature: Playtest 0.1.1 graphics update for The Nexus. The battle view adds illuminated lanes, crystal cores, role-specific unit art, team symbols, node status under the timer, separated health bars and a respawn indicator on Dash. No changes to the simulation, input mapping, trial stats or save format.
Implementation evidence: `Assets/_RIVAL/Scripts/View/Arena.cs`, `Assets/_RIVAL/Scripts/View/Art.cs`, `Android/MainActivity.cs`, `Android/Rival.Android.csproj`, `Tools/Desktop.cs`, `Tools/Windows/Rival.Windows.csproj` and `Tools/Preview.ps1`. Windows security blocked an intermediate Mono-built preview. The Windows project now builds with the Microsoft .NET SDK for .NET Framework 4.8. Security settings were unchanged.
Tests executed: `Tools/Preview.ps1 -Smoke` passed on the SDK build. Compare `Builds/v0.1.0/Nexus.png` with `Builds/Nexus.png`. Additional Windows captures in `Builds/Nexus-Start.png`, `Builds/Nexus-Combat.png`, `Builds/Nexus-Lanes.png` and `Builds/Nexus-Late.png` show the touch layout. `Tools/FreeAndroid.ps1` passed all 11 tests. All 7 audit groups passed again, including 3,600 replay comparisons. `Tools/CheckUnity.ps1` passed reference compilation.
Android build evidence: Version 0.1.1 (2), ARM64, 3,081,526 bytes, SHA-256 `A3CD88CEC4B6B0B4E9C4633C940A4B6C2D942C321FEAC1AE2B9AFA933394F482`. Zero warnings or errors in `Logs/GraphicsBuild.log`. APK signatures v2 and v3 verified. Package ID and signing certificate match P02.
Android device evidence: ADB listed no connected device. The new APK has not been installed or tested on the OnePlus. Small-screen readability, effect clarity, frame rate and production art remain open. Checklist count remains 151 of 418.
Next smallest verified step: Check the update on the OnePlus during a crowded fight and respawn, then test persistence on a separate test profile.

Batch ID: P05, 2026-12-18 01:29 IST. OnePlus update and launch.
Installed the P04 APK over version 0.1.0 on the OnePlus Nord CE4 (CPH2613) using `adb install --no-incremental -r`. Android reported success, version 0.1.1 (2) and an unchanged first installation time. A cold launch opened the home screen with a record of 1 win, 1 loss and 0 draws. See `Builds/OnePlus-v011-Launch.png`.
No new match was started. Battle graphics, performance and full save migration remain unverified on this build. No additional checklist boxes were marked.

Batch ID: P06, 2026-12-18 02:45 IST. Vanguard steering playtest 0.1.2 (3).
Scope and evidence: `docs/Steering.md`, `Assets/_RIVAL/Scripts/View/Play.cs`, `Arena.cs`, `Art.cs`, `Android/MainActivity.cs` and `Tools/Standalone/SteeringTests.cs`. The stick starts neutral under the thumb. Movement and Dash compensate for arena perspective. Vanguard, his shadow and health bar move between fixed combat ticks. No combat stats or save format changed.
Checks: `Tools/Test.ps1` and `Tools/FreeAndroid.ps1` each passed 16 tests including 5 steering groups. `Tools/Preview.ps1 -Smoke` and `Tools/CheckUnity.ps1` passed. The P03 audit again passed 3,600 replay comparisons. Simulated 30, 60, 90, 120 and 144 Hz input gave the same travel over one second. These are input tests, not measured hardware frame rates.
Android: `Logs/SteeringBuild.log` records zero warnings and errors. Signed ARM64 APK SHA-256 `6545EEC49F2972C82B6361832752F462C8D72FEE4B9083430FAF2AF4CF49395C`. Installed over 0.1.1 and launched on CPH2613. In `Builds/OnePlus-v012-{Start,Steer,Stop,Still,Right}.png` the left edge of Vanguard's health bar moved from (803,388) through (803,339) to (803,231), stayed there after release and then moved to (909,231). A straight vertical swipe previously had 2.28 horizontal pixels of projected movement per 8.5 vertical pixels at design resolution. The new swipe showed zero lateral drift.
The test match was paused and abandoned. The record display matched pixel for pixel in `Builds/OnePlus-v011-Record.png`, `Builds/OnePlus-v012-Home.png` and `Builds/OnePlus-v012-Return.png`. Multi-finger Dash was checked in software. Human control preference and responsiveness under load remain open. No extra boxes checked.

Batch ID: P07, 2026-12-18 07:05 IST. Offline lobby and progression, version 0.1.3 (4), local main, no commit created.
Scope: The requested home, profile, shop and currencies are documented in `docs/Lobby.md`. The playtest adds Prisms alongside Tech Credits. Rewards and prices are trial values. No payments, ads, online services or gameplay advantages were added.
Implementation: `Assets/_RIVAL/Scripts/Simulation/{Economy,Record,Battle}.cs`, `Assets/_RIVAL/Scripts/View/{Hangar,Lobby,MenuInput,Store,Play,Art,Arena}.cs`, the Windows and Android hosts, and `Tools/Standalone/LobbyTests.cs`. See `docs/Verification.txt`, `docs/ChecklistAudit.txt`, `Builds/Smoke.txt` and `Logs/LobbyBuild.log`.
Evidence for the 17 added checks: `Tools/Preview.ps1 -Smoke` renders the profile, settings, six troops, Vanguard, equipment, practice and results. `MigrateV1InventoryAndSettings` verifies identity, settings, equipment, exact-balance spending, re-equipping and backup recovery. `CancelInsufficientAndFailedPurchase` verifies cancel, insufficient funds and rollback. `ExactlyOnceProgressAndPractice` verifies the three result payouts, immediate and delayed duplicate callbacks, abandoned matches, isolated training and rematches. `CosmeticsPreserveBattle` compares per-tick combat before and after cosmetic changes. `SteeringAndMenuSettings` checks the switches and actual stick travel. All 21 tests passed through both standalone runners. The 3,600 replay audit, Windows playthrough and Unity reference compilation passed.
Device proof: `Builds/OnePlus-beforeLobby.png` shows the old record. The signed 3,097,910-byte APK was installed over 0.1.2 on the OnePlus Nord CE4. SHA-256 `04D1EE9217C7928A3608D678D9B9FB18D1E3E7D0A732FB3C241B639F5295D438`. See `Builds/OnePlus-v013-Home.png`, `-Armor.png`, `-Emblems.png`, `-Practice.png` and `-Pause.png` with the same prefix. The profile capture was identical before and after exiting practice. After stopping the app and launching again, the Profile and Memory captures matched their pre-restart files byte for byte.
Limits: The phone check did not spend credits, rename the owner or finish a recorded match. Purchase and payout tests used disposable local records. Duplicate protection applies to finalized battle instances. Durable match IDs, crash injection during a write, full campaign, audio settings, release tuning and store acceptance remain open. Next test a complete duel and purchase on a separate Android test profile.

Batch ID: P08, 2026-12-18 07:33 IST. Shared rivals and arena progression, playtest 0.2.0 (5).
Scope change: The user authorized four more opponents and progressively harder maps for offline duels. This replaces the earlier single-rival and single-arena restrictions in §2. The 20 new checks cover three plans, evidence-based adaptation and the verified portions of §8. The total remains 418 items.
Implementation: See docs/Rivals.md, Simulation/{Circuit,Scout,Tactics,Record,Battle}.cs and View/{Matchups,Play,MenuInput,Lobby,Arena,Art}.cs under Assets/_RIVAL/Scripts. Each rival can use the same 12-duel history. The map is selected independently of the shared statistics. Both sides use the same spawn, attack, energy, unit and Dash rules. Actors now decide whether they can attack before any actor walks.
Evidence: Both test runners passed 27 tests. Tools/Standalone/RivalTests.cs covers observed timing, deployment mix, node and lane reversal, sample thresholds, read/write isolation, migration, invalid samples, and progression over 17 consecutive starts. It checks 90 mirrored unit pairs across the five maps. Changing the player's private hand and charge left the rival's actions unchanged across all 25 pairings. The public snapshot used for these actions was ten ticks old. See docs/Verification.txt, Builds/Smoke.txt and Logs/RivalsBuild.log.
Adaptation: In 300 paired seeds per rival with eight repeated north openings, north responses rose from 100 to 252 for VEX, Krait and Bastion, 159 to 269 for Nyx and 67 to 243 for Oracle. A separate eight-in-ten VEX fixture produced 242 versus 100. The audit repeated 3,600 scenarios with matching per-tick results and checked 600 recap explanations. See docs/ChecklistAudit.txt.
Device proof: The 3,110,198-byte signed development APK upgraded 0.1.3 in place on the OnePlus Nord CE4. SHA-256 4805CFEB91340EE2342690ED2DA85E67B44D7BEBB23318A34F7133CB77AD1404. See Builds/OnePlus-beforeRivals.png and Builds/OnePlus-v020-*.png. Level 2, 200/300 XP, 2 wins, 6 losses, 600 credits and 12 prisms survived. Oracle on Nightfall was available in Practice only at this level. The profile image matched after leaving practice. The profile and memory images matched again after a cold restart.
Limits: The phone test avoided recording a match on the owner's profile. New match statistics and rewards were tested with disposable records. Six simple scripts won only 13 of the 3,600 VEX scenarios. These results depend on the scripts and do not establish human balance or a strictly increasing win difficulty. Human playtests, a complete decision trace, durable match IDs, production QA and the campaign remain open.

Batch ID: A01, 2026-12-18 08:16 IST, release readiness audit on local main. No commit, game change, upload or new binary.
Documents updated: CHECKLIST.MD, PROJECT SUMMARY.MD, README.md and docs/PlayReadiness.md. Next priority is P09.1, a guided first duel that preserves the regular record.
Evidence: See docs/PlayReadiness.md, docs/Verification.txt, docs/ChecklistAudit.txt, Logs/ReleaseAuditTests.txt and Logs/ReleaseReplay.txt. The .NET runner passed 27 tests with zero failures. The seven replay audit groups passed and all 3,600 scenarios matched the prior report. The OnePlus installed APK matched the local SHA-256. Checks on the development APK passed for signature integrity, ZIP alignment and all ten ARM64 ELF libraries. The phone uses 4 KB pages.
Checklist changes: §0.6 adds 20 verified details from the graphics, controls, lobby, shop and rival work. Existing checks closed in §§3.4, 8.5, 10.2 and 14.1 cover faction identifiers, the pre-build test gate, migration and reload, and two AI test groups. Duplicate protection is limited to the running battle object. §0.7 and §15.1 add 17 open tasks. No Play Console, purchase, release bundle, human balance or 16 KB runtime acceptance is inferred.

Batch ID: P09, 2026-12-18, local main, no commit created. RIVAL 0.3.0 (6).
Implementation: Assets/_RIVAL/Scripts/Simulation/{Battle,Record}.cs and View/{FirstDuel,Play,Art,Arena,Lobby,MenuInput}.cs. Android/Rival.Android.csproj and Android/Properties/AndroidManifest.xml provide the app identity. Tools/Desktop.cs, Tools/Windows/Rival.Windows.csproj and Tools/Preview.ps1 provide the Windows and temporary trial builds. See docs/P09.md.
Tests: Tools/FreeAndroid.ps1 and Tools/Test.ps1 each passed 34 tests, including seven in Tools/Standalone/FirstDuelTests.cs. Tools/Preview.ps1 -Smoke and Tools/CheckUnity.ps1 passed. The latter is reference compilation only. The seven docs/ChecklistAudit.cs groups passed with 3,600 deterministic comparisons and 600 recap checks. Reports are docs/Verification.txt, docs/ChecklistAudit.txt, Builds/Smoke.txt and Logs/FirstDuelBuild.log.
Android evidence: Builds/RIVAL-dev.apk upgraded the OnePlus Nord CE4 in place. Installed SHA-256 9190940673B6834311D6B51175AB3350F92BBAD56C48064F4394230B7CB214B5. The prior level 3 record and wallet survived. Builds/RIVAL-Trial.apk is a separate profile. The trial ran a guided duel, background pause, force-stop and interruption recovery, then three normal offline duels. Three losses, two center and one south openings, 180 credits, 3 Prisms and 150 XP matched the result screens. The profile, memory and scouting captures matched after restart. See Builds/OnePlus-Trial-*.png and Builds/OnePlus-v030-Home.png.
Limits: The trial has no Internet permission. Airplane mode and incoming calls were not tested. File failures and interrupted replacement were simulated on the host. The Android force-stop occurred during play. No combat balance changes, ad integration, cloud services or Play upload were made.
