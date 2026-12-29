# First playable · December 18, 2026

Scope approved for this pass includes adjustable trial values. The design document remains authoritative for the match rules. These trials do not establish release balance.

| Feature and behavior | Input data | Screen | Failure behavior | Persistence | Test and completion evidence |
|---|---|---|---|---|---|
| Start, pause, resume, abandon and rematch | Match phase, 20 Hz clock | Home, Nexus, pause, results | Ignore actions outside combat and stop the clock on focus loss | Only completed matches count | State and restart tests, interactive preview |
| Three lanes, deploy and fight | Trial roster, mirrored positions, deck, energy, node presence | Nexus | Reject illegal lanes, insufficient energy and cap overflow without spending | Per match | Economy, rotation, capture, simultaneous damage and score tests |
| Vanguard moves, attacks automatically and dashes | Stick or keys, arena bounds and cooldown | Nexus | Clamp position, ignore cooldown taps | Per match | Movement, cooldown and respawn tests |
| VEX chooses deployments using a baseline policy | Own hand and energy, public board state, prior completed openings | Nexus and recap | Same deployment checks as player. No evidence means no learned claim | Completed first-lane observations only | Reproduce decisions and compare fixed openings with fresh memory |
| Preserve rivalry record | Versioned local file with counters | Home and result | Recover from valid backup or visibly disable writes on unsupported or invalid data | Atomic local replacement | Round trip, corruption, interruption and duplicate tests |
| Boot Unity and offer a portable Windows playtest | Shared C# model and drawing commands | All | Document toolchain failures separately | Separate playtest data per host | Compile adapters, run headless tests, inspect preview frames. Unity and device sign-off require real runs |

The simulator applies input before each step. VEX orders, movement, attacks, simultaneous health resolution and capture precede the next tick. Energy uses the node state at tick start. Uncontested presence flips a node in five seconds. Contest freezes progress and awards no time or income bonus. Empty nodes retain ownership and reset partial capture. Three fixed attack paths converge on the cores. The first slice omits obstacles, fog, campaign, purchases and telemetry. A full 3D production scene, full Commander kit, complete adaptive system and release gates remain open.
