# RELAY

A single-player rooftop parkour and combat prototype for Windows by Muhammad Umair Sheikh. Built with Unity 6.6 and C#.

![A leap above the Flood District in Night Current](Media/Leap.png)

A clean run takes more than speed. Every guard must be defeated before the exit opens. A checkpoint only activates once the earlier guards are clear. Each route awards one star for finishing, another for avoiding respawns and another for meeting the target time.

[Windows build](https://github.com/umairrrrrrrrr/RELAY/releases/latest) · [Gameplay clip](Media/Relay-Motion.mp4) · [Project credits](ThirdPartyNotices.txt)

## Design files

- [Game design document](Docs/RELAY-Game-Design.pdf) · [Editable Word document](Docs/RELAY-Game-Design.docx)
- [Project presentation](Docs/RELAY-Presentation.pdf) · [PowerPoint](Docs/RELAY-Presentation.pptx)
- [Google Play listing concept](Docs/RELAY-Play-Store.png) · [PDF](Docs/RELAY-Play-Store.pdf) · [Icon](Media/RELAY-Icon.png) · [Feature graphic](Media/RELAY-Feature.png)

## Play on Windows

Download the game ZIP from Releases, extract the whole folder and run Relay.exe. Choose Cinder Line and press Enter. Hold D to vault the first cyan crate, press S before the shutter and jump just before the roof edge. Tap J three times as you approach the first guard.

| Input | Action |
|---|---|
| A / D or arrow keys | Move and choose a route |
| Space | Jump or launch from a slide |
| S or Down | Slide on a roof or dive in the air |
| J | Strike, chain a combo or kick in midair |
| K | Parry an incoming strike |
| Left Shift | Spend 30 flow on a dash |
| Tab / H | Open the shop or field manual from the menu |
| B / R / Esc | Toggle sound, retry or pause |

## Campaign

| Route | Distance | Guards | Target | Challenge |
|---|---:|---:|---:|---|
| Cinder Line | 121 m | 5 | 32 s | Vault crates and slide through shutters |
| Night Current | 146 m | 7 | 39 s | Time jumps over live coils in the rain |
| Blast Furnace | 169 m | 9 | 48 s | Use recharge pads and dash through phase walls |
| White Silence | 194 m | 11 | 58 s | Combine slide launches, phase walls and faster guards |

## Open the source

1. Clone this repository and add its root folder in Unity Hub.
2. Use Editor 6000.6.2f1. Let Unity restore the packages in Packages/manifest.json.
3. Open Assets/Scenes/CinderLine.unity and press Play. The rigged characters load at runtime. All four routes share this scene.
4. For a local build, choose Windows x86-64 and include CinderLine as the first enabled scene.

## Implementation

The C# scripts in Assets/Relay share the NightRun component. NightRun.cs handles traversal and combat. Campaign.cs defines routes, loadouts and local progress. HumanRig.cs and Performance.cs retarget captured motion and solve limb placement. Rooftops.cs and Districts.cs draw the environment. Interface.cs draws the menus and HUD. SoundBank.cs synthesizes the effects.

This is a work in progress. Vaults combine a captured tuck with hand placement. Slides and ledge catches use procedural animation. The Android storefront is a design study only. The tested build uses keyboard input on Windows.

## Credits

The game uses the [Microsoft Rocketbox Avatar Library](https://github.com/microsoft/Microsoft-Rocketbox) and [CMU Graphics Lab motion data](https://mocap.cs.cmu.edu/) converted to BVH by Bruce Hahn. See [ThirdPartyNotices.txt](ThirdPartyNotices.txt) for the license, attribution and recordings used.
