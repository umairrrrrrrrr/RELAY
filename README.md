# RELAY

**[Download RELAY for Windows x64 (117 MB)](https://github.com/umairrrrrrrrr/RELAY/releases/download/v1.0.0/RELAY-Precision-Windows.zip)** · [Release notes](https://github.com/umairrrrrrrrr/RELAY/releases/latest)

**A single-player parkour and combat game for Windows x64 by Muhammad Umair Sheikh.**

Race across rooftops, fight through patrols and defeat the district boss to open the extraction lift. The campaign covers **857 metres across four districts**. Near each finish, choose between a slide under the steps and a wall run toward a moving platform. Each route has its own reward.

![Kira jumps for a signal above the first gap on Cinder Line](Media/RELAY-Cinder-Line.png)

## Game and project documents

| Document | Read | Editable file |
| --- | --- | --- |
| Game design document | [PDF · 7 pages](Docs/RELAY-Game-Design.pdf) | [Word](Docs/RELAY-Game-Design.docx) |
| Class presentation | [PDF · 10 slides](Docs/RELAY-Presentation.pdf) | [PowerPoint with presenter notes](Docs/RELAY-Presentation.pptx) |
| Technical report | [PDF · 6 pages](Docs/RELAY-Technical-Report.pdf) | [Word](Docs/RELAY-Technical-Report.docx) |

[Full controls and rewards](Docs/Controls.txt) · [Credits and licences](Docs/ThirdPartyNotices.txt)

## Play on Windows

1. [Download RELAY-Precision-Windows.zip](https://github.com/umairrrrrrrrr/RELAY/releases/download/v1.0.0/RELAY-Precision-Windows.zip) from GitHub Releases. Choose the game ZIP under **Assets** if you open the release page.
2. Right-click the ZIP and select **Extract All**. Use a folder you can write to on the PC.
3. Open **RelayPrecision** and double-click **Relay.exe**. Keep the executable beside Relay_Data, UnityPlayer.dll and the other libraries.

The game runs offline with a keyboard. You only need Unity to build from source.

At the home screen, use **A / D** to choose a district, **C** to change runner and **V** to cycle modes. Press **Enter** to start. Press **H** for the field manual or **O** for settings. Saves and unlocks are local to the Windows profile.

## Choose a mode

- **Campaign** — Defeat all 37 opponents across the four districts, including the four bosses. A finish earns one medal. Avoid a respawn and meet the time target to earn the other two.
- **Endless Practice** — Chain districts without a time limit. The fourth exit takes you back to Cinder Line. You can pass enemies and keep running for a distance record.
- **Gauntlet** — Survive five waves in a single district. Fight two guards in wave four and the boss in wave five. Recover one HP between waves.

| District | Length | Opponents | Target | Boss |
| --- | ---: | ---: | ---: | --- |
| Cinder Line | 165 m | 6 | 46 s | Counter Ram’s charge. |
| Night Current | 190 m | 8 | 53 s | Slide under Siren’s beam. |
| Blast Furnace | 234 m | 10 | 67 s | Jump over Kiln’s shockwave. |
| White Silence | 268 m | 13 | 79 s | Move away from Rime’s spike markers. |

![Rook climbs the cyan steps over the spike bed in Night Current](Media/RELAY-Night-Current.png)

## Controls

| Key | Action |
| --- | --- |
| A / D | Move left or right. Run into a low crate to vault it. |
| Space | Jump. Take off close to a shutter or striped board to catch the lip from either side. |
| W + D | Wall run at the marked approach. |
| S | Slide, drop from a hang or strike down in midair. |
| J | Jab, cross and uppercut. Press in the air for a jumping punch. |
| K | Roundhouse and push kick. Press in the air for a flying kick. |
| L | Defend just before impact to counter. |
| Left Shift | Spend 30 Flow to dash. |
| Q / E / Space twice / F | Use Shockwave, Aegis, Air Step or Overdrive once unlocked. |
| X | Use the runner’s signature power at full charge. |
| Esc / R / B | Pause, restart or toggle sound. Press M while paused to return home. |

Release movement after a catch to hang. Hold toward the ledge or press Space to climb. At the steps, jump up each tread or slide under the first one to reach the street route.

## Runners and progression

Kira’s **Slipstream** adds speed and protection. Vale’s **Iron Guard** shields the runner and strengthens attacks. Rook’s **Aftershock** hits nearby enemies together. Campaign finishes and Gauntlet wins earn mastery XP for the selected runner.

Press **Tab** to choose an accent, a weapon and a module. Press **U** to unlock and upgrade four shared abilities. Each has three ranks. Daily missions, district seals, route caches and personal records reward repeat runs.

## Build from source

1. Clone the repository and add its root in Unity Hub.
2. Open it in Unity **6000.6.2f1** and let the editor restore the packages.
3. Open [CinderLine.unity](Assets/Scenes/CinderLine.unity) and press Play. The same scene loads all districts and modes.
4. In Build Profiles, select Windows x86-64. Enable only the CinderLine scene, build to a separate folder and name the executable Relay.exe.

The [game scripts](Assets/Relay) share movement, collision and combat logic across districts. The [audio sources](Tools/Audio) include the score, percussion, ambience and effects generators. Rendered audio ships with the project.

## Verification

[Unity Play Mode checks](Tests/PlayChecks) covered both campaign paths in all four districts, 588 landing cases, 120 obstacle catches and 80 climbs to the moving deck. The [technical report](Docs/RELAY-Technical-Report.pdf) explains the checks and records the Windows launch test.

## Storefront concept

The [Google Play mockup](Docs/RELAY-Play-Store.pdf) uses Windows gameplay captures to illustrate a possible Android listing. The finished game runs on Windows. Mobile development is separate.

[Listing image](Docs/RELAY-Play-Store.png) · [App icon](Media/RELAY-Icon.png) · [Feature graphic](Media/RELAY-Feature.png)
