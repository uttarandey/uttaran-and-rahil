# Shared rivals · 0.2.0 playtest

The requested expansion adds four opponents and four maps to the original duel. Auto rotates opponents and uses the highest unlocked map. A player can pick any opponent and replay unlocked maps. All arenas unlock for unrecorded practice. The two sides have mirrored routes, identical cards, stats, energy, dash, respawn and capture rules. Level only unlocks arenas. Higher difficulty comes from terrain, holding objectives longer and changes in the opponents' decisions.

Only legal deployments, public damage, commander positions, completed dashes and capture events count. Collect local summaries during the match and add them once to a rolling profile after a regular victory, loss or draw. The profile is common to all rivals. Practice, abandoned matches and interrupted games do not update it. Preserve earlier openings and progression when migrating. Missing observations remain unknown. Reject malformed or newer records and retain the existing backup policy.

The planner sees a delayed public board, its own cards and energy, objective rules and estimates from completed duels. It cannot read touches, the player's hand, future actions or wallet. The HUD names the opponent, map and unavailable node. The lobby previews maps and rivals. The memory screen distinguishes recorded data from estimates and the recap identifies a decision actually made.

Test mirrored travel, objectives, energy, cooldowns and unit caps on every map. Compare fixed seeds with empty, repeated and reversed habits. Check private information invariance, delayed reactions, replay determinism, save migration and practice isolation. Smoke-test the UI and the connected phone without changing the player's record.
