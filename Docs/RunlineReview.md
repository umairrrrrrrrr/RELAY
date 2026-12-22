# RELAY Runline playability review

This historical review covers the earlier Runline build. See the [technical report](RELAY-Technical-Report.pdf) for the finished Windows game and its latest test results.

## Findings and fixes

| Area | Reproduction | Resolution |
| --- | --- | --- |
| Roof edges | Move toward a roof while facing back. A grab could target the other end of the roof. | Choose the face by travel direction and reject targets outside reach. |
| Sky route | Stand on either upper deck. Repeated landings triggered particles, audio and the recovery pose every simulation step. | Keep the rider grounded until jumping or leaving the deck. |
| Vault | Press jump as a low vault begins. The old animation changed its entire path midway through the move. | Redirect only the remaining travel and keep the hand target on the crate. |
| Air Step | Spend the jump before catching a ledge, then kick away. | A wall kick now refreshes Air Step if unlocked. This is a traversal balance change. |
| Vale | Trigger Iron Guard before buying Overdrive. Attacks gained no extra damage. | Give at least one bonus damage. A shorter shield or power cannot shorten an existing effect. |
| Combat | Parry beside Rime after leaving the marked area, or face a guard during a fatal exchange. | Count only connecting boss attacks, respect a guard's facing and stop processing attacks and rewards on death. |
| Pause and practice | Pause with movement inputs queued or leave the game during practice. | Clear buffered actions on pause and save the distance record on focus loss and normal exit. |
| Feedback | Disable alerts and approach a locked lift. | Show the number of remaining guards. Boss attack warnings also remain visible. Ability bindings and quick settings are available on pause. |

## Checks

- The initial test set reproduced seven failures. All 13 checks in the expanded reviewQA suite passed after changes.
- 54 landing and jump-off cases passed across three obstacle types, three approach distances, two directions and three simulation rates.
- Scripted movement completed all eight campaign paths with zero falls. The motion check sampled 6,777 poses for invalid joint positions.
- The practice circuit reached 857 metres and looped. Tests also exercised all four boss attacks and defenses, three signature powers and daily reward limits.
- Inspected both pause layouts and the boss and exit warning states in Play Mode.

## Remaining risks

The automated runner times its defenses precisely and finished every route at full health. That is a useful repeatable test, but gives little evidence about difficulty for a new player. Next, observe first attempts with the help screen closed, particularly the upper path launch and Rime's timing. Verify persistence with a throwaway Windows profile and test the HUD on a narrow display. The current checks do not measure frame pacing, perceived animation naturalness or retention.
